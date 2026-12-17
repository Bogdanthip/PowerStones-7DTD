using UnityEngine.Scripting;

namespace Platform.Kraken;

[Preserve]
[PlatformFactory(EPlatformIdentifier.Kraken)]
public class Factory : AbsPlatform
{
	public override void CreateInstances()
	{
		if (!GameManager.IsDedicatedServer)
		{
			Api = new Api();
			User = new User();
		}
	}
}
