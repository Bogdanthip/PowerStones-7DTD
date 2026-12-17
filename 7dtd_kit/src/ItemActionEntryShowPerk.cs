using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class ItemActionEntryShowPerk : BaseItemActionEntry
{
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly RecipeUnlockData unlockData;

	public ItemActionEntryShowPerk(XUiController _controller, RecipeUnlockData _unlockData)
		: base(_controller, "OVERRIDDEN BELOW", "OVERRIDDEN BELOW", GamepadShortCut.DPadUp)
	{
		unlockData = _unlockData;
		switch (_unlockData.UnlockType)
		{
		case RecipeUnlockData.UnlockTypes.Book:
			ActionName = Localization.Get("xuiBook");
			IconName = "ui_game_symbol_book";
			break;
		case RecipeUnlockData.UnlockTypes.Perk:
			ActionName = Localization.Get("xuiPerk");
			IconName = "ui_game_symbol_skills";
			break;
		case RecipeUnlockData.UnlockTypes.Skill:
			ActionName = Localization.Get("RewardSkill_keyword");
			IconName = "ui_game_symbol_hammer";
			break;
		case RecipeUnlockData.UnlockTypes.Schematic:
			ActionName = Localization.Get("xuiItem");
			IconName = "ui_game_symbol_hammer";
			break;
		}
	}

	public override void RefreshEnabled()
	{
		Enabled = true;
	}

	public override void OnActivated()
	{
		XUi xui = ItemController.xui;
		xui.playerUI.windowManager.Close(XUiC_LootWindowGroup.ID);
		List<XUiC_SkillList> childrenByType = xui.GetChildrenByType<XUiC_SkillList>();
		XUiC_SkillList xUiC_SkillList = null;
		for (int i = 0; i < childrenByType.Count; i++)
		{
			if (childrenByType[i].WindowGroup != null && childrenByType[i].WindowGroup.isShowing)
			{
				xUiC_SkillList = childrenByType[i];
				break;
			}
		}
		if (xUiC_SkillList == null)
		{
			XUiC_WindowSelector.OpenSelectorAndWindow(xui.playerUI.entityPlayer, "skills");
			xUiC_SkillList = xui.GetChildByType<XUiC_SkillList>();
		}
		xUiC_SkillList?.SetSelectedByUnlockData(unlockData);
	}
}
