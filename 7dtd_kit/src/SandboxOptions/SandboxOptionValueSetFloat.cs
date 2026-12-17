namespace SandboxOptions;

public class SandboxOptionValueSetFloat : SandboxOptionValueSet
{
	public float[] FloatValues;

	public override bool GetValue(int index, out object val)
	{
		bool floatValue = GetFloatValue(index, out var val2);
		val = val2;
		return floatValue;
	}

	public override bool GetFloatValue(int index, out float val)
	{
		if (index >= 0 && index < FloatValues.Length)
		{
			val = FloatValues[index];
			return true;
		}
		val = 0f;
		return false;
	}

	public override bool GetIntValue(int index, out int val)
	{
		if (index >= 0 && index < FloatValues.Length)
		{
			val = (int)(FloatValues[index] * 100f);
			return true;
		}
		val = 0;
		return false;
	}

	public override int GetFloatIndex(float val)
	{
		for (int i = 0; i < FloatValues.Length; i++)
		{
			if (val == FloatValues[i])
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
			return index < FloatValues.Length;
		}
		return false;
	}

	public override int GetValueCount()
	{
		return FloatValues.Length;
	}

	public override string GetDisplayAtIndex(int index, string languageName = null)
	{
		if (index < 0 || index >= FloatValues.Length)
		{
			return "";
		}
		string text = "";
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
		return string.Format(format, (text != "") ? text : ((object)(FloatValues[index] * 100f)));
	}

	public override string GetValueListString()
	{
		return string.Join(", ", FloatValues);
	}
}
