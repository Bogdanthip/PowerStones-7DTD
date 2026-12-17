using System.Net;
using JetBrains.Annotations;
using SandboxOptions;
using UnityEngine.Scripting;
using Utf8Json;
using Utf8Json.Resolvers;

namespace Webserver.WebAPI.APIs.ServerState;

[Preserve]
public class SandboxSettings : AbsRestApi
{
	[PublicizedFrom(EAccessModifier.Private)]
	public struct SandboxOptionInfo
	{
		[UsedImplicitly]
		public string CategoryName;

		[UsedImplicitly]
		public string InternalName;

		[UsedImplicitly]
		public string LocalizedName;

		[UsedImplicitly]
		public string Description;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public struct SandboxOptionValue
	{
		[UsedImplicitly]
		public int Index;

		[UsedImplicitly]
		public object Value;

		[UsedImplicitly]
		public string LocalizedName;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public const string QueryParamCode = "code";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string QueryParamOnlyChanged = "onlyChanged";

	[PublicizedFrom(EAccessModifier.Private)]
	public const string QueryParamDetailed = "detailed";

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] jsonCodeKey = JsonWriter.GetEncodedPropertyNameWithBeginObject("code");

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] jsonOptionsKey = JsonWriter.GetEncodedPropertyNameWithPrefixValueSeparator("options");

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] jsonOptInternalKey = JsonWriter.GetEncodedPropertyNameWithBeginObject("key");

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] jsonOptDetailsKey = JsonWriter.GetEncodedPropertyNameWithPrefixValueSeparator("details");

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] jsonOptTypeKey = JsonWriter.GetEncodedPropertyNameWithPrefixValueSeparator("type");

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] jsonOptActiveValueKey = JsonWriter.GetEncodedPropertyNameWithPrefixValueSeparator("activeValue");

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] jsonOptDefaultValueKey = JsonWriter.GetEncodedPropertyNameWithPrefixValueSeparator("defaultValue");

	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly byte[] jsonOptValueSetKey = JsonWriter.GetEncodedPropertyNameWithPrefixValueSeparator("valueSet");

	public SandboxSettings()
		: base("SandboxSettings")
	{
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void HandleRestGet(RequestContext _context)
	{
		string code = _context.QueryParameters["code"] ?? global::GameStats.GetString(EnumGameStats.SandboxCode);
		if (_context.QueryParameters["onlyChanged"] == null || !bool.TryParse(_context.QueryParameters["onlyChanged"], out var result))
		{
			result = false;
		}
		if (_context.QueryParameters["detailed"] == null || !bool.TryParse(_context.QueryParameters["detailed"], out var result2))
		{
			result2 = false;
		}
		SandboxOptionPreset sandboxOptionPreset = new SandboxOptionPreset();
		if (!SandboxOptionManager.Current.LoadOptionsFromCode(code, sandboxOptionPreset))
		{
			AbsRestApi.SendEmptyResponse(_context, HttpStatusCode.InternalServerError, null, EApiErrorCode.NO_SANDBOX_DATA);
			return;
		}
		AbsRestApi.PrepareEnvelopedResult(out var _writer);
		_writer.WriteRaw(jsonCodeKey);
		_writer.WriteString(sandboxOptionPreset.SandboxCode);
		_writer.WriteRaw(jsonOptionsKey);
		_writer.WriteBeginArray();
		logSandbox(ref _writer, sandboxOptionPreset, result, result2);
		_writer.WriteEndArray();
		_writer.WriteEndObject();
		AbsRestApi.SendEnvelopedResult(_context, ref _writer);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void logSandbox(ref JsonWriter _writer, SandboxOptionPreset _preset, bool _onlyChanged, bool _detailed)
	{
		JsonSerializer.SetDefaultResolver(StandardResolver.CamelCase);
		bool flag = false;
		SandboxOptionInfo value3 = default;
		for (int i = 0; i < 165; i++)
		{
			global::SandboxOptions.SandboxOptions sandboxOptions = (global::SandboxOptions.SandboxOptions)i;
			if (!SandboxOptionManager.Current.SandboxOptionsDict.TryGetValue(sandboxOptions, out var value))
			{
				continue;
			}
			int defaultIndex = value.GetDefaultIndex();
			if (!_preset.PresetValues.TryGetValue(sandboxOptions, out var value2))
			{
				if (_onlyChanged)
				{
					continue;
				}
				value2 = defaultIndex;
			}
			string valueTextFromIndex = value.GetValueTextFromIndex(value2);
			string valueTextFromIndex2 = value.GetValueTextFromIndex(defaultIndex);
			if (flag)
			{
				_writer.WriteValueSeparator();
			}
			flag = true;
			_writer.WriteRaw(jsonOptInternalKey);
			_writer.WriteString(value.Option.ToStringCached());
			_writer.WriteRaw(jsonOptTypeKey);
			_writer.WriteString(value.OptionType.ToStringCached());
			_writer.WriteRaw(jsonOptActiveValueKey);
			logValue(ref _writer, value2, value.GetValue(), valueTextFromIndex);
			_writer.WriteRaw(jsonOptDefaultValueKey);
			logValue(ref _writer, defaultIndex, value.GetDefaultValue(), valueTextFromIndex2);
			if (_detailed)
			{
				_writer.WriteRaw(jsonOptValueSetKey);
				_writer.WriteBeginArray();
				SandboxOptionValueSet valueSet = value.GetValueSet();
				for (int j = 0; j < valueSet.GetValueCount(); j++)
				{
					if (j > 0)
					{
						_writer.WriteValueSeparator();
					}
					if (!valueSet.GetValue(j, out var val))
					{
						Log.Error(string.Format("[Web] In {0}: Could not get value set element at index {1} for option {2}", "SandboxSettings", j, sandboxOptions.ToStringCached()));
					}
					else
					{
						logValue(ref _writer, j, val, valueSet.GetDisplayAtIndex(j));
					}
				}
				_writer.WriteEndArray();
				value3.CategoryName = value.CategoryName;
				value3.InternalName = value.OptionName;
				value3.LocalizedName = value.OptionNameText;
				value3.Description = value.DescriptionText;
				_writer.WriteRaw(jsonOptDetailsKey);
				JsonSerializer.Serialize(ref _writer, value3);
			}
			_writer.WriteEndObject();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void logValue(ref JsonWriter _writer, int _index, object _value, string _localizedValue)
	{
		SandboxOptionValue value = default;
		value.Index = _index;
		value.Value = _value;
		value.LocalizedName = _localizedValue;
		JsonSerializer.Serialize(ref _writer, value);
	}
}
