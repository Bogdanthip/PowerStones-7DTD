using BhvrKraken.Services;

namespace Platform.Kraken.LoginTicketProviders;

public interface IKrakenLoginTicketProvider
{
	public delegate void AuthTicketDelegate(bool bSuccess, KrakenAuthService.LoginData loginData, KrakenAuthService.AuthCredentialType credentialType);

	void RetrieveAuthTicket(AuthTicketDelegate callback);
}
