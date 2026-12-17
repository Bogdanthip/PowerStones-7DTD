using System;
using System.Collections.Generic;
using System.Linq;

namespace GearVariants;

[Serializable]
public class PartFitTable
{
	public List<GearFitEntry> entries = new List<GearFitEntry>();

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, GearFitEntry> _byWornKey;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public int _builtStamp = -1;

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public int _stamp;

	[PublicizedFrom(EAccessModifier.Private)]
	public void EnsureIndex()
	{
		if (_byWornKey != null && _builtStamp == _stamp)
		{
			return;
		}
		_byWornKey = new Dictionary<string, GearFitEntry>(StringComparer.Ordinal);
		foreach (GearFitEntry item in entries.Where([PublicizedFrom(EAccessModifier.Internal)] (GearFitEntry e) => e != null && !string.IsNullOrEmpty(e.wornKey)))
		{
			_byWornKey[item.wornKey] = item;
		}
		_builtStamp = _stamp;
	}

	public void InvalidateIndex()
	{
		_stamp++;
		_byWornKey = null;
	}

	public GearFitEntry Find(string wornKey)
	{
		if (string.IsNullOrEmpty(wornKey))
		{
			return null;
		}
		EnsureIndex();
		return _byWornKey.GetValueOrDefault(wornKey);
	}

	public string GetVariantOrEmpty(string wornKey, string bodyKey)
	{
		if (string.IsNullOrEmpty(bodyKey))
		{
			return "";
		}
		GearFitEntry gearFitEntry = Find(wornKey);
		if (gearFitEntry == null)
		{
			return "";
		}
		using (IEnumerator<BodyFit> enumerator = gearFitEntry.fits.Where([PublicizedFrom(EAccessModifier.Internal)] (BodyFit fit) => string.Equals(fit.bodyKey, bodyKey, StringComparison.Ordinal)).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.variant ?? "";
			}
		}
		return "";
	}
}
