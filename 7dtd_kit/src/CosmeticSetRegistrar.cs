using System.Collections.Generic;
using UnityEngine;

public static class CosmeticSetRegistrar
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void RegisterAddressablePrefixes()
	{
		IDictionary<string, EntitlementSetEnum> addressablesStringMap = EntitlementAddressablesMaps.AddressablesStringMap;
		(EntitlementSetEnum, string, (string, int)[])[] all = CosmeticSets.All;
		for (int i = 0; i < all.Length; i++)
		{
			(EntitlementSetEnum, string, (string, int)[]) tuple = all[i];
			if (addressablesStringMap.TryGetValue(tuple.Item2, out var value))
			{
				if (value != tuple.Item1)
				{
					Log.Warning($"[Cosmetics] '{tuple.Item2}' is hardcoded to {value} in " + $"EntitlementAddressableMappings.cs but {tuple.Item1} claims it. Keeping {value}.");
				}
			}
			else
			{
				addressablesStringMap.Add(tuple.Item2, tuple.Item1);
			}
		}
	}

	public static void RegisterCosmeticMappings()
	{
		(EntitlementSetEnum, string, (string, int)[])[] all = CosmeticSets.All;
		for (int i = 0; i < all.Length; i++)
		{
			(string, int)[] item = all[i].Item3;
			for (int j = 0; j < item.Length; j++)
			{
				(string, int) tuple = item[j];
				string value2;
				if (Equipment.CosmeticMappingStringID.TryGetValue(tuple.Item1, out var value))
				{
					if (value != tuple.Item2)
					{
						Log.Error($"[Cosmetics] '{tuple.Item1}' is mapped to id {value}, generated data says {tuple.Item2}. Keeping {value}.");
					}
				}
				else if (Equipment.CosmeticMappingIDString.TryGetValue(tuple.Item2, out value2))
				{
					Log.Error($"[Cosmetics] id {tuple.Item2} already used by '{value2}'; skipping '{tuple.Item1}'.");
				}
				else
				{
					Equipment.AddCosmeticMapping(tuple.Item2, tuple.Item1);
				}
			}
		}
	}
}
