public readonly struct IntRange(int _min, int _max)
{
	public readonly int min = _min;

	public readonly int max = _max;

	public bool IsSet()
	{
		if (min == 0)
		{
			return max != 0;
		}
		return true;
	}

	public int Random(GameRandom _rnd)
	{
		return _rnd.RandomRange(min, max);
	}

	public int RandomInclusive(GameRandom _rnd)
	{
		return _rnd.RandomRange(min, max + 1);
	}

	public override string ToString()
	{
		string[] array = new string[5] { "(", null, null, null, null };
		int num = min;
		array[1] = num.ToString();
		array[2] = "-";
		num = max;
		array[3] = num.ToString();
		array[4] = ")";
		return string.Concat(array);
	}
}
