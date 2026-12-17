using UnityEngine.Scripting;

[Preserve]
public class ItemActionEntryShowCosmetics : BaseItemActionEntry
{
	public ItemActionEntryShowCosmetics(XUiController _controller)
		: base(_controller, "xuiCosmetics", "ui_game_symbol_wardrobe", GamepadShortCut.DPadUp)
	{
	}

	public override void RefreshEnabled()
	{
		Enabled = true;
	}

	public override void OnActivated()
	{
		if (ItemController is XUiC_EquipmentStack xUiC_EquipmentStack && xUiC_EquipmentStack.ItemValue.ItemClass is ItemClassArmor itemClassArmor)
		{
			XUiC_CharacterCosmeticWindowGroup.Open(ItemController.xui, itemClassArmor.EquipSlot);
		}
	}
}
