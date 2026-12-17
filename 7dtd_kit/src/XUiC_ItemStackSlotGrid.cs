using UnityEngine.Scripting;

[Preserve]
public class XUiC_ItemStackSlotGrid : XUiController
{
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_ItemStackSlot[] itemControllers;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStackGrid source;

	public ItemStackGrid Source => source;

	public override void Init()
	{
		base.Init();
		itemControllers = GetChildrenByType<XUiC_ItemStackSlot>();
		for (int i = 0; i < itemControllers.Length; i++)
		{
			itemControllers[i].Bind(this, i);
		}
	}

	public void SetSource(ItemStackGrid _source)
	{
		if (source != null)
		{
			source.SlotChanged -= OnSlotChanged;
		}
		source = _source;
		if (source != null)
		{
			if (source.Length != itemControllers.Length)
			{
				Log.Error(string.Format("[{0}] Length mismatch: Source has {1} slots, expected {2}.", "XUiC_ItemStackSlotGrid", source.Length, itemControllers.Length));
			}
			else
			{
				source.SlotChanged += OnSlotChanged;
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnSlotChanged(int _index)
	{
		itemControllers[_index].IsDirty = true;
	}

	public void OnCellSelected(int _index)
	{
		if (source == null)
		{
			return;
		}
		ItemStack currentStack = xui.DragAndDropWindow.CurrentStack;
		if (currentStack.IsEmpty())
		{
			ItemStack itemStack = source[_index];
			if (!itemStack.IsEmpty())
			{
				xui.DragAndDropWindow.SetCurrentStack(itemStack.Clone());
				source.SetItem(_index, ItemStack.Empty);
			}
		}
		else
		{
			ItemStack stack = source[_index].Clone();
			source.SetItem(_index, currentStack.Clone());
			xui.DragAndDropWindow.SetCurrentStack(stack);
		}
	}

	public void MoveToPreferred(int _index)
	{
		if (source == null || source.IsLocked(_index))
		{
			return;
		}
		ItemStack itemStack = source[_index].Clone();
		if (!itemStack.IsEmpty())
		{
			IInventory playerInventory = xui.PlayerInventory;
			playerInventory.TryStackItem(0, itemStack);
			if (itemStack.count > 0 && playerInventory.AddItem(itemStack))
			{
				itemStack = ItemStack.Empty;
			}
			source.SetItem(_index, (itemStack.count > 0) ? itemStack : ItemStack.Empty);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (source != null)
		{
			source.SlotChanged -= OnSlotChanged;
		}
	}

	public XUiC_ItemStackSlot[] GetItemStackControllers()
	{
		return itemControllers;
	}
}
