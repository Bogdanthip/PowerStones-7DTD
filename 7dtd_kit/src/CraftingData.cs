public class CraftingData
{
	public enum BreakdownType
	{
		None,
		Part,
		Recipe
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort Version = 2;

	public ItemStack[] items;

	public ItemStack[] outputItems;

	public bool isCrafting;

	public ulong lastWorldTick;

	public int totalLeftToCraft;

	public float currentRecipeTimer;

	public Recipe currentRecipeToCraft;

	public Recipe lastRecipeToCraft;

	public ItemValue repairedItem;

	public BreakdownType breakDownType;

	public bool isItemPlacedByUser;

	public ulong savedWorldTick;

	public RecipeQueueItem[] RecipeQueueItems;

	public CraftingData()
	{
		items = new ItemStack[0];
		outputItems = new ItemStack[0];
		breakDownType = BreakdownType.None;
		RecipeQueueItems = new RecipeQueueItem[0];
	}

	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write((ushort)2);
		int num = RecipeQueueItems.Length;
		_bw.Write((byte)num);
		for (int i = 0; i < num; i++)
		{
			if (RecipeQueueItems[i] == null)
			{
				RecipeQueueItems[i] = new RecipeQueueItem();
			}
			RecipeQueueItems[i].Write(_bw);
		}
	}

	public void Read(PooledBinaryReader _br)
	{
		_br.ReadUInt16();
		int num = _br.ReadByte();
		RecipeQueueItems = new RecipeQueueItem[num];
		for (int i = 0; i < num; i++)
		{
			RecipeQueueItems[i] = new RecipeQueueItem();
			RecipeQueueItems[i].Read(_br);
		}
	}

	public void ReadLegacy(PooledBinaryReader _br)
	{
		int num = _br.ReadByte();
		RecipeQueueItems = new RecipeQueueItem[num];
		for (int i = 0; i < num; i++)
		{
			RecipeQueueItems[i] = new RecipeQueueItem();
			RecipeQueueItems[i].ReadLegacy(_br);
		}
	}
}
