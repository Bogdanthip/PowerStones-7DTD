// Мешочки зомби: замена заготовки камнем с полным роллом, бонусы «Коллекционера», режим stonebag.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using PowerStones.Generation;

namespace PowerStones
{
    public static class StoneState
    {
        // stonebag живёт только в пределах мира, где его включили, и не сохраняется.
        private static object bagWorld;
        public static bool BagForced
        {
            get { return bagWorld != null && ReferenceEquals(bagWorld, G.World()); }
            set { bagWorld = value ? G.World() : null; }
        }

        public static string ItemName(ItemValue v)
        {
            if (v == null || v.IsEmpty()) return null;
            object cls = Refl.Get(v, "ItemClass");
            if (cls == null) return null;
            object n;
            if (Refl.TryCall(cls, "GetItemName", out n) && n is string) return (string)n;
            return Refl.Get(cls, "Name") as string;
        }

        private static HashSet<int> stoneTypes;

        /// <summary>Заготовка = предмет одного из трёх камней без metadata. Сравниваем по type (id предмета), а не по имени:
        /// GetItemName() может вернуть локализованное название.</summary>
        public static bool IsStoneBase(ItemValue v)
        {
            if (v == null || v.IsEmpty()) return false;
            if (stoneTypes == null)
            {
                HashSet<int> set = new HashSet<int>();
                foreach (string n in new[] { StoneConfig.ItemNameSmall, StoneConfig.ItemNameMedium, StoneConfig.ItemNameLarge })
                {
                    ItemValue b = ItemClass.GetItem(n, false);
                    if (b != null && !b.IsEmpty()) set.Add(Refl.ToInt(Refl.Get(b, "type"), -1));
                }
                if (set.Count == 0) return IsStoneId(ItemName(v));
                stoneTypes = set;
            }
            return stoneTypes.Contains(Refl.ToInt(Refl.Get(v, "type"), -2));
        }

        public static bool IsStoneId(string name)
        {
            return name != null && (name == StoneConfig.ItemNameSmall || name == StoneConfig.ItemNameMedium || name == StoneConfig.ItemNameLarge);
        }
    }

    public static class LootPatch
    {
        public class LootState
        {
            public object Container;
            public string List;
            public bool FirstOpen;
            public object Opener;
        }

        public static bool Install(Harmony h)
        {
            Type t = Refl.TypeByName("LootManager");
            if (t == null) { PsLog.Error("не найден LootManager"); return false; }
            bool any = false;
            // ВСЕ перегрузки: для мешочков зомби и для контейнеров мира может вызываться разная
            foreach (MethodInfo m in t.GetMethods(Refl.Any | BindingFlags.DeclaredOnly))
            {
                if (m.Name != "LootContainerOpened") continue;
                string sig = "";
                foreach (ParameterInfo p in m.GetParameters()) sig += p.ParameterType.Name + " ";
                if (Hooks.Patch(m, typeof(LootPatch), "Prefix", "Postfix")) { any = true; PsLog.Info("лут-патч: LootManager.LootContainerOpened(" + sig.Trim() + ")"); }
            }
            if (!any) PsLog.Error("не найден LootManager.LootContainerOpened");
            return any;
        }

        // __args вместо имён параметров: тип контейнера менялся между версиями.
        public static void Prefix(object[] __args, out LootState __state)
        {
            __state = null;
            try
            {
                LootState st = null;
                object opener = null;
                if (PsLog.Debug)
                {
                    string types = "";
                    foreach (object a in __args) types += (a == null ? "null" : a.GetType().Name) + " ";
                    PsLog.Trace("LootContainerOpened аргументы: " + types);
                }
                foreach (object arg in __args)
                {
                    if (arg is int && opener == null)
                    {
                        object e = G.Entity((int)arg);
                        if (G.IsPlayer(e)) opener = e;
                        continue;
                    }
                    object list;
                    if (st != null || arg == null || arg is int) continue;
                    // контейнер = аргумент с lootListName ИЛИ хотя бы с ItemStack[] items
                    if (!Refl.TryGet(arg, "lootListName", out list))
                    {
                        if (!(Refl.Get(arg, "items") is ItemStack[])) continue;
                        list = "?";
                    }
                    object touched;
                    bool known = Refl.TryGet(arg, "bTouched", out touched) && touched is bool;
                    st = new LootState { Container = arg, List = Convert.ToString(list), FirstOpen = known && !(bool)touched };
                    PsLog.Trace("открытие '" + st.List + "', первое=" + (known ? st.FirstOpen.ToString() : "неизвестно"));
                }
                if (st == null) { PsLog.Trace("открытие: среди аргументов нет контейнера с lootListName"); return; }
                st.Opener = opener ?? G.PrimaryPlayer();
                __state = st;
            }
            catch (Exception e) { PsLog.Error("LootPrefix: " + e); }
        }

        public static void Postfix(LootState __state)
        {
            if (__state == null) { PsLog.Trace("LootContainerOpened: контейнер среди аргументов не опознан"); return; }
            try { Fill(__state); }
            catch (Exception e) { PsLog.Error("генерация в мешочке: " + e); }
        }

        private static void Fill(LootState state)
        {
            ItemStack[] items = Refl.Get(state.Container, "items") as ItemStack[];
            if (items == null) { PsLog.Error("у контейнера (" + state.Container.GetType().Name + ") нет items типа ItemStack[]"); return; }
            if (PsLog.Debug)
            {
                int n = 0, bases = 0;
                foreach (ItemStack x in items) if (x != null && !x.IsEmpty()) { n++; if (StoneState.IsStoneBase(x.itemValue)) bases++; }
                PsLog.Trace("'" + state.List + "': предметов " + n + ", заготовок камня " + bases);
            }

            bool collector = state.Opener != null && Hooks.TotalsFor(state.Opener).Collector;
            bool changed = false, hasStone = false;
            for (int i = 0; i < items.Length; i++)
            {
                ItemStack s = items[i];
                if (s == null || s.IsEmpty()) continue;
                if (StoneMetadata.IsStone(s.itemValue)) { hasStone = true; continue; }      // уже роллованный не трогаем
                if (!StoneState.IsStoneBase(s.itemValue)) continue;                         // не наша заготовка

                items[i] = StoneItemFactory.CreateRandom(collector);
                changed = hasStone = true;
                PsLog.Trace("слот " + i + ": заготовка заменена" + (collector ? " (Коллекционер ×1.3)" : "") + ": " + StoneMetadata.Snapshot(items[i].itemValue));
            }

            bool isBag = state.List != null && state.List.StartsWith("zPack", StringComparison.OrdinalIgnoreCase);
            if (!hasStone && isBag && StoneState.BagForced && state.FirstOpen)
            {
                int slot = Array.FindIndex(items, s => s == null || s.IsEmpty());
                if (slot < 0) slot = items.Length - 1;
                if (slot >= 0)
                {
                    ItemValue unknown = ItemClass.GetItem("powerStoneUnknown", false);
                    if (unknown == null || unknown.IsEmpty()) return;
                    items[slot] = new ItemStack(unknown.Clone(), 1);
                    changed = true;
                    PsLog.Trace("stonebag: камень добавлен в слот " + slot + ": " + StoneMetadata.Snapshot(items[slot].itemValue));
                }
            }

            if (!changed) { PsLog.Trace(state.List + ": без изменений"); return; }
            object ignored;
            Refl.TryCall(state.Container, "SetModified", out ignored);
        }
    }

    /// <summary>Шанс мешочка при смерти зомби: stonebag (100%) и «Коллекционер» (×1.25, только если убил сам владелец).</summary>
    public static class BagDropPatch
    {
        public static bool Install(Harmony h)
        {
            Type alive = Refl.TypeByName("EntityAlive");
            if (alive == null || AccessTools.Field(alive, "lootDropProb") == null)
            { PsLog.Error("EntityAlive.lootDropProb не найден — stonebag и Коллекционер (шанс мешочка) недоступны"); return false; }

            bool any = false;
            foreach (MethodInfo m in Hooks.Declared("EntityAlive", "dropItemOnDeath", "DropItemOnDeath"))
                any |= Hooks.Patch(m, typeof(BagDropPatch), "Prefix", "Postfix");
            if (!any) PsLog.Error("не найден EntityAlive.dropItemOnDeath — используйте 'stonebag spawn'");
            return any;
        }

        public static void Prefix(object __instance, out float __state)
        {
            __state = float.NaN;
            try
            {
                if (!G.IsZombie(__instance)) return;
                FieldInfo f = AccessTools.Field(__instance.GetType(), "lootDropProb");
                if (f == null) return;
                float orig = (float)Convert.ChangeType(f.GetValue(__instance), typeof(float));

                if (StoneState.BagForced)
                {
                    __state = orig; f.SetValue(__instance, 1f);
                    PsLog.Trace("stonebag: " + __instance.GetType().Name + " LootDropProb " + orig + " -> 1");
                    return;
                }
                object killer = Hooks.KillerOf(__instance);
                if (killer != null && orig > 0f && Hooks.TotalsFor(killer).Collector)
                {
                    float boosted = Math.Min(1f, orig * (float)StoneConfig.CollectorBagDropMult);
                    __state = orig; f.SetValue(__instance, boosted);
                    PsLog.Trace("Коллекционер: шанс мешочка " + orig + " -> " + boosted);
                }
            }
            catch (Exception e) { PsLog.WarnOnce("bagdrop", e.ToString()); }
        }

        public static void Postfix(object __instance, float __state)
        {
            if (float.IsNaN(__state)) return;
            try { AccessTools.Field(__instance.GetType(), "lootDropProb").SetValue(__instance, __state); }
            catch (Exception e) { PsLog.WarnOnce("bagdrop.restore", e.Message); }
        }
    }
}
