using System;
using UnityEngine.Scripting;

[Preserve]
public class DialogRequirementDroneState : BaseDialogRequirement
{
	public override RequirementTypes RequirementType => RequirementTypes.DroneState;

	public override bool CheckRequirement(EntityPlayer player, EntityNPC talkingTo)
	{
		EntityDrone entityDrone = talkingTo as EntityDrone;
		if ((bool)entityDrone)
		{
			if (Enum.TryParse<EntityDrone.Orders>(Value, out var result))
			{
				return entityDrone.OrderState == result;
			}
			if (Enum.TryParse<EntityDrone.AllyHealMode>(Value, out var result2) && entityDrone.IsHealModAttached)
			{
				return entityDrone.HealAllyMode == result2;
			}
			if (entityDrone.IsFlashlightAttached)
			{
				if (Value.Equals("LightOff"))
				{
					return !entityDrone.IsFlashlightOn;
				}
				if (Value.Equals("LightOn"))
				{
					return entityDrone.IsFlashlightOn;
				}
			}
			bool flag = entityDrone.TargetCanBeHealed(player);
			if (Value.Equals("Heal") & flag)
			{
				return flag;
			}
		}
		return false;
	}
}
