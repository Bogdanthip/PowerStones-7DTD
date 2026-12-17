using System.Collections.Generic;

public class RecipeQueueItem
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort Version = 2;

	public Recipe Recipe;

	public short Multiplier;

	public float CraftingTimeLeft;

	public float OneItemCraftTime = -1f;

	public bool IsCrafting;

	public ItemValue RepairItem;

	public ushort AmountToRepair;

	public byte Quality;

	public int StartingEntityId = -1;

	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write((ushort)2);
		_bw.Write(Multiplier);
		_bw.Write(IsCrafting);
		_bw.Write(CraftingTimeLeft);
		bool flag = RepairItem != null;
		_bw.Write(flag);
		if (flag)
		{
			RepairItem.Write(_bw);
			_bw.Write(AmountToRepair);
		}
		_bw.Write(Quality);
		_bw.Write(StartingEntityId);
		_bw.Write(OneItemCraftTime);
		bool flag2 = Recipe != null;
		_bw.Write(flag2);
		if (flag2)
		{
			Recipe.Write(_bw);
		}
		if (flag2)
		{
			ItemClass outputItemClass = Recipe.GetOutputItemClass();
			(outputItemClass.IsBlock() ? Block.nameIdMapping : ItemClass.nameIdMapping)?.AddMapping(outputItemClass.Id, outputItemClass.Name);
		}
	}

	public void Read(PooledBinaryReader _br)
	{
		ushort num = _br.ReadUInt16();
		int num2 = 0;
		if (num < 2)
		{
			num2 = _br.ReadInt32();
		}
		Multiplier = _br.ReadInt16();
		IsCrafting = _br.ReadBoolean();
		CraftingTimeLeft = _br.ReadSingle();
		if (_br.ReadBoolean())
		{
			RepairItem = ItemValue.ReadOrNull(_br);
			AmountToRepair = _br.ReadUInt16();
		}
		Quality = _br.ReadByte();
		StartingEntityId = _br.ReadInt32();
		OneItemCraftTime = _br.ReadSingle();
		if (num >= 2)
		{
			if (_br.ReadBoolean())
			{
				Recipe = Recipe.Read(_br);
			}
		}
		else if (_br.ReadBoolean())
		{
			Recipe = new Recipe();
			Recipe.itemValueType = _br.ReadInt32();
			Recipe.count = _br.ReadInt32();
			int num3 = _br.ReadInt32();
			Recipe.ingredients = new List<ItemStack>();
			for (int i = 0; i < num3; i++)
			{
				Recipe.ingredients.Add(new ItemStack().Read(_br));
			}
			Recipe.craftingTime = _br.ReadSingle();
			Recipe.craftExpGain = _br.ReadInt32();
			Recipe.IsScrap = _br.ReadBoolean();
		}
		else if (num2 != 0)
		{
			Log.Warning("[RecipeQueueItem] In-progress recipe has outdata data and has been discarded.");
		}
	}

	public void ReadLegacy(PooledBinaryReader _br)
	{
		int num = _br.ReadInt32();
		Multiplier = _br.ReadInt16();
		IsCrafting = _br.ReadBoolean();
		CraftingTimeLeft = _br.ReadSingle();
		if (_br.ReadBoolean())
		{
			RepairItem = ItemValue.ReadOrNull(_br);
			AmountToRepair = _br.ReadUInt16();
		}
		Quality = _br.ReadByte();
		StartingEntityId = _br.ReadInt32();
		OneItemCraftTime = _br.ReadSingle();
		if (_br.ReadBoolean())
		{
			Recipe = new Recipe();
			Recipe.itemValueType = _br.ReadInt32();
			Recipe.count = _br.ReadInt32();
			int num2 = _br.ReadInt32();
			Recipe.ingredients = new List<ItemStack>();
			for (int i = 0; i < num2; i++)
			{
				Recipe.ingredients.Add(new ItemStack().Read(_br));
			}
			Recipe.craftingTime = _br.ReadSingle();
			Recipe.craftExpGain = _br.ReadInt32();
			Recipe.IsScrap = _br.ReadBoolean();
		}
		else if (num != 0)
		{
			Log.Warning("[RecipeQueueItem] In-progress recipe has outdata data and has been discarded.");
			Clear();
		}
	}

	public void Clear()
	{
		Recipe = null;
		Multiplier = 0;
		CraftingTimeLeft = 0f;
		OneItemCraftTime = -1f;
		IsCrafting = false;
		RepairItem?.Clear();
		AmountToRepair = 0;
		Quality = 0;
		StartingEntityId = -1;
	}
}
