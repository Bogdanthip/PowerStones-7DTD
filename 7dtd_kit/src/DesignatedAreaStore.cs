using System;
using System.Collections.Generic;
using UnityEngine;

public class DesignatedAreaStore<T> where T : class, IDesignatedArea
{
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<T> areas = new List<T>();

	[PublicizedFrom(EAccessModifier.Private)]
	public int maxSizeX = int.MinValue;

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Comparison<T> sortByMinX = [PublicizedFrom(EAccessModifier.Internal)] (T a, T b) => a.AreaBounds.xMin - b.AreaBounds.xMin;

	public List<T> Areas => areas;

	public int Count => areas.Count;

	public void Clear()
	{
		areas.Clear();
		maxSizeX = int.MinValue;
	}

	public void Add(T _area)
	{
		maxSizeX = Utils.FastMax(maxSizeX, _area.AreaBounds.size.x);
		areas.Add(_area);
		areas.Sort(sortByMinX);
	}

	public bool OverlapsBounds(Vector3i _min, Vector3i _max)
	{
		for (int i = 0; i < areas.Count; i++)
		{
			BoundsInt areaBounds = areas[i].AreaBounds;
			if (_max.x >= areaBounds.xMin && _min.x < areaBounds.xMax && _max.z >= areaBounds.zMin && _min.z < areaBounds.zMax)
			{
				return true;
			}
		}
		return false;
	}

	public T GetAt(int _x, int _z, int _padding = 0)
	{
		T result = null;
		int num = _x - maxSizeX - _padding;
		int num2 = 0;
		int num3 = areas.Count;
		while (num2 < num3)
		{
			int num4 = (num2 + num3) / 2;
			if (areas[num4].AreaBounds.xMin < num)
			{
				num2 = num4 + 1;
			}
			else
			{
				num3 = num4;
			}
		}
		for (int i = num2; i < areas.Count; i++)
		{
			T val = areas[i];
			if (val.AreaBounds.xMin > _x + _padding)
			{
				break;
			}
			if (_x <= val.AreaBounds.xMax + _padding && _z >= val.AreaBounds.zMin - _padding && _z <= val.AreaBounds.zMax + _padding)
			{
				return val;
			}
		}
		return result;
	}

	public T GetOuterAt(int _x, int _z, int _depth = 0)
	{
		T result = null;
		int num = _x - maxSizeX;
		int num2 = 0;
		int num3 = areas.Count;
		while (num2 < num3)
		{
			int num4 = (num2 + num3) / 2;
			if (areas[num4].AreaBounds.xMin < num)
			{
				num2 = num4 + 1;
			}
			else
			{
				num3 = num4;
			}
		}
		for (int i = num2; i < areas.Count; i++)
		{
			T val = areas[i];
			if (val.AreaBounds.xMin > _x)
			{
				break;
			}
			if (_x <= val.AreaBounds.xMax && _z >= val.AreaBounds.zMin && _z <= val.AreaBounds.zMax && (_x <= val.AreaBounds.xMin + _depth || _x >= val.AreaBounds.xMax - _depth || _z <= val.AreaBounds.zMin + _depth || _z >= val.AreaBounds.zMax - _depth))
			{
				return val;
			}
		}
		return result;
	}

	public bool ContainsPoint(int _x, int _z, int _padding = 0)
	{
		return GetAt(_x, _z, _padding) != null;
	}
}
