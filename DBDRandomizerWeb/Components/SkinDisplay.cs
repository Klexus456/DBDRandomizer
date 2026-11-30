using System.Globalization;
using System.Text;
using DBDRandomizer.Models;

namespace DBDRandomizerWeb.Components;

// Cómo se muestran las skins (orden, textos y nombre de cada outfit).
public static class SkinDisplay
{
    // Orden fijo: Head, Torso y Legs / Weapon (es el orden del enum SkinPart).
    public static IEnumerable<SkinPiece> InOrder(IEnumerable<SkinPiece> pieces) =>
        pieces.OrderBy(piece => piece.Part);

    // Las skins por defecto vienen de la carpeta "base and prestige":
    // images/cosmetics/{rol}/{personaje}/base and prestige/...
    public static bool IsBaseAndPrestige(IEnumerable<SkinPiece> outfit) =>
        outfit.Any(piece =>
        {
            string[] path = piece.Image.Split('/');

            return path.Length > 4 &&
                   path[4].Equals("base and prestige", StringComparison.OrdinalIgnoreCase);
        });

    // El clasificador guarda cada outfit así:
    // images/cosmetics/{rol}/{personaje}/{categoría}/{outfit}/{pieza}.webp
    // En ese caso el nombre del outfit es la carpeta. Si las piezas no tienen
    // carpeta propia, se usa el nombre de la cabeza (o de la primera pieza).
    public static string OutfitName(IEnumerable<SkinPiece> outfit)
    {
        List<SkinPiece> pieces = InOrder(outfit).ToList();
        string[] path = pieces[0].Image.Split('/');

        return pieces.Count > 1 && path.Length >= 7
            ? TitleCase(path[^2])
            : pieces[0].Name;
    }

    // Las carpetas están en minúsculas y usan "_" en lugar de ' o :
    private static string TitleCase(string folder)
    {
        string text = folder
            .Replace("_ ", ": ")
            .Replace('_', '\'')
            .Trim(' ', '\'', ':');

        string[] minorWords = { "of", "the", "and", "to", "in", "on", "a", "an", "for", "from" };
        string[] words = text.Split(' ');

        for (int i = 0; i < words.Length; i++)
        {
            if (i > 0 && minorWords.Contains(words[i]))
            {
                continue;
            }

            char[] letters = words[i].ToCharArray();

            for (int j = 0; j < letters.Length; j++)
            {
                if (j == 0 || letters[j - 1] is '(' or '-' or '.')
                {
                    letters[j] = char.ToUpperInvariant(letters[j]);
                }
            }

            words[i] = new string(letters);
        }

        return string.Join(' ', words);
    }

    // Normalizar es lento en el navegador y los nombres se repiten en cada
    // dibujo, así que cada resultado se calcula una sola vez.
    private static readonly Dictionary<string, string> Normalized = new();

    // Para buscar sin importar mayúsculas ni tildes.
    public static string Normalize(string text)
    {
        text ??= "";

        lock (Normalized)
        {
            if (!Normalized.TryGetValue(text, out string? result))
            {
                result = Normalized[text] = RemoveAccents(text);
            }

            return result;
        }
    }

    private static string RemoveAccents(string text) =>
        string.Concat(
            text
                .Trim()
                .Replace('’', '\'')
                .Normalize(NormalizationForm.FormD)
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark))
            .ToLowerInvariant();

    public static bool Matches(string text, string search) =>
        Normalize(text).Contains(Normalize(search));
}
