using Meitou.Data;
using Meitou.Data.Fcs;
using Meitou.Modding;

namespace WayOfTheFist;

/// <summary>
/// What the fist weapons share (docs/way-of-the-fist.md): the game's fists they are copied from, the bladesmiths who make them, and the Ronin
/// weapon smiths and Shinobi traders who sell them.
/// </summary>
public static class FistWeapons
{
    /// <summary>
    /// The game's fists, the record each fist weapon is copied from.
    /// </summary>
    public const string Fists = "FISTS";

    /// <summary>
    /// The VENDOR_LIST of the Ronin weapon smiths (<c>weapon vendor Ronin</c>), which sell blades to wanderers; the Shinobi Thieves' ninja tower
    /// squad stocks from it too.
    /// </summary>
    public const string RoninVendor = "1026-gamedata.base";

    /// <summary>
    /// The VENDOR_LIST <c>shinobi gear</c>: the Shinobi Thieves' traders (the Shinobi Trader and the Thieves Guild shops).
    /// </summary>
    public const string ShinobiVendor = "42079-rebirth.mod";

    /// <summary>
    /// The vendor lists that sell the fist weapons.
    /// </summary>
    public static readonly string[] Vendors = [RoninVendor, ShinobiVendor];

    /// <summary>
    /// The WEAPON_MANUFACTURERs both vendor lists name: Metal Purity, Old-Eye Blades and Catun Scrapmaster. A shop stocks a weapon only when one
    /// of its list's manufacturers has it in <c>weapon types</c> (engine <c>VendorList.From</c>), so the fist weapons join theirs.
    /// </summary>
    public static readonly string[] Makers = ["917-gamedata.base", "927-gamedata.base", "1057-gamedata.base"];

    /// <summary>
    /// The game's fists. Throws when the game has none.
    /// </summary>
    public static GameRecord FindFists(ModDataContext c) =>
        c.Data.Find(Fists) ?? throw new InvalidOperationException("The game data has no FISTS to copy.");

    /// <summary>
    /// The changes that put <paramref name="weapons"/> in the shops: each loaded maker's <c>weapon types</c> and each loaded vendor list's
    /// <c>weapons</c> gain them, one change per record; a record the game lacks is skipped.
    /// </summary>
    public static IEnumerable<FcsRecord> Sales(GameDatabase data, params string[] weapons)
    {
        foreach (string maker in Makers)
        {
            if (Change(data, maker) is { } edit) yield return With(edit, "weapon types", weapons, chance: 100);
        }

        foreach (string vendor in Vendors)
        {
            if (Change(data, vendor) is { } edit) yield return With(edit, "weapons", weapons, chance: 0);
        }
    }

    /// <summary>
    /// A change of the loaded record <paramref name="id"/>, as <c>ModDataContext.Edit</c> makes one; null when it is not loaded.
    /// </summary>
    static FcsRecord? Change(GameDatabase data, string id) =>
        data.Find(id) is { } record ? new FcsRecord { StringId = id, RecordType = record.Type, Name = record.Name, Flags = 1 } : null;

    /// <summary>
    /// <paramref name="edit"/> with <paramref name="weapons"/> added to its <paramref name="list"/>, each with v0 <paramref name="chance"/> (a vendor
    /// list's 0 counts as 100).
    /// </summary>
    static FcsRecord With(FcsRecord edit, string list, string[] weapons, int chance)
    {
        edit.References[list] = [.. weapons.Select(w => new FcsReference(w, chance, 0, 0))];
        return edit;
    }

    /// <summary>
    /// Copies every value and reference of a loaded record onto a new one.
    /// </summary>
    public static void CopyFrom(GameRecord from, FcsRecord to)
    {
        foreach (var (key, value) in from.Bools) to.Bools[key] = value;
        foreach (var (key, value) in from.Floats) to.Floats[key] = value;
        foreach (var (key, value) in from.Ints) to.Ints[key] = value;
        foreach (var (key, value) in from.Vector3S) to.Vector3S[key] = value;
        foreach (var (key, value) in from.Vector4S) to.Vector4S[key] = value;
        foreach (var (key, value) in from.Strings) to.Strings[key] = value;
        foreach (var (key, value) in from.Filenames) to.Filenames[key] = value;
        foreach (string list in from.ReferenceLists) to.References[list] = [.. from.GetReferences(list).Select(Link)];
    }

    /// <summary>
    /// A loaded link as a data file's.
    /// </summary>
    static FcsReference Link(GameReference link) => new(link.TargetStringId, link.Values.Value0, link.Values.Value1, link.Values.Value2);
}
