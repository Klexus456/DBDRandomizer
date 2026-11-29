namespace DBDRandomizerWeb.Manual;

// Un número sorteado. null (en vez de ManualRoll) = todavía no hay resultado,
// por ejemplo porque falta cargar la cantidad. Value = 0 = slot vacío.
public readonly record struct ManualRoll(int Value)
{
    public static readonly ManualRoll Empty = new(0);
    public bool IsEmpty => Value == 0;
}

public class ManualRandomizer
{
    private readonly Random _random;

    public ManualRandomizer(Random? random = null)
    {
        _random = random ?? new Random();
    }

    private bool Chance(int percent) => _random.Next(100) < percent;

    // Número entre 1 y count. null si no hay cantidad cargada.
    public ManualRoll? Number(int count) =>
        count > 0 ? new ManualRoll(_random.Next(count) + 1) : null;

    // Igual que Number, pero puede salir vacío (item y ofrenda).
    public ManualRoll? NumberOrEmpty(int count, int emptyChance)
    {
        if (count <= 0) return null;
        return Chance(emptyChance) ? ManualRoll.Empty : Number(count);
    }

    // Varios slots sin repetir (perks y addons).
    // maxEmpty limita los vacíos por probabilidad. Si no alcanzan los
    // elementos distintos, los slots que sobran quedan vacíos igual.
    public ManualRoll[]? Slots(int count, int slots, int emptyChance, int maxEmpty)
    {
        if (count <= 0) return null;

        ManualRoll[] result = new ManualRoll[slots];
        List<int> used = new();
        int empties = 0;

        // Orden al azar para que, con un máximo de vacíos menor a la
        // cantidad de slots, no queden vacíos casi siempre los primeros.
        foreach (int slot in Enumerable.Range(0, slots).OrderBy(_ => _random.Next()))
        {
            bool empty = used.Count >= count ||
                         (empties < maxEmpty && Chance(emptyChance));

            if (empty)
            {
                result[slot] = ManualRoll.Empty;
                empties++;
                continue;
            }

            int value = Pick(count, used);
            used.Add(value);
            result[slot] = new ManualRoll(value);
        }

        return result;
    }

    // Vuelve a sortear un solo slot, sin repetir lo que hay en los otros
    // ni (si hay alternativas) el número que tenía.
    public void RerollSlot(ManualRoll[] current, int index, int count, int emptyChance, int maxEmpty)
    {
        if (count <= 0) return;

        List<ManualRoll> others = current.Where((_, i) => i != index).ToList();

        if (others.Count(r => r.IsEmpty) < maxEmpty && Chance(emptyChance))
        {
            current[index] = ManualRoll.Empty;
            return;
        }

        List<int> used = others.Where(r => !r.IsEmpty).Select(r => r.Value).ToList();
        int previous = current[index].Value;

        if (previous >= 1 && previous <= count && !used.Contains(previous) &&
            Available(count, used) > 1)
        {
            used.Add(previous);
        }

        current[index] = Available(count, used) > 0
            ? new ManualRoll(Pick(count, used))
            : ManualRoll.Empty;
    }

    private static int Available(int count, List<int> used) =>
        count - used.Distinct().Count(v => v >= 1 && v <= count);

    // Requiere que quede al menos un número libre.
    private int Pick(int count, List<int> used)
    {
        List<int> free = Enumerable.Range(1, count).Except(used).ToList();
        return free[_random.Next(free.Count)];
    }

    // ===== Posiciones en las grillas del juego =====

    public static (int Row, int Column) CharacterPosition(int number, int perRow) =>
        ((number - 1) / perRow + 1, (number - 1) % perRow + 1);

    public static (int Page, int Row, int Column) PerkPosition(int number, int columns, int rows)
    {
        int index = number - 1;
        int perPage = columns * rows;
        return (index / perPage + 1, index % perPage / columns + 1, index % columns + 1);
    }
}
