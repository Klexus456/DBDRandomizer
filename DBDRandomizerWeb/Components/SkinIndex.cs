using DBDRandomizer.Models;

namespace DBDRandomizerWeb.Components;

// Las skins agrupadas por personaje, para no recorrer las miles de piezas
// cada vez que se dibuja la página o se escribe en un buscador.
public sealed class SkinIndex
{
    private readonly ILookup<int, SkinPiece> byCharacter;
    private readonly Dictionary<int, List<SkinPiece>> lists = new();

    // Nombres de outfits y piezas ya normalizados. Se arman la primera vez
    // que se busca algo de ese personaje.
    private readonly Dictionary<int, string[]> searchNames = new();

    public SkinIndex(IEnumerable<SkinPiece> skins) =>
        byCharacter = skins.ToLookup(skin => skin.CharacterId);

    public IReadOnlyList<SkinPiece> Of(int characterId)
    {
        if (!lists.TryGetValue(characterId, out List<SkinPiece>? list))
        {
            list = lists[characterId] = byCharacter[characterId].ToList();
        }

        return list;
    }

    // "search" tiene que venir ya normalizado.
    public bool Matches(int characterId, string search)
    {
        if (!searchNames.TryGetValue(characterId, out string[]? names))
        {
            names = searchNames[characterId] = byCharacter[characterId]
                .GroupBy(skin => skin.OutfitId)
                .SelectMany(outfit => outfit
                    .Select(skin => skin.Name)
                    .Prepend(SkinDisplay.OutfitName(outfit)))
                .Select(SkinDisplay.Normalize)
                .Distinct()
                .ToArray();
        }

        return Array.Exists(names, name => name.Contains(search, StringComparison.Ordinal));
    }
}
