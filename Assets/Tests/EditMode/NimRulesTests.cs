using System;
using NUnit.Framework;

public class NimRulesTests
{
    [Test]
    public void LosingPosition_IsMultipleOfMaxTakePlusOne()
    {
        Assert.IsTrue(NimRules.IsLosingPosition(4, 3));
        Assert.IsTrue(NimRules.IsLosingPosition(24, 5));
        Assert.IsFalse(NimRules.IsLosingPosition(5, 3));
        Assert.IsFalse(NimRules.IsLosingPosition(0, 3));
    }

    [TestCase(1, 3, 1)]
    [TestCase(3, 3, 3)]
    [TestCase(4, 3, 1)]   // the thua: lay 1
    [TestCase(7, 3, 3)]
    [TestCase(10, 4, 1)]   // 10 chia het cho 5: the thua
    [TestCase(9, 4, 4)]
    [TestCase(2, 5, 2)]
    public void OptimalMove_MatchesTheory(int stones, int maxTake, int expected)
    {
        Assert.AreEqual(expected, NimRules.OptimalMove(stones, maxTake));
    }

    [Test]
    public void OptimalMove_NeverExceedsRuleOrStones()
    {
        for (int max = 1; max <= 8; max++)
            for (int s = 1; s <= 80; s++)
            {
                int m = NimRules.OptimalMove(s, max);
                Assert.That(m, Is.InRange(1, Math.Min(max, s)), $"s={s} max={max}");
            }
    }

    [Test]
    public void HardBot_AlwaysWins_WhenItCanAndRespondsOptimally()
    {
        // Mo phong: nguoi di truoc o the thang, bot kho phai thua neu nguoi choi di dung;
        // nguoc lai bot kho phai thang khi nguoi choi bat dau o the thua.
        var rng = new Random(1);
        for (int max = 3; max <= 5; max++)
            for (int start = 1; start <= 70; start++)
            {
                bool botWins = NimRules.IsLosingPosition(start, max);
                int stones = start;
                bool playerTurn = true;
                int guard = 0;
                while (stones > 0 && guard++ < 500)
                {
                    int take = playerTurn
                        ? NimRules.BotMove(stones, max, 1.0, rng)   // nguoi choi cung di toi uu
                        : NimRules.BotMove(stones, max, 1.0, rng);
                    stones -= take;
                    if (stones == 0) { Assert.AreEqual(botWins, !playerTurn, $"start={start} max={max}"); break; }
                    playerTurn = !playerTurn;
                }
            }
    }

    [Test]
    public void EasyBot_StaysWithinRule()
    {
        var rng = new Random(7);
        for (int i = 0; i < 2000; i++)
        {
            int max = rng.Next(3, 6), stones = rng.Next(1, 70);
            int m = NimRules.BotMove(stones, max, 0.0, rng);
            Assert.That(m, Is.InRange(1, Math.Min(max, stones)));
        }
    }

    [Test]
    public void StartingCount_IsNeverLosingForFirstPlayer()
    {
        var rng = new Random(3);
        for (int i = 0; i < 5000; i++)
        {
            int max = rng.Next(3, 6);
            int c = NimRules.PickStartingCount(10, 70, max, rng);
            Assert.That(c, Is.InRange(10, 70));
            Assert.IsFalse(NimRules.IsLosingPosition(c, max), $"count={c} max={max}");
        }
    }

    [Test]
    public void MediumBot_PlaysOptimalRoughlyAsOftenAsConfigured()
    {
        var rng = new Random(11);
        int optimal = 0, trials = 4000;
        for (int i = 0; i < trials; i++)
        {
            // the thang (khong chia het 4) de nuoc toi uu va nuoc ngau nhien phan biet duoc
            int stones = 4 * rng.Next(2, 10) + 3;     // toi uu = 3
            int m = NimRules.BotMove(stones, 3, 0.6, rng);
            Assert.That(m, Is.InRange(1, 3));
            if (m == NimRules.OptimalMove(stones, 3)) optimal++;
        }
        // 60% toi uu + 40% * (1/3 ngau nhien trung toi uu) ~ 73%
        double rate = optimal / (double)trials;
        Assert.That(rate, Is.InRange(0.66, 0.80), $"rate={rate}");
    }

    [Test]
    public void StartingCount_WhenFirstMoverShouldLose_IsMultipleOfMaxTakePlusOne()
    {
        var rng = new Random(5);
        for (int i = 0; i < 3000; i++)
        {
            int max = rng.Next(3, 6);
            int c = NimRules.PickStartingCount(10, 70, max, rng, firstMoverShouldWin: false);
            Assert.That(c, Is.InRange(10, 70));
            Assert.IsTrue(NimRules.IsLosingPosition(c, max), $"count={c} max={max}");
        }
    }
}
