using UnityEngine.Scripting;

[Preserve]
public class ItemActionEntryEquip : BaseItemActionEntry
{
	public ItemActionEntryEquip(XUiController _controller)
		: base(_controller, "lblContextActionEquip", "ui_game_symbol_knife", GamepadShortCut.DPadUp)
	{
	}

	public override void RefreshEnabled()
	{
		XUi xui = ItemController.xui;
		EntityPlayerLocal entityPlayer = xui.playerUI.entityPlayer;
		Inventory toolbelt = xui.PlayerInventory.Toolbelt;
		Enabled = !entityPlayer.AttachedToEntity && !toolbelt.IsHandBusy();
	}

	public override void OnActivated()
	{
		XUi xui = ItemController.xui;
		XUiM_PlayerInventory playerInventory = xui.PlayerInventory;
		Inventory toolbelt = playerInventory.Toolbelt;
		int focusedItemIdx = playerInventory.Toolbelt.GetFocusedItemIdx();
		ItemStack itemStack = playerInventory.Toolbelt.GetItem(focusedItemIdx).Clone();
		ItemStack itemStack2 = ((IItemStackController)ItemController).ItemStack.Clone();
		if (xui.AssembleItem.CurrentItemStackController != null)
		{
			XUiC_ItemStack currentItemStackController = xui.AssembleItem.CurrentItemStackController;
			if (currentItemStackController.StackLocation == XUiC_ItemStack.StackLocationTypes.ToolBelt && currentItemStackController.SlotNumber == focusedItemIdx)
			{
				return;
			}
		}
		if (!itemStack.Equals(itemStack2) && (itemStack.IsEmpty() || !itemStack.itemValue.ItemClass.IsQuestItem))
		{
			toolbelt.SuppressToolBeltUsageLog = true;
			toolbelt.SetItem(focusedItemIdx, new ItemStack(new ItemValue(ItemClass.GetItem("UselessThing").GetItemId()), 1));
			toolbelt.SuppressToolBeltUsageLog = false;
			toolbelt.Hand.OnUpdate();
			((IItemStackController)ItemController).ItemStack = ItemStack.Empty;
			if (!xui.PlayerInventory.AddItem(itemStack))
			{
				((IItemStackController)ItemController).ItemStack = itemStack;
			}
			toolbelt.ToolBeltPreviousItem = itemStack.itemValue;
			toolbelt.SetItem(focusedItemIdx, itemStack2);
			toolbelt.ToolBeltPreviousItem = null;
			toolbelt.Hand.OnUpdate();
			toolbelt.SetHoldingItemIdx(focusedItemIdx);
		}
	}
}
