using System;

public abstract class InventoryBase : IInventory
{
	public abstract bool AddItem(ItemStack _itemStack);

	public abstract bool HasItem(ItemValue _item);

	public abstract (bool anyMoved, bool allMoved) TryStackItem(int startIndex, ItemStack _itemStack);

	public abstract void PerformActionOnSlots(Action<ItemStack> _action);

	[PublicizedFrom(EAccessModifier.Protected)]
	public InventoryBase()
	{
	}
}
