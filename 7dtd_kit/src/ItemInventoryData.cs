using System.Collections.Generic;
using AssetManagement;
using UnityEngine;

public sealed class ItemInventoryData
{
	public enum SoundPlayType
	{
		None = -2,
		IdleReady,
		Idle
	}

	public const int NoSlot = -1;

	public const byte NoRotation = 128;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly EntityAlive entity;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int toolbeltSlotIdx;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack stack;

	[PublicizedFrom(EAccessModifier.Private)]
	public InstanceHandle<GameObject> heldModel;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue physicalItemValue;

	public List<ItemActionData> actionData;

	public int holdingEntitySoundID = -2;

	public float lastBuildTime;

	public byte rotation;

	public BlockPlacement.EnumRotationMode mode = BlockPlacement.EnumRotationMode.Simple;

	public int localRot;

	public int damage;

	public PropTransform propTransform = PropTransform.identity;

	[PublicizedFrom(EAccessModifier.Private)]
	public BlockPlacement.EnumPlacement placement;

	public World world => GameManager.Instance.World;

	public EntityAlive holdingEntity => entity;

	public int slotIdx => toolbeltSlotIdx;

	public ItemStack itemStack => stack;

	public ItemValue itemValue => stack.itemValue;

	public ItemClass item => stack.itemValue.ItemClass;

	public ItemValue PhysicalItemValue => physicalItemValue;

	public Transform model
	{
		get
		{
			if (!(heldModel.Instance != null))
			{
				return null;
			}
			return heldModel.Instance.transform;
		}
	}

	public ItemValue BuiltItemValue
	{
		get
		{
			if (!NeedsRebuild)
			{
				return stack.itemValue;
			}
			return physicalItemValue;
		}
	}

	public bool HasItem => !stack.IsEmpty();

	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool IsEquipped
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	public bool IsBlock
	{
		get
		{
			if (item != null)
			{
				return item.IsBlock();
			}
			return false;
		}
	}

	public BlockPlacement.EnumPlacement Placement
	{
		get
		{
			bool flag = placement switch
			{
				BlockPlacement.EnumPlacement.Voxel => true, 
				BlockPlacement.EnumPlacement.Free => item.IsProp(), 
				_ => true, 
			};
			if (!(LaunchPrefs.EnableProps.Value & flag))
			{
				return BlockPlacement.EnumPlacement.Voxel;
			}
			return placement;
		}
		set
		{
			placement = value;
		}
	}

	public bool NeedsRebuild
	{
		get
		{
			if (physicalItemValue == null && item == null)
			{
				return false;
			}
			if (item != null)
			{
				return !itemValue.EqualsExceptUseTimesAndMeta(physicalItemValue);
			}
			return true;
		}
	}

	public static ItemInventoryData Create(EntityAlive _entity, ItemStack _stack, int _toolbeltSlotIdx)
	{
		return new ItemInventoryData(_entity, _stack, _toolbeltSlotIdx);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemInventoryData(EntityAlive _entity, ItemStack _stack, int _toolbeltSlotIdx)
	{
		entity = _entity;
		stack = _stack ?? ItemStack.Empty;
		toolbeltSlotIdx = _toolbeltSlotIdx;
		actionData = new List<ItemActionData> { null, null };
	}

	public void SetStack(ItemStack _stack)
	{
		stack = _stack ?? ItemStack.Empty;
	}

	public bool Rebuild()
	{
		if (IsEquipped || !NeedsRebuild)
		{
			EnsureActionData();
			return false;
		}
		Teardown();
		Build();
		return true;
	}

	public void EnsureActionData()
	{
		ItemClass itemClass = item;
		if (itemClass == null)
		{
			return;
		}
		for (int i = 0; i < 3 && i < itemClass.Actions.Length; i++)
		{
			if (itemClass.Actions[i] != null)
			{
				while (actionData.Count <= i)
				{
					actionData.Add(null);
				}
				List<ItemActionData> list = actionData;
				int index = i;
				if (list[index] == null)
				{
					ItemActionData itemActionData = (list[index] = itemClass.Actions[i].CreateModifierData(this, i));
				}
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Build()
	{
		lastBuildTime = 0f;
		rotation = 128;
		localRot = 0;
		damage = 0;
		propTransform = PropTransform.identity;
		placement = BlockPlacement.EnumPlacement.Voxel;
		mode = BlockPlacement.EnumRotationMode.Simple;
		ItemClass itemClass = item;
		if (itemClass == null)
		{
			return;
		}
		physicalItemValue = itemValue.Clone();
		if (itemClass.IsBlock())
		{
			Block obj = Block.list[itemClass.Id];
			if (obj.HandleFace != BlockFace.None)
			{
				mode = BlockPlacement.EnumRotationMode.ToFace;
			}
			if (obj.BlockPlacementHelper != BlockPlacement.None)
			{
				mode = BlockPlacement.EnumRotationMode.Auto;
			}
		}
		actionData[0] = ((itemClass.Actions[0] != null) ? itemClass.Actions[0].CreateModifierData(this, 0) : null);
		actionData[1] = ((itemClass.Actions[1] != null) ? itemClass.Actions[1].CreateModifierData(this, 1) : null);
		if (itemClass.Actions[2] != null)
		{
			actionData.Add(itemClass.Actions[2].CreateModifierData(this, 2));
		}
	}

	public void Teardown()
	{
		if (physicalItemValue != null)
		{
			physicalItemValue.ItemClass?.CleanupHoldingActions(this);
		}
		actionData.Clear();
		actionData.Add(null);
		actionData.Add(null);
		physicalItemValue = null;
		DestroyModel();
	}

	public void OnEquipped()
	{
		IsEquipped = true;
		BuildModel();
	}

	public void OnUnequipped()
	{
		IsEquipped = false;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BuildModel()
	{
		if (!(heldModel.Instance != null) && item != null && item.CanHold())
		{
			heldModel = item.CloneModel(itemValue, entity.InactiveItemTransform, BlockShape.MeshPurpose.Hold);
			if (heldModel.Instance != null)
			{
				heldModel.Instance.SetActive(value: false);
			}
			actionData[0]?.InitModelTransforms(this);
			actionData[1]?.InitModelTransforms(this);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void DestroyModel()
	{
		if ((bool)heldModel.Instance)
		{
			heldModel.Instance.transform.SetParent(null, worldPositionStays: false);
			heldModel.Instance.gameObject.SetActive(value: false);
			heldModel.Destroy();
		}
		heldModel = default;
	}

	public void SeatModel()
	{
		Transform transform = model;
		entity.SetHoldingItemTransform(transform);
		if (transform != null)
		{
			transform.position = Vector3.zero;
			transform.localPosition = (entity.emodel.IsFPV ? Vector3.zero : AnimationGunjointOffsetData.AnimationGunjointOffset[item.HoldType.Value].position);
			transform.eulerAngles = Vector3.zero;
			transform.localEulerAngles = (entity.emodel.IsFPV ? Vector3.zero : AnimationGunjointOffsetData.AnimationGunjointOffset[item.HoldType.Value].rotation);
			transform.localEulerAngles = transform.localRotation.eulerAngles;
			if (!item.GetCorrectionScale().Equals(Vector3.zero))
			{
				transform.localScale = item.GetCorrectionScale();
			}
			transform.gameObject.SetActive(!item.HoldingItemHidden);
		}
		entity.ShowHoldingItem(_show: true);
	}

	public void UnseatModel()
	{
		if (heldModel.Instance != null)
		{
			heldModel.Instance.transform.SetParent(entity.InactiveItemTransform, worldPositionStays: false);
			heldModel.Instance.SetActive(value: false);
		}
	}

	public InstanceHandle<GameObject> CloneModel()
	{
		return heldModel.Clone();
	}
}
