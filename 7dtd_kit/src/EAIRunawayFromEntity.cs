using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class EAIRunawayFromEntity : EAIRunAway
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cRunNoiseVolume = 8;

	[PublicizedFrom(EAccessModifier.Private)]
	public EntityFlags flags;

	[PublicizedFrom(EAccessModifier.Private)]
	public EntityFlags safeFlags;

	[PublicizedFrom(EAccessModifier.Private)]
	public float safeDistance = 38f;

	[PublicizedFrom(EAccessModifier.Private)]
	public float dangerDistance = 4.5f;

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly List<Entity> entityList = new List<Entity>();

	public override void Init(EntityAlive _theEntity)
	{
		base.Init(_theEntity);
		MutexBits = 1;
	}

	public override void SetData(Dictionary<string, string> data)
	{
		base.SetData(data);
		if (data.TryGetValue("flags", out var value))
		{
			EntityClass.ParseEntityFlags(value, ref flags);
		}
		if (data.TryGetValue("safeFlags", out value))
		{
			EntityClass.ParseEntityFlags(value, ref safeFlags);
		}
		GetData(data, "safeDistance", ref safeDistance);
		GetData(data, "dangerDistance", ref dangerDistance);
	}

	public override bool CanExecute()
	{
		FindEnemy();
		if (!enemy)
		{
			return false;
		}
		return base.CanExecute();
	}

	public void FindEnemy()
	{
		enemy = null;
		if ((bool)theEntity.noisePlayer && theEntity.noisePlayerVolume >= 8f)
		{
			enemy = theEntity.noisePlayer;
			return;
		}
		float radius = Utils.FastMin(theEntity.GetSeeDistance(), safeDistance) * 0.8f;
		theEntity.world.GetEntitiesAround(EntityFlags.None, safeFlags, theEntity.position, radius, entityList);
		float num = float.MaxValue;
		for (int i = 0; i < entityList.Count; i++)
		{
			Entity entity = entityList[i];
			if ((entity.entityFlags & flags) == 0)
			{
				continue;
			}
			if (entity is EntityPlayer entityPlayer)
			{
				float seeDistance = manager.GetSeeDistance(entityPlayer);
				float num2 = seeDistance * seeDistance;
				if (num2 < num && theEntity.CanSee(entityPlayer) && theEntity.CanSeeStealth(seeDistance, entityPlayer.Stealth.lightLevel) && !entityPlayer.IsIgnoredByAI())
				{
					num = num2;
					enemy = entityPlayer;
				}
			}
			else if (entity is EntityAlive entityAlive)
			{
				float distanceSq = theEntity.GetDistanceSq(entityAlive);
				if (distanceSq < num && (distanceSq <= dangerDistance * dangerDistance || (theEntity.CanSee(entityAlive) && !entityAlive.IsIgnoredByAI())))
				{
					num = distanceSq;
					enemy = entityAlive;
				}
			}
		}
	}

	public override bool Continue()
	{
		if (theEntity.GetDistanceSq(enemy) >= safeDistance * safeDistance)
		{
			return false;
		}
		return base.Continue();
	}

	public override void Update()
	{
		base.Update();
		theEntity.navigator.setMoveSpeed(theEntity.IsSwimming() ? theEntity.GetMoveSpeed() : theEntity.GetMoveSpeedPanic());
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override Vector3 GetFleeFromPos()
	{
		return enemy.position;
	}
}
