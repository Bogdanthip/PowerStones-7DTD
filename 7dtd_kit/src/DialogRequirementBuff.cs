using UnityEngine.Scripting;

[Preserve]
public class DialogRequirementBuff : BaseDialogRequirement
{
	[PublicizedFrom(EAccessModifier.Private)]
	public string name = "";

	public override RequirementTypes RequirementType => RequirementTypes.Buff;

	public override void SetupRequirement()
	{
		string arg = Localization.Get("RequirementBuff_keyword");
		Description = $"{arg} {BuffManager.GetBuff(ID).Name}";
	}

	public override bool CheckRequirement(EntityPlayer player, EntityNPC talkingTo)
	{
		return false;
	}
}
