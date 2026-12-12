using Meitou.Data;
using Meitou.Data.Fcs;
using Meitou.Data.Gameplay.Economy;

namespace WayOfTheFist.Tests;

/// <summary>
/// The fist weapons are stocked by the Ronin weapon smiths and the Shinobi traders: both vendor lists name them, and the bladesmiths those
/// lists buy from make them, without which a shop drops a weapon.
/// </summary>
public sealed class SalesTests
{
    /// <summary>
    /// A blade every maker makes and both vendor lists sell, standing in for the game's katana.
    /// </summary>
    const string Katana = "476-gamedata.base";

    /// <summary>
    /// The three fist weapons.
    /// </summary>
    static readonly string[] Weapons = [BeakGauntlets.Weapon, DogKnuckles.Weapon, CrabFoot.Weapon];

    [Fact]
    public void Both_vendor_lists_stock_every_fist_weapon_beside_their_own_blades()
    {
        var game = Game(withShinobi: true);
        var data = Load(game, FistWeapons.Sales(GameDatabase.Load(Order(game)), Weapons));

        foreach (string vendor in FistWeapons.Vendors)
        {
            var stock = VendorList.From(data, data.Find(vendor)!).Entries.Select(e => e.Id).ToList();
            Assert.Contains(Katana, stock);
            foreach (string weapon in Weapons) Assert.Contains(weapon, stock);
        }
    }

    [Fact]
    public void A_fist_weapon_listed_without_a_maker_is_not_stocked()
    {
        var game = Game(withShinobi: true);
        var listOnly = FistWeapons.Sales(GameDatabase.Load(Order(game)), Weapons).Where(r => r.RecordType == FcsRecordType.VendorList);
        var data = Load(game, listOnly);

        var stock = VendorList.From(data, data.Find(FistWeapons.ShinobiVendor)!).Entries.Select(e => e.Id).ToList();
        Assert.Contains(Katana, stock);
        Assert.DoesNotContain(BeakGauntlets.Weapon, stock);
    }

    [Fact]
    public void The_makers_keep_their_blades_and_make_the_fist_weapons()
    {
        var game = Game(withShinobi: true);
        var data = Load(game, FistWeapons.Sales(GameDatabase.Load(Order(game)), Weapons));

        foreach (string maker in FistWeapons.Makers)
        {
            var types = data.Find(maker)!.GetReferences("weapon types").Select(r => r.TargetStringId).ToList();
            Assert.Equal([Katana, .. Weapons], types);
        }
    }

    [Fact]
    public void A_game_without_the_shinobi_list_changes_only_what_it_has()
    {
        var sales = FistWeapons.Sales(GameDatabase.Load(Order(Game(withShinobi: false))), Weapons).ToList();

        Assert.DoesNotContain(sales, r => r.StringId == FistWeapons.ShinobiVendor);
        Assert.Contains(sales, r => r.StringId == FistWeapons.RoninVendor);
        Assert.Equal(FistWeapons.Makers.Length + 1, sales.Count);
    }

    /// <summary>
    /// A synthetic game file: the makers making the katana, the vendor lists selling it from the makers, and the fist weapons.
    /// </summary>
    static string Game(bool withShinobi)
    {
        var file = new FcsFile();
        file.Records.Add(new FcsRecord { StringId = Katana, RecordType = FcsRecordType.Weapon, Name = "Katana" });
        foreach (string weapon in Weapons) file.Records.Add(new FcsRecord { StringId = weapon, RecordType = FcsRecordType.Weapon, Name = weapon });
        foreach (string maker in FistWeapons.Makers) file.Records.Add(Maker(maker));
        file.Records.Add(Vendor(FistWeapons.RoninVendor, "weapon vendor Ronin"));
        if (withShinobi) file.Records.Add(Vendor(FistWeapons.ShinobiVendor, "shinobi gear"));

        return Write(file);
    }

    /// <summary>
    /// A WEAPON_MANUFACTURER making the katana.
    /// </summary>
    static FcsRecord Maker(string id)
    {
        var maker = new FcsRecord { StringId = id, RecordType = FcsRecordType.WeaponManufacturer, Name = id };
        maker.References["weapon types"] = [new FcsReference(Katana, 100, 0, 0)];
        return maker;
    }

    /// <summary>
    /// A VENDOR_LIST selling the katana from every maker.
    /// </summary>
    static FcsRecord Vendor(string id, string name)
    {
        var vendor = new FcsRecord { StringId = id, RecordType = FcsRecordType.VendorList, Name = name };
        vendor.References["weapon manufacturers"] = [.. FistWeapons.Makers.Select(m => new FcsReference(m, 100, 0, 0))];
        vendor.References["weapons"] = [new FcsReference(Katana, 50, 0, 0)];
        return vendor;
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
