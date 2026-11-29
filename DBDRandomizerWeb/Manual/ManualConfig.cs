namespace DBDRandomizerWeb.Manual;

// Configuración del modo "a prueba de updates".
// Solo guarda CANTIDADES y preferencias: no depende de los JSON del juego.
// Una cantidad en 0 significa "todavía no la cargué".
public class ManualConfig
{
    public ManualRoleConfig Survivor { get; set; } = new();
    public ManualRoleConfig Killer { get; set; } = new();

    // Forma de las grillas del juego (editable por si un update la cambia).
    public int CharactersPerRow { get; set; } = 4;
    public int PerkColumns { get; set; } = 5;
    public int PerkRows { get; set; } = 3;

    // Grillas de addons y ofrendas. En asesino son 5x3 (20 addons = una
    // página completa y una fila en la segunda). Las otras dos son un valor
    // inicial: si no coinciden con el juego, se corrigen desde la página.
    public ManualGrid KillerAddonGrid { get; set; } = new();
    public ManualGrid SurvivorAddonGrid { get; set; } = new();
    public ManualGrid OfferingGrid { get; set; } = new();

    public bool ShowHelp { get; set; } = true;

    public int PerksPerPage => PerkColumns * PerkRows;

    // Corrige valores fuera de rango (entrada manual o guardado dañado).
    public void Normalize()
    {
        Survivor ??= new();
        Killer ??= new();
        Survivor.Normalize();
        Killer.Normalize();

        KillerAddonGrid ??= new();
        SurvivorAddonGrid ??= new();
        OfferingGrid ??= new();
        KillerAddonGrid.Normalize();
        SurvivorAddonGrid.Normalize();
        OfferingGrid.Normalize();

        CharactersPerRow = Math.Clamp(CharactersPerRow, 1, 20);
        PerkColumns = Math.Clamp(PerkColumns, 1, 20);
        PerkRows = Math.Clamp(PerkRows, 1, 20);
    }
}

public class ManualGrid
{
    public int Columns { get; set; } = 5;
    public int Rows { get; set; } = 3;

    public void Normalize()
    {
        Columns = Math.Clamp(Columns, 1, 20);
        Rows = Math.Clamp(Rows, 1, 20);
    }
}

public class ManualRoleConfig
{
    public const int PerkSlots = 4;
    public const int AddonSlots = 2;
    public const int MaxCount = 9999;

    // Qué se randomiza (lo contrario de "saltear" en el programa en C).
    public bool UseCharacter { get; set; } = true;
    public bool UseSkin { get; set; } = true;
    public bool UsePerks { get; set; } = true;
    public bool UseItem { get; set; } = true;      // solo Sobreviviente
    public bool UseAddons { get; set; } = true;
    public bool UseOffering { get; set; } = true;

    public int CharacterCount { get; set; }
    public int PerkCount { get; set; }
    public int ItemCount { get; set; }
    public int AddonCount { get; set; }            // solo Asesino
    public int OfferingCount { get; set; }

    public int PerkEmptyChance { get; set; }
    public int ItemEmptyChance { get; set; }
    public int AddonEmptyChance { get; set; }
    public int OfferingEmptyChance { get; set; }

    public int MaxEmptyPerks { get; set; } = PerkSlots;
    public int MaxEmptyAddons { get; set; } = AddonSlots;

    public void Normalize()
    {
        CharacterCount = Math.Clamp(CharacterCount, 0, MaxCount);
        PerkCount = Math.Clamp(PerkCount, 0, MaxCount);
        ItemCount = Math.Clamp(ItemCount, 0, MaxCount);
        AddonCount = Math.Clamp(AddonCount, 0, MaxCount);
        OfferingCount = Math.Clamp(OfferingCount, 0, MaxCount);

        PerkEmptyChance = Math.Clamp(PerkEmptyChance, 0, 100);
        ItemEmptyChance = Math.Clamp(ItemEmptyChance, 0, 100);
        AddonEmptyChance = Math.Clamp(AddonEmptyChance, 0, 100);
        OfferingEmptyChance = Math.Clamp(OfferingEmptyChance, 0, 100);

        MaxEmptyPerks = Math.Clamp(MaxEmptyPerks, 0, PerkSlots);
        MaxEmptyAddons = Math.Clamp(MaxEmptyAddons, 0, AddonSlots);
    }
}
