namespace SandboxOptions;

public class SandboxOptionValueSetInt : SandboxOptionValueSet
{
	public int[] IntValues;

	public override bool GetValue(int index, out object val)
	{
		bool intValue = GetIntValue(index, out var val2);
		val = val2;
		return intValue;
	}

	public override bool GetIntValue(int index, out int val)
	{
		if (index >= 0 && index < IntValues.Length)
		{
			val = IntValues[index];
			return true;
		}
		val = 0;
		return false;
	}

	public override int GetIntIndex(int val)
	{
		for (int i = 0; i < IntValues.Length; i++)
		{
			if (val == IntValues[i])
			{
				return i;
			}
		}
		return -1;
	}

	public override bool IsValidIndex(int index)
	{
		if (index >= 0)
		{
			return index < IntValues.Length;
		}
		return false;
	}

	public override int GetValueCount()
	{
		return IntValues.Length;
	}

	public override string GetDisplayAtIndex(int index, string languageName = null)
	{
		if (index < 0 || index >= IntValues.Length)
		{
			return "";
		}
		string text = null;
		if (AlternateDisplayValues != null && AlternateDisplayValues.Length > index)
		{
			text = AlternateDisplayValues[index];
		}
		string format;
		if (DisplayValues != null && DisplayValues.Length > index && DisplayValues[index] != null)
		{
			format = Localization.Get(DisplayValues[index], _caseInsensitive: false, languageName);
		}
		else
		{
			format = ((DisplayFormat == null) ? "{0}" : Localization.Get(DisplayFormat, _caseInsensitive: false, languageName));
		}
		return string.Format(format, (text != null) ? text : ((object)IntValues[index]));
	}

	public override string GetValueListString()
	{
		return string.Join(", ", IntValues);
	}
}
