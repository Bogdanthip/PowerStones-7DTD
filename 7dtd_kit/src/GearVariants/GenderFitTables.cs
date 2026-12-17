using System;
using System.Collections.Generic;

namespace GearVariants;

[Serializable]
public class GenderFitTables
{
	public List<string> gearPaths = new List<string>();

	public List<string> gearGuids = new List<string>();

	public PartFitTable head = new PartFitTable();

	public PartFitTable hands = new PartFitTable();

	public PartFitTable feet = new PartFitTable();

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public HashSet<string> _known;

	public PartFitTable GetTable(GearFitMatrixSO.GearPart part)
	{
		return part switch
		{
			GearFitMatrixSO.GearPart.Head => head, 
			GearFitMatrixSO.GearPart.Hands => hands, 
			GearFitMatrixSO.GearPart.Feet => feet, 
			_ => hands, 
		};
	}

	public bool IsKnownGear(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		if (_known == null)
		{
			_known = new HashSet<string>(gearPaths, StringComparer.Ordinal);
		}
		return _known.Contains(path);
	}

	public void InvalidateIndexes()
	{
		_known = null;
		head.InvalidateIndex();
		hands.InvalidateIndex();
		feet.InvalidateIndex();
	}

	public void EnsureRegistry()
	{
		while (gearGuids.Count < gearPaths.Count)
		{
			gearGuids.Add(string.Empty);
		}
		if (gearGuids.Count > gearPaths.Count)
		{
			gearGuids.RemoveRange(gearPaths.Count, gearGuids.Count - gearPaths.Count);
		}
	}
}
