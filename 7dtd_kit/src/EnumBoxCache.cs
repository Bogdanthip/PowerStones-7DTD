using System.Collections.Generic;

[PublicizedFrom(EAccessModifier.Internal)]
public sealed class EnumBoxCache<TEnum>
{
	public static readonly EnumBoxCache<TEnum> Instance = new EnumBoxCache<TEnum>();

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<TEnum, object> boxes = new Dictionary<TEnum, object>();

	[PublicizedFrom(EAccessModifier.Private)]
	public EnumBoxCache()
	{
	}

	public object GetBoxed(TEnum _value)
	{
		if (!boxes.TryGetValue(_value, out var value))
		{
			value = _value;
			boxes[_value] = value;
		}
		return value;
	}
}
