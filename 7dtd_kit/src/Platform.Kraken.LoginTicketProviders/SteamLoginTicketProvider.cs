using BhvrKraken.Services;

namespace Platform.Kraken.LoginTicketProviders;

public class SteamLoginTicketProvider : IKrakenLoginTicketProvider
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const string ServiceIdentity = "7DTD_KRAKEN";

	public void RetrieveAuthTicket(IKrakenLoginTicketProvider.AuthTicketDelegate callback)
	{
		PlatformManager.NativePlatform.User.GetLoginTicketForWebApi("7DTD_KRAKEN", [PublicizedFrom(EAccessModifier.Internal)] (bool success, byte[] byteTicket, string stringTicket) =>
		{
			callback(success, new KrakenAuthService.LoginData(stringTicket, null), KrakenAuthService.AuthCredentialType.SteamTicket);
		});
	}
}
