using UnityEngine.Scripting;

[Preserve]
public class ItemActionEntryShowChallenge : BaseItemActionEntry
{
	public RecipeUnlockData UnlockData;

	public ItemActionEntryShowChallenge(XUiController controller, RecipeUnlockData unlockData)
		: base(controller, "Challenge", "ui_game_symbol_challenge", GamepadShortCut.DPadUp)
	{
		UnlockData = unlockData;
		ActionName = Localization.Get("challenge");
		IconName = "ui_game_symbol_challenge";
	}

	public override void RefreshEnabled()
	{
		Enabled = true;
	}

	public override void OnActivated()
	{
		XUi xui = ItemController.xui;
		xui.playerUI.windowManager.Close(XUiC_LootWindowGroup.ID);
		XUiC_WindowSelector.OpenSelectorAndWindow(xui.playerUI.entityPlayer, "challenges");
		xui.GetChildByType<XUiC_ChallengeEntryListWindow>()?.SetSelectedByUnlockData(UnlockData);
	}
}
