// Эффекты, которые не выразить через passive_effect: уклонение, крит, «Новая жизнь», шанс не потратить патрон.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace PowerStones
{
    /// <summary>
    /// EntityAlive.DamageEntity(DamageSource, int strength, ...): уклонение (жертва — локальный игрок),
    /// крит ×2 (атакующий — игрок с камнем), запись «кто бил» для Коллекционера, запасной путь «Новой жизни».
    /// Индексы аргументов определяются при установке патча по имени/типу параметров.
    /// </summary>
    public static class DamagePatch
    {
        private static int strengthIdx = -1;
        private static int sourceIdx = -1;
        public static int DodgeCount, CritCount;

        // Override'ы (EntityPlayerLocal -> EntityPlayer -> EntityAlive) вызывают друг друга: один удар не должен
        // обрабатываться дважды. Узнаём «тот же удар» по жертве + объекту DamageSource + кадру.
        [ThreadStatic] private static object lastVictim;
        [ThreadStatic] private static object lastSource;
        [ThreadStatic] private static int lastFrame;

        public static bool Install(Harmony h)
        {
            bool any = false;
            foreach (string typeName in new[] { "EntityAlive", "EntityPlayer", "EntityPlayerLocal" })
            {
                foreach (MethodInfo m in Hooks.Declared(typeName, "DamageEntity"))
                {
                    ParameterInfo[] ps = m.GetParameters();
                    int si = -1, di = -1;
                    for (int i = 0; i < ps.Length; i++)
                    {
                        if (ps[i].ParameterType == typeof(int) && si < 0 && (ps[i].Name.ToLowerInvariant().Contains("strength") || ps[i].Name.ToLowerInvariant().Contains("damage"))) si = i;
                        if (ps[i].ParameterType.Name == "DamageSource" && di < 0) di = i;
                    }
                    if (si < 0)
                        for (int i = 0; i < ps.Length && si < 0; i++) if (ps[i].ParameterType == typeof(int)) si = i;
                    if (si < 0 || di < 0) { PsLog.Warn("DamageEntity: не опознал параметры " + m); continue; }
                    strengthIdx = si; sourceIdx = di;

                    string prefix = m.ReturnType == typeof(int) ? "PrefixInt" : "PrefixVoid";
                    any |= Hooks.Patch(m, typeof(DamagePatch), prefix, null);
                }
            }
            if (!any) PsLog.Error("DamageEntity не найден — уклонение и крит отключены");
            return any;
        }

        public static bool PrefixInt(object __instance, object[] __args, ref int __result)
        {
            bool cancel = Handle(__instance, __args);
            if (cancel) { __result = 0; return false; }
            return true;
        }

        public static void PrefixVoid(object __instance, object[] __args)
        {
            if (Handle(__instance, __args)) __args[strengthIdx] = 0;   // без возможности отмены: обнуляем урон
        }

        /// <summary>true — урон полностью отменить.</summary>
        private static bool Handle(object victim, object[] args)
        {
            try
            {
                if (strengthIdx < 0 || args == null || args.Length <= strengthIdx) return false;
                int strength = Refl.ToInt(args[strengthIdx]);
                if (strength <= 0) return false;

                object src = sourceIdx >= 0 && args.Length > sourceIdx ? args[sourceIdx] : null;
                int frame = UnityEngine.Time.frameCount;
                if (src != null && ReferenceEquals(src, lastSource) && ReferenceEquals(victim, lastVictim) && frame == lastFrame)
                    return false;                       // вложенный вызов того же удара
                lastSource = src; lastVictim = victim; lastFrame = frame;

                // --- жертва: локальный игрок ---
                if (G.IsLocalPlayer(victim))
                {
                    StoneTotals t = Runtime.Local;
                    if (t.Dodge > 0 && Hooks.Chance(t.Dodge))
                    {
                        DodgeCount++;
                        PsLog.Trace("уклонение (" + t.Dodge + "%): урон " + strength + " отменён");
                        return true;
                    }
                    // Запасной путь: если Kill не запатчен, гасим летальный удар здесь (до учёта брони — приблизительно).
                    if (t.NewLife && !Hooks.Ok("kill") && Refl.ToInt(Refl.Get(victim, "Health")) - strength <= 0 && NewLife.TryActivate(victim))
                        return true;
                }

                // --- атакующий: игрок ---
                int aid = AttackerId(src);
                if (aid < 0) return false;
                int vid = G.EntityId(victim);
                if (aid == vid) return false;
                object attacker = G.Entity(aid);
                if (!G.IsPlayer(attacker)) return false;

                if (!G.IsPlayer(victim)) Hooks.RecordAttacker(vid, aid);   // для Коллекционера
                StoneTotals at = Hooks.TotalsFor(attacker);
                if (at.Crit > 0 && Hooks.Chance(at.Crit))
                {
                    args[strengthIdx] = strength * 2;       // 200% урона (ТЗ §8.3)
                    CritCount++;
                    PsLog.Trace("крит (" + at.Crit + "%): " + strength + " -> " + (strength * 2));
                }
            }
            catch (Exception e) { PsLog.WarnOnce("damage", e.ToString()); }
            return false;
        }

        private static int AttackerId(object damageSource)
        {
            if (damageSource == null) return -1;
            object r;
            foreach (string m in new[] { "getEntityId", "GetEntityId" })
                if (Refl.TryCall(damageSource, m, out r) && r is int) return (int)r;
            object v = Refl.GetFirst(damageSource, "ownerEntityId", "entityId", "m_EntityId");
            return v is int ? (int)v : -1;
        }
    }

    /// <summary>EntityAlive.Kill(DamageResponse): «Новая жизнь» отменяет смерть локального игрока.</summary>
    public static class KillPatch
    {
        public static bool Install(Harmony h)
        {
            bool any = false;
            foreach (string typeName in new[] { "EntityAlive", "EntityPlayer", "EntityPlayerLocal" })
                foreach (MethodInfo m in Hooks.Declared(typeName, "Kill"))
                    if (m.ReturnType == typeof(void) && m.GetParameters().Length == 1)
                        any |= Hooks.Patch(m, typeof(KillPatch), "Prefix", null);
            if (!any) PsLog.Warn("Kill не найден — «Новая жизнь» работает по запасному пути (DamageEntity, до учёта брони)");
            return any;
        }

        public static bool Prefix(object __instance)
        {
            try
            {
                if (!G.IsLocalPlayer(__instance) || !Runtime.Local.NewLife) return true;
                return !NewLife.TryActivate(__instance);       // true из TryActivate = смерть отменена
            }
            catch (Exception e) { PsLog.WarnOnce("kill", e.ToString()); return true; }
        }
    }

    /// <summary>
    /// Шанс не потратить патрон. Хук стоит на расходе боезапаса в ItemActionRanged и наследниках, а не на
    /// перечислении типов патронов, поэтому работает с любыми патронами, включая добавленные другими модами (ТЗ §8.1).
    /// </summary>
    public static class AmmoPatch
    {
        public static int SavedCount;
        [ThreadStatic] private static object lastData;
        [ThreadStatic] private static int lastFrame;

        public static bool Install(Harmony h)
        {
            Type ranged = Refl.TypeByName("ItemActionRanged");
            if (ranged == null) { PsLog.Error("ItemActionRanged не найден — «не потратить патрон» отключено"); return false; }

            bool any = false;
            foreach (string name in new[] { "ConsumeAmmo", "consumeAmmo", "decreaseAmmo", "DecreaseAmmo" })
            {
                foreach (Type t in ranged.Assembly.GetTypes())
                {
                    if (t != ranged && !t.IsSubclassOf(ranged)) continue;
                    foreach (MethodInfo m in t.GetMethods(Refl.Any | BindingFlags.DeclaredOnly))
                    {
                        if (m.Name != name || m.IsAbstract || m.ReturnType != typeof(void) || m.GetParameters().Length < 1) continue;
                        any |= Hooks.Patch(m, typeof(AmmoPatch), "Prefix", null);
                    }
                }
                if (any) break;
            }
            if (!any) PsLog.Error("метод расхода патрона (ConsumeAmmo) не найден — «не потратить патрон» отключено");
            return any;
        }

        public static bool Prefix(object[] __args)
        {
            try
            {
                StoneTotals t = Runtime.Local;
                if (t.AmmoSave <= 0 || __args == null || __args.Length == 0) return true;
                // override'ы вызывают базу: один выстрел = один бросок
                int frame = UnityEngine.Time.frameCount;
                if (ReferenceEquals(__args[0], lastData) && frame == lastFrame) return true;
                lastData = __args[0]; lastFrame = frame;
                object shooter = Refl.Get(Refl.Get(__args[0], "invData"), "holdingEntity");
                if (!G.IsLocalPlayer(shooter)) return true;
                if (!Hooks.Chance(t.AmmoSave)) return true;
                SavedCount++;
                PsLog.Trace("патрон не потрачен (" + t.AmmoSave + "%)");
                return false;
            }
            catch (Exception e) { PsLog.WarnOnce("ammo", e.ToString()); return true; }
        }
    }
}
