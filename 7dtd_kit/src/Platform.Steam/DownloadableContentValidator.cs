using System;
using System.Collections;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;

namespace Platform.Steam;

public class DownloadableContentValidator : IEntitlementValidator
{
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Dictionary<EntitlementSetEnum, uint> entitlementMap = new Dictionary<EntitlementSetEnum, uint>
	{
		{
			EntitlementSetEnum.MarauderCosmetic,
			3486400u
		},
		{
			EntitlementSetEnum.HoarderCosmetic,
			3314750u
		},
		{
			EntitlementSetEnum.DesertCosmetic,
			3635260u
		},
		{
			EntitlementSetEnum.ClassicSurvivorCosmetic,
			4206290u
		},
		{
			EntitlementSetEnum.PirateCosmetic,
			4234590u
		},
		{
			EntitlementSetEnum.ChristmasCosmetics,
			4234580u
		},
		{
			EntitlementSetEnum.HellreaverCosmetic,
			4234570u
		},
		{
			EntitlementSetEnum.ButcherCosmetic,
			4234560u
		},
		{
			EntitlementSetEnum.BeachCosmetic,
			4767590u
		},
		{
			EntitlementSetEnum.WorkingStiffCosmetic,
			4767600u
		},
		{
			EntitlementSetEnum.HenpocalypseCosmetic,
			4924490u
		},
		{
			EntitlementSetEnum.OktoberfestCosmetic,
			5239930u
		},
		{
			EntitlementSetEnum.WraithWoodWitch,
			5403990u
		},
		{
			EntitlementSetEnum.ScarletScoundrel,
			5404000u
		},
		{
			EntitlementSetEnum.RedRidingRogue,
			5404020u
		},
		{
			EntitlementSetEnum.ShotgunMessiahStore,
			5456760u
		},
		{
			EntitlementSetEnum.WorkingStiffsStore,
			5456740u
		},
		{
			EntitlementSetEnum.PopNPillsStore,
			5456660u
		},
		{
			EntitlementSetEnum.CreepyTheSnowman,
			5719500u
		},
		{
			EntitlementSetEnum.MolassesMarauder,
			5719510u
		},
		{
			EntitlementSetEnum.NaughtyList,
			5719530u
		},
		{
			EntitlementSetEnum.Watcher02,
			5710070u
		}
	};

	[PublicizedFrom(EAccessModifier.Private)]
	public IPlatform _owner;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly HashSet<EntitlementSetEnum> pendingDlcChecks = new HashSet<EntitlementSetEnum>();

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<EntitlementSetEnum, Action<EntitlementSetEnum>> dlcPurchaseCallbacks = new Dictionary<EntitlementSetEnum, Action<EntitlementSetEnum>>();

	public void Init(IPlatform _owner)
	{
		this._owner = _owner;
	}

	public bool IsAvailableOnPlatform(EntitlementSetEnum _dlcSet)
	{
		if (_dlcSet != EntitlementSetEnum.None)
		{
			return entitlementMap.ContainsKey(_dlcSet);
		}
		return true;
	}

	public bool IsEntitlementPurchasable(EntitlementSetEnum _dlcSet)
	{
		return DLCTitleStorageManager.Instance.IsDLCPurchasable(_dlcSet, DLCEnvironmentFlags.Dev | DLCEnvironmentFlags.Cert | DLCEnvironmentFlags.Retail);
	}

	public string GetEntitlementSetId(EntitlementSetEnum _entitlementSet)
	{
		if (!entitlementMap.TryGetValue(_entitlementSet, out var value))
		{
			return null;
		}
		return value.ToString();
	}

	public DateTime? GetAcquiredDate(EntitlementSetEnum _entitlementSet)
	{
		if (_entitlementSet == EntitlementSetEnum.None)
		{
			return null;
		}
		if (!entitlementMap.ContainsKey(_entitlementSet))
		{
			return null;
		}
		if (_owner.Api.ClientApiStatus != EApiStatus.Ok)
		{
			Log.Out("[DownloadableContentValidator] Ignored, game not fully loaded yet");
			return null;
		}
		uint earliestPurchaseUnixTime = SteamApps.GetEarliestPurchaseUnixTime(new AppId_t(entitlementMap[_entitlementSet]));
		if (earliestPurchaseUnixTime == 0)
		{
			return null;
		}
		return DateTimeOffset.FromUnixTimeSeconds(earliestPurchaseUnixTime).ToUniversalTime().DateTime;
	}

	public bool IsFetchingEntitlements()
	{
		return false;
	}

	public bool HasEntitlement(EntitlementSetEnum _dlcSet)
	{
		if (_dlcSet == EntitlementSetEnum.None)
		{
			return true;
		}
		if (!entitlementMap.ContainsKey(_dlcSet))
		{
			return false;
		}
		if (_owner.Api.ClientApiStatus != EApiStatus.Ok)
		{
			Log.Out("[DownloadableContentValidator] Ignored, game not fully loaded yet");
			return false;
		}
		return SteamApps.BIsDlcInstalled(new AppId_t(entitlementMap[_dlcSet]));
	}

	public bool OpenStore(EntitlementSetEnum _dlcSet, Action<EntitlementSetEnum> _onDlcPurchased)
	{
		if (!entitlementMap.ContainsKey(_dlcSet))
		{
			return false;
		}
		if (_owner.Api.ClientApiStatus != EApiStatus.Ok)
		{
			Log.Out("[DownloadableContentValidator] Ignored, game not fully loaded yet");
			return true;
		}
		SteamFriends.ActivateGameOverlayToStore(new AppId_t(entitlementMap[_dlcSet]), EOverlayToStoreFlag.k_EOverlayToStoreFlag_AddToCartAndShow);
		pendingDlcChecks.Add(_dlcSet);
		dlcPurchaseCallbacks[_dlcSet] = _onDlcPurchased;
		if (pendingDlcChecks.Count == 1)
		{
			ThreadManager.StartCoroutine(CheckDlcPurchases());
		}
		return true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator CheckDlcPurchases()
	{
		while (pendingDlcChecks.Count > 0)
		{
			yield return new WaitForSeconds(2f);
			List<EntitlementSetEnum> list = new List<EntitlementSetEnum>();
			foreach (EntitlementSetEnum pendingDlcCheck in pendingDlcChecks)
			{
				if (SteamApps.BIsDlcInstalled(new AppId_t(entitlementMap[pendingDlcCheck])))
				{
					list.Add(pendingDlcCheck);
				}
			}
			foreach (EntitlementSetEnum item in list)
			{
				pendingDlcChecks.Remove(item);
				if (dlcPurchaseCallbacks.ContainsKey(item))
				{
					dlcPurchaseCallbacks[item]?.Invoke(item);
					dlcPurchaseCallbacks.Remove(item);
				}
			}
		}
	}
}
