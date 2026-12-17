public class CraftCompleteData
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort Version = 1;

	public int CrafterEntityID;

	public ItemStack CraftedItemStack;

	public string RecipeName = "";

	public string ItemScrapped = "";

	public ushort RecipeUsedCount;

	public int CraftExpGain;

	public CraftCompleteData()
	{
	}

	public CraftCompleteData(int crafterEntityID, ItemStack craftedItemStack, string recipeName, string itemScrapped, int craftExpGain, ushort recipeUsedCount)
	{
		CrafterEntityID = crafterEntityID;
		CraftedItemStack = craftedItemStack;
		RecipeName = recipeName;
		ItemScrapped = itemScrapped;
		RecipeUsedCount = recipeUsedCount;
		CraftExpGain = craftExpGain;
	}

	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write((ushort)1);
		_bw.Write(CrafterEntityID);
		CraftedItemStack.Write(_bw);
		_bw.Write(RecipeName);
		_bw.Write(CraftExpGain);
		_bw.Write(RecipeUsedCount);
		_bw.Write(ItemScrapped);
	}

	public void Read(PooledBinaryReader _br)
	{
		_br.ReadUInt16();
		CrafterEntityID = _br.ReadInt32();
		CraftedItemStack = new ItemStack().Read(_br);
		RecipeName = _br.ReadString();
		CraftExpGain = _br.ReadInt32();
		RecipeUsedCount = _br.ReadUInt16();
		ItemScrapped = _br.ReadString();
	}

	public void ReadLegacy(PooledBinaryReader _br)
	{
		CrafterEntityID = _br.ReadInt32();
		CraftedItemStack = new ItemStack().Read(_br);
		RecipeName = _br.ReadString();
		CraftExpGain = _br.ReadInt32();
		RecipeUsedCount = _br.ReadUInt16();
		ItemScrapped = _br.ReadString();
	}
}
