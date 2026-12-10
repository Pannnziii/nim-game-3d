using System;

/// <summary>
/// Luat Nim thuan (khong phu thuoc Unity) de de kiem thu.
/// Nguoi di sau khi lay duoc vien cuoi thi thang; moi luot lay 1..maxTake vien.
/// Vi tri THUA cho nguoi sap di la khi so da chia het cho (maxTake + 1).
/// </summary>
public static class NimRules
{
    public const int MinMaxTake = 1;

    public static bool IsLosingPosition(int stones, int maxTake)
    {
        if (maxTake < MinMaxTake) throw new ArgumentOutOfRangeException(nameof(maxTake));
        return stones > 0 && stones % (maxTake + 1) == 0;
    }

    /// <summary>So vien nen lay de dua doi thu vao the thua. O the thua thi lay 1 vien.</summary>
    public static int OptimalMove(int stones, int maxTake)
    {
        if (stones <= 0) return 0;
        int r = stones % (maxTake + 1);
        int move = r != 0 ? r : 1;
        return Math.Min(move, stones);
    }

    /// <summary>
    /// May di: voi xac suat <paramref name="optimalChance"/> (0..1) lay nuoc toi uu, con lai lay ngau nhien 1..maxTake.
    /// 0 = De, 1 = Kho, o giua = Trung binh.
    /// </summary>
    public static int BotMove(int stones, int maxTake, double optimalChance, Random rng)
    {
        if (stones <= 0) return 0;
        if (optimalChance >= 1.0 || (optimalChance > 0.0 && rng.NextDouble() < optimalChance))
            return OptimalMove(stones, maxTake);
        return rng.Next(1, Math.Min(maxTake, stones) + 1);
    }

    /// <summary>
    /// Chon so da ban dau trong [min, max]. Neu <paramref name="firstMoverShouldWin"/> = true thi nguoi di truoc
    /// KHONG o the thua (co cach thang neu choi dung); neu false thi nguoi di truoc o the thua
    /// (tuc nguoi di sau co cach thang). Neu khong co gia tri phu hop thi tra ve gia tri gan nhat.
    /// </summary>
    public static int PickStartingCount(int min, int max, int maxTake, Random rng, bool firstMoverShouldWin = true)
    {
        if (max < min) max = min;
        int count = rng.Next(min, max + 1);

        if (firstMoverShouldWin)
        {
            if (!IsLosingPosition(count, maxTake)) return count;
            if (count + 1 <= max) return count + 1;
            if (count - 1 >= min && count - 1 > 0) return count - 1;
            return count;
        }

        // Nguoi di truoc phai o the thua: chon mot boi cua (maxTake + 1) trong khoang.
        int step = maxTake + 1;
        int first = ((min + step - 1) / step) * step;
        if (first > max) return count;
        int slots = (max - first) / step + 1;
        return first + rng.Next(0, slots) * step;
    }
}
