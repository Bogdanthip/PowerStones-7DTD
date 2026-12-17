using System.Collections;
using UnityEngine.Scripting;

[Preserve]
public class ItemActionEntryUse : BaseItemActionEntry
{
	[PublicizedFrom(EAccessModifier.Private)]
	public enum StateTypes
	{
		Normal,
		RecipeKnown,
		SkillRequirementsNotMet,
		SkillKnown
	}

	public enum ConsumeType
	{
		None,
		Eat,
		Drink,
		Heal,
		Read,
		Quest,
		Open
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ConsumeType consumeType;

	[PublicizedFrom(EAccessModifier.Private)]
	public StateTypes state;

	public ItemActionEntryUse(XUiController _controller, ConsumeType _consumeType)
		: base(_controller, "OVERRIDDEN BELOW", "OVERRIDDEN BELOW", GamepadShortCut.DPadLeft)
	{
		consumeType = _consumeType;
		switch (_consumeType)
		{
		case ConsumeType.Drink:
			ActionName = Localization.Get("lblContextActionDrink");
			IconName = "ui_game_symbol_water";
			SoundName = "";
			break;
		case ConsumeType.Eat:
			ActionName = Localization.Get("lblContextActionEat");
			IconName = "ui_game_symbol_fork";
			SoundName = "";
			break;
		case ConsumeType.Heal:
			ActionName = Localization.Get("lblContextActionHeal");
			IconName = "ui_game_symbol_medical";
			break;
		case ConsumeType.Read:
			ActionName = Localization.Get("lblContextActionRead");
			IconName = "ui_game_symbol_book";
			SoundName = "";
			break;
		case ConsumeType.Quest:
			ActionName = Localization.Get("lblContextActionRead");
			IconName = "ui_game_symbol_quest";
			break;
		case ConsumeType.Open:
			ActionName = Localization.Get("lblContextActionOpen");
			IconName = "ui_game_symbol_treasure";
			break;
		}
		RefreshEnabled();
	}

	public override void OnDisabledActivate()
	{
		EntityPlayerLocal entityPlayer = ItemController.xui.playerUI.entityPlayer;
		if ((bool)entityPlayer.AttachedToEntity)
		{
			GameManager.ShowTooltip(entityPlayer, Localization.Get("ttCannotUseWhileOnVehicle"));
			return;
		}
		if (ItemController.xui.PlayerInventory.Toolbelt.IsHoldingItemActionRunning() || ItemController.xui.IsUsingItemActionEntryUse)
		{
			GameManager.ShowTooltip(entityPlayer, Localization.Get("isBusy"));
			return;
		}
		if (XUiC_AssembleWindowGroup.GetWindowGroup(ItemController.xui).IsOpen)
		{
			GameManager.ShowTooltip(entityPlayer, Localization.Get("ttCannotUseWhileAssembling"));
			return;
		}
		switch (consumeType)
		{
		case ConsumeType.Drink:
			if (XUiM_Player.GetWaterPercent(entityPlayer) >= 1f)
			{
				GameManager.ShowTooltip(entityPlayer, Localization.Get("notThirsty"));
			}
			else
			{
				GameManager.ShowTooltip(entityPlayer, Localization.Get("isBusy"));
			}
			break;
		case ConsumeType.Eat:
			if (XUiM_Player.GetFoodPercent(entityPlayer) >= 1f)
			{
				GameManager.ShowTooltip(entityPlayer, Localization.Get("notHungry"));
			}
			else
			{
				GameManager.ShowTooltip(entityPlayer, Localization.Get("isBusy"));
			}
			break;
		case ConsumeType.Heal:
			GameManager.ShowTooltip(entityPlayer, Localization.Get("notHurt"));
			break;
		case ConsumeType.Read:
			switch (state)
			{
			case StateTypes.RecipeKnown:
				GameManager.ShowTooltip(entityPlayer, Localization.Get("alreadyKnown"));
				break;
			case StateTypes.SkillRequirementsNotMet:
				GameManager.ShowTooltip(entityPlayer, Localization.Get("ttSkillRequirementsNotMet"));
				break;
			case StateTypes.SkillKnown:
				GameManager.ShowTooltip(entityPlayer, Localization.Get("ttSkillMaxLevel"));
				break;
			}
			break;
		case ConsumeType.Quest:
			GameManager.ShowTooltip(entityPlayer, Localization.Get("questunavailable"));
			break;
		}
	}

	public override void RefreshEnabled()
	{
		state = StateTypes.Normal;
		EntityPlayer entityPlayer = ItemController.xui.playerUI.entityPlayer;
		if ((bool)entityPlayer.AttachedToEntity)
		{
			Enabled = false;
			return;
		}
		if (entityPlayer.inventory.IsHoldingItemActionRunning())
		{
			Enabled = false;
			return;
		}
		if (XUiC_AssembleWindowGroup.GetWindowGroup(ItemController.xui).IsOpen)
		{
			Enabled = false;
			return;
		}
		ItemStack itemStack = ((XUiC_ItemStack)ItemController).ItemStack;
		switch (consumeType)
		{
		case ConsumeType.Drink:
			Enabled = !ItemController.xui.IsUsingItemActionEntryUse && XUiM_Player.GetWaterPercent(entityPlayer) < 1f;
			break;
		case ConsumeType.Eat:
			Enabled = !ItemController.xui.IsUsingItemActionEntryUse && XUiM_Player.GetFoodPercent(entityPlayer) < 1f;
			break;
		case ConsumeType.Heal:
			Enabled = true;
			break;
		case ConsumeType.Read:
			if (itemStack != null && !itemStack.IsEmpty())
			{
				ItemClass forId2 = ItemClass.GetForId(itemStack.itemValue.type);
				bool flag2 = false;
				for (int j = 0; j < forId2.Actions.Length; j++)
				{
					if (!(forId2.Actions[j] is ItemActionLearnRecipe itemActionLearnRecipe))
					{
						continue;
					}
					for (int k = 0; k < itemActionLearnRecipe.RecipesToLearn.Length; k++)
					{
						state = StateTypes.RecipeKnown;
						if (!XUiM_Recipes.GetRecipeIsUnlocked(ItemController.xui, itemActionLearnRecipe.RecipesToLearn[k]))
						{
							state = StateTypes.Normal;
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						break;
					}
				}
				Enabled = flag2;
			}
			else
			{
				Enabled = false;
			}
			break;
		case ConsumeType.Quest:
		{
			if (itemStack == null || itemStack.IsEmpty())
			{
				break;
			}
			ItemClass forId = ItemClass.GetForId(itemStack.itemValue.type);
			for (int i = 0; i < forId.Actions.Length; i++)
			{
				if (forId.Actions[i] is ItemActionQuest itemActionQuest)
				{
					if (!QuestClass.GetQuest(itemActionQuest.QuestGiven).CanActivate())
					{
						Enabled = false;
						break;
					}
					Quest quest = ItemController.xui.playerUI.entityPlayer.QuestJournal.FindQuest(itemActionQuest.QuestGiven);
					bool flag = ItemController.xui.playerUI.entityPlayer.QuestJournal.FindActiveQuest(itemActionQuest.QuestGiven) != null;
					Enabled = quest == null || (QuestClass.GetQuest(itemActionQuest.QuestGiven).Repeatable && !flag);
					break;
				}
			}
			break;
		}
		case ConsumeType.Open:
			Enabled = true;
			break;
		}
		Inventory toolbelt = ItemController.xui.PlayerInventory.Toolbelt;
		Enabled = Enabled && !toolbelt.IsHandBusy();
	}

	public override void OnActivated()
	{
		if (ItemController.xui.IsUsingItemActionEntryUse)
		{
			return;
		}
		XUiC_ItemStack stackControl = (XUiC_ItemStack)ItemController;
		ItemClass itemClass = stackControl.ItemStack.itemValue.ItemClass;
		if (!itemClass.CanExecuteAction(0, ItemController.xui.playerUI.entityPlayer, stackControl.ItemStack.itemValue))
		{
			GameManager.ShowTooltip(ItemController.xui.playerUI.entityPlayer, Localization.Get("ttCannotUseAtThisTime"), string.Empty, "ui_denied");
			return;
		}
		ItemController.xui.IsUsingItemActionEntryUse = true;
		ItemStack itemStack = new ItemStack(stackControl.ItemStack.itemValue.Clone(), 1);
		ItemStack itemStack2 = new ItemStack(stackControl.ItemStack.itemValue.Clone(), stackControl.ItemStack.count);
		Inventory inventory = ItemController.xui.PlayerInventory.Toolbelt;
		if (consumeType == ConsumeType.Quest)
		{
			ItemController.xui.FindWindowGroupByName("questOffer").GetChildByType<XUiC_QuestOfferWindow>().ItemStackController = stackControl;
			stackControl.QuestLock = true;
		}
		else
		{
			stackControl.HiddenLock = true;
		}
		stackControl.WindowGroup.Controller.SetAllChildrenDirty();
		RefreshEnabled();
		int actionIdx = 0;
		for (int i = 0; i < itemClass.Actions.Length; i++)
		{
			bool flag = false;
			switch (consumeType)
			{
			case ConsumeType.Eat:
			case ConsumeType.Drink:
			case ConsumeType.Heal:
				if (itemClass.Actions[i] != null)
				{
					flag = true;
				}
				break;
			case ConsumeType.Quest:
				if (itemClass.Actions[i] is ItemActionQuest)
				{
					flag = true;
				}
				break;
			case ConsumeType.Read:
				if (itemClass.Actions[i] is ItemActionLearnRecipe)
				{
					flag = true;
				}
				break;
			case ConsumeType.Open:
			{
				ItemAction itemAction = itemClass.Actions[i];
				if (itemAction is ItemActionOpenBundle || itemAction is ItemActionOpenLootBundle)
				{
					flag = true;
				}
				break;
			}
			}
			if (flag)
			{
				actionIdx = i;
				break;
			}
		}
		if (!(itemStack.itemValue.ItemClass.Actions[actionIdx] is ItemActionEat))
		{
			itemStack2.count--;
			if (itemStack2.count == 0)
			{
				itemStack2 = ItemStack.Empty;
			}
		}
		if (consumeType != ConsumeType.Quest)
		{
			stackControl.ItemStack = itemStack2;
		}
		if (!itemStack.itemValue.ItemClass.Actions[actionIdx].UseAnimation && itemStack.itemValue.ItemClass.Actions[actionIdx].ExecuteInstantAction(ItemController.xui.playerUI.entityPlayer, itemStack, isHeldItem: false, stackControl))
		{
			if (consumeType != ConsumeType.Quest)
			{
				stackControl.HiddenLock = false;
				stackControl.WindowGroup.Controller.SetAllChildrenDirty();
			}
			ItemController.xui.IsUsingItemActionEntryUse = false;
		}
		else if (itemStack.itemValue.ItemClass.Actions[actionIdx] is ItemActionEat { UsePrompt: not false } itemActionEat)
		{
			XUiC_MessageBoxWindowGroup.ShowOkCancel(ItemController.xui, Localization.Get(itemActionEat.PromptTitle), Localization.Get(itemActionEat.PromptDescription), "", UseItemWithAnimation, SwitchBack);
		}
		else
		{
			UseItemWithAnimation();
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		void SwitchBack()
		{
			GameManager.Instance.StartCoroutine(SwitchBackCoroutine(inventory));
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		void UseItemWithAnimation()
		{
			GameManager.Instance.StartCoroutine(UseItemWithAnimationCoroutine());
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		IEnumerator UseItemWithAnimationCoroutine()
		{
			EntityPlayerLocal player = ItemController.xui.playerUI.entityPlayer;
			player.MoveController.AllowPlayerInput(allow: false);
			ItemStackGrid itemStackGrid = stackControl.Source;
			int sourceIdx = stackControl.SlotNumber;
			if (itemStackGrid == null && stackControl.StackLocation == XUiC_ItemStack.StackLocationTypes.Workstation)
			{
				ItemStack stack = new ItemStack(stackControl.ItemStack.itemValue.Clone(), 1);
				ItemStack itemStack3 = stackControl.ItemStack.Clone();
				itemStack3.count--;
				stackControl.ItemStack = ((itemStack3.count > 0) ? itemStack3 : ItemStack.Empty);
				itemStackGrid = ItemStackGrid.Create(new Vector2i(1, 1), XUiC_ItemStack.StackLocationTypes.None, _hasLocks: false, _hasPreferences: false, null);
				itemStackGrid.SetItem(0, stack);
				sourceIdx = 0;
			}
			if (itemStackGrid != null)
			{
				ItemController.xui.IsUsingItemActionEntryPromptComplete = true;
				yield return inventory.SimulateActionExecution(actionIdx, itemStackGrid, sourceIdx);
			}
			stackControl.WindowGroup.Controller.SetAllChildrenDirty();
			player.Hand.OnUpdate();
			player.MoveController.AllowPlayerInput(allow: true);
			SwitchBack();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator SwitchBackCoroutine(Inventory _inventory)
	{
		while (_inventory.IsHandBusy())
		{
			yield return null;
		}
		((XUiC_ItemStack)ItemController).HiddenLock = false;
		ParentActionList.RefreshActionList();
		ItemController.xui.IsUsingItemActionEntryUse = false;
		RefreshEnabled();
	}

	public override void OnTimerCompleted()
	{
	}
}
