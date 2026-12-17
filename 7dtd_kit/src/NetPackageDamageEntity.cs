using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class NetPackageDamageEntity : NetPackage
{
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsCanHitSpecialBodyParts = 1;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsCrippleLegs = 2;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsCritical = 4;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsDismember = 8;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsFatal = 16;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsFromBuff = 32;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsIgnoreConsecutiveDamages = 64;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsIgnorePartyShare = 128;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsPainHit = 256;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsTurnIntoCrawler = 512;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFlagsTrapKillXP = 1024;

	[PublicizedFrom(EAccessModifier.Private)]
	public uint flags;

	[PublicizedFrom(EAccessModifier.Private)]
	public int attackerEntityId;

	[PublicizedFrom(EAccessModifier.Private)]
	public EnumDamageSource damageSrc;

	[PublicizedFrom(EAccessModifier.Private)]
	public EnumDamageTypes damageTyp;

	[PublicizedFrom(EAccessModifier.Private)]
	public ushort strength;

	[PublicizedFrom(EAccessModifier.Private)]
	public int hitDirection;

	[PublicizedFrom(EAccessModifier.Private)]
	public short hitBodyPart;

	[PublicizedFrom(EAccessModifier.Private)]
	public int movementState;

	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 dirV;

	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i blockPos;

	[PublicizedFrom(EAccessModifier.Private)]
	public string hitTransformName;

	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 hitTransformPosition;

	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2 uvHit;

	[PublicizedFrom(EAccessModifier.Private)]
	public float damageMultiplier;

	[PublicizedFrom(EAccessModifier.Private)]
	public float random;

	[PublicizedFrom(EAccessModifier.Private)]
	public byte bonusDamageType;

	[PublicizedFrom(EAccessModifier.Private)]
	public byte StunType;

	[PublicizedFrom(EAccessModifier.Private)]
	public float StunDuration;

	[PublicizedFrom(EAccessModifier.Private)]
	public EquipmentSlots ArmorSlot;

	[PublicizedFrom(EAccessModifier.Private)]
	public EquipmentSlotGroups ArmorSlotGroup;

	[PublicizedFrom(EAccessModifier.Private)]
	public int ArmorDamage;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue attackingItem;

	[PublicizedFrom(EAccessModifier.Private)]
	public float KillXPScale;

	public NetPackageDamageEntity Setup(int _targetEntityId, DamageResponse _dmResponse)
	{
		entityId = _targetEntityId;
		DamageSource source = _dmResponse.Source;
		flags = 0u;
		flags |= (uint)(source.canHitSpecialBodyParts ? 1 : 0);
		flags |= (uint)(_dmResponse.CrippleLegs ? 2 : 0);
		flags |= (uint)(_dmResponse.Critical ? 4 : 0);
		flags |= (uint)(_dmResponse.Dismember ? 8 : 0);
		flags |= (uint)(_dmResponse.Fatal ? 16 : 0);
		flags |= (uint)((source.BuffClass != null) ? 32 : 0);
		flags |= (uint)(source.IsIgnoreConsecutiveDamages() ? 64 : 0);
		flags |= (uint)(source.bIgnorePartyShare ? 128 : 0);
		flags |= (uint)(_dmResponse.PainHit ? 256 : 0);
		flags |= (uint)(_dmResponse.TurnIntoCrawler ? 512 : 0);
		flags |= (uint)(source.bTrapKillXP ? 1024 : 0);
		damageSrc = source.GetSource();
		damageTyp = source.GetDamageType();
		attackingItem = source.AttackingItem;
		int num = _dmResponse.Strength;
		if (num > 65535)
		{
			num = 65535;
		}
		strength = (ushort)num;
		hitDirection = (int)_dmResponse.HitDirection;
		hitBodyPart = (short)_dmResponse.HitBodyPart;
		movementState = _dmResponse.MovementState;
		attackerEntityId = source.getEntityId();
		dirV = source.getDirection();
		blockPos = source.BlockPosition;
		hitTransformName = source.getHitTransformName() ?? string.Empty;
		hitTransformPosition = source.getHitTransformPosition();
		uvHit = source.getUVHit();
		KillXPScale = source.KillXPScale;
		damageMultiplier = source.DamageMultiplier;
		bonusDamageType = (byte)source.BonusDamageType;
		random = _dmResponse.Random;
		StunType = (byte)_dmResponse.Stun;
		StunDuration = _dmResponse.StunDuration;
		ArmorSlot = _dmResponse.ArmorSlot;
		ArmorSlotGroup = _dmResponse.ArmorSlotGroup;
		ArmorDamage = _dmResponse.ArmorDamage;
		return this;
	}

	public override void read(PooledBinaryReader _reader)
	{
		entityId = _reader.ReadInt32();
		flags = _reader.ReadUInt32();
		damageSrc = (EnumDamageSource)_reader.ReadByte();
		damageTyp = (EnumDamageTypes)_reader.ReadByte();
		strength = _reader.ReadUInt16();
		hitDirection = _reader.ReadByte();
		hitBodyPart = _reader.ReadInt16();
		movementState = _reader.ReadByte();
		attackerEntityId = _reader.ReadInt32();
		dirV.x = _reader.ReadSingle();
		dirV.y = _reader.ReadSingle();
		dirV.z = _reader.ReadSingle();
		blockPos = StreamUtils.ReadVector3i(_reader);
		hitTransformName = _reader.ReadString();
		hitTransformPosition.x = _reader.ReadSingle();
		hitTransformPosition.y = _reader.ReadSingle();
		hitTransformPosition.z = _reader.ReadSingle();
		uvHit.x = _reader.ReadSingle();
		uvHit.y = _reader.ReadSingle();
		KillXPScale = _reader.ReadSingle();
		damageMultiplier = _reader.ReadSingle();
		random = _reader.ReadSingle();
		bonusDamageType = _reader.ReadByte();
		StunType = _reader.ReadByte();
		StunDuration = _reader.ReadSingle();
		ArmorSlot = (EquipmentSlots)_reader.ReadByte();
		ArmorSlotGroup = (EquipmentSlotGroups)_reader.ReadByte();
		ArmorDamage = _reader.ReadInt16();
		if (_reader.ReadBoolean())
		{
			attackingItem = new ItemValue();
			attackingItem.Read(_reader);
		}
	}

	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(entityId);
		_writer.Write(flags);
		_writer.Write((byte)damageSrc);
		_writer.Write((byte)damageTyp);
		_writer.Write(strength);
		_writer.Write((byte)hitDirection);
		_writer.Write(hitBodyPart);
		_writer.Write((byte)movementState);
		_writer.Write(attackerEntityId);
		_writer.Write(dirV.x);
		_writer.Write(dirV.y);
		_writer.Write(dirV.z);
		StreamUtils.Write(_writer, blockPos);
		_writer.Write(hitTransformName);
		_writer.Write(hitTransformPosition.x);
		_writer.Write(hitTransformPosition.y);
		_writer.Write(hitTransformPosition.z);
		_writer.Write(uvHit.x);
		_writer.Write(uvHit.y);
		_writer.Write(KillXPScale);
		_writer.Write(damageMultiplier);
		_writer.Write(random);
		_writer.Write(bonusDamageType);
		_writer.Write(StunType);
		_writer.Write(StunDuration);
		_writer.Write((byte)ArmorSlot);
		_writer.Write((byte)ArmorSlotGroup);
		_writer.Write((ushort)ArmorDamage);
		_writer.Write(attackingItem != null);
		if (attackingItem != null)
		{
			attackingItem.Write(_writer);
		}
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityPlayerLocal primaryPlayer = _world.GetPrimaryPlayer();
		if ((bool)primaryPlayer && primaryPlayer.entityId == entityId && (damageTyp == EnumDamageTypes.Falling || (damageSrc == EnumDamageSource.External && (damageTyp == EnumDamageTypes.Piercing || damageTyp == EnumDamageTypes.BarbedWire) && attackerEntityId == -1)))
		{
			return;
		}
		Entity entity = _world.GetEntity(entityId);
		if ((bool)entity)
		{
			DamageSourceEntity damageSourceEntity = new DamageSourceEntity(damageSrc, damageTyp, attackerEntityId, dirV, hitTransformName, hitTransformPosition, uvHit);
			damageSourceEntity.canHitSpecialBodyParts = (flags & 1) != 0;
			damageSourceEntity.bIgnorePartyShare = (flags & 0x80) != 0;
			damageSourceEntity.bTrapKillXP = (flags & 0x400) != 0;
			damageSourceEntity.KillXPScale = KillXPScale;
			damageSourceEntity.SetIgnoreConsecutiveDamages((flags & 0x40) != 0);
			damageSourceEntity.DamageMultiplier = damageMultiplier;
			damageSourceEntity.BonusDamageType = (EnumDamageBonusType)bonusDamageType;
			damageSourceEntity.AttackingItem = attackingItem;
			damageSourceEntity.BlockPosition = blockPos;
			DamageResponse dmResponse = new DamageResponse
			{
				Strength = strength,
				ModStrength = 0,
				MovementState = movementState,
				HitDirection = (Utils.EnumHitDirection)hitDirection,
				HitBodyPart = (EnumBodyPartHit)hitBodyPart,
				PainHit = ((flags & 0x100) != 0),
				Fatal = ((flags & 0x10) != 0),
				Critical = ((flags & 4) != 0),
				Random = random,
				Source = damageSourceEntity,
				CrippleLegs = ((flags & 2) != 0),
				Dismember = ((flags & 8) != 0),
				TurnIntoCrawler = ((flags & 0x200) != 0),
				Stun = (EnumEntityStunType)StunType,
				StunDuration = StunDuration,
				ArmorSlot = ArmorSlot,
				ArmorSlotGroup = ArmorSlotGroup,
				ArmorDamage = ArmorDamage
			};
			if ((flags & 0x20) != 0)
			{
				dmResponse.Source.BuffClass = new BuffClass();
			}
			entity.FireAttackedEvents(dmResponse);
			entity.ProcessDamageResponse(dmResponse);
		}
	}
}
