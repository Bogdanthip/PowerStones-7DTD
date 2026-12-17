#define DEBUG_ENTITYBACKPACK
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class EntityBackpack : EntityContainerAbs
{
	public int RefPlayerId = -1;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public int safetyCounter;

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Awake()
	{
		pmEntityType = new ProfilerMarker("EntityBackpack");
		base.Awake();
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Start()
	{
		LogBackpack("Start");
		base.Start();
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Update()
	{
		base.Update();
		Vector3 _pos = position;
		if (world.AdjustBoundsForPlayers(ref _pos, 0.06f))
		{
			itemRB.velocity *= 0.5f;
			_pos.y = itemRB.position.y + Origin.position.y;
			itemRB.position = _pos - Origin.position;
			SetPosition(_pos);
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updatePosition()
	{
		base.updatePosition();
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && !bRemoved && !isEntityRemote && transform.position.y + Origin.position.y < 1f)
		{
			Vector3 vector = new Vector3(position.x, (float)(world.GetHeight(Utils.Fastfloor(position.x), Utils.Fastfloor(position.z)) + 5) + rand.RandomFloat * 20f, position.z);
			Log.Warning("EntityBackpack below world {0}, moving to {1}", position.ToCultureInvariantString(), vector.ToCultureInvariantString());
			SetPosition(vector);
			transform.position = vector - Origin.position;
			if (++safetyCounter > 500)
			{
				removeBackpack("retries");
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateMarkers()
	{
		base.updateMarkers();
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer || bRemoved || isEntityRemote || RefPlayerId == -1)
		{
			return;
		}
		using IEnumerator<PersistentPlayerData> enumerator = GameManager.Instance.persistentPlayers.Players.Values.GetEnumerator();
		while (enumerator.MoveNext() && !enumerator.Current.TryUpdateBackpackPosition(entityId, new Vector3i(position)))
		{
		}
	}

	public override string GetActivationText()
	{
		if (bag == null)
		{
			return string.Empty;
		}
		EntityPlayerLocal entityPlayerLocal = GameManager.Instance?.World?.GetPrimaryPlayer();
		if (entityPlayerLocal == null)
		{
			return string.Empty;
		}
		PlayerActionsLocal playerInput = entityPlayerLocal.playerInput;
		string arg = playerInput.Activate.GetBindingXuiMarkupString() + playerInput.PermanentActions.Activate.GetBindingXuiMarkupString();
		return string.Format(Localization.Get("lootTooltipTouched"), arg, LocalizedEntityName);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void onBackpackRemoved(string reason)
	{
		base.onBackpackRemoved(reason);
		LogBackpack("RemoveBackpack empty {0}, reason {1}", bag == null || bag.IsEmpty(), reason);
		_ = Vector3i.zero;
		if (!isEntityRemote && RefPlayerId != -1)
		{
			foreach (PersistentPlayerData value in GameManager.Instance.persistentPlayers.Players.Values)
			{
				if (value.TryRemoveDroppedBackpack(entityId))
				{
					_ = value.MostRecentBackpackPosition;
					break;
				}
			}
		}
		EntityPlayer entityPlayer = world.GetEntity(RefPlayerId) as EntityPlayer;
		if (entityPlayer != null)
		{
			if (!entityPlayer.isEntityRemote && SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				entityPlayer.SetDroppedBackpackPositions(GameManager.Instance.persistentLocalPlayer.GetDroppedBackpackPositions());
			}
			else if (!world.IsRemote())
			{
				PersistentPlayerData persistentPlayerData = GameManager.Instance.persistentPlayers.EntityToPlayerMap[entityPlayer.entityId];
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackagePlayerSetBackpackPosition>().Setup(entityPlayer.entityId, persistentPlayerData.GetDroppedBackpackPositions()), _onlyClientsAttachedToAnEntity: false, entityPlayer.entityId);
			}
		}
	}

	public override void OnEntityUnload()
	{
		LogBackpack("OnEntityUnload markedForUnload {0}, IsDead {1}, IsDespawned {2}", markedForUnload, IsDead(), IsDespawned);
		base.OnEntityUnload();
	}

	public override void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		LogBackpack("Write");
		base.Write(_bw, _eStreamMode);
		_bw.Write(RefPlayerId);
		bag.Write(_bw, _eStreamMode);
	}

	public override void Read(byte _version, PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		base.Read(_version, _br, _eStreamMode);
		RefPlayerId = _br.ReadInt32();
		if (_version >= 35)
		{
			bag.ReadInto(_br, _eStreamMode);
		}
		LogBackpack("Read");
	}

	public override string GetLootList()
	{
		return lootList;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void HandleNavObject()
	{
		if (RefPlayerId == -1)
		{
			return;
		}
		EntityPlayerLocal entityPlayerLocal = world.GetEntity(RefPlayerId) as EntityPlayerLocal;
		if (entityPlayerLocal != null && RefPlayerId == entityPlayerLocal.entityId)
		{
			if (GamePrefs.GetInt(EnumGamePrefs.DeathPenalty) == 3 && entityPlayerLocal.GetDroppedBackpackPositions().Count == 0)
			{
				RefPlayerId = -1;
			}
			else if (EntityClass.list[entityClass].NavObject != "")
			{
				NavObject = NavObjectManager.Instance.RegisterNavObject(EntityClass.list[entityClass].NavObject, transform);
			}
		}
	}

	[Conditional("DEBUG_ENTITYBACKPACK")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void LogBackpack(string format, params object[] args)
	{
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && !world.IsLocalPlayer(RefPlayerId))
		{
			return;
		}
		string text = "?";
		if (bag != null)
		{
			text = string.Empty;
			int num = 0;
			for (int i = 0; i < bag.SlotCount; i++)
			{
				ItemStack itemStack = bag.ItemGrid[i];
				if (!itemStack.IsEmpty())
				{
					num++;
					if (num == 1)
					{
						text = itemStack.itemValue.ItemClass.Name;
					}
					if (num == 2)
					{
						text = text + ", " + itemStack.itemValue.ItemClass.Name;
					}
				}
			}
			text = $"{num} {text} at ({position})";
		}
		int num2 = 0;
		if (ThreadManager.IsMainThread())
		{
			num2 = Time.frameCount;
		}
		format = $"{num2} EntityBackpack id {entityId}, plyrId {RefPlayerId}, {position.ToCultureInvariantString()} ({World.toChunkXZ(position)}), chunk {addedToChunk} ({chunkPosAddedEntityTo}), items {text} : {format}";
		Log.Out(format, args);
	}
}
