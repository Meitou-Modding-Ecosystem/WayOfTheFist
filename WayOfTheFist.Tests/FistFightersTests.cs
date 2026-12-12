using Meitou.Data;
using Meitou.Data.Fcs;

namespace WayOfTheFist.Tests;

/// <summary>
/// The game's martial artists carry a fist weapon at the hip now and then, and keep what they had.
/// </summary>
public sealed class FistFightersTests
{
    /// <summary>
    /// The three fist weapons.
    /// </summary>
    static readonly string[] Weapons = [BeakGauntlets.Weapon, DogKnuckles.Weapon, CrabFoot.Weapon];

    /// <summary>
    /// A first aid kit standing in for what a carrier already has in its weapons list.
    /// </summary>
    const string Kit = "209-gamedata.base";

    [Fact]
    public void Every_carrier_has_each_fist_weapon_once_at_the_hip_beside_what_it_had()
    {
        string game = Game(FistFighters.Characters);
        var data = Load(game, FistFighters.Arming(GameDatabase.Load(Order(game)), Weapons));

        foreach (string id in FistFighters.Characters)
        {
            var weapons = data.Find(id)!.GetReferences("weapons");
            Assert.Equal([Kit, .. Weapons], weapons.Select(r => r.TargetStringId));
            foreach (var w in weapons.Skip(1))
            {
                Assert.Equal(1, w.Values.Value0);
                Assert.Equal(0, w.Values.Value1);
                Assert.Equal(FistFighters.Chance, w.Values.Value2);
            }
        }
    }

    [Fact]
    public void A_carrier_rolls_a_fist_weapon_less_often_than_bare_fists()
    {
        int total = Weapons.Length * FistFighters.Chance;

        Assert.InRange(total, 1, 49);
    }

    [Fact]
    public void A_character_the_game_lacks_is_left_out()
    {
        string game = Game(FistFighters.Characters[..1]);

        var arming = FistFighters.Arming(GameDatabase.Load(Order(game)), Weapons).ToList();

        Assert.Equal(FistFighters.Characters[0], Assert.Single(arming).StringId);
    }

    /// <summary>
    /// A synthetic game file with the fist weapons and <paramref name="characters"/>, each with the kit in its weapons list.
    /// </summary>
    static string Game(IEnumerable<string> characters)
    {
        var file = new FcsFile();
        foreach (string weapon in Weapons) file.Records.Add(new FcsRecord { StringId = weapon, RecordType = FcsRecordType.Weapon, Name = weapon });
        foreach (string id in characters)
        {
            var character = new FcsRecord { StringId = id, RecordType = FcsRecordType.Character, Name = id };
            character.References["weapons"] = [new FcsReference(Kit, 0, 0, 0)];
            file.Records.Add(character);
        }

        return Write(file);
    }

    /// <summary>
    /// The game file with the mod's <paramref name="changes"/> loaded after it, as the data phase applies them.
    /// </summary>
    static GameDatabase Load(string game, IEnumerable<FcsRecord> changes)
    {
        var mod = new FcsFile();
        mod.Records.AddRange(changes);
        var order = Order(game);
        order.Entries.Add(new LoadOrderEntry("WayOfTheFist.mod", Write(mod)));
        return GameDatabase.Load(order);
    }

    /// <summary>
    /// A load order of the game file alone.
    /// </summary>
    static LoadOrder Order(string game)
    {
        var order = new LoadOrder();
        order.Entries.Add(new LoadOrderEntry("gamedata.base", game));
        return order;
    }

    /// <summary>
    /// <paramref name="file"/> written to a new temporary file.
    /// </summary>
    static string Write(FcsFile file)
    {
        string path = Path.Combine(Directory.CreateTempSubdirectory("wayofthefist").FullName, "data.mod");
        FcsWriter.WriteFile(file, path);
        return path;
    }
}
