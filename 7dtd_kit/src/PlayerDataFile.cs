using System;
using System.Collections.Generic;
using System.IO;
using Audio;
using UnityEngine;

public class PlayerDataFile
{
	public static string EXT = "ttp";

	[PublicizedFrom(EAccessModifier.Private)]
	public const int cFileVersion = 62;

	public bool bLoaded;

	public bool bModifiedSinceLastSave;

	public EntityCreationData ecd = new EntityCreationData();

	public MemoryStream inventoryData = new MemoryStream(0);

	public MemoryStream bagData = new MemoryStream(0);

	public MemoryStream equipmentData = new MemoryStream(0);

	public ItemStack dragAndDropItem = new ItemStack();

	public List<Vector3i> spawnPoints = new List<Vector3i>();

	public long selectedSpawnPointKey;

	public HashSet<string> alreadyCraftedList = new HashSet<string>();

	public List<string> unlockedRecipeList = new List<string>();

	public List<string> favoriteRecipeList = new List<string>();

	public SpawnPosition lastSpawnPosition = SpawnPosition.Undef;

	public List<OwnedEntityData> ownedEntities = new List<OwnedEntityData>();

	public int playerKills;

	public int zombieKills;

	public int deaths;

	public int score;

	public int id = -1;

	public Vector3i markerPosition;

	public bool markerHidden;

	public bool bCrouchedLocked;

	public CraftingData craftingData = new CraftingData();

	public int deathUpdateTime;

	public bool bDead;

	public float distanceWalked;

	public uint totalItemsCrafted;

	public float longestLife;

	public float currentLife;

	public float totalTimePlayed;

	public ulong gameStageBornAtWorldTime = ulong.MaxValue;

	public MemoryStream progressionData = new MemoryStream(0);

	[PublicizedFrom(EAccessModifier.Private)]
	public MemoryStream buffData = new MemoryStream(0);

	[PublicizedFrom(EAccessModifier.Private)]
	public MemoryStream stealthData = new MemoryStream(0);

	public WaypointCollection waypoints = new WaypointCollection();

	public QuestJournal questJournal = new QuestJournal();

	[PublicizedFrom(EAccessModifier.Private)]
	public bool bModdedSaveGame;

	public ChallengeJournal challengeJournal = new ChallengeJournal();

	public Vector3i rentedVMPosition = Vector3i.zero;

	public ulong rentalEndTime;

	public int rentalEndDay;

	public List<ushort> favoriteCreativeStacks = new List<ushort>();

	public List<string> favoriteShapes = new List<string>();

	[PublicizedFrom(EAccessModifier.Private)]
	public PlayerMetaInfo metadata;

	public void ToPlayer(EntityPlayer _player, StreamModeRead _eStreamMode)
	{
		if (id != -1)
		{
			_player.entityId = id;
		}
		if (ecd.stats != null)
		{
			_player.SetStats(ecd.stats);
		}
		_player.position = ecd.pos;
		_player.rotation = ecd.rot;
		StreamUtils.FromBlob(bagData, [PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryReader pbr) =>
		{
			_player.bag.ReadInto(pbr, _eStreamMode);
		});
		StreamUtils.FromBlob(equipmentData, [PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryReader pbr) =>
		{
			_player.equipment.ReadInto(pbr, _eStreamMode);
		});
		List<ItemStack> overflow = null;
		StreamUtils.FromBlob(inventoryData, [PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryReader pbr) =>
		{
			overflow = _player.inventory.ReadInto(pbr, _eStreamMode);
		});
		int num = 0;
		while (overflow != null && num < overflow.Count)
		{
			if (!_player.bag.AddItem(overflow[num]) && _player.inventory.ItemGrid.AddItem(overflow[num]) < 0)
			{
				GameManager.Instance.ItemDropServer(overflow[num], _player.GetDropPosition(), Vector3.zero, _player.entityId);
				Manager.BroadcastPlay("itemdropped");
			}
			num++;
		}
		if (spawnPoints.Count > 0)
		{
			_player.SpawnPoints.Set(spawnPoints[0]);
		}
		_player.onGround = ecd.onGround;
		_player.selectedSpawnPointKey = selectedSpawnPointKey;
		_player.lastSpawnPosition = lastSpawnPosition;
		_player.belongsPlayerId = id;
		_player.KilledPlayers = playerKills;
		_player.KilledZombies = zombieKills;
		_player.Died = deaths;
		_player.Score = score;
		_player.navMarkerHidden = markerHidden;
		_player.markerPosition = markerPosition;
		_player.CrouchingLocked = bCrouchedLocked;
		_player.deathUpdateTime = deathUpdateTime;
		if (bDead)
		{
			_player.SetDead();
		}
		if (_player is EntityPlayerLocal entityPlayerLocal)
		{
			CraftingManager.AlreadyCraftedList = alreadyCraftedList;
			for (int num2 = 0; num2 < unlockedRecipeList.Count; num2++)
			{
				CraftingManager.UnlockedRecipeList.Add(unlockedRecipeList[num2]);
			}
			for (int num3 = 0; num3 < favoriteRecipeList.Count; num3++)
			{
				CraftingManager.FavoriteRecipeList.Add(favoriteRecipeList[num3]);
			}
			entityPlayerLocal.DragAndDropItem = dragAndDropItem;
		}
		StreamUtils.FromBlob(progressionData, [PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryReader pbr) =>
		{
			_player.Progression = Progression.Read(pbr, _player);
		});
		if (buffData.Length > 0 && _player.Buffs == null)
		{
			_player.Buffs = new EntityBuffs(_player);
		}
		StreamUtils.FromBlob(buffData, [PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryReader pbr) =>
		{
			_player.Buffs.Read(pbr);
		});
		StreamUtils.FromBlob(stealthData, [PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryReader pbr) =>
		{
			_player.Stealth = PlayerStealth.Read(_player, pbr);
		});
		if (ownedEntities.Count > 0)
		{
			for (int num4 = 0; num4 < ownedEntities.Count; num4++)
			{
				_player.AddOwnedEntity(ownedEntities[num4]);
			}
		}
		_player.totalItemsCrafted = totalItemsCrafted;
		_player.distanceWalked = distanceWalked;
		_player.longestLife = longestLife;
		_player.currentLife = currentLife;
		_player.totalTimePlayed = totalTimePlayed;
		ulong worldTime = _player.world.worldTime;
		if (worldTime != 0L && gameStageBornAtWorldTime > worldTime)
		{
			gameStageBornAtWorldTime = worldTime;
		}
		_player.gameStageBornAtWorldTime = gameStageBornAtWorldTime;
		_player.Waypoints = waypoints;
		_player.QuestJournal = questJournal;
		_player.QuestJournal.OwnerPlayer = _player as EntityPlayerLocal;
		_player.challengeJournal = challengeJournal;
		_player.challengeJournal.Player = _player as EntityPlayerLocal;
		_player.RentedVMPosition = rentedVMPosition;
		_player.RentalEndTime = rentalEndTime;
		_player.RentalEndDay = rentalEndDay;
		if (_player is EntityPlayerLocal)
		{
			for (int num5 = 0; num5 < _player.Waypoints.Collection.list.Count; num5++)
			{
				Waypoint waypoint = _player.Waypoints.Collection.list[num5];
				waypoint.navObject = NavObjectManager.Instance.RegisterNavObject("waypoint", waypoint.pos.ToVector3(), waypoint.icon, waypoint.hiddenOnCompass);
				waypoint.navObject.IsActive = waypoint.bTracked;
				waypoint.navObject.name = waypoint.name.Text;
				waypoint.navObject.usingLocalizationId = waypoint.bUsingLocalizationId;
				waypoint.navObject.hiddenOnMap = waypoint.HiddenOnMap;
			}
		}
		_player.favoriteCreativeStacks = favoriteCreativeStacks;
		_player.favoriteShapes = favoriteShapes;
	}

	public void SetInventoryFrom(EntityPlayer _player, StreamModeWrite _eStreamMode)
	{
		inventoryData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
		{
			_player.inventory.Write(pbw, _eStreamMode);
		});
		bagData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
		{
			_player.bag.Write(pbw, _eStreamMode);
		});
		equipmentData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
		{
			_player.equipment.Write(pbw, _eStreamMode);
		});
	}

	public void FromPlayer(EntityPlayer _player, StreamModeWrite _eStreamMode = StreamModeWrite.Persistency)
	{
		ecd = new EntityCreationData(_player);
		SetInventoryFrom(_player, _eStreamMode);
		spawnPoints = new List<Vector3i>(new Vector3i[0]);
		selectedSpawnPointKey = _player.selectedSpawnPointKey;
		lastSpawnPosition = _player.lastSpawnPosition;
		playerKills = _player.KilledPlayers;
		zombieKills = _player.KilledZombies;
		deaths = _player.Died;
		score = _player.Score;
		deathUpdateTime = _player.deathUpdateTime;
		bDead = _player.IsDead();
		id = _player.entityId;
		markerPosition = _player.markerPosition;
		markerHidden = _player.navMarkerHidden;
		bCrouchedLocked = _player.CrouchingLocked;
		if (_player is EntityPlayerLocal entityPlayerLocal)
		{
			alreadyCraftedList = CraftingManager.AlreadyCraftedList;
			unlockedRecipeList.AddRange(CraftingManager.UnlockedRecipeList);
			favoriteRecipeList.AddRange(CraftingManager.FavoriteRecipeList);
			dragAndDropItem = entityPlayerLocal.DragAndDropItem;
		}
		LocalPlayerUI uIForPlayer = LocalPlayerUI.GetUIForPlayer(_player as EntityPlayerLocal);
		if (_player is EntityPlayerLocal && uIForPlayer.xui != null && uIForPlayer.xui.IsReady)
		{
			craftingData = uIForPlayer.xui.GetCraftingData();
		}
		progressionData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
		{
			_player.Progression.Write(pbw);
		});
		buffData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
		{
			_player.Buffs.Write(pbw);
		});
		stealthData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
		{
			_player.Stealth.Write(pbw);
		});
		ownedEntities = new List<OwnedEntityData>(_player.ownedEntities);
		totalItemsCrafted = _player.totalItemsCrafted;
		distanceWalked = _player.distanceWalked;
		longestLife = _player.longestLife;
		currentLife = _player.currentLife;
		totalTimePlayed = _player.totalTimePlayed;
		if (_player.gameStageBornAtWorldTime > _player.world.worldTime)
		{
			_player.gameStageBornAtWorldTime = _player.world.worldTime;
		}
		gameStageBornAtWorldTime = _player.gameStageBornAtWorldTime;
		waypoints = _player.Waypoints.Clone();
		questJournal.ClearSharedQuestMarkers();
		questJournal = _player.QuestJournal.Clone();
		challengeJournal = _player.challengeJournal.Clone();
		rentedVMPosition = _player.RentedVMPosition;
		rentalEndTime = _player.RentalEndTime;
		rentalEndDay = _player.RentalEndDay;
		favoriteCreativeStacks = new List<ushort>(_player.favoriteCreativeStacks);
		favoriteShapes = new List<string>(_player.favoriteShapes);
		metadata = new PlayerMetaInfo((GameManager.Instance.persistentPlayers?.GetPlayerDataFromEntityID(_player.entityId))?.NativeId, _player.EntityName, _player.Progression.Level, _player.distanceWalked);
		bLoaded = true;
	}

	public void ToggleWaypointHiddenStatus(NavObject nav)
	{
		Waypoint waypointForNavObject = waypoints.GetWaypointForNavObject(nav);
		if (waypointForNavObject != null)
		{
			waypointForNavObject.hiddenOnCompass = nav.hiddenOnCompass;
		}
	}

	public void Load(string _dir, string _playerName)
	{
		try
		{
			string path = _dir + "/" + _playerName + "." + EXT;
			if (!SdFile.Exists(path))
			{
				return;
			}
			using Stream baseStream = SdFile.OpenRead(path);
			using PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(_bReset: false);
			pooledBinaryReader.SetBaseStream(baseStream);
			if (pooledBinaryReader.ReadChar() == 't' && pooledBinaryReader.ReadChar() == 't' && pooledBinaryReader.ReadChar() == 'p' && pooledBinaryReader.ReadChar() == '\0')
			{
				uint version = pooledBinaryReader.ReadByte();
				Read(pooledBinaryReader, version, StreamModeRead.Persistency);
				bLoaded = true;
			}
		}
		catch (Exception ex)
		{
			try
			{
				Log.Error("Loading player data failed for player '" + _playerName + "', rolling back: " + ex.Message + "\n" + ex.StackTrace);
				string path2 = _dir + "/" + _playerName + "." + EXT + ".bak";
				if (!SdFile.Exists(path2))
				{
					return;
				}
				using Stream baseStream2 = SdFile.OpenRead(path2);
				using PooledBinaryReader pooledBinaryReader2 = MemoryPools.poolBinaryReader.AllocSync(_bReset: false);
				pooledBinaryReader2.SetBaseStream(baseStream2);
				if (pooledBinaryReader2.ReadChar() == 't' && pooledBinaryReader2.ReadChar() == 't' && pooledBinaryReader2.ReadChar() == 'p' && pooledBinaryReader2.ReadChar() == '\0')
				{
					uint version2 = pooledBinaryReader2.ReadByte();
					Read(pooledBinaryReader2, version2, StreamModeRead.Persistency);
					bLoaded = true;
				}
			}
			catch (Exception ex2)
			{
				Log.Error("Loading backup player data failed for player '" + _playerName + "', rolling back: " + ex2.Message + "\n" + ex2.StackTrace);
			}
		}
	}

	public void ReadNetwork(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		Read(_br, uint.MaxValue, _eStreamMode);
		metadata = PlayerMetaInfo.FromStream(_br);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Read(PooledBinaryReader _br, uint _version, StreamModeRead _eStreamMode)
	{
		if (_version <= 37)
		{
			return;
		}
		ecd = new EntityCreationData();
		ecd.read(_br, _eStreamMode);
		if (_version >= 62)
		{
			inventoryData = StreamUtils.ReadBlob(_br);
		}
		else
		{
			ItemStackGrid itemGrid = ItemStackGrid.Create(new Vector2i(0, 0), XUiC_ItemStack.StackLocationTypes.ToolBelt, _hasLocks: false, _hasPreferences: false, null);
			if (_version >= 61)
			{
				StreamUtils.FromBlob(StreamUtils.ReadBlob(_br), [PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryReader pbr) =>
				{
					itemGrid.ReadInto(pbr, StreamModeRead.Persistency);
				});
			}
			else if (_version >= 60)
			{
				itemGrid.ReadInto(_br, _eStreamMode);
			}
			else
			{
				ItemStack[] array = ((_version >= 10) ? GameUtils.ReadItemStack(_br) : GameUtils.ReadItemStackOld(_br));
				itemGrid.Resize(new Vector2i(array.Length, 1));
				itemGrid.SetItems(array, _fireSlotChanged: false);
			}
			Inventory inventory = new Inventory(itemGrid, _br.ReadByte());
			inventoryData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
			{
				inventory.Write(pbw, StreamModeWrite.Persistency);
			});
		}
		switch (_version)
		{
		default:
			bagData = StreamUtils.ReadBlob(_br);
			break;
		case 58u:
		case 59u:
		case 60u:
		{
			Bag legacyBag2 = Bag.Read(_br, XUiC_ItemStack.StackLocationTypes.Backpack, _eStreamMode, null);
			bagData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
			{
				legacyBag2.Write(pbw, StreamModeWrite.Persistency);
			});
			break;
		}
		case 0u:
		case 1u:
		case 2u:
		case 3u:
		case 4u:
		case 5u:
		case 6u:
		case 7u:
		case 8u:
		case 9u:
		case 10u:
		case 11u:
		case 12u:
		case 13u:
		case 14u:
		case 15u:
		case 16u:
		case 17u:
		case 18u:
		case 19u:
		case 20u:
		case 21u:
		case 22u:
		case 23u:
		case 24u:
		case 25u:
		case 26u:
		case 27u:
		case 28u:
		case 29u:
		case 30u:
		case 31u:
		case 32u:
		case 33u:
		case 34u:
		case 35u:
		case 36u:
		case 37u:
		case 38u:
		case 39u:
		case 40u:
		case 41u:
		case 42u:
		case 43u:
		case 44u:
		case 45u:
		case 46u:
		case 47u:
		case 48u:
		case 49u:
		case 50u:
		case 51u:
		case 52u:
		case 53u:
		case 54u:
		case 55u:
		case 56u:
		case 57u:
		{
			ItemStack[] array2 = GameUtils.ReadItemStack(_br);
			PackedBoolArray packedBoolArray = null;
			switch (_version)
			{
			default:
				if (_br.ReadBoolean())
				{
					packedBoolArray = new PackedBoolArray();
					packedBoolArray.Read(_br);
				}
				else
				{
					packedBoolArray = null;
				}
				break;
			case 55u:
			case 56u:
			{
				ushort num3 = _br.ReadUInt16();
				if (num3 == 0)
				{
					packedBoolArray = null;
					break;
				}
				packedBoolArray = new PackedBoolArray(num3);
				for (int num4 = 0; num4 < num3; num4++)
				{
					packedBoolArray[num4] = _br.ReadBoolean();
				}
				break;
			}
			case 53u:
			case 54u:
			{
				int num = _br.ReadInt32();
				packedBoolArray = new PackedBoolArray(num);
				for (int num2 = 0; num2 < num; num2++)
				{
					packedBoolArray[num2] = true;
				}
				break;
			}
			case 0u:
			case 1u:
			case 2u:
			case 3u:
			case 4u:
			case 5u:
			case 6u:
			case 7u:
			case 8u:
			case 9u:
			case 10u:
			case 11u:
			case 12u:
			case 13u:
			case 14u:
			case 15u:
			case 16u:
			case 17u:
			case 18u:
			case 19u:
			case 20u:
			case 21u:
			case 22u:
			case 23u:
			case 24u:
			case 25u:
			case 26u:
			case 27u:
			case 28u:
			case 29u:
			case 30u:
			case 31u:
			case 32u:
			case 33u:
			case 34u:
			case 35u:
			case 36u:
			case 37u:
			case 38u:
			case 39u:
			case 40u:
			case 41u:
			case 42u:
			case 43u:
			case 44u:
			case 45u:
			case 46u:
			case 47u:
			case 48u:
			case 49u:
			case 50u:
			case 51u:
			case 52u:
				break;
			}
			if (packedBoolArray == null)
			{
				packedBoolArray = new PackedBoolArray(array2.Length);
			}
			packedBoolArray.Length = array2.Length;
			Bag legacyBag = new Bag(new Vector2i(array2.Length, 1), XUiC_ItemStack.StackLocationTypes.Backpack, null);
			legacyBag.ItemGrid.SetItems(array2, _fireSlotChanged: false);
			legacyBag.ItemGrid.SetSlotLocks(packedBoolArray);
			bagData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
			{
				legacyBag.Write(pbw, StreamModeWrite.Persistency);
			});
			break;
		}
		}
		if (_version >= 52)
		{
			ItemStack[] array3 = GameUtils.ReadItemStack(_br);
			if (array3 != null && array3.Length != 0)
			{
				dragAndDropItem = array3[0];
			}
		}
		alreadyCraftedList = new HashSet<string>();
		int num5 = _br.ReadUInt16();
		for (int num6 = 0; num6 < num5; num6++)
		{
			alreadyCraftedList.Add(_br.ReadString());
		}
		byte b = _br.ReadByte();
		for (int num7 = 0; num7 < b; num7++)
		{
			spawnPoints.Add(new Vector3i(_br.ReadInt32(), _br.ReadInt32(), _br.ReadInt32()));
		}
		selectedSpawnPointKey = _br.ReadInt64();
		_br.ReadBoolean();
		_br.ReadInt16();
		bLoaded = _br.ReadBoolean();
		lastSpawnPosition = new SpawnPosition(new Vector3i(_br.ReadInt32(), _br.ReadInt32(), _br.ReadInt32()), _br.ReadSingle());
		id = _br.ReadInt32();
		if (_version < 49)
		{
			_br.ReadInt32();
			_br.ReadInt32();
			_br.ReadInt32();
		}
		playerKills = _br.ReadInt32();
		zombieKills = _br.ReadInt32();
		deaths = _br.ReadInt32();
		score = _br.ReadInt32();
		if (_version >= 61)
		{
			equipmentData = StreamUtils.ReadBlob(_br);
		}
		else
		{
			Equipment legacyEquipment = Equipment.Read(_br, _eStreamMode);
			equipmentData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
			{
				legacyEquipment.Write(pbw, StreamModeWrite.Persistency);
			});
		}
		unlockedRecipeList = new List<string>();
		num5 = _br.ReadUInt16();
		for (int num8 = 0; num8 < num5; num8++)
		{
			unlockedRecipeList.Add(_br.ReadString());
		}
		_br.ReadUInt16();
		markerPosition = StreamUtils.ReadVector3i(_br);
		if (_version > 49)
		{
			markerHidden = _br.ReadBoolean();
		}
		if (_version < 54)
		{
			Equipment.Read(_br, _eStreamMode);
		}
		bCrouchedLocked = _br.ReadBoolean();
		if (_version >= 59)
		{
			craftingData.Read(_br);
		}
		else
		{
			craftingData.ReadLegacy(_br);
		}
		favoriteRecipeList = new List<string>();
		num5 = _br.ReadUInt16();
		for (int num9 = 0; num9 < num5; num9++)
		{
			favoriteRecipeList.Add(_br.ReadString());
		}
		totalItemsCrafted = _br.ReadUInt32();
		distanceWalked = _br.ReadSingle();
		longestLife = _br.ReadSingle();
		gameStageBornAtWorldTime = _br.ReadUInt64();
		waypoints = new WaypointCollection();
		waypoints.Read(_br);
		questJournal = new QuestJournal();
		questJournal.Read(_br);
		deathUpdateTime = _br.ReadInt32();
		currentLife = _br.ReadSingle();
		bDead = _br.ReadBoolean();
		_br.ReadByte();
		bModdedSaveGame = _br.ReadBoolean();
		if (bModdedSaveGame)
		{
			Log.Out("Modded save game");
		}
		challengeJournal = new ChallengeJournal();
		challengeJournal.Read(_br);
		rentedVMPosition = StreamUtils.ReadVector3i(_br);
		if (_version <= 38)
		{
			rentalEndTime = _br.ReadUInt64();
		}
		else
		{
			rentalEndDay = _br.ReadInt32();
		}
		int num10;
		if (_version <= 55)
		{
			num10 = _br.ReadUInt16();
			for (int num11 = 0; num11 < num10; num11++)
			{
				_br.ReadInt32();
			}
		}
		progressionData = StreamUtils.ReadBlob(_br);
		buffData = StreamUtils.ReadBlob(_br);
		stealthData = StreamUtils.ReadBlob(_br);
		favoriteCreativeStacks.Clear();
		num10 = _br.ReadUInt16();
		for (int num12 = 0; num12 < num10; num12++)
		{
			favoriteCreativeStacks.Add(_br.ReadUInt16());
		}
		if (_version > 50)
		{
			favoriteShapes.Clear();
			num10 = _br.ReadUInt16();
			for (int num13 = 0; num13 < num10; num13++)
			{
				favoriteShapes.Add(_br.ReadString());
			}
		}
		if (_version > 44)
		{
			num10 = _br.ReadUInt16();
			ownedEntities.Clear();
			for (int num14 = 0; num14 < num10; num14++)
			{
				if (_version > 47)
				{
					OwnedEntityData ownedEntityData = new OwnedEntityData();
					ownedEntityData.Read(_br);
					ownedEntities.Add(ownedEntityData);
					continue;
				}
				int entityId = _br.ReadInt32();
				int classId = -1;
				if (_version > 46)
				{
					classId = _br.ReadInt32();
				}
				ownedEntities.Add(new OwnedEntityData(entityId, classId));
			}
		}
		if (_version > 45)
		{
			totalTimePlayed = _br.ReadSingle();
		}
	}

	public void Save(string _dir, string _playerId)
	{
		try
		{
			if (!SdDirectory.Exists(_dir))
			{
				SdDirectory.CreateDirectory(_dir);
			}
			string text = _dir + "/" + _playerId + "." + EXT;
			if (SdFile.Exists(text))
			{
				SdFile.Copy(text, text + ".bak", overwrite: true);
			}
			if (SdFile.Exists(text + ".tmp"))
			{
				SdFile.Delete(text + ".tmp");
			}
			using (Stream baseStream = SdFile.Open(text + ".tmp", FileMode.CreateNew, FileAccess.Write, FileShare.Read))
			{
				using PooledBinaryWriter pooledBinaryWriter = MemoryPools.poolBinaryWriter.AllocSync(_bReset: false);
				pooledBinaryWriter.SetBaseStream(baseStream);
				pooledBinaryWriter.Write('t');
				pooledBinaryWriter.Write('t');
				pooledBinaryWriter.Write('p');
				pooledBinaryWriter.Write((byte)0);
				pooledBinaryWriter.Write((byte)62);
				Write(pooledBinaryWriter, StreamModeWrite.Persistency);
				bModifiedSinceLastSave = false;
			}
			if (SdFile.Exists(text + ".tmp"))
			{
				SdFile.Copy(text + ".tmp", text, overwrite: true);
				SdFile.Delete(text + ".tmp");
			}
			metadata.Write(text + ".meta");
		}
		catch (Exception ex)
		{
			Log.Error("Save PlayerData file: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	public void WriteNetwork(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		Write(_bw, _eStreamMode);
		metadata.Write(_bw);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		ecd.write(_bw, _eStreamMode);
		StreamUtils.WriteBlob(_bw, inventoryData);
		StreamUtils.WriteBlob(_bw, bagData);
		GameUtils.WriteItemStack(_bw, new List<ItemStack> { dragAndDropItem });
		_bw.Write((ushort)alreadyCraftedList.Count);
		foreach (string alreadyCrafted in alreadyCraftedList)
		{
			_bw.Write(alreadyCrafted);
		}
		_bw.Write((byte)0);
		_bw.Write(selectedSpawnPointKey);
		_bw.Write(true);
		_bw.Write((short)0);
		_bw.Write(bLoaded);
		_bw.Write((int)lastSpawnPosition.position.x);
		_bw.Write((int)lastSpawnPosition.position.y);
		_bw.Write((int)lastSpawnPosition.position.z);
		_bw.Write(lastSpawnPosition.heading);
		_bw.Write(id);
		_bw.Write(playerKills);
		_bw.Write(zombieKills);
		_bw.Write(deaths);
		_bw.Write(score);
		StreamUtils.WriteBlob(_bw, equipmentData);
		_bw.Write((ushort)unlockedRecipeList.Count);
		foreach (string unlockedRecipe in unlockedRecipeList)
		{
			_bw.Write(unlockedRecipe);
		}
		_bw.Write((ushort)1);
		StreamUtils.Write(_bw, markerPosition);
		_bw.Write(markerHidden);
		_bw.Write(bCrouchedLocked);
		craftingData.Write(_bw);
		_bw.Write((ushort)favoriteRecipeList.Count);
		foreach (string favoriteRecipe in favoriteRecipeList)
		{
			_bw.Write(favoriteRecipe);
		}
		_bw.Write(totalItemsCrafted);
		_bw.Write(distanceWalked);
		_bw.Write(longestLife);
		_bw.Write(gameStageBornAtWorldTime);
		waypoints.Write(_bw);
		questJournal.Write(_bw);
		_bw.Write(deathUpdateTime);
		_bw.Write(currentLife);
		_bw.Write(bDead);
		_bw.Write((byte)88);
		_bw.Write(bModdedSaveGame);
		challengeJournal.Write(_bw);
		StreamUtils.Write(_bw, rentedVMPosition);
		_bw.Write(rentalEndDay);
		StreamUtils.WriteBlob(_bw, progressionData);
		StreamUtils.WriteBlob(_bw, buffData);
		StreamUtils.WriteBlob(_bw, stealthData);
		_bw.Write((ushort)favoriteCreativeStacks.Count);
		for (int i = 0; i < favoriteCreativeStacks.Count; i++)
		{
			_bw.Write(favoriteCreativeStacks[i]);
		}
		_bw.Write((ushort)favoriteShapes.Count);
		for (int j = 0; j < favoriteShapes.Count; j++)
		{
			_bw.Write(favoriteShapes[j]);
		}
		_bw.Write((ushort)ownedEntities.Count);
		for (int k = 0; k < ownedEntities.Count; k++)
		{
			ownedEntities[k].Write(_bw);
		}
		_bw.Write(totalTimePlayed);
	}

	public static bool Exists(string _dir, string _playerName)
	{
		return SdFile.Exists(_dir + "/" + _playerName + "." + EXT);
	}
}
