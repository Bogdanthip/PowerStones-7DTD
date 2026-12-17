using System;
using System.Collections.Generic;
using System.Linq;
using PowerStones;
using PowerStones.Generation;

public static class Harness
{
    static int fails;
    static void Check(bool ok, string msg) { Console.WriteLine((ok ? "OK   " : "FAIL ") + msg); if (!ok) fails++; }

    public static int Main()
    {
        string err; Check(StoneConfig.SelfCheck(out err), "StoneConfig.SelfCheck " + err);
        Check(StoneBuffPools.ForSize(StoneSize.Small).Count == 10, "small pool = 10");
        Check(StoneBuffPools.ForSize(StoneSize.Medium).Count == 11, "medium pool = 11");
        Check(StoneBuffPools.ForSize(StoneSize.Large).Count == 13, "large pool = 13");

        var rng = new Random(777);
        const int N = 1000000;
        var size = new int[3]; var stars = new int[5];
        int large3 = 0, large5 = 0, wrongCount = 0, singleRepeat = 0, maxBelow3 = 0, badRange = 0, badColor = 0, unknownCh = 0;
        for (int i = 0; i < N; i++)
        {
            var r = StoneRoller.Roll(rng);
            size[(int)r.Size]++; stars[r.Stars - 1]++;
            if (r.Size == StoneSize.Large && r.Stars >= 3) large3++;
            if (r.Size == StoneSize.Large && r.Stars == 5) large5++;
            if (r.Buffs.Count != StoneRoller.BuffCount(r.Size, r.Stars)) wrongCount++;
            foreach (var g in r.Buffs.GroupBy(b => b.Id)) if (g.Count() > 1 && g.First().Def.IsSingle) singleRepeat++;
            foreach (var b in r.Buffs)
            {
                var d = b.Def; int mag = Math.Abs(b.Raw);
                if (d.Pool != r.Size) badRange++;
                if (!d.IsSingle)
                {
                    if (Math.Sign(b.Raw) != d.Sign || mag < d.MinMag || mag > d.MaxMag) badRange++;
                    if (r.Stars < 3 && mag == d.MaxMag) maxBelow3++;
                }
                var t = StoneTotals.From(new List<StoneRoll> { r });
                if (i < 20000 && t.StoneCount != 1) unknownCh++;
            }
            int mx = Math.Max(r.Color.R, Math.Max(r.Color.G, r.Color.B)), mn = Math.Min(r.Color.R, Math.Min(r.Color.G, r.Color.B));
            if (mx < 215 || (mx - mn) < 0.69 * mx) badColor++;
        }
        double k = 1000.0 / N;
        Console.WriteLine("на 1000: small {0:F0} medium {1:F0} large {2:F0}; stars {3:F1}/{4:F1}/{5:F2}/{6:F2}/{7:F2}; large3+ {8:F2} large5 {9:F2}",
            size[0]*k, size[1]*k, size[2]*k, stars[0]*k, stars[1]*k, stars[2]*k, stars[3]*k, stars[4]*k, large3*k, large5*k);
        Check(size[2]*k > 100 && size[2]*k < 150, "large 100-150");
        Check(size[1]*k > 200 && size[1]*k < 300, "medium 200-300");
        Check(large3*k >= 3 && large3*k <= 5, "large 3+★ in 3..5");
        Check(large5*k >= 1 && large5*k <= 2, "large 5★ in 1..2");
        Check(stars[0] > stars[1] && stars[1] > stars[2] && stars[2] > stars[3] && stars[3] > stars[4], "чем больше звёзд — тем реже");
        Check(wrongCount == 0, "число бафов по таблице §3.1");
        Check(singleRepeat == 0, "единичные не повторяются");
        Check(maxBelow3 == 0, "максимум диапазона недоступен при <3★");
        Check(badRange == 0, "значения в диапазоне, знак, пул");
        Check(badColor == 0, "цвет яркий");

        // Коллекционер: умножение шансов ×1.3
        int cm = 0, cl = 0, c4 = 0, n2 = 400000;
        var rng2 = new Random(5);
        for (int i = 0; i < n2; i++) { var s = StoneRoller.RollSize(rng2, true); if (s == StoneSize.Medium) cm++; if (s == StoneSize.Large) cl++; if (StoneRoller.RollStars(rng2, true) >= 4) c4++; }
        Console.WriteLine("collector: medium {0:P2} (ожид 32.5%) large {1:P2} (16.25%) 4★+ {2:P3} (ожид {3:P3})", (double)cm/n2, (double)cl/n2, (double)c4/n2, 0.019*1.3);
        Check(Math.Abs((double)cm/n2 - 0.325) < 0.004, "collector medium ×1.3");
        Check(Math.Abs((double)cl/n2 - 0.1625) < 0.004, "collector large ×1.3");
        Check(Math.Abs((double)c4/n2 - 0.0247) < 0.0015, "collector 4★+ ×1.3");

        // Правило ТЗ §3: medium 5★ слабее large 1★ по совпадающим эффектам (минимум large1★ >= максимум medium)
        int ruleBad = 0;
        foreach (var m in StoneBuffPools.ForSize(StoneSize.Medium))
            foreach (var l in StoneBuffPools.ForSize(StoneSize.Large))
                if (l.EffectKey == m.EffectKey && !m.IsSingle)
                {
                    int lo, hi; StoneRoller.ValueWindow(l, 1, out lo, out hi);
                    int largeMin1 = l.MinMag + lo * l.Step; if (largeMin1 < m.MaxMag) { ruleBad++; Console.WriteLine("  правило: " + m.EffectKey + " large1★min " + largeMin1 + " < medium max " + m.MaxMag); }
                }
        Check(ruleBad == 0, "medium 5★ не сильнее large 1★ (по значению совпадающих эффектов)");

        // metadata round-trip + Totals + имя + тинт
        int rt = 0;
        for (int i = 0; i < 20000; i++)
        {
            var roll = StoneRoller.Roll(rng);
            var st = StoneItemFactory.CreateStack(roll);
            StoneRoll back;
            if (!StoneMetadata.TryRead(st.itemValue, out back)) { rt++; continue; }
            if (back.Size != roll.Size || back.Stars != roll.Stars || back.Color.ToHex() != roll.Color.ToHex() || back.Buffs.Count != roll.Buffs.Count) { rt++; continue; }
            for (int b = 0; b < roll.Buffs.Count; b++) if (back.Buffs[b].Id != roll.Buffs[b].Id || back.Buffs[b].Raw != roll.Buffs[b].Raw) rt++;
            UnityEngine.Color c; if (!StoneItemFactory.TryGetTint(st.itemValue, out c)) rt++;
            if (StoneItemFactory.GetDisplayName(st.itemValue) != StoneText.DisplayName(roll)) rt++;
        }
        Check(rt == 0, "metadata round-trip 20000 камней");
        Console.WriteLine(StoneText.DisplayName(StoneSize.Small, 3) + " | " + StoneText.DisplayName(StoneSize.Large, 1));

        // Totals
        var fixedRoll = new StoneRoll { Size = StoneSize.Large, Stars = 5, Color = new StoneRgb(255,0,0) };
        fixedRoll.Buffs.Add(new StoneBuff("large_food_water_drain", -20));
        fixedRoll.Buffs.Add(new StoneBuff("large_head_damage", 60));
        fixedRoll.Buffs.Add(new StoneBuff("large_head_damage", 58));
        fixedRoll.Buffs.Add(new StoneBuff("large_dodge_chance", 15));
        fixedRoll.Buffs.Add(new StoneBuff("large_new_life", 1));
        var tt = StoneTotals.From(new List<StoneRoll> { fixedRoll });
        Check(tt.Get("food_drain") == 20 && tt.Get("water_drain") == 20 && tt.Get("head_damage") == 118 && tt.Dodge == 15 && tt.NewLife && !tt.Collector, "Totals: " + tt);
        var many = new List<StoneRoll>(); for (int i = 0; i < 6; i++) many.Add(fixedRoll);
        var tm = StoneTotals.From(many);
        Check(tm.Get("food_drain") == 90 && tm.Dodge == 75, "Totals clamp (6 камней): " + tm);
        // битые данные
        var bad = new ItemValue(); StoneRoll tmp;
        Check(!StoneMetadata.TryRead(bad, out tmp), "пустой предмет не камень");
        bad.SetMetadata("ps_ver", 1, TypedMetadataValue.TypeTag.Integer); bad.SetMetadata("ps_size", 9, TypedMetadataValue.TypeTag.Integer);
        Check(!StoneMetadata.TryRead(bad, out tmp), "битый size → false без исключения");

        var pr = new Random(1); var seenN = new HashSet<int>();
        for (int i = 0; i < 2000; i++) seenN.Add(PlaceholderSweep.PouchCount(pr));
        Check(seenN.Count == 4 && seenN.Min() == 2 && seenN.Max() == 5, "мешочек даёт 2..5");
        Check(Disassembler.ShardsFor(StoneSize.Small) == 1 && Disassembler.ShardsFor(StoneSize.Medium) == 2 && Disassembler.ShardsFor(StoneSize.Large) == 3, "осколки 1/2/3");

        var stone = StoneItemFactory.Create(StoneSize.Large, 5).itemValue;
        var rec = new Recipe { IsScrap = true, count = 1, craftingTime = 99f };
        rec.ingredients.Add(new ItemStack(stone, 3));
        Check(Disassembler.Rewrite(rec) && rec.count == 3 && rec.craftingTime == 5f && rec.ingredients[0].count == 1 && rec.ingredients[0].itemValue == stone, "Scrap камня: 3 осколка, 5 с");
        rec.IsScrap = false; Check(!Disassembler.Rewrite(rec), "обычный крафт не трогаем");

        Console.WriteLine(fails == 0 ? "ALL PASS" : fails + " FAILS");
        return fails;
    }
}
