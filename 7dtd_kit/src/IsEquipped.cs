using UnityEngine.Scripting;

[Preserve]
public class IsEquipped : TargetedCompareRequirementBase
{
	public override bool IsValid(MinEventParams _params)
	{
		if (base.IsValid(_params))
		{
			ItemValue itemValue = _params.ItemValue;
			if (itemValue != null && target != null)
			{
				if (itemValue.IsMod)
				{
					int slotCount = target.equipment.GetSlotCount();
					for (int i = 0; i < slotCount; i++)
					{
						ItemValue slotItem = target.equipment.GetSlotItem(i);
						if (slotItem.IsEmpty() || !slotItem.HasModSlots)
						{
							continue;
						}
						for (int j = 0; j < slotItem.ModificationCount; j++)
						{
							ItemValue modification = slotItem.GetModification(j);
							if (modification != null && modification == _params.ItemValue)
							{
								return true;
							}
						}
					}
				}
				else
				{
					int slotCount2 = target.equipment.GetSlotCount();
					for (int k = 0; k < slotCount2; k++)
					{
						if (target.equipment.GetSlotItem(k) == itemValue)
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}
}
