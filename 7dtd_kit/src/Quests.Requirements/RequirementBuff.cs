using UnityEngine.Scripting;

namespace Quests.Requirements;

[Preserve]
public class RequirementBuff : BaseRequirement
{
	[PublicizedFrom(EAccessModifier.Private)]
	public string name = "";

	public override void SetupRequirement()
	{
		string arg = Localization.Get("RequirementBuff_keyword");
		Description = $"{arg} {BuffManager.GetBuff(ID).Name}";
	}

	public override bool CheckRequirement()
	{
		if (!OwnerQuest.Active)
		{
			return true;
		}
		if (OwnerQuest.OwnerJournal.OwnerPlayer.Buffs.HasBuff(ID))
		{
			return true;
		}
		return false;
	}

	public override BaseRequirement Clone()
	{
		return new RequirementBuff
		{
			ID = ID,
			Value = Value,
			Phase = Phase
		};
	}
}
