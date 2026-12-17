using UnityEngine.Scripting;

[Preserve]
public class ItemActionEntryCombine : BaseItemActionEntry
{
	public ItemActionEntryCombine(XUiController _controller)
		: base(_controller, "xuiCombine", "ui_game_symbol_add", GamepadShortCut.DPadUp)
	{
	}

	public override void RefreshEnabled()
	{
		XUi xui = ItemController.xui;
		if (xui.CurrentCombineGrid == null)
		{
			Enabled = false;
		}
		else
		{
			Enabled = xui.CurrentCombineGrid.HasEmptySlot();
		}
	}

	public override void OnActivated()
	{
		XUi xui = ItemController.xui;
		if (xui.CurrentCombineGrid != null)
		{
			XUiC_ItemStack xUiC_ItemStack = (XUiC_ItemStack)ItemController;
			if (xui.CurrentCombineGrid.TryAddItemToSlot(xUiC_ItemStack.ItemStack.itemValue.ItemClass, xUiC_ItemStack.ItemStack))
			{
				xUiC_ItemStack.ItemStack = ItemStack.Empty;
			}
		}
	}
}
