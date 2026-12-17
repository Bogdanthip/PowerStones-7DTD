using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class ItemActionEntryDrop : BaseItemActionEntry
{
	public ItemActionEntryDrop(XUiController _controller)
		: base(_controller, "lblContextActionDrop", "ui_game_symbol_drop", GamepadShortCut.DPadDown)
	{
	}

	public override void OnActivated()
	{
		LocalPlayerUI playerUI = ItemController.xui.playerUI;
		IItemStackController itemStackController = (IItemStackController)ItemController;
		ItemController.xui.CollectedItemList.RemoveItemStack(itemStackController.ItemStack);
		GameManager.Instance.ItemDropServer(itemStackController.ItemStack, playerUI.entityPlayer.GetDropPosition(), Vector3.zero, playerUI.entityPlayer.entityId);
		playerUI.entityPlayer.PlayOneShot("itemdropped");
		itemStackController.ItemStack = ItemStack.Empty;
	}

	public override void RefreshEnabled()
	{
		IItemStackController itemStackController = (IItemStackController)ItemController;
		Enabled = !itemStackController.ItemStack.IsEmpty() && itemStackController.ItemStack.itemValue.ItemClass.CanDrop(itemStackController.ItemStack.itemValue) && (!(ItemController is XUiC_ItemStack xUiC_ItemStack) || !xUiC_ItemStack.StackLock);
	}

	public override void OnDisabledActivate()
	{
		GameManager.ShowTooltip(ItemController.xui.playerUI.entityPlayer, "This item cannot be dropped.");
	}
}
