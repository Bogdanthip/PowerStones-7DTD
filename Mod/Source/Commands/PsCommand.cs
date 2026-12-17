using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using PowerStones.Generation;

namespace PowerStones
{
    public abstract class PsCommand : ConsoleCmdAbstract
    {
        protected abstract string Name { get; }
        protected abstract string Help { get; }
        protected abstract void Run(List<string> args, CommandSenderInfo sender);

        public override string[] getCommands() { return new[] { Name }; }
        public override string getDescription() { return "PowerStones: " + Help; }
        public override string getHelp() { return Help; }

        public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
        {
            try { Run(_params, _senderInfo); }
            catch (Exception e)
            {
                Out("ОШИБКА " + Name + ": " + e.Message);
                PsLog.Info(e.ToString());
            }
        }

        /// <summary>Строка в консоль игры и в лог-файл мода.</summary>
        public static void Out(string msg)
        {
            object console = Refl.Get(Refl.TypeByName("SdtdConsole"), "Instance");
            object ignored;
            Refl.TryCall(console, "Output", out ignored, msg);
            PsLog.Info(msg);
        }

        protected static bool IsRemote(CommandSenderInfo sender)
        {
            return Refl.Get(sender, "RemoteClientInfo") != null;
        }

        /// <summary>Игрок, у которого открыта консоль (одиночная игра / хост). null для удалённого клиента.</summary>
        protected static object LocalPlayer(CommandSenderInfo sender)
        {
            return IsRemote(sender) ? null : G.PrimaryPlayer();
        }

        protected static object SenderPlayer(CommandSenderInfo sender)
        {
            object p = IsRemote(sender)
                ? G.Entity(Refl.ToInt(Refl.Get(Refl.Get(sender, "RemoteClientInfo"), "entityId"), -1))
                : G.PrimaryPlayer();
            if (p == null) throw new InvalidOperationException("нет игрока (команда из консоли сервера?)");
            return p;
        }

        /// <summary>Локальному игроку — в инвентарь; удалённому или при полном инвентаре — под ноги.</summary>
        protected static string Give(CommandSenderInfo sender, ItemStack stack)
        {
            object local = LocalPlayer(sender);
            if (local != null)
            {
                foreach (string holder in new[] { "bag", "inventory" })
                {
                    object h = Refl.Get(local, holder), r;
                    if (h != null && Refl.TryCall(h, "AddItem", out r, stack) && (r == null || !(r is bool) || (bool)r)) return "в инвентаре";
                }
            }
            return Armor.DropAtFeet(SenderPlayer(sender), stack) ? "брошен под ноги" : "НЕ ВЫДАН (нет API дропа)";
        }

        protected static string StacksSource = "-";

        /// <summary>Все ItemStack из хранилища (Bag / Inventory): GetSlots(), либо любое поле/свойство ItemStack[] / List&lt;ItemStack&gt;.</summary>
        protected static List<ItemStack> StacksOf(object holder)
        {
            List<ItemStack> list = new List<ItemStack>();
            StacksSource = "нет объекта";
            if (holder == null) return list;

            // Bag и Inventory этой версии: PerformActionOnSlots(Action<ItemStack>)
            List<ItemStack> viaAction = new List<ItemStack>();
            Action<ItemStack> collect = st => { if (st != null && !st.IsEmpty()) viaAction.Add(st); };
            object ignored;
            if (Refl.TryCall(holder, "PerformActionOnSlots", out ignored, collect)) { StacksSource = "PerformActionOnSlots"; return viaAction; }

            object slots = null;
            foreach (string m in new[] { "GetSlots", "GetItems", "CloneItemStack" })
                if (Refl.TryCall(holder, m, out slots) && slots is IEnumerable) { StacksSource = m + "()"; break; } else slots = null;

            for (Type t = holder.GetType(); t != null && slots == null; t = t.BaseType)
            {
                foreach (System.Reflection.FieldInfo f in t.GetFields(Refl.Any | System.Reflection.BindingFlags.DeclaredOnly))
                    if (f.FieldType == typeof(ItemStack[]) || f.FieldType == typeof(List<ItemStack>)) { slots = f.GetValue(holder); StacksSource = "поле " + f.Name; break; }
                if (slots != null) break;
                foreach (System.Reflection.PropertyInfo pr in t.GetProperties(Refl.Any | System.Reflection.BindingFlags.DeclaredOnly))
                    if (pr.GetIndexParameters().Length == 0 && (pr.PropertyType == typeof(ItemStack[]) || pr.PropertyType == typeof(List<ItemStack>)))
                    { slots = pr.GetValue(holder, null); StacksSource = "свойство " + pr.Name; break; }
            }
            IEnumerable en = slots as IEnumerable;
            if (en == null) { StacksSource = "не найден ни GetSlots, ни поле ItemStack[]"; return list; }
            foreach (object o in en)
            {
                ItemStack s = o as ItemStack ?? Refl.Get(o, "itemStack") as ItemStack;
                if (s != null && !s.IsEmpty()) list.Add(s);
            }
            return list;
        }

        public static string Describe(ItemValue v)
        {
            StoneRoll roll;
            if (!StoneMetadata.TryRead(v, out roll)) return "(нет данных камня)";
            return StoneText.DisplayName(roll) + "  цвет #" + roll.Color.ToHex() + "\n" + StoneText.BuffLines(roll, "    • ");
        }
    }
}
