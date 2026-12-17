using System;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public abstract class EntityContainerAbs : EntityItem
{
	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Protected)]
	public int deathUpdateTime;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Protected)]
	public int timeStayAfterDeath;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool bRemoved;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Protected)]
	public ProfilerMarker pmEntityType;

	public override void CopyPropertiesFromEntityClass()
	{
		base.CopyPropertiesFromEntityClass();
		EntityClass entityClass = EntityClass.list[base.entityClass];
		float optionalValue = 5f;
		entityClass.Properties.ParseFloat(EntityClass.PropTimeStayAfterDeath, ref optionalValue);
		timeStayAfterDeath = (int)(optionalValue * 20f);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Start()
	{
		base.Start();
		Collider[] componentsInChildren = transform.GetComponentsInChildren<Collider>();
		foreach (Collider obj in componentsInChildren)
		{
			obj.gameObject.tag = "E_BP_Body";
			obj.gameObject.layer = 13;
			obj.enabled = true;
			obj.gameObject.AddMissingComponent<RootTransformRefEntity>().RootTransform = transform;
		}
		SetDead();
	}

	public override void OnUpdateEntity()
	{
		base.OnUpdateEntity();
		using (pmEntityType.Auto())
		{
			if (!(SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer ? LockManager.Instance.IsLockedServer(this, 0) : LockManager.Instance.IsLockedByLocalPlayer(this, 0)))
			{
				if (bag.Touched && bag.IsEmpty())
				{
					removeBackpack("empty");
					return;
				}
				if (deathUpdateTime >= timeStayAfterDeath - 1)
				{
					removeBackpack("old");
					return;
				}
				deathUpdateTime++;
				updatePosition();
				updateMarkers();
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void updatePosition()
	{
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void updateMarkers()
	{
	}

	public override bool AllowActivationCommand(ReadOnlySpan<char> _commandName, EntityPlayerLocal _playerFocusing)
	{
		if (CommandIs(_commandName, "search"))
		{
			return bag != null;
		}
		return base.AllowActivationCommand(_commandName, _playerFocusing);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public void removeBackpack(string reason)
	{
		deathUpdateTime = timeStayAfterDeath;
		onBackpackRemoved(reason);
		bRemoved = true;
		MarkToUnload();
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void onBackpackRemoved(string reason)
	{
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createMesh()
	{
	}

	public override bool IsMarkedForUnload()
	{
		if (base.IsMarkedForUnload())
		{
			return bRemoved;
		}
		return false;
	}

	public override void OnUnlockedServer(int _unlockingPlayerId, ushort _channel)
	{
		if (bag.IsEmpty())
		{
			KillLootContainer();
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public EntityContainerAbs()
	{
	}
}
