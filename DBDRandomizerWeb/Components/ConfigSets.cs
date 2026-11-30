using DBDRandomizer.Models;

namespace DBDRandomizerWeb.Components;

// Las listas de deshabilitados como HashSet, para consultarlas rápido.
public sealed class DisabledSets
{
    public HashSet<int> Survivors { get; }
    public HashSet<int> Killers { get; }
    public HashSet<int> SurvivorSkins { get; }
    public HashSet<int> KillerSkins { get; }
    public HashSet<int> SurvivorPerks { get; }
    public HashSet<int> KillerPerks { get; }
    public HashSet<int> Items { get; }
    public HashSet<int> Addons { get; }
    public HashSet<int> Offerings { get; }

    public DisabledSets(RandomizerConfig config)
    {
        Survivors = config.DisabledSurvivors.ToHashSet();
        Killers = config.DisabledKillers.ToHashSet();
        SurvivorSkins = config.DisabledSurvivorSkins.ToHashSet();
        KillerSkins = config.DisabledKillerSkins.ToHashSet();
        SurvivorPerks = config.DisabledSurvivorPerks.ToHashSet();
        KillerPerks = config.DisabledKillerPerks.ToHashSet();
        Items = config.DisabledItems.ToHashSet();
        Addons = config.DisabledAddons.ToHashSet();
        Offerings = config.DisabledOfferings.ToHashSet();
    }
}

// Cómo estaba la configuración guardada, para saber si hay cambios.
// No importa el orden de las listas: deshabilitar y volver a habilitar
// algo no cuenta como un cambio.
public sealed class SavedState
{
    private readonly DisabledSets disabled;
    private readonly object options;

    public SavedState(RandomizerConfig config)
    {
        disabled = new(config);
        options = Options(config);
    }

    public bool Matches(RandomizerConfig c) =>
        options.Equals(Options(c)) &&
        disabled.Survivors.SetEquals(c.DisabledSurvivors) &&
        disabled.Killers.SetEquals(c.DisabledKillers) &&
        disabled.SurvivorSkins.SetEquals(c.DisabledSurvivorSkins) &&
        disabled.KillerSkins.SetEquals(c.DisabledKillerSkins) &&
        disabled.SurvivorPerks.SetEquals(c.DisabledSurvivorPerks) &&
        disabled.KillerPerks.SetEquals(c.DisabledKillerPerks) &&
        disabled.Items.SetEquals(c.DisabledItems) &&
        disabled.Addons.SetEquals(c.DisabledAddons) &&
        disabled.Offerings.SetEquals(c.DisabledOfferings);

    private static object Options(RandomizerConfig c) =>
        (c.SurvivorSkinMode, c.KillerSkinMode,
         c.PerkEmptyChance, c.ItemEmptyChance,
         c.AddonEmptyChance, c.OfferingEmptyChance);
}
