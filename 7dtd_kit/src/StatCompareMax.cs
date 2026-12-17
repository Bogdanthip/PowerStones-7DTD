using UnityEngine.Scripting;

[Preserve]
public class StatCompareMax : StatCompareAbs
{
	public override bool Compare(MinEventParams _params)
	{
		float max;
		switch (stat)
		{
		case StatTypes.Health:
			max = Stats.Health.Max;
			break;
		case StatTypes.Stamina:
			max = Stats.Stamina.Max;
			break;
		case StatTypes.Water:
			max = Stats.Water.Max;
			break;
		case StatTypes.Food:
			max = Stats.Food.Max;
			break;
		default:
			return false;
		}
		return invert != RequirementBase.compareValues(max, operation, value);
	}
}
