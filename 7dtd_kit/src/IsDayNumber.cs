using UnityEngine.Scripting;

[Preserve]
public class IsDayNumber : TargetedCompareRequirementBase
{
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		int num = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime);
		if (invert)
		{
			return !RequirementBase.compareValues(num, operation, value);
		}
		return RequirementBase.compareValues(num, operation, value);
	}
}
