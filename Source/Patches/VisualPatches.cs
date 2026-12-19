// Цвет иконки экземпляра и динамическое название/описание. Хрупкая часть (UI): не встала — мод жив,
// полный набор бафов всё равно виден в stoneinfo и логе.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using PowerStones.Generation;

namespace PowerStones
{
    public static class VisualPatch
    {
        // ---------------- цвет ----------------

        public static bool InstallTint(Harmony h)
        {
            Type cls = Refl.TypeByName("ItemClass");
            if (cls == null) return false;
            bool any = false;
            foreach (MethodInfo m in cls.GetMethods(Refl.Any | BindingFlags.DeclaredOnly))
            {
                if (m.Name != "GetIconTint" || m.ReturnType != typeof(UnityEngine.Color)) continue;
                bool takesValue = false;
                foreach (ParameterInfo p in m.GetParameters()) if (p.ParameterType == typeof(ItemValue)) takesValue = true;
                if (takesValue) any |= Hooks.Patch(m, typeof(VisualPatch), null, "TintPostfix");
            }
            if (!any) PsLog.Warn("ItemClass.GetIconTint(ItemValue) не найден — иконки останутся белыми");
            return any;
        }

        public static void TintPostfix(object[] __args, ref UnityEngine.Color __result)
        {
            try
            {
                foreach (object a in __args)
                {
                    ItemValue iv = a as ItemValue;
                    if (iv == null) continue;
                    UnityEngine.Color c;
                    if (StoneItemFactory.TryGetTint(iv, out c)) __result = c;
                    return;
                }
            }
            catch (Exception e) { PsLog.WarnOnce("tint", e.Message); }
        }

        // ---------------- название и описание ----------------

        // Ищем по ВСЕЙ сборке (имена UI-методов в версии неизвестны): строковые методы с «ItemName»/«ItemDescription»,
        // принимающие ItemValue/ItemStack (или объявленные в самих ItemValue/ItemStack). Патч трогает только камни.
        private static bool InstallStringGetters(string needle, string postfix, string what)
        {
            int count = 0;
            foreach (Type t in typeof(ItemValue).Assembly.GetTypes())
            {
                if (t.Name.StartsWith("ConsoleCmd")) continue;
                foreach (MethodInfo m in t.GetMethods(Refl.Any | BindingFlags.DeclaredOnly))
                {
                    if (m.ReturnType != typeof(string) || m.IsAbstract || m.ContainsGenericParameters) continue;
                    if (m.Name.IndexOf(needle, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    bool hasItem = !m.IsStatic && (t == typeof(ItemValue) || t == typeof(ItemStack));
                    foreach (ParameterInfo p in m.GetParameters())
                        if (p.ParameterType == typeof(ItemStack) || p.ParameterType == typeof(ItemValue)) hasItem = true;
                    if (!hasItem) continue;
                    if (Hooks.Patch(m, typeof(VisualPatch), null, postfix)) { count++; PsLog.Info("UI-патч (" + what + "): " + t.Name + "." + m.Name); }
                }
            }
            return count > 0;
        }

        public static bool InstallName(Harmony h)
        {
            return InstallStringGetters("ItemName", "NamePostfix", "название");
        }

        public static bool InstallDescription(Harmony h)
        {
            return InstallStringGetters("ItemDescription", "DescriptionPostfix", "описание");
        }

        // ---------------- привязки XUi: окно предмета / ячейка / тултип ----------------

        private static readonly HashSet<string> seenBindings = new HashSet<string>();

        private static readonly string[] BindingTypePrefixes = { "XUiC_Item", "XUiC_ToolTip", "XUiC_Recipe", "XUiC_Info", "XUiC_Loot" };

        public static bool InstallBindings(Harmony h)
        {
            int count = 0;
            foreach (Type t in typeof(ItemValue).Assembly.GetTypes())
            {
                bool match = false;
                foreach (string pre in BindingTypePrefixes) if (t.Name.StartsWith(pre)) { match = true; break; }
                if (!match) continue;
                foreach (MethodInfo m in t.GetMethods(Refl.Any | BindingFlags.DeclaredOnly))
                {
                    if ((m.Name != "GetBindingValueInternal" && m.Name != "GetBindingValue") || m.ReturnType != typeof(bool)) continue;
                    ParameterInfo[] ps = m.GetParameters();
                    // позиционные __0/__1: имена параметров в игре не важны
                    if (ps.Length < 2 || !ps[0].ParameterType.IsByRef || ps[0].ParameterType.GetElementType() != typeof(string) || ps[1].ParameterType != typeof(string)) continue;
                    if (Hooks.Patch(m, typeof(VisualPatch), null, "BindingPostfix")) { count++; PsLog.Info("UI-патч (привязки): " + t.Name + "." + m.Name); }
                }
            }
            return count > 0;
        }

        // Поля контроллера, в которых лежит предмет (по ТИПУ поля, а не по имени), кэш на тип контроллера.
        private static readonly Dictionary<Type, FieldInfo[]> itemFields = new Dictionary<Type, FieldInfo[]>();

        private static FieldInfo[] ItemFieldsOf(Type t)
        {
            lock (itemFields)
            {
                FieldInfo[] list;
                if (itemFields.TryGetValue(t, out list)) return list;
                List<FieldInfo> l = new List<FieldInfo>();
                for (Type c = t; c != null && c != typeof(object); c = c.BaseType)
                    foreach (FieldInfo f in c.GetFields(Refl.Any | BindingFlags.DeclaredOnly))
                        if (f.FieldType == typeof(ItemStack) || f.FieldType == typeof(ItemValue)) l.Add(f);
                list = l.ToArray();
                itemFields[t] = list;
                return list;
            }
        }

        /// <summary>Предмет-камень (или заготовка камня), который сейчас показывает контроллер.</summary>
        private static ItemValue StoneItemFromController(object ctrl)
        {
            foreach (FieldInfo f in ItemFieldsOf(ctrl.GetType()))
            {
                object o;
                try { o = f.GetValue(ctrl); } catch (Exception) { continue; }
                ItemValue iv = o as ItemValue;
                if (iv == null && o is ItemStack) iv = ((ItemStack)o).itemValue;
                if (iv != null && StoneState.IsStoneBase(iv)) return iv;
            }
            return null;
        }

        // Горячий путь: вызывается для КАЖДОЙ привязки КАЖДОЙ ячейки КАЖДЫЙ кадр. Сначала дешёвый отсев по имени.
        private static bool Is(string b, string x) { return string.Equals(b, x, StringComparison.OrdinalIgnoreCase); }

        public static void BindingPostfix(object __instance, ref string __0, string __1, bool __result)
        {
            string name = __1;
            try
            {
                if (!__result || name == null) return;

                // Логические привязки (visible/enabled и т.п.) НЕЛЬЗЯ перезаписывать текстом: UI падает с «Can not parse input».
                if (name.StartsWith("has", StringComparison.OrdinalIgnoreCase) || name.StartsWith("is", StringComparison.OrdinalIgnoreCase) ||
                    name.StartsWith("show", StringComparison.OrdinalIgnoreCase) || name.StartsWith("can", StringComparison.OrdinalIgnoreCase) ||
                    name.EndsWith("visible", StringComparison.OrdinalIgnoreCase) || name.EndsWith("enabled", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(__0, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(__0, "false", StringComparison.OrdinalIgnoreCase))
                {
                    if (PsLog.Debug) LogBinding(__instance, name);
                    return;
                }

                bool isName = string.Equals(name, "itemname", StringComparison.OrdinalIgnoreCase);
                bool isDesc = !isName && (string.Equals(name, "itemdescription", StringComparison.OrdinalIgnoreCase) ||
                                          string.Equals(name, "description", StringComparison.OrdinalIgnoreCase) ||
                                          string.Equals(name, "itemdesc", StringComparison.OrdinalIgnoreCase));
                bool isTip = !isName && !isDesc && string.Equals(name, "tooltip", StringComparison.OrdinalIgnoreCase);
                bool isIcon = !isName && !isDesc && !isTip && string.Equals(name, "itemicon", StringComparison.OrdinalIgnoreCase);
                if (!isName && !isDesc && !isTip && !isIcon)
                {
                    if (PsLog.Debug) LogBinding(__instance, name);
                    return;
                }
                ItemValue iv = StoneItemFromController(__instance);
                if (iv == null) return;
                if (PsLog.Debug) LogBinding(__instance, name);

                StoneRoll roll;
                if (StoneMetadata.TryRead(iv, out roll))
                {
                    if (isIcon) return;                                    // иконка изученного камня — обычная, цвет даёт GetIconTint
                    if (isName) __0 = StoneText.DisplayNameColored(roll);
                    else if (isDesc)
                    {
                        // Описание предмета: название, звёзды (с пустыми), тёмная линия, строки бафов — вместо ванильного текста.
                        __0 = StoneText.DescriptionText(roll);
                        if (PsLog.Debug) LogCard(__instance, name, "описание", roll, __0);
                    }
                    else
                    {
                        __0 = StoneText.TooltipText(roll);                // подсказка при наведении: звёзды только в названии
                        if (PsLog.Debug) LogCard(__instance, name, "подсказка", roll, __0);
                    }
                }
                else
                {
                    // Заготовка из мешочка, ещё не изученная: «?», название и описание-подсказка. Станет камнем, когда окажется в рюкзаке.
                    if (isIcon) __0 = StoneText.UnknownIcon;
                    else if (isName) __0 = StoneText.Color(StoneText.ColorName, StoneText.UnknownName);
                    else if (isDesc) __0 = StoneText.UnknownDesc;
                    else __0 = StoneText.Color(StoneText.ColorName, StoneText.UnknownName) + "\n" + StoneText.Color(StoneText.ColorBuff, StoneText.UnknownDesc);
                }
            }
            catch (Exception e) { PsLog.WarnOnce("bindpatch", e.Message); }
        }

        // только для stonedebug: что именно показано в описании/подсказке камня (один раз на уникальный текст, не каждый кадр)
        private static readonly HashSet<string> seenCards = new HashSet<string>();

        private static void LogCard(object ctrl, string binding, string kind, StoneRoll roll, string text)
        {
            string key = ctrl.GetType().Name + "|" + binding.ToLowerInvariant() + "|" + text;
            lock (seenCards)
            {
                if (seenCards.Count > 300) seenCards.Clear();       // потолок: сессия с сотнями камней не раздувает память
                if (!seenCards.Add(key)) return;
            }
            PsLog.Trace(kind + ": окно=" + ctrl.GetType().Name + " привязка='" + binding + "' размер=" + roll.Size + " звёзд=" + roll.Stars +
                        " бафов=" + roll.Buffs.Count + " текст=[" + text.Replace("\n", " | ") + "]");
        }

        // только для stonedebug: имена привязок, чтобы найти нужные (логируем без разбора камня, один раз на имя)
        private static void LogBinding(object ctrl, string binding)
        {
            if (seenBindings.Add(ctrl.GetType().Name + ":" + binding.ToLowerInvariant()))
                PsLog.Trace("привязка: " + ctrl.GetType().Name + " '" + binding + "'");
        }

        private static StoneRoll RollFrom(object instance, object[] args)
        {
            ItemValue iv = instance as ItemValue;
            if (iv == null && instance is ItemStack) iv = ((ItemStack)instance).itemValue;
            if (iv == null)
                foreach (object a in args)
                {
                    iv = a as ItemValue;
                    if (iv == null && a is ItemStack) iv = ((ItemStack)a).itemValue;
                    if (iv != null) break;
                }
            StoneRoll roll;
            return iv != null && StoneState.IsStoneBase(iv) && StoneMetadata.TryRead(iv, out roll) ? roll : null;
        }

        public static void NamePostfix(object __instance, object[] __args, ref string __result)
        {
            try
            {
                StoneRoll roll = RollFrom(__instance, __args);
                if (roll != null) __result = StoneText.DisplayName(roll);
            }
            catch (Exception e) { PsLog.WarnOnce("namepatch", e.Message); }
        }

        public static void DescriptionPostfix(object __instance, object[] __args, ref string __result)
        {
            try
            {
                StoneRoll roll = RollFrom(__instance, __args);
                if (roll == null) return;
                __result = (__result ?? "") + "\n\n" + StoneText.BuffLines(roll, "• ");
            }
            catch (Exception e) { PsLog.WarnOnce("descpatch", e.Message); }
        }
    }
}
