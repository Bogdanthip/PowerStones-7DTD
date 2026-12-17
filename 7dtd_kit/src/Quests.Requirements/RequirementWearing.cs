using UnityEngine.Scripting;

namespace Quests.Requirements;

[Preserve]
public class RequirementWearing : BaseRequirement
{
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue expectedItem = ItemValue.None;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	public override void SetupRequirement()
	{
		string arg = Localization.Get("RequirementWearing_keyword");
		expectedItem = ItemClass.GetItem(ID);
		expectedItemClass = ItemClass.GetItemClass(ID);
		Description = $"{arg} {expectedItemClass.GetLocalizedItemName()}";
	}

	public override bool CheckRequirement()
	{
		if (!OwnerQuest.Active)
		{
			return true;
		}
		return LocalPlayerUI.GetUIForPlayer(OwnerQuest.OwnerJournal.OwnerPlayer).xui.PlayerEquipment.IsWearing(expectedItem);
	}

	public override BaseRequirement Clone()
	{
		return new RequirementWearing
		{
			ID = ID,
			Value = Value,
			Phase = Phase
		};
	}
}
