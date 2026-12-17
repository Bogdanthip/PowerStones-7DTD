using UnityEngine.Scripting;

namespace Quests.Requirements;

[Preserve]
public class RequirementHolding : BaseRequirement
{
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue expectedItem = ItemValue.None;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	public override void SetupRequirement()
	{
		XUi xui = LocalPlayerUI.GetUIForPlayer(OwnerQuest.OwnerJournal.OwnerPlayer).xui;
		string arg = Localization.Get("RequirementHolding_keyword");
		expectedItem = ((ID != "" && ID != null) ? ItemClass.GetItem(ID) : xui.PlayerInventory.Toolbelt.Hand.BareHandItemValue);
		expectedItemClass = ((ID != "" && ID != null) ? ItemClass.GetItemClass(ID) : xui.PlayerInventory.Toolbelt.Hand.BareHandItem);
		if (ID == "" || ID == null)
		{
			Description = "Bare Hands";
		}
		else
		{
			Description = $"{arg} {expectedItemClass.GetLocalizedItemName()}";
		}
	}

	public override bool CheckRequirement()
	{
		if (!OwnerQuest.Active)
		{
			return true;
		}
		return LocalPlayerUI.GetUIForPlayer(OwnerQuest.OwnerJournal.OwnerPlayer).xui.PlayerInventory.Toolbelt.holdingItemStack.itemValue.type == expectedItem.type;
	}

	public override BaseRequirement Clone()
	{
		return new RequirementHolding
		{
			ID = ID,
			Value = Value,
			Phase = Phase
		};
	}
}
