using System;

namespace Platform;

public interface IEntitlementValidator
{
	void Init(IPlatform _owner);

	bool HasEntitlement(EntitlementSetEnum _entitlementSet);

	bool IsAvailableOnPlatform(EntitlementSetEnum _entitlementSet);

	bool IsEntitlementPurchasable(EntitlementSetEnum _entitlementSet);

	string GetEntitlementSetId(EntitlementSetEnum _entitlementSet);

	DateTime? GetAcquiredDate(EntitlementSetEnum _entitlementSet);

	bool IsFetchingEntitlements();

	bool OpenStore(EntitlementSetEnum _entitlementSet, Action<EntitlementSetEnum> _onPurchased);
}
