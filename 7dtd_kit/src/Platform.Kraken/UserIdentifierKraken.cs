using System;
using UnityEngine.Scripting;

namespace Platform.Kraken;

[Serializable]
[Preserve]
[DoNotTouchSerializableFlags]
public class UserIdentifierKraken : PlatformUserIdentifierAbs
{
	public override EPlatformIdentifier PlatformIdentifier => EPlatformIdentifier.Kraken;

	[field: PublicizedFrom(EAccessModifier.Private)]
	public override string PlatformIdentifierString { get; } = PlatformManager.PlatformStringFromEnum(EPlatformIdentifier.Kraken);

	[field: PublicizedFrom(EAccessModifier.Private)]
	public override string ReadablePlatformUserIdentifier { get; }

	[field: PublicizedFrom(EAccessModifier.Private)]
	public override string CombinedString { get; }

	public UserIdentifierKraken(string krakenId)
	{
		ReadablePlatformUserIdentifier = krakenId;
		CombinedString = PlatformIdentifierString + "_" + krakenId;
	}

	public override bool DecodeTicket(string ticket)
	{
		throw new NotImplementedException();
	}

	public override bool Equals(PlatformUserIdentifierAbs other)
	{
		if (other == null)
		{
			return false;
		}
		if (this == other)
		{
			return false;
		}
		if (other is UserIdentifierKraken)
		{
			return other.ReadablePlatformUserIdentifier.Equals(ReadablePlatformUserIdentifier);
		}
		return false;
	}
}
