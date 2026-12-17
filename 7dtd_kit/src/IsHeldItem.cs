using System.Collections.Generic;
using UnityEngine.Scripting;

[Preserve]
public class IsHeldItem : TargetedCompareRequirementBase
{
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		bool flag = target.inventory.holdingItemStack.itemValue == _params.ItemValue;
		if (!invert)
		{
			return flag;
		}
		return !flag;
	}

	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Is {0} Held Item", invert ? "NOT " : ""));
	}
}
