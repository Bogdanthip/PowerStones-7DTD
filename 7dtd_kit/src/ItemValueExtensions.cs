public static class ItemValueExtensions
{
	public static ItemValue[] CloneItemValueArray(this ItemValue[] _items)
	{
		if (_items == null)
		{
			return null;
		}
		ItemValue[] array = new ItemValue[_items.Length];
		for (int i = 0; i < _items.Length; i++)
		{
			array[i] = _items[i]?.Clone();
		}
		return array;
	}

	public static void ClearItemValueArray(this ItemValue[] _items)
	{
		if (_items != null)
		{
			for (int i = 0; i < _items.Length; i++)
			{
				_items[i] = ItemValue.None;
			}
		}
	}
}
