using UnityEngine.Scripting;

[Preserve]
public class ItemActionEntryWear : BaseItemActionEntry
{
	public ItemActionEntryWear(XUiController _controller)
		: base(_controller, "lblContextActionWear", "ui_game_symbol_shirt", GamepadShortCut.DPadUp)
	{
	}

	public override void OnActivated()
	{
		XUiM_PlayerEquipment playerEquipment = ItemController.xui.PlayerEquipment;
		ItemStack stack = ((IItemStackController)ItemController).ItemStack.Clone();
		((IItemStackController)ItemController).ItemStack = playerEquipment.EquipItem(stack);
	}
}
