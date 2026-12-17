using BhvrKraken.Services;

namespace Platform.Kraken.LoginTicketProviders;

public class PsnLoginTicketProvider : IKrakenLoginTicketProvider
{
	public void RetrieveAuthTicket(IKrakenLoginTicketProvider.AuthTicketDelegate callback)
	{
		PlatformManager.NativePlatform.User.GetLoginTicketForWebApi("", [PublicizedFrom(EAccessModifier.Internal)] (bool success, byte[] byteTicket, string stringTicket) =>
		{
			callback(success, new KrakenAuthService.LoginData(stringTicket, null), KrakenAuthService.AuthCredentialType.PsnToken);
		});
	}
}
