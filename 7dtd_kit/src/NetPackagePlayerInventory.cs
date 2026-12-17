using System.IO;
using UnityEngine.Scripting;

[Preserve]
public class NetPackagePlayerInventory : NetPackage
{
	[PublicizedFrom(EAccessModifier.Private)]
	public MemoryStream inventoryData;

	[PublicizedFrom(EAccessModifier.Private)]
	public MemoryStream bagData;

	[PublicizedFrom(EAccessModifier.Private)]
	public MemoryStream equipmentData;

	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack dragAndDropItem;

	public override NetPackageDirection PackageDirection => NetPackageDirection.ToServer;

	public NetPackagePlayerInventory Setup(EntityPlayerLocal _player, bool _changedToolbelt, bool _changedBag, bool _changedEquipment, bool _changedDragAndDropItem)
	{
		if (_changedToolbelt)
		{
			inventoryData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
			{
				_player.inventory.Write(pbw, StreamModeWrite.Persistency);
			});
		}
		if (_changedBag)
		{
			bagData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
			{
				_player.bag.Write(pbw, StreamModeWrite.Persistency);
			});
		}
		if (_changedEquipment)
		{
			equipmentData = StreamUtils.ToBlob([PublicizedFrom(EAccessModifier.Internal)] (PooledBinaryWriter pbw) =>
			{
				_player.equipment.Write(pbw, StreamModeWrite.Persistency);
			});
		}
		if (_changedDragAndDropItem)
		{
			dragAndDropItem = _player.DragAndDropItem.Clone();
		}
		return this;
	}

	public override void read(PooledBinaryReader _reader)
	{
		if (_reader.ReadBoolean())
		{
			inventoryData = StreamUtils.ReadBlob(_reader);
		}
		if (_reader.ReadBoolean())
		{
			bagData = StreamUtils.ReadBlob(_reader);
		}
		if (_reader.ReadBoolean())
		{
			equipmentData = StreamUtils.ReadBlob(_reader);
		}
		if (_reader.ReadBoolean())
		{
			ItemStack[] array = GameUtils.ReadItemStack(_reader);
			if (array != null && array.Length != 0)
			{
				dragAndDropItem = array[0];
			}
		}
	}

	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(inventoryData != null);
		if (inventoryData != null)
		{
			StreamUtils.WriteBlob(_writer, inventoryData);
		}
		_writer.Write(bagData != null);
		if (bagData != null)
		{
			StreamUtils.WriteBlob(_writer, bagData);
		}
		_writer.Write(equipmentData != null);
		if (equipmentData != null)
		{
			StreamUtils.WriteBlob(_writer, equipmentData);
		}
		_writer.Write(dragAndDropItem != null);
		if (dragAndDropItem != null)
		{
			GameUtils.WriteItemStack(_writer, new ItemStack[1] { dragAndDropItem });
		}
	}

	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		PlayerDataFile latestPlayerData = Sender.latestPlayerData;
		if (inventoryData != null)
		{
			latestPlayerData.inventoryData = inventoryData;
		}
		if (bagData != null)
		{
			latestPlayerData.bagData = bagData;
		}
		if (equipmentData != null)
		{
			latestPlayerData.equipmentData = equipmentData;
		}
		if (dragAndDropItem != null)
		{
			latestPlayerData.dragAndDropItem = dragAndDropItem;
		}
		latestPlayerData.bModifiedSinceLastSave = true;
	}
}
