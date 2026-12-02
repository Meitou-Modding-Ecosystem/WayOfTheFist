using Meitou.Data;
using Meitou.Data.Fcs;

namespace WayOfTheFist;

/// <summary>
/// The game's martial artists who may carry a fist weapon (docs/way-of-the-fist.md "Who carries them"): the characters built to fight
/// unarmed, with high Martial Arts and no weapon of their own.
/// </summary>
public static class FistFighters
{
    /// <summary>
    /// The Anti-Slavers' unarmed fighters, the Anti-Slaver recruits, Tinfist's HQ guards and the Drifters' Karate Seeker. Tinfist himself
    /// is left as he is.
    /// </summary>
    public static readonly string[] Characters =
    [
        "62177-rebirth.mod",          // Anti-Slaver unarmed
        "62180-rebirth.mod",          // Anti-Slaver
        "1535070-__November6.mod",    // Anti-Slaver unarmed HQ
        "96180-rebirth.mod",          // Karate Drifter
    ];

    /// <summary>
    /// Each fist weapon's chance in percent to be the one a carrier rolls for the hip: a character's hip weapons are one absolute roll, so
    /// three weapons at 10 give one of them 30% of the time and fists the rest.
    /// </summary>
    public const int Chance = 10;

    /// <summary>
    /// The changes that give each loaded carrier <paramref name="weapons"/> in its <c>weapons</c> list: one each, at the hip, at
    /// <see cref="Chance"/>; a character the game lacks is skipped.
    /// </summary>
    public static IEnumerable<FcsRecord> Arming(GameDatabase data, params string[] weapons)
    {
        foreach (string id in Characters)
        {
            if (data.Find(id) is not { } character) continue;

            var edit = new FcsRecord { StringId = id, RecordType = character.Type, Name = character.Name, Flags = 1 };
            edit.References["weapons"] = [.. weapons.Select(w => new FcsReference(w, 1, 0, Chance))];
            yield return edit;
        }
    }
}
