public interface IItemStackGridHolder : IHasWorldAddress
{
	byte GetItemStackGridKey(ItemStackGrid _grid);

	ItemStackGrid GetItemStackGrid(byte _key);
}
