using System.Collections.Generic;
using BhvrKraken.Services;

namespace Platform.Kraken.LoginTicketProviders;

public class XblLoginTicketProvider : IKrakenLoginTicketProvider
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const string AuthHeader = "XBL3.0 x=";

	[PublicizedFrom(EAccessModifier.Private)]
	public const char Separator = ';';

	public void RetrieveAuthTicket(IKrakenLoginTicketProvider.AuthTicketDelegate callback)
	{
		PlatformManager.NativePlatform.User.GetLoginTicketForWebApi("", [PublicizedFrom(EAccessModifier.Internal)] (bool success, byte[] byteTicket, string stringTicket) =>
		{
			KrakenAuthService.LoginData loginData = null;
			if (success)
			{
				string[] array = stringTicket?.Split(';');
				if (array != null && array.Length == 2)
				{
					loginData = new KrakenAuthService.LoginData(array[1], new Dictionary<string, string> { ["User_Hash"] = array[0].Replace("XBL3.0 x=", "") });
				}
			}
			callback(success, loginData, KrakenAuthService.AuthCredentialType.XstsToken);
		});
	}
}
