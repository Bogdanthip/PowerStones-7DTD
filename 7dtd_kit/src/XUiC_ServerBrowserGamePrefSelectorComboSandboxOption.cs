using System;
using SandboxOptions;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_ServerBrowserGamePrefSelectorComboSandboxOption : XUiC_ServerBrowserGamePrefSelectorCombo
{
	[XuiXmlAttribute("sandboxoption", false)]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public global::SandboxOptions.SandboxOptions SandboxOption
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void setupOptions()
	{
		controlCombo.Elements.Clear();
		controlCombo.Elements.Add(new GameOptionValue(EOptionValueType.Custom, ""));
		if (allowAny)
		{
			controlCombo.Elements.Add(new GameOptionValue(EOptionValueType.Any, Localization.Get("goAnyValue")));
		}
		string[] array;
		int[] array2;
		switch (valueType)
		{
		case GamePrefs.EnumType.Int:
		{
			BaseSandboxOption baseSandboxOption2 = SandboxOptionManager.Current.SandboxOptionsDict[SandboxOption];
			if (baseSandboxOption2.OptionType != BaseSandboxOption.OptionTypes.Int && baseSandboxOption2.OptionType != BaseSandboxOption.OptionTypes.Float)
			{
				Log.Error("SandboxOption " + SandboxOption.ToStringCached() + " for " + getGameInfoName() + " is neither Int nor Float option. Hierarchy: " + GetXuiHierarchy());
				return;
			}
			SandboxOptionValueSet valueSet2 = baseSandboxOption2.GetValueSet();
			int valueCount2 = valueSet2.GetValueCount();
			array = new string[valueCount2];
			array2 = new int[valueCount2];
			for (int j = 0; j < valueCount2; j++)
			{
				array[j] = valueSet2.GetDisplayAtIndex(j);
				valueSet2.GetIntValue(j, out var val2);
				array2[j] = val2;
			}
			break;
		}
		case GamePrefs.EnumType.Bool:
		{
			BaseSandboxOption baseSandboxOption = SandboxOptionManager.Current.SandboxOptionsDict[SandboxOption];
			if (baseSandboxOption.OptionType != BaseSandboxOption.OptionTypes.Bool)
			{
				Log.Error("SandboxOption " + SandboxOption.ToStringCached() + " for " + getGameInfoName() + " is not a Bool option. Hierarchy: " + GetXuiHierarchy());
				return;
			}
			SandboxOptionValueSet valueSet = baseSandboxOption.GetValueSet();
			int valueCount = valueSet.GetValueCount();
			array = new string[valueCount];
			array2 = new int[valueCount];
			for (int i = 0; i < valueCount; i++)
			{
				array[i] = valueSet.GetDisplayAtIndex(i);
				valueSet.GetBoolValue(i, out var val);
				array2[i] = (val ? 1 : 0);
			}
			break;
		}
		case GamePrefs.EnumType.String:
			throw new Exception("Option type string not supported for SandboxOptions. " + getGameInfoName() + ". Hierarchy: " + GetXuiHierarchy());
		default:
			throw new NotSupportedException("Not a valid GameInfoX: " + viewComponent.ID);
		}
		if (array == null)
		{
			throw new Exception("Illegal option setup for " + getGameInfoName() + " (names null)");
		}
		if (valueType != GamePrefs.EnumType.String)
		{
			if (array2 == null)
			{
				throw new Exception("Illegal option setup for " + getGameInfoName() + " (values still null)");
			}
			for (int k = 0; k < array2.Length; k++)
			{
				controlCombo.Elements.Add(new GameOptionValue(array2[k], array[k]));
			}
		}
		controlCombo.MinIndex = (((valueType != GamePrefs.EnumType.Int && valueType != GamePrefs.EnumType.String) || (!ForceCustom && !AllowCustom)) ? 1 : 0);
		setDefaultValues();
	}
}
