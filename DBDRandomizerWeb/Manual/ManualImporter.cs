using DBDRandomizer.Data;
using DBDRandomizer.Models;
using DBDRandomizer.Randomizer;
using DBDRandomizerWeb.Services;

namespace DBDRandomizerWeb.Manual;

public class ManualImport
{
    public ManualConfig Config { get; init; } = new();
    public List<string> Changes { get; } = new();
    public List<string> Notes { get; } = new();
}

// Lee la configuración del randomizador principal y la convierte al modo
// manual. Es de una sola dirección: NUNCA escribe en el guardado principal.
// Es la única parte del modo manual que usa los JSON del juego.
public static class ManualImporter
{
    public static async Task<ManualImport> Import(
        HttpClient http,
        LocalStorageService mainStorage,
        ManualConfig current,
        bool includeCounts)
    {
        WebDataLoader loader = new(http);

        RandomizerConfig source =
            await mainStorage.LoadConfig() ?? await loader.LoadConfig();

        // Copia, para no tocar la configuración actual hasta que se confirme.
        ManualImport result = new()
        {
            Config = ManualStorage.FromJson(ManualStorage.ToJson(current))
        };

        ManualRoleConfig s = result.Config.Survivor;
        ManualRoleConfig k = result.Config.Killer;

        void Set(string label, int before, int after, Action<int> apply, string suffix = "")
        {
            if (before == after) return;
            apply(after);
            result.Changes.Add($"{label}: {before}{suffix} → {after}{suffix}");
        }

        Set("Sobreviviente · prob. perk vacía", s.PerkEmptyChance, source.PerkEmptyChance, v => s.PerkEmptyChance = v, "%");
        Set("Sobreviviente · prob. item vacío", s.ItemEmptyChance, source.ItemEmptyChance, v => s.ItemEmptyChance = v, "%");
        Set("Sobreviviente · prob. addon vacío", s.AddonEmptyChance, source.AddonEmptyChance, v => s.AddonEmptyChance = v, "%");
        Set("Sobreviviente · prob. ofrenda vacía", s.OfferingEmptyChance, source.OfferingEmptyChance, v => s.OfferingEmptyChance = v, "%");
        Set("Asesino · prob. perk vacía", k.PerkEmptyChance, source.PerkEmptyChance, v => k.PerkEmptyChance = v, "%");
        Set("Asesino · prob. addon vacío", k.AddonEmptyChance, source.AddonEmptyChance, v => k.AddonEmptyChance = v, "%");
        Set("Asesino · prob. ofrenda vacía", k.OfferingEmptyChance, source.OfferingEmptyChance, v => k.OfferingEmptyChance = v, "%");

        result.Config.Normalize();

        if (!includeCounts)
        {
            return result;
        }

        var survivors = await loader.LoadSurvivors();
        var killers = await loader.LoadKillers();
        var survivorPerks = await loader.LoadSurvivorPerks();
        var killerPerks = await loader.LoadKillerPerks();
        var items = await loader.LoadItems();
        var addons = await loader.LoadAddons();
        var offerings = await loader.LoadOfferings();

        // Mismos ajustes que hace la página principal, pero solo en memoria.
        ConfigMigrator.Migrate(source, survivorPerks, killerPerks);
        ConfigMigrator.NormalizeLinkedPerks(source, survivorPerks, killerPerks);

        int survivorCount = survivors.Count(x => !source.DisabledSurvivors.Contains(x.Id));
        int killerCount = killers.Count(x => !source.DisabledKillers.Contains(x.Id));
        int survivorPerkCount = survivorPerks.Count(x => !source.DisabledSurvivorPerks.Contains(x.Id));
        int killerPerkCount = killerPerks.Count(x => !source.DisabledKillerPerks.Contains(x.Id));

        // Mismo filtro de items que usa RandomizerEngine.
        int itemCount = items.Count(item =>
            !source.DisabledItems.Contains(item.Id) &&
            (item.AddonGroupId == null ||
             addons.Count(a => a.AddonGroupId == item.AddonGroupId &&
                               a.CharacterId == null &&
                               !source.DisabledAddons.Contains(a.Id)) >= 2));

        int OfferingsFor(string role) => offerings.Count(o =>
            !source.DisabledOfferings.Contains(o.Id) &&
            (o.Role == role || o.Role == "Both"));

        Set("Sobreviviente · personajes", s.CharacterCount, survivorCount, v => s.CharacterCount = v);
        Set("Sobreviviente · perks", s.PerkCount, survivorPerkCount, v => s.PerkCount = v);
        Set("Sobreviviente · items", s.ItemCount, itemCount, v => s.ItemCount = v);
        Set("Sobreviviente · ofrendas", s.OfferingCount, OfferingsFor("Survivor"), v => s.OfferingCount = v);
        Set("Asesino · personajes", k.CharacterCount, killerCount, v => k.CharacterCount = v);
        Set("Asesino · perks", k.PerkCount, killerPerkCount, v => k.PerkCount = v);
        Set("Asesino · ofrendas", k.OfferingCount, OfferingsFor("Killer"), v => k.OfferingCount = v);

        // El modo manual tiene un solo número de addons de asesino:
        // solo se importa si todos los asesinos habilitados tienen el mismo.
        List<int> addonCounts = killers
            .Where(x => !source.DisabledKillers.Contains(x.Id))
            .Select(x => addons.Count(a => a.CharacterId == x.Id &&
                                           !source.DisabledAddons.Contains(a.Id)))
            .Distinct()
            .ToList();

        if (addonCounts.Count == 1)
        {
            Set("Asesino · addons", k.AddonCount, addonCounts[0], v => k.AddonCount = v);
        }
        else
        {
            result.Notes.Add("Addons de asesino: no se importan porque la cantidad cambia según el asesino.");
        }

        result.Notes.Add("Skins y addons de sobreviviente no se importan (dependen del personaje o del item). Se cargan al sortear.");
        result.Notes.Add("El modo manual sortea posiciones, no nombres. Las cantidades solo son exactas si lo que deshabilitaste no aparece en esa lista del juego o está al final. Revisalas contra el juego.");

        result.Config.Normalize();
        return result;
    }
}
