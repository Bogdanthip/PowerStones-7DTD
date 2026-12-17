using System;
using System.Collections.Generic;
using UnityEngine;

namespace SDCS;

[CreateAssetMenu(fileName = "SkinToneTable", menuName = "SDCS/Skin Tone Table")]
public sealed class SkinToneTable : ScriptableObject
{
	[Serializable]
	public sealed class RaceSkinTones
	{
		public string Race;

		[Tooltip("Element 0 is variant 01, element 1 is variant 02, ...")]
		[ColorUsage(false, false)]
		public List<Color> Variants = new List<Color>();
	}

	public static readonly int TintPropertyId = Shader.PropertyToID("_Tint");

	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public List<Shader> tintableShaders = new List<Shader>();

	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public List<RaceSkinTones> male = new List<RaceSkinTones>();

	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public List<RaceSkinTones> female = new List<RaceSkinTones>();

	[NonSerialized]
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, Color> tonesByVariant;

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		tonesByVariant = null;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnValidate()
	{
		tonesByVariant = null;
	}

	public bool TryGetTone(Archetype archetype, out Color tone)
	{
		if (tonesByVariant == null)
		{
			BuildLookup();
		}
		return tonesByVariant.TryGetValue(GetKey(archetype.IsMale, archetype.Race, archetype.Variant), out tone);
	}

	public bool IsTintable(Material material)
	{
		string b = material.shader.name;
		foreach (Shader tintableShader in tintableShaders)
		{
			if (tintableShader != null && string.Equals(tintableShader.name, b, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BuildLookup()
	{
		tonesByVariant = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);
		AddToLookup(male, isMale: true);
		AddToLookup(female, isMale: false);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void AddToLookup(List<RaceSkinTones> races, bool isMale)
	{
		foreach (RaceSkinTones race in races)
		{
			for (int i = 0; i < race.Variants.Count; i++)
			{
				tonesByVariant[GetKey(isMale, race.Race, i + 1)] = race.Variants[i];
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static string GetKey(bool isMale, string race, int variant)
	{
		return string.Format("{0}/{1}/{2}", isMale ? "Male" : "Female", race, variant);
	}
}
