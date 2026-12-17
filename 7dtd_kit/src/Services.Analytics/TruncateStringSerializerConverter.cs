using System;
using Newtonsoft.Json;

namespace Services.Analytics;

public class TruncateStringSerializerConverter : JsonConverter<string>
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const int DefaultMaxLength = 50;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int _maxLength;

	public TruncateStringSerializerConverter(int maxLength)
	{
		_maxLength = maxLength;
	}

	public TruncateStringSerializerConverter()
	{
		_maxLength = 50;
	}

	public override void WriteJson(JsonWriter writer, string value, JsonSerializer serializer)
	{
		if (string.IsNullOrEmpty(value))
		{
			writer.WriteNull();
		}
		else
		{
			writer.WriteValue((value.Length > _maxLength) ? value.Substring(0, _maxLength) : value);
		}
	}

	public override string ReadJson(JsonReader reader, Type objectType, string existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		return null;
	}
}
