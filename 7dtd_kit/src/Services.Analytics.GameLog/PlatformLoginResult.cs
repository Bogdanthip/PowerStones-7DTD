using System;
using System.Runtime.CompilerServices;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Platform;

namespace Services.Analytics.GameLog;

public record PlatformLoginResult
{
	[CompilerGenerated]
	public virtual Type EqualityContract
	{
		[CompilerGenerated]
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return typeof(PlatformLoginResult);
		}
	}

	[JsonProperty(PropertyName = "platformId")]
	[JsonConverter(typeof(StringEnumConverter))]
	public EPlatformIdentifier PlatformId
	{
		[CompilerGenerated]
		get
		{
			return PlatformId__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PlatformId__BackingField = value;
		}
	}

	[JsonProperty(PropertyName = "loginStatus")]
	[JsonConverter(typeof(StringEnumConverter))]
	public EUserStatus LoginStatus
	{
		[CompilerGenerated]
		get
		{
			return LoginStatus__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LoginStatus__BackingField = value;
		}
	}

	[JsonProperty(PropertyName = "isLoggedIn")]
	public bool IsLoggedIn => LoginStatus == EUserStatus.LoggedIn;

	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("PlatformId = ");
		builder.Append(PlatformId.ToString());
		builder.Append(", LoginStatus = ");
		builder.Append(LoginStatus.ToString());
		builder.Append(", IsLoggedIn = ");
		builder.Append(IsLoggedIn.ToString());
		return true;
	}

	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Protected)]
	public PlatformLoginResult(PlatformLoginResult original)
	{
		PlatformId__BackingField = original.PlatformId__BackingField;
		LoginStatus__BackingField = original.LoginStatus__BackingField;
	}

	public PlatformLoginResult()
	{
	}

	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public EPlatformIdentifier PlatformId__BackingField;

	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public EUserStatus LoginStatus__BackingField;
}
