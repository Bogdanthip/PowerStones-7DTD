using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GearVariants;

public class GearFitMatrixSO : ScriptableObject
{
	public enum GearPart
	{
		Head,
		Hands,
		Feet
	}

	public enum Gender
	{
		Male,
		Female
	}

	public enum CopyMode
	{
		Replace,
		Merge
	}

	public readonly struct CopyResult(int copied, int skipped, bool baseMeshOnly)
	{
		public readonly int Copied = copied;

		public readonly int Skipped = skipped;

		public readonly bool BaseMeshOnly = baseMeshOnly;

		public static readonly CopyResult Nothing = new CopyResult(0, 0, baseMeshOnly: false);
	}

	[Header("Gender: Male")]
	public GenderFitTables male = new GenderFitTables();

	[Header("Gender: Female")]
	public GenderFitTables female = new GenderFitTables();

	public const string AssetAddress = "@:Entities/Player/Common/GearFitMatrix.asset";

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public static GearFitMatrixSO _instance;

	public static GearFitMatrixSO Instance
	{
		get
		{
			if (_instance != null)
			{
				return _instance;
			}
			if (!Application.isPlaying)
			{
				LoadManager.InitSync();
			}
			_instance = DataLoader.LoadAsset<GearFitMatrixSO>("@:Entities/Player/Common/GearFitMatrix.asset");
			return _instance;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public GenderFitTables GetGenderTables(Gender gender)
	{
		if (gender != Gender.Male)
		{
			return female;
		}
		return male;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static Gender? ParseGender(string genderName)
	{
		string text = genderName.Trim().ToLowerInvariant();
		if (!(text == "male"))
		{
			if (text == "female")
			{
				return Gender.Female;
			}
			return null;
		}
		return Gender.Male;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static GearPart? ParsePart(string partName)
	{
		return partName?.Trim().ToLowerInvariant() switch
		{
			"head" => (GearPart?)GearPart.Head, 
			"hands" => GearPart.Hands, 
			"feet" => GearPart.Feet, 
			_ => null, 
		};
	}

	public string GetVariantOrEmpty(string gender, string part, string sourceGearPath, string targetBodyPath)
	{
		if (string.IsNullOrEmpty(sourceGearPath) || string.IsNullOrEmpty(targetBodyPath))
		{
			return string.Empty;
		}
		GearPart? gearPart = ParsePart(part);
		if (gearPart.HasValue)
		{
			GearPart valueOrDefault = gearPart.GetValueOrDefault();
			Gender? gender2 = ParseGender(gender);
			if (gender2.HasValue)
			{
				Gender valueOrDefault2 = gender2.GetValueOrDefault();
				GenderFitTables genderTables = GetGenderTables(valueOrDefault2);
				if (!genderTables.IsKnownGear(sourceGearPath) || !genderTables.IsKnownGear(targetBodyPath))
				{
					return string.Empty;
				}
				return genderTables.GetTable(valueOrDefault).GetVariantOrEmpty(sourceGearPath, targetBodyPath);
			}
		}
		return string.Empty;
	}

	public IReadOnlyList<BodyFit> GetFits(Gender gender, GearPart part, string wornKey)
	{
		IReadOnlyList<BodyFit> readOnlyList = GetGenderTables(gender).GetTable(part).Find(wornKey)?.fits;
		return readOnlyList ?? Array.Empty<BodyFit>();
	}

	public int FitCount(Gender gender, GearPart part, string wornKey)
	{
		return GetGenderTables(gender).GetTable(part).Find(wornKey)?.fits.Count ?? 0;
	}

	public void SetFit(Gender gender, GearPart part, string wornKey, string wornGuid, string bodyKey, string bodyGuid, string variant)
	{
		if (string.IsNullOrEmpty(wornKey) || string.IsNullOrEmpty(bodyKey))
		{
			return;
		}
		PartFitTable table = GetGenderTables(gender).GetTable(part);
		GearFitEntry gearFitEntry = table.Find(wornKey);
		if (gearFitEntry == null)
		{
			if (string.IsNullOrEmpty(variant))
			{
				return;
			}
			gearFitEntry = AddEntry(table, wornKey, wornGuid);
		}
		SetFitInline(gearFitEntry, bodyKey, bodyGuid, variant);
		PruneIfEmpty(table, gearFitEntry);
		table.InvalidateIndex();
	}

	public int SetFitMany(Gender gender, GearPart part, string wornKey, string wornGuid, IEnumerable<(string bodyKey, string bodyGuid)>? bodies, string variant)
	{
		if (string.IsNullOrEmpty(wornKey) || bodies == null)
		{
			return 0;
		}
		PartFitTable table = GetGenderTables(gender).GetTable(part);
		GearFitEntry gearFitEntry = table.Find(wornKey);
		int num = 0;
		foreach (var body in bodies)
		{
			if (!string.IsNullOrEmpty(body.bodyKey) && !string.Equals((gearFitEntry == null) ? "" : VariantIn(gearFitEntry, body.bodyKey), variant, StringComparison.Ordinal))
			{
				if (gearFitEntry == null)
				{
					gearFitEntry = AddEntry(table, wornKey, wornGuid);
				}
				SetFitInline(gearFitEntry, body.bodyKey, body.bodyGuid, variant);
				num++;
			}
		}
		if (gearFitEntry != null)
		{
			PruneIfEmpty(table, gearFitEntry);
		}
		table.InvalidateIndex();
		return num;
	}

	public CopyResult CopyFits(Gender gender, GearPart part, string targetKey, string targetGuid, string sourceKey, CopyMode mode, ISet<string> targetValidVariants)
	{
		PartFitTable table = GetGenderTables(gender).GetTable(part);
		GearFitEntry gearFitEntry = table.Find(sourceKey);
		if (gearFitEntry == null || string.Equals(sourceKey, targetKey, StringComparison.Ordinal))
		{
			return CopyResult.Nothing;
		}
		GearFitEntry gearFitEntry2 = table.Find(targetKey) ?? AddEntry(table, targetKey, targetGuid);
		if (mode == CopyMode.Replace)
		{
			gearFitEntry2.fits.Clear();
		}
		int num = 0;
		int num2 = 0;
		foreach (BodyFit fit in gearFitEntry.fits)
		{
			if (targetValidVariants != null && targetValidVariants.Contains(fit.variant))
			{
				SetFitInline(gearFitEntry2, fit.bodyKey, fit.bodyGuid, fit.variant);
				num++;
			}
			else
			{
				num2++;
			}
		}
		PruneIfEmpty(table, gearFitEntry2);
		table.InvalidateIndex();
		return new CopyResult(num, num2, !HasNonBaseVariant(targetValidVariants));
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool HasNonBaseVariant(ISet<string>? variants)
	{
		if (variants != null)
		{
			return variants.Any([PublicizedFrom(EAccessModifier.Internal)] (string v) => !string.IsNullOrEmpty(v));
		}
		return false;
	}

	public int ClampToValidOptions(Gender gender, GearPart part, Func<string, HashSet<string>> validForWornKey)
	{
		PartFitTable table = GetGenderTables(gender).GetTable(part);
		int num = 0;
		foreach (GearFitEntry entry in table.entries)
		{
			HashSet<string> ok = validForWornKey?.Invoke(entry.wornKey);
			if (ok != null)
			{
				num += entry.fits.RemoveAll([PublicizedFrom(EAccessModifier.Internal)] (BodyFit bodyFit) => !ok.Contains(bodyFit.variant));
			}
		}
		table.entries.RemoveAll(IsEmpty);
		table.InvalidateIndex();
		return num;
	}

	public int PruneOrphans(Gender gender, GearPart part, HashSet<string> validKeys)
	{
		PartFitTable table = GetGenderTables(gender).GetTable(part);
		int num = 0;
		foreach (GearFitEntry entry in table.entries)
		{
			num += entry.fits.RemoveAll([PublicizedFrom(EAccessModifier.Internal)] (BodyFit f) => !validKeys.Contains(f.bodyKey));
		}
		foreach (GearFitEntry entry2 in table.entries)
		{
			if (!validKeys.Contains(entry2.wornKey))
			{
				num += entry2.fits.Count;
			}
		}
		table.entries.RemoveAll([PublicizedFrom(EAccessModifier.Internal)] (GearFitEntry gearFitEntry) => !validKeys.Contains(gearFitEntry.wornKey) || IsEmpty(gearFitEntry));
		table.InvalidateIndex();
		return num;
	}

	public int PruneKey(Gender gender, GearPart part, string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return 0;
		}
		PartFitTable table = GetGenderTables(gender).GetTable(part);
		int num = 0;
		foreach (GearFitEntry entry in table.entries)
		{
			if (string.Equals(entry.wornKey, key, StringComparison.Ordinal))
			{
				num += entry.fits.Count;
				entry.fits.Clear();
			}
			else
			{
				num += entry.fits.RemoveAll([PublicizedFrom(EAccessModifier.Internal)] (BodyFit f) => string.Equals(f.bodyKey, key, StringComparison.Ordinal));
			}
		}
		table.entries.RemoveAll(IsEmpty);
		table.InvalidateIndex();
		return num;
	}

	public int ClearFits(Gender gender, GearPart part, string wornKey)
	{
		if (string.IsNullOrEmpty(wornKey))
		{
			return 0;
		}
		PartFitTable table = GetGenderTables(gender).GetTable(part);
		GearFitEntry gearFitEntry = table.Find(wornKey);
		if (gearFitEntry == null)
		{
			return 0;
		}
		int count = gearFitEntry.fits.Count;
		gearFitEntry.fits.Clear();
		table.entries.Remove(gearFitEntry);
		table.InvalidateIndex();
		return count;
	}

	public void EnsureRegistry()
	{
		male?.EnsureRegistry();
		female?.EnsureRegistry();
	}

	public void InvalidateIndexes()
	{
		male?.InvalidateIndexes();
		female?.InvalidateIndexes();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static GearFitEntry AddEntry(PartFitTable partFitTable, string key, string guid)
	{
		GearFitEntry gearFitEntry = new GearFitEntry
		{
			wornKey = key,
			wornGuid = (guid ?? "")
		};
		partFitTable.entries.Add(gearFitEntry);
		partFitTable.InvalidateIndex();
		return gearFitEntry;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void SetFitInline(GearFitEntry gearFitEntry, string bodyKey, string bodyGuid, string variant)
	{
		BodyFit bodyFit = gearFitEntry.fits.Find([PublicizedFrom(EAccessModifier.Internal)] (BodyFit x) => string.Equals(x.bodyKey, bodyKey, StringComparison.Ordinal));
		if (string.IsNullOrEmpty(variant))
		{
			if (bodyFit != null)
			{
				gearFitEntry.fits.Remove(bodyFit);
			}
		}
		else if (bodyFit == null)
		{
			gearFitEntry.fits.Add(new BodyFit
			{
				bodyKey = bodyKey,
				bodyGuid = (bodyGuid ?? ""),
				variant = variant
			});
		}
		else
		{
			bodyFit.variant = variant;
			if (string.IsNullOrEmpty(bodyFit.bodyGuid) && !string.IsNullOrEmpty(bodyGuid))
			{
				bodyFit.bodyGuid = bodyGuid;
			}
		}
	}

	public string GetVariant(Gender gender, GearPart part, string wornKey, string bodyKey)
	{
		return GetGenderTables(gender).GetTable(part).GetVariantOrEmpty(wornKey, bodyKey);
	}

	public IEnumerable<(string wornKey, string bodyKey, string variant)> EnumerateFits(Gender gender, GearPart part)
	{
		return from gearFitEntry in GetGenderTables(gender).GetTable(part).entries
			from f in gearFitEntry.fits
			select (wornKey: gearFitEntry.wornKey, bodyKey: f.bodyKey, variant: f.variant);
	}

	public int TotalFitCount(Gender gender, GearPart part)
	{
		return GetGenderTables(gender).GetTable(part).entries.Sum([PublicizedFrom(EAccessModifier.Internal)] (GearFitEntry e) => e.fits.Count);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool IsEmpty(GearFitEntry gearFitEntry)
	{
		return gearFitEntry.fits.Count == 0;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void PruneIfEmpty(PartFitTable partFitTable, GearFitEntry gearFitEntry)
	{
		if (IsEmpty(gearFitEntry))
		{
			partFitTable.entries.Remove(gearFitEntry);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static string VariantIn(GearFitEntry gearFitEntry, string bodyKey)
	{
		return gearFitEntry.fits.Find([PublicizedFrom(EAccessModifier.Internal)] (BodyFit x) => string.Equals(x.bodyKey, bodyKey, StringComparison.Ordinal))?.variant ?? "";
	}
}
