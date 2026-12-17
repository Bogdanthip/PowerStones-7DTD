using System;
using System.Collections;
using System.Xml.Linq;

public static class ToolbeltFromXml
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const int MinSlotsPerBar = 1;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int MaxSlotsPerBar = 10;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int MinBarPerPage = 1;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int MaxBarPerPage = 2;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int MinPages = 1;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int MaxPages = 10;

	public static IEnumerator Load(XmlFile _xmlFile)
	{
		XElement root = _xmlFile.XmlDoc.Root;
		if (root != null)
		{
			ParseConfig(root, "editorconfig", ToolbeltConfig.EditorConfig);
		}
		yield break;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void ParseConfig(XElement root, string configId, ToolbeltConfig config)
	{
		XElement xElement = root.Element(configId)?.Element("slots");
		if (xElement == null)
		{
			return;
		}
		if (xElement.HasAttribute("slot_per_bar") && int.TryParse(xElement.GetAttribute("slot_per_bar"), out var result))
		{
			if (result < 1 && result > 10)
			{
				Log.Warning($"Invalid slot_per_bar amount in toolbelt.xml value must be between {1} and {10}.");
			}
			config.SlotsPerBar = Math.Clamp(result, 1, 10);
		}
		if (xElement.HasAttribute("bar_per_page") && int.TryParse(xElement.GetAttribute("bar_per_page"), out var result2))
		{
			if (result2 < 1 && result2 > 2)
			{
				Log.Warning($"Invalid bar_per_page amount in toolbelt.xml value must be between {1} and {2}.");
			}
			config.BarsPerPage = Math.Clamp(result2, 1, 2);
		}
		if (xElement.HasAttribute("page_count") && int.TryParse(xElement.GetAttribute("page_count"), out var result3))
		{
			if (result3 < 1 && result3 > 10)
			{
				Log.Warning($"Invalid page_count amount in toolbelt.xml value must be between {1} and {10}.");
			}
			config.PageCount = Math.Clamp(result3, 1, 10);
		}
	}
}
