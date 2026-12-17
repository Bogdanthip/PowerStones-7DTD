using System;
using System.Collections.Generic;

namespace PowerStones.Generation
{
    /// <summary>Потокобезопасный источник случайности по умолчанию (System.Random, не UnityEngine.Random).</summary>
    public static class StoneRng
    {
        [ThreadStatic] private static Random _shared;
        private static int _seedCounter = Environment.TickCount;

        public static Random Shared
        {
            get
            {
                if (_shared == null)
                {
                    int seed = System.Threading.Interlocked.Increment(ref _seedCounter) ^ Guid.NewGuid().GetHashCode();
                    _shared = new Random(seed);
                }
                return _shared;
            }
        }
    }

    /// <summary>
    /// Чистая логика ролла камня (без зависимостей от игры → тестируется отдельно).
    /// Порядок по ТЗ §4: размер → звёзды → число бафов → выбор бафов → значения → цвет.
    /// Все методы принимают Random; null = <see cref="StoneRng.Shared"/>.
    /// </summary>
    public static class StoneRoller
    {
        // Базовый вес каждого бафа = вес категории / число бафов этой категории в пуле.
        private static readonly Dictionary<StoneSize, double[]> _baseWeights = BuildBaseWeights();

        static StoneRoller()
        {
            string err;
            if (!StoneConfig.SelfCheck(out err)) PsLog.Error("StoneConfig invalid: " + err);
        }

        // ------------------------------------------------------------------ полный ролл

        /// <summary>Полный ролл. size == null → случайный размер; stars == null → случайные звёзды.</summary>
        public static StoneRoll Roll(Random rng = null, StoneSize? size = null, int? stars = null, bool collector = false)
        {
            rng = rng ?? StoneRng.Shared;

            StoneRoll roll = new StoneRoll();
            roll.Size = size.HasValue ? size.Value : RollSize(rng, collector);
            roll.Stars = stars.HasValue
                ? Math.Max(StoneConfig.MinStars, Math.Min(StoneConfig.MaxStars, stars.Value))
                : RollStars(rng, collector);
            roll.Buffs = RollBuffs(rng, roll.Size, roll.Stars);
            roll.Color = RollColor(rng);
            return roll;
        }

        // ------------------------------------------------------------------ 1. размер

        public static StoneSize RollSize(Random rng, bool collector = false)
        {
            if (!collector)
            {
                int r = rng.Next(StoneConfig.SizeWeightTotal);           // 0..999
                if (r < StoneConfig.SizeWeightSmall) return StoneSize.Small;
                if (r < StoneConfig.SizeWeightSmall + StoneConfig.SizeWeightMedium) return StoneSize.Medium;
                return StoneSize.Large;
            }
            // Коллекционер: шансы medium и large × 1.3 (умножение, ТЗ §9.3); small забирает остаток.
            double m = StoneConfig.SizeWeightMedium * StoneConfig.CollectorRollMult;
            double l = StoneConfig.SizeWeightLarge * StoneConfig.CollectorRollMult;
            double total = StoneConfig.SizeWeightTotal;
            double x = rng.NextDouble() * total;
            double smallW = Math.Max(0.0, total - m - l);
            if (x < smallW) return StoneSize.Small;
            if (x < smallW + m) return StoneSize.Medium;
            return StoneSize.Large;
        }

        // ------------------------------------------------------------------ 2. звёзды

        public static int RollStars(Random rng, bool collector = false)
        {
            if (!collector)
            {
                int r = rng.Next(StoneConfig.StarWeightTotal);           // 0..999
                int acc = 0;
                for (int i = 0; i < StoneConfig.StarWeights.Length; i++)
                {
                    acc += StoneConfig.StarWeights[i];
                    if (r < acc) return i + 1;
                }
                return StoneConfig.MaxStars; // недостижимо при корректной сумме
            }
            // Коллекционер: веса звёзд > 3 (т.е. 4★ и 5★) × 1.3, остальные сжимаются, сумма сохраняется.
            double[] w = new double[StoneConfig.StarWeights.Length];
            double boosted = 0.0, others = 0.0;
            for (int i = 0; i < w.Length; i++)
            {
                w[i] = StoneConfig.StarWeights[i];
                if (i + 1 >= StoneConfig.CollectorMinStars) boosted += w[i]; else others += w[i];
            }
            double newBoosted = Math.Min(StoneConfig.StarWeightTotal, boosted * StoneConfig.CollectorRollMult);
            double kBoost = boosted > 0 ? newBoosted / boosted : 1.0;
            double kOther = others > 0 ? (StoneConfig.StarWeightTotal - newBoosted) / others : 0.0;
            for (int i = 0; i < w.Length; i++) w[i] *= (i + 1 >= StoneConfig.CollectorMinStars) ? kBoost : kOther;

            double x = rng.NextDouble() * StoneConfig.StarWeightTotal;
            double accum = 0.0;
            for (int i = 0; i < w.Length; i++)
            {
                accum += w[i];
                if (x < accum) return i + 1;
            }
            return StoneConfig.MaxStars;
        }

        // ------------------------------------------------------------------ 3. число бафов (ТЗ §3.1)

        public static int BuffCount(StoneSize size, int stars)
        {
            int s = Math.Max(StoneConfig.MinStars, Math.Min(StoneConfig.MaxStars, stars));
            return StoneConfig.BuffCountTable[(int)size][s - 1];
        }

        // ------------------------------------------------------------------ 4. выбор бафов

        public static List<StoneBuff> RollBuffs(Random rng, StoneSize size, int stars)
        {
            IList<BuffDef> pool = StoneBuffPools.ForSize(size);
            double[] baseW = _baseWeights[size];
            int count = BuffCount(size, stars);

            List<StoneBuff> result = new List<StoneBuff>(count);
            int[] taken = new int[pool.Count];
            double[] w = new double[pool.Count];

            for (int n = 0; n < count; n++)
            {
                double total = 0.0;
                for (int i = 0; i < pool.Count; i++)
                {
                    double wi = baseW[i];
                    if (taken[i] > 0)
                        wi = pool[i].IsSingle ? 0.0 : wi * StoneConfig.RepeatWeightFactor;
                    w[i] = wi;
                    total += wi;
                }
                if (total <= 0.0) break; // пул исчерпан (в норме недостижимо)

                double pick = rng.NextDouble() * total;
                int chosen = pool.Count - 1;
                double acc = 0.0;
                for (int i = 0; i < pool.Count; i++)
                {
                    acc += w[i];
                    if (pick < acc && w[i] > 0.0) { chosen = i; break; }
                }
                // защита от попадания на нулевой вес из-за округления
                while (w[chosen] <= 0.0 && chosen > 0) chosen--;

                taken[chosen]++;
                BuffDef def = pool[chosen];
                result.Add(new StoneBuff(def.Id, RollValue(rng, def, stars)));
            }
            return result;
        }

        // ------------------------------------------------------------------ 5–6. значение

        /// <summary>
        /// Индексное окно допустимых шагов [lo, hi] для бафа при заданных звёздах (включительно).
        /// Индекс 0 = минимум диапазона, ValueCount−1 = максимум.
        /// </summary>
        public static void ValueWindow(BuffDef def, int stars, out int lo, out int hi)
        {
            int n = def.ValueCount;
            if (n <= 1) { lo = 0; hi = 0; return; }

            int last = n - 1;
            int s = Math.Max(StoneConfig.MinStars, Math.Min(StoneConfig.MaxStars, stars));
            // целочисленно (промилле), без float-ошибок
            lo = (StoneConfig.LoPermille(s) * last + 999) / 1000;   // ceil
            hi = (StoneConfig.HiPermille(s) * last) / 1000;         // floor
            if (hi > last) hi = last;
            if (lo > hi) lo = hi;
        }

        /// <summary>Значение (Raw, со знаком). Единичные → 1. Проценты шагом 1 п.п.; реген шагом 0.1.</summary>
        public static int RollValue(Random rng, BuffDef def, int stars)
        {
            if (def.IsSingle) return 1;

            int lo, hi;
            ValueWindow(def, stars, out lo, out hi);
            int idx = lo + rng.Next(hi - lo + 1);
            int mag = def.MinMag + idx * def.Step;
            return def.Sign * mag;
        }

        // ------------------------------------------------------------------ 7. цвет

        /// <summary>Яркий случайный цвет: HSV, S∈[0.70,1], V∈[0.85,1] — не серый и не тёмный.</summary>
        public static StoneRgb RollColor(Random rng)
        {
            double h = rng.NextDouble() * 360.0;
            double s = StoneConfig.ColorSatMin + rng.NextDouble() * (StoneConfig.ColorSatMax - StoneConfig.ColorSatMin);
            double v = StoneConfig.ColorValMin + rng.NextDouble() * (StoneConfig.ColorValMax - StoneConfig.ColorValMin);
            return HsvToRgb(h, s, v);
        }

        public static StoneRgb HsvToRgb(double h, double s, double v)
        {
            double c = v * s;
            double hp = (h % 360.0) / 60.0;
            double x = c * (1.0 - Math.Abs(hp % 2.0 - 1.0));
            double r = 0, g = 0, b = 0;
            if      (hp < 1) { r = c; g = x; }
            else if (hp < 2) { r = x; g = c; }
            else if (hp < 3) { g = c; b = x; }
            else if (hp < 4) { g = x; b = c; }
            else if (hp < 5) { r = x; b = c; }
            else             { r = c; b = x; }
            double m = v - c;
            return new StoneRgb(ToByte(r + m), ToByte(g + m), ToByte(b + m));
        }

        private static byte ToByte(double d)
        {
            int i = (int)Math.Round(d * 255.0);
            return (byte)Math.Max(0, Math.Min(255, i));
        }

        // ------------------------------------------------------------------ служебное

        private static double CategoryWeight(BuffCategory c)
        {
            switch (c)
            {
                case BuffCategory.Ordinary: return StoneConfig.CategoryWeightOrdinary;
                case BuffCategory.Rare:     return StoneConfig.CategoryWeightRare;
                default:                    return StoneConfig.CategoryWeightVeryRare;
            }
        }

        private static Dictionary<StoneSize, double[]> BuildBaseWeights()
        {
            Dictionary<StoneSize, double[]> map = new Dictionary<StoneSize, double[]>();
            foreach (StoneSize size in new[] { StoneSize.Small, StoneSize.Medium, StoneSize.Large })
            {
                IList<BuffDef> pool = StoneBuffPools.ForSize(size);
                int[] perCat = new int[3];
                for (int i = 0; i < pool.Count; i++) perCat[(int)pool[i].Category]++;

                double[] w = new double[pool.Count];
                for (int i = 0; i < pool.Count; i++)
                    w[i] = CategoryWeight(pool[i].Category) / perCat[(int)pool[i].Category];
                map[size] = w;
            }
            return map;
        }
    }
}
