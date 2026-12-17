using System;

namespace GearVariants;

public static class GearFitNaming
{
	public const string BodyChild = "body";

	public const string HeadChild = "head";

	public const string HandsChild = "hands";

	public const string FeetChild = "feet";

	public static string MeshName(string part, string variant)
	{
		if (!string.IsNullOrEmpty(variant))
		{
			return part + "_" + variant;
		}
		return part;
	}

	public static string VariantOf(string childName, string part)
	{
		if (string.IsNullOrEmpty(childName) || string.IsNullOrEmpty(part))
		{
			return null;
		}
		if (string.Equals(childName, part, StringComparison.Ordinal))
		{
			return "";
		}
		string text = part + "_";
		if (!childName.StartsWith(text, StringComparison.Ordinal))
		{
			return null;
		}
		int length = text.Length;
		string text2 = childName.Substring(length, childName.Length - length);
		if (!string.IsNullOrEmpty(text2))
		{
			return text2;
		}
		return null;
	}
}
