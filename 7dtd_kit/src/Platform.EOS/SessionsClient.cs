using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using BhvrAnalyticsServices.Interfaces;
using Epic.OnlineServices;
using Epic.OnlineServices.Sessions;
using Services;
using Services.Analytics.GameLog;
using UnityEngine;

namespace Platform.EOS;

public class SessionsClient : IServerListInterface
{
	[PublicizedFrom(EAccessModifier.Private)]
	public enum ESessionSearchType
	{
		Single,
		NoCrossplatform,
		OnlyCrossplatform
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public class SessionSearchArgs
	{
		public readonly SessionSearch SearchHandle;

		public readonly MicroStopwatch Stopwatch;

		public readonly GameServerFoundCallback Callback;

		public readonly EServerRelationType RelationType;

		public readonly bool CallbackOnFailure;

		public readonly bool UpdateRefreshing;

		public readonly ESessionSearchType SearchType;

		public readonly IList<IServerListInterface.ServerFilter> SearchFilters;

		public SessionSearchArgs(SessionSearch _searchHandle, MicroStopwatch _stopwatch, GameServerFoundCallback _callback, EServerRelationType _relation, bool _callbackOnFailure, bool _updateRefreshing, ESessionSearchType _searchType, IList<IServerListInterface.ServerFilter> _activeFilters)
		{
			SearchHandle = _searchHandle;
			Stopwatch = _stopwatch;
			Callback = _callback;
			RelationType = _relation;
			CallbackOnFailure = _callbackOnFailure;
			UpdateRefreshing = _updateRefreshing;
			SearchType = _searchType;
			SearchFilters = _activeFilters;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public class SessionsResult
	{
		public readonly Dictionary<SessionGrouping, SessionsGroup> SessionGroups = new Dictionary<SessionGrouping, SessionsGroup>();

		public void AddSession(GameServerInfo gsi)
		{
			SessionGrouping key = new SessionGrouping(gsi);
			if (!SessionGroups.TryGetValue(key, out var value))
			{
				value = new SessionsGroup();
				SessionGroups.Add(key, value);
			}
			value.AddSession(gsi);
		}

		public void Clear()
		{
			SessionGroups.Clear();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public struct SessionGrouping(GameServerInfo _gsi) : IEquatable<SessionGrouping>
	{
		public readonly string IP = _gsi.GetValue(GameInfoString.IP);

		public readonly int Port = _gsi.GetValue(GameInfoInt.Port);

		public bool Equals(SessionGrouping _other)
		{
			if (string.Equals(IP, _other.IP, StringComparison.Ordinal))
			{
				return Port == _other.Port;
			}
			return false;
		}

		public override bool Equals(object _obj)
		{
			if (_obj is SessionGrouping other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(IP, Port);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public class SessionsGroup
	{
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly List<GameServerInfo> sessions = new List<GameServerInfo>();

		public readonly IReadOnlyList<GameServerInfo> Sessions;

		[field: PublicizedFrom(EAccessModifier.Private)]
		public bool AnyWithClientId
		{
			get;
			[PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		public SessionsGroup()
		{
			Sessions = sessions.AsReadOnly();
		}

		public void AddSession(GameServerInfo gsi)
		{
			AnyWithClientId |= gsi.HasServerKey;
			sessions.Add(gsi);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public IPlatform owner;

	[PublicizedFrom(EAccessModifier.Private)]
	public SessionsInterface sessionsInterface;

	[PublicizedFrom(EAccessModifier.Private)]
	public HashSet<ESessionSearchType> refreshingSearchTypes = new HashSet<ESessionSearchType>();

	[PublicizedFrom(EAccessModifier.Private)]
	public GameServerFoundCallback gameServerFoundCallback;

	[PublicizedFrom(EAccessModifier.Private)]
	public MaxResultsReachedCallback maxResultsCallback;

	[PublicizedFrom(EAccessModifier.Private)]
	public ServerSearchErrorCallback sessionSearchErrorCallback;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string compatibilityVersionString;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly SessionsResult results = new SessionsResult();

	[PublicizedFrom(EAccessModifier.Private)]
	public bool pingCoroutineStarted;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int concurrentPingRequests = 8;

	[PublicizedFrom(EAccessModifier.Private)]
	public int pingRequestsInProgress;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Queue<GameServerInfo> serverPingsToGet = new Queue<GameServerInfo>();

	public bool IsPrefiltered => true;

	public bool IsRefreshing => refreshingSearchTypes.Count > 0;

	public SessionsClient()
	{
		compatibilityVersionString = Constants.cVersionInformation.SerializableString;
		compatibilityVersionString = compatibilityVersionString.Substring(0, compatibilityVersionString.LastIndexOf('.') + 1);
	}

	public void Init(IPlatform _owner)
	{
		owner = _owner;
		owner.Api.ClientApiInitialized += apiInitialized;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void apiInitialized()
	{
		lock (AntiCheatCommon.LockObject)
		{
			sessionsInterface = ((Api)owner.Api).PlatformInterface.GetSessionsInterface();
		}
	}

	public void RegisterGameServerFoundCallback(GameServerFoundCallback _serverFound, MaxResultsReachedCallback _maxResultsCallback, ServerSearchErrorCallback _sessionSearchErrorCallback)
	{
		gameServerFoundCallback = _serverFound;
		maxResultsCallback = _maxResultsCallback;
		sessionSearchErrorCallback = _sessionSearchErrorCallback;
	}

	public void StartSearch(IList<IServerListInterface.ServerFilter> _activeFilters)
	{
		if (!pingCoroutineStarted)
		{
			ThreadManager.StartCoroutine(getServerPingsCo());
		}
		EosHelpers.AssertMainThread("SeCl.Start");
		bool flag = PermissionsManager.IsCrossplayAllowed();
		List<IServerListInterface.ServerFilter> list = new List<IServerListInterface.ServerFilter>();
		bool? flag2 = null;
		foreach (IServerListInterface.ServerFilter _activeFilter in _activeFilters)
		{
			if (_activeFilter.Name.ContainsCaseInsensitive(GameInfoString.PlayGroup.ToStringCached()))
			{
				Log.Error("[EOS] Play group should not be filterable by the user. It is for internal use only. Ignoring.");
			}
			else if (_activeFilter.Name.ContainsCaseInsensitive(GameInfoBool.AllowCrossplay.ToStringCached()))
			{
				flag2 = _activeFilter.BoolValue;
			}
			else
			{
				list.Add(_activeFilter);
			}
		}
		if (flag)
		{
			if (flag2.HasValue)
			{
				AddCrossplayFiltersAndSearch(list, flag2.Value);
				return;
			}
			List<IServerListInterface.ServerFilter> filters = new List<IServerListInterface.ServerFilter>(list);
			AddCrossplayFiltersAndSearch(list, _allowCrossplay: false);
			AddCrossplayFiltersAndSearch(filters, _allowCrossplay: true);
		}
		else if (flag2 == true)
		{
			Log.Warning("[EOS] Active filter set for servers that allow crossplay, but client does not have crossplay permissions. No work to do.");
		}
		else
		{
			AddCrossplayFiltersAndSearch(list, _allowCrossplay: false);
		}
		[PublicizedFrom(EAccessModifier.Private)]
		void AddCrossplayFiltersAndSearch(List<IServerListInterface.ServerFilter> _filters, bool _allowCrossplay)
		{
			_filters.Add(new IServerListInterface.ServerFilter(GameInfoBool.AllowCrossplay.ToStringCached(), IServerListInterface.ServerFilter.EServerFilterType.BoolValue, 0, 0, _allowCrossplay));
			if (_allowCrossplay)
			{
				Log.Out("[EOS] Searching for servers that allow crossplay.");
				_filters.Add(new IServerListInterface.ServerFilter(GameInfoBool.SanctionsIgnored.ToStringCached(), IServerListInterface.ServerFilter.EServerFilterType.BoolValue));
				_filters.Add(new IServerListInterface.ServerFilter(GameInfoInt.MaxPlayers.ToStringCached(), IServerListInterface.ServerFilter.EServerFilterType.IntMax, 0, 8));
				Log.Out("[EOS] Searching for servers that have crossplay compatible settings.");
			}
			else
			{
				string text = EPlayGroupExtensions.Current.ToStringCached();
				_filters.Add(new IServerListInterface.ServerFilter(GameInfoString.PlayGroup.ToStringCached(), IServerListInterface.ServerFilter.EServerFilterType.StringValue, 0, 0, _boolValue: false, text));
				Log.Out("[EOS] Searching for servers that do not allow crossplay and are in the play group '" + text + "'.");
			}
			StartSearchInternal(_filters, (!_allowCrossplay) ? ESessionSearchType.NoCrossplatform : ESessionSearchType.OnlyCrossplatform);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void StartSearchInternal(IList<IServerListInterface.ServerFilter> _activeFilters, ESessionSearchType searchType)
	{
		CreateSessionSearchOptions options = new CreateSessionSearchOptions
		{
			MaxSearchResults = 200u
		};
		Result result;
		SessionSearch outSessionSearchHandle;
		lock (AntiCheatCommon.LockObject)
		{
			result = sessionsInterface.CreateSessionSearch(ref options, out outSessionSearchHandle);
		}
		if (result != Result.Success)
		{
			sessionSearchErrorCallback?.Invoke(Localization.Get("xuiServerBrowserSearchErrorEOS"));
			Log.Error("[EOS] Failed creating sessions search: " + result.ToStringCached());
			return;
		}
		if (!setSearchParameters(outSessionSearchHandle, _activeFilters))
		{
			lock (AntiCheatCommon.LockObject)
			{
				outSessionSearchHandle.Release();
				return;
			}
		}
		MicroStopwatch stopwatch = new MicroStopwatch(_bStart: true);
		Log.Out($"[EOS] Starting session search with {_activeFilters.Count} filters");
		SessionSearchFindOptions options2 = new SessionSearchFindOptions
		{
			LocalUserId = ((UserIdentifierEos)owner.User.PlatformUserId).ProductUserId
		};
		refreshingSearchTypes.Add(searchType);
		lock (AntiCheatCommon.LockObject)
		{
			outSessionSearchHandle.Find(ref options2, new SessionSearchArgs(outSessionSearchHandle, stopwatch, gameServerFoundCallback, EServerRelationType.Internet, _callbackOnFailure: false, _updateRefreshing: true, searchType, _activeFilters), searchFinishedCallback);
		}
	}

	public void StopSearch()
	{
		refreshingSearchTypes.Clear();
		serverPingsToGet.Clear();
	}

	public void Disconnect()
	{
		StopSearch();
		gameServerFoundCallback = null;
		maxResultsCallback = null;
	}

	public void GetSingleServerDetails(GameServerInfo _serverInfo, EServerRelationType _relation, GameServerFoundCallback _callback)
	{
		string value = _serverInfo.GetValue(GameInfoString.UniqueId);
		if (string.IsNullOrEmpty(value))
		{
			Log.Error("[EOS] No session to search for in server info");
			_callback(owner, null, _relation);
			return;
		}
		EosHelpers.AssertMainThread("SeCl.Single");
		CreateSessionSearchOptions options = new CreateSessionSearchOptions
		{
			MaxSearchResults = 200u
		};
		Result result;
		SessionSearch outSessionSearchHandle;
		lock (AntiCheatCommon.LockObject)
		{
			result = sessionsInterface.CreateSessionSearch(ref options, out outSessionSearchHandle);
		}
		if (result != Result.Success)
		{
			Log.Error("[EOS] Failed creating sessions search: " + result.ToStringCached());
			_callback(owner, null, _relation);
			return;
		}
		SessionSearchSetSessionIdOptions options2 = new SessionSearchSetSessionIdOptions
		{
			SessionId = value
		};
		lock (AntiCheatCommon.LockObject)
		{
			result = outSessionSearchHandle.SetSessionId(ref options2);
		}
		if (result != Result.Success)
		{
			Log.Error("[EOS] Failed setting search session: " + result.ToStringCached());
			outSessionSearchHandle.Release();
			_callback(owner, null, _relation);
			return;
		}
		MicroStopwatch stopwatch = new MicroStopwatch(_bStart: true);
		SessionSearchFindOptions options3 = new SessionSearchFindOptions
		{
			LocalUserId = ((UserIdentifierEos)owner.User.PlatformUserId).ProductUserId
		};
		refreshingSearchTypes.Add(ESessionSearchType.Single);
		lock (AntiCheatCommon.LockObject)
		{
			outSessionSearchHandle.Find(ref options3, new SessionSearchArgs(outSessionSearchHandle, stopwatch, _callback, _relation, _callbackOnFailure: true, _updateRefreshing: false, ESessionSearchType.Single, null), searchFinishedCallback);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool setSearchParameters(SessionSearch _searchHandle, IList<IServerListInterface.ServerFilter> _activeFilters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!setSingleSearchParameter(_searchHandle, stringBuilder, GameInfoString.ServerVersion.ToStringCached(), AttributeType.String, ComparisonOp.Contains, ":", 0, _boolValue: false, compatibilityVersionString))
		{
			return false;
		}
		string matchmakingGroupTag = SessionsHost.GetMatchmakingGroupTag(PlatformManager.MultiPlatform.User.GetMatchmakingGroup());
		setSingleSearchParameter(_searchHandle, stringBuilder, SessionsInterface.SEARCH_BUCKET_ID, AttributeType.String, ComparisonOp.Equal, "=", 0, _boolValue: false, matchmakingGroupTag);
		if (_activeFilters.Count == 0)
		{
			Log.Warning("[EOS] Session search started without any filters from: " + StackTraceUtility.ExtractStackTrace());
			return setSingleSearchParameter(_searchHandle, stringBuilder, GameInfoString.LevelName.ToStringCached(), AttributeType.String, ComparisonOp.Contains, ":", 0, _boolValue: false, "");
		}
		foreach (IServerListInterface.ServerFilter _activeFilter in _activeFilters)
		{
			bool flag;
			switch (_activeFilter.Type)
			{
			case IServerListInterface.ServerFilter.EServerFilterType.BoolValue:
			{
				string stringValue = "," + _activeFilter.Name + "=" + (_activeFilter.BoolValue ? "1" : "0") + ",";
				flag = setSingleSearchParameter(_searchHandle, stringBuilder, "-BoolValues-", AttributeType.String, ComparisonOp.Contains, ":", 0, _boolValue: false, stringValue);
				break;
			}
			case IServerListInterface.ServerFilter.EServerFilterType.IntValue:
				flag = setSingleSearchParameter(_searchHandle, stringBuilder, _activeFilter.Name, AttributeType.Int64, ComparisonOp.Equal, "=", _activeFilter.IntMinValue);
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntNotValue:
				flag = setSingleSearchParameter(_searchHandle, stringBuilder, _activeFilter.Name, AttributeType.Int64, ComparisonOp.Notequal, "!=", _activeFilter.IntMinValue);
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntMin:
				flag = setSingleSearchParameter(_searchHandle, stringBuilder, _activeFilter.Name, AttributeType.Int64, ComparisonOp.Greaterthanorequal, ">=", _activeFilter.IntMinValue);
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntMax:
				flag = setSingleSearchParameter(_searchHandle, stringBuilder, _activeFilter.Name, AttributeType.Int64, ComparisonOp.Lessthanorequal, "<=", _activeFilter.IntMaxValue);
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntRange:
				flag = setSingleSearchParameter(_searchHandle, stringBuilder, _activeFilter.Name, AttributeType.Int64, ComparisonOp.Greaterthanorequal, ">=", _activeFilter.IntMinValue);
				if (flag)
				{
					flag = setSingleSearchParameter(_searchHandle, stringBuilder, _activeFilter.Name, AttributeType.Int64, ComparisonOp.Lessthanorequal, "<=", _activeFilter.IntMaxValue);
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.StringValue:
				flag = setSingleSearchParameter(_searchHandle, stringBuilder, _activeFilter.Name, AttributeType.String, ComparisonOp.Contains, "=", 0, _boolValue: false, "~$#$~" + _activeFilter.StringNeedle.ToLowerInvariant());
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.StringContains:
				flag = setSingleSearchParameter(_searchHandle, stringBuilder, _activeFilter.Name, AttributeType.String, ComparisonOp.Contains, ":", 0, _boolValue: false, _activeFilter.StringNeedle.ToLowerInvariant());
				break;
			default:
				throw new ArgumentOutOfRangeException("Type", _activeFilter.Type, null);
			case IServerListInterface.ServerFilter.EServerFilterType.Any:
				continue;
			}
			if (!flag)
			{
				return false;
			}
		}
		Log.Out("[EOS] Session search filters: " + stringBuilder);
		return true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool setSingleSearchParameter(SessionSearch _searchHandle, StringBuilder _sb, string _key, AttributeType _type, ComparisonOp _comparison, string _comparisonString, int _intValue = 0, bool _boolValue = false, string _stringValue = null)
	{
		AttributeDataValue value = _type switch
		{
			AttributeType.String => (AttributeDataValue)_stringValue, 
			AttributeType.Boolean => _boolValue, 
			AttributeType.Int64 => _intValue, 
			AttributeType.Double => throw new NotSupportedException("[EOS] Session attribute search type Double not supported!"), 
			_ => throw new ArgumentOutOfRangeException("_type", _type, null), 
		};
		SessionSearchSetParameterOptions options = new SessionSearchSetParameterOptions
		{
			Parameter = new AttributeData
			{
				Key = _key,
				Value = value
			},
			ComparisonOp = _comparison
		};
		Result result;
		lock (AntiCheatCommon.LockObject)
		{
			result = _searchHandle.SetParameter(ref options);
		}
		string text = _type switch
		{
			AttributeType.String => "\"" + _stringValue + "\"", 
			AttributeType.Boolean => _boolValue.ToString(), 
			AttributeType.Int64 => _intValue.ToString(), 
			AttributeType.Double => throw new NotSupportedException("[EOS] Session attribute search type Double not supported!"), 
			_ => throw new ArgumentOutOfRangeException("_type", _type, null), 
		};
		if (result != Result.Success)
		{
			Log.Error("[EOS] Failed setting search param '" + _key + "' to '" + text + "': " + result.ToStringCached());
		}
		_sb.Append(_key);
		_sb.Append(_comparisonString);
		_sb.Append(text);
		_sb.Append(", ");
		return result == Result.Success;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void searchFinishedCallback(ref SessionSearchFindCallbackInfo _callbackData)
	{
		SessionSearchArgs sessionSearchArgs = (SessionSearchArgs)_callbackData.ClientData;
		sessionSearchArgs.Stopwatch.Stop();
		Log.Out($"[EOS] Search took: {sessionSearchArgs.Stopwatch.ElapsedMilliseconds} ms");
		if (_callbackData.ResultCode != Result.Success)
		{
			if (!sessionSearchArgs.CallbackOnFailure)
			{
				Log.Error("[EOS] Failed searching sessions on backend: " + _callbackData.ResultCode.ToStringCached());
				sessionSearchErrorCallback?.Invoke(Localization.Get("xuiServerBrowserSearchErrorEOS"));
			}
			lock (AntiCheatCommon.LockObject)
			{
				sessionSearchArgs.SearchHandle.Release();
			}
			if (sessionSearchArgs.UpdateRefreshing)
			{
				refreshingSearchTypes.Remove(sessionSearchArgs.SearchType);
			}
			if (sessionSearchArgs.CallbackOnFailure)
			{
				sessionSearchArgs.Callback?.Invoke(owner, null, sessionSearchArgs.RelationType);
			}
			return;
		}
		SessionSearchGetSearchResultCountOptions options = default;
		uint searchResultCount;
		lock (AntiCheatCommon.LockObject)
		{
			searchResultCount = sessionSearchArgs.SearchHandle.GetSearchResultCount(ref options);
		}
		if (sessionSearchArgs.SearchType != ESessionSearchType.Single)
		{
			maxResultsCallback?.Invoke(owner, searchResultCount >= 200, 200);
		}
		Log.Out("[EOS] Sessions received: " + searchResultCount);
		Api.EDebugLevel eDebugLevel = Api.EDebugLevel.Off;
		string launchArgument = GameUtils.GetLaunchArgument("debugsessions");
		if (launchArgument != null)
		{
			eDebugLevel = ((!(launchArgument == "verbose")) ? Api.EDebugLevel.Normal : Api.EDebugLevel.Verbose);
		}
		List<string> foundKeys = null;
		List<Dictionary<string, string>> sessions = null;
		StringBuilder sbDebugText = null;
		if (eDebugLevel != Api.EDebugLevel.Off)
		{
			foundKeys = new List<string>();
			sessions = new List<Dictionary<string, string>>();
			sbDebugText = new StringBuilder();
		}
		results.Clear();
		for (uint num = 0u; num < searchResultCount; num++)
		{
			SessionSearchCopySearchResultByIndexOptions options2 = new SessionSearchCopySearchResultByIndexOptions
			{
				SessionIndex = num
			};
			Result result;
			SessionDetails outSessionHandle;
			lock (AntiCheatCommon.LockObject)
			{
				result = sessionSearchArgs.SearchHandle.CopySearchResultByIndex(ref options2, out outSessionHandle);
			}
			if (result != Result.Success)
			{
				Log.Error($"[EOS] Failed getting session {num} data: {result.ToStringCached()}");
				continue;
			}
			SessionDetailsCopyInfoOptions options3 = default;
			SessionDetailsInfo? outSessionInfo;
			lock (AntiCheatCommon.LockObject)
			{
				result = outSessionHandle.CopyInfo(ref options3, out outSessionInfo);
			}
			if (result != Result.Success)
			{
				Log.Error($"[EOS] Failed getting session {num} data details: {result.ToStringCached()}");
				outSessionHandle.Release();
				continue;
			}
			if (eDebugLevel != Api.EDebugLevel.Off && !debugLogSessionInfo(num, outSessionHandle, outSessionInfo.Value, eDebugLevel == Api.EDebugLevel.Verbose, sbDebugText, foundKeys, sessions))
			{
				outSessionHandle.Release();
				continue;
			}
			GameServerInfo gameServerInfo = parseSession(outSessionHandle, outSessionInfo.Value);
			string text = outSessionInfo.Value.OwnerServerClientId;
			outSessionHandle.Release();
			if (matchesFilters(gameServerInfo, sessionSearchArgs.SearchFilters))
			{
				gameServerInfo.HasServerKey = text != null;
				results.AddSession(gameServerInfo);
			}
		}
		foreach (var (_, sessionsGroup2) in results.SessionGroups)
		{
			int count = sessionsGroup2.Sessions.Count;
			if (count > 1)
			{
				GameServerInfo gameServerInfo2 = sessionsGroup2.Sessions[0];
				ServiceProvider.Instance.Get<IAnalyticsService>().LogGameLogEvent(new DuplicateServerSessionEventData(serverJoined: false, count, gameServerInfo2.HasServerKey, gameServerInfo2.IsDedicated, gameServerInfo2.GetValue(GameInfoString.IP), gameServerInfo2.GetValue(GameInfoInt.Port), gameServerInfo2.GetValue(GameInfoString.SessionId), gameServerInfo2.GetValue(GameInfoString.UniqueId), gameServerInfo2.GetValue(GameInfoString.GameHost)));
			}
			foreach (GameServerInfo session in sessionsGroup2.Sessions)
			{
				session.SessionCount = count;
				sessionSearchArgs.Callback?.Invoke(owner, session, sessionSearchArgs.RelationType);
				serverPingsToGet.Enqueue(session);
			}
		}
		if (eDebugLevel != Api.EDebugLevel.Off)
		{
			debugWriteSessionsCsv(foundKeys, sessions);
		}
		if (results.SessionGroups.Count == 0 && sessionSearchArgs.CallbackOnFailure)
		{
			sessionSearchArgs.Callback?.Invoke(owner, null, sessionSearchArgs.RelationType);
		}
		sessionSearchArgs.SearchHandle.Release();
		if (sessionSearchArgs.UpdateRefreshing)
		{
			refreshingSearchTypes.Remove(sessionSearchArgs.SearchType);
		}
		results.Clear();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool matchesFilters(GameServerInfo _gameServerInfo, IList<IServerListInterface.ServerFilter> _searchFilters)
	{
		if (_searchFilters == null)
		{
			return true;
		}
		foreach (IServerListInterface.ServerFilter _searchFilter in _searchFilters)
		{
			switch (_searchFilter.Type)
			{
			case IServerListInterface.ServerFilter.EServerFilterType.BoolValue:
				if (!TestBoolInfo(_searchFilter))
				{
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntValue:
			case IServerListInterface.ServerFilter.EServerFilterType.IntNotValue:
			case IServerListInterface.ServerFilter.EServerFilterType.IntMin:
			case IServerListInterface.ServerFilter.EServerFilterType.IntMax:
			case IServerListInterface.ServerFilter.EServerFilterType.IntRange:
				if (!TestIntInfo(_searchFilter))
				{
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.StringValue:
			case IServerListInterface.ServerFilter.EServerFilterType.StringContains:
				if (!TestStringInfo(_searchFilter))
				{
					return false;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException("Type", _searchFilter.Type, null);
			case IServerListInterface.ServerFilter.EServerFilterType.Any:
				break;
			}
		}
		return true;
		[PublicizedFrom(EAccessModifier.Internal)]
		static void LogMismatch(string _s)
		{
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		bool TestBoolInfo(IServerListInterface.ServerFilter _filter)
		{
			if (!EnumUtils.TryParse<GameInfoBool>(_filter.Name, out var _result))
			{
				LogMismatch("[EOS] Dropped search result, could not parse bool filter name '" + _filter.Name + "' to GameInfoBool");
				return false;
			}
			bool value = _gameServerInfo.GetValue(_result);
			if (value != _filter.BoolValue)
			{
				LogMismatch($"[EOS] Dropped search result, bool value {value} does not match filter {_filter.Name}=={_filter.BoolValue}");
				return false;
			}
			return true;
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		bool TestIntInfo(IServerListInterface.ServerFilter _filter)
		{
			if (!EnumUtils.TryParse<GameInfoInt>(_filter.Name, out var _result))
			{
				LogMismatch("[EOS] Dropped search result, could not parse int filter name '" + _filter.Name + "' to GameInfoInt");
				return false;
			}
			int value = _gameServerInfo.GetValue(_result);
			switch (_filter.Type)
			{
			case IServerListInterface.ServerFilter.EServerFilterType.IntValue:
				if (value != _filter.IntMinValue)
				{
					LogMismatch($"[EOS] Dropped search result, int value {value} does not match filter {_filter.Name}=={_filter.IntMinValue}");
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntNotValue:
				if (value == _filter.IntMinValue)
				{
					LogMismatch($"[EOS] Dropped search result, int value {value} does not match filter {_filter.Name}!={_filter.IntMinValue}");
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntMin:
				if (value < _filter.IntMinValue)
				{
					LogMismatch($"[EOS] Dropped search result, int value {value} does not match filter {_filter.Name}>={_filter.IntMinValue}");
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntMax:
				if (value > _filter.IntMaxValue)
				{
					LogMismatch($"[EOS] Dropped search result, int value {value} does not match filter {_filter.Name}<={_filter.IntMaxValue}");
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.IntRange:
				if (value < _filter.IntMinValue || value > _filter.IntMaxValue)
				{
					LogMismatch($"[EOS] Dropped search result, int value {value} does not match filter {_filter.Name}>={_filter.IntMinValue} && {_filter.Name}<={_filter.IntMaxValue}");
					return false;
				}
				break;
			}
			return true;
		}
		[PublicizedFrom(EAccessModifier.Internal)]
		bool TestStringInfo(IServerListInterface.ServerFilter _filter)
		{
			if (!EnumUtils.TryParse<GameInfoString>(_filter.Name, out var _result))
			{
				LogMismatch("[EOS] Dropped search result, could not parse string filter name '" + _filter.Name + "' to GameInfoString");
				return false;
			}
			string value = _gameServerInfo.GetValue(_result);
			switch (_filter.Type)
			{
			case IServerListInterface.ServerFilter.EServerFilterType.StringValue:
				if (!string.Equals(value, _filter.StringNeedle))
				{
					LogMismatch("[EOS] Dropped search result, string value '" + value + "' does not match filter " + _filter.Name + "=='" + _filter.StringNeedle + "'");
					return false;
				}
				break;
			case IServerListInterface.ServerFilter.EServerFilterType.StringContains:
				if (value.IndexOf(_filter.StringNeedle, StringComparison.OrdinalIgnoreCase) < 0)
				{
					LogMismatch("[EOS] Dropped search result, string value '" + value + "' not included in match filter " + _filter.Name + ".Contains('" + _filter.StringNeedle + "')");
					return false;
				}
				break;
			}
			return true;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public GameServerInfo parseSession(SessionDetails _sessionDetails, SessionDetailsInfo _sessionDetailsInfo)
	{
		GameServerInfo gameServerInfo = new GameServerInfo();
		GameServerInfo gameServerInfo2 = gameServerInfo;
		gameServerInfo2.SetValue(GameInfoInt.ServerVisibility, _sessionDetailsInfo.Settings.Value.PermissionLevel switch
		{
			OnlineSessionPermissionLevel.PublicAdvertised => 2, 
			OnlineSessionPermissionLevel.JoinViaPresence => 1, 
			_ => 0, 
		});
		gameServerInfo.SetValue(GameInfoString.SessionId, _sessionDetailsInfo.SessionId);
		gameServerInfo.SetValue(GameInfoInt.MaxPlayers, (int)_sessionDetailsInfo.Settings.Value.NumPublicConnections);
		gameServerInfo.SetValue(GameInfoInt.CurrentPlayers, (int)(_sessionDetailsInfo.Settings.Value.NumPublicConnections - _sessionDetailsInfo.NumOpenPublicConnections));
		gameServerInfo.SetValue(GameInfoString.IP, _sessionDetailsInfo.HostAddress);
		if (_sessionDetailsInfo.OwnerUserId != null)
		{
			gameServerInfo.SetValue(GameInfoString.CombinedPrimaryId, UserIdentifierEos.CreateCombinedString(_sessionDetailsInfo.OwnerUserId));
		}
		SessionDetailsGetSessionAttributeCountOptions options = default;
		uint sessionAttributeCount;
		lock (AntiCheatCommon.LockObject)
		{
			sessionAttributeCount = _sessionDetails.GetSessionAttributeCount(ref options);
		}
		for (uint num = 0u; num < sessionAttributeCount; num++)
		{
			SessionDetailsCopySessionAttributeByIndexOptions options2 = new SessionDetailsCopySessionAttributeByIndexOptions
			{
				AttrIndex = num
			};
			Result result;
			SessionDetailsAttribute? outSessionAttribute;
			lock (AntiCheatCommon.LockObject)
			{
				result = _sessionDetails.CopySessionAttributeByIndex(ref options2, out outSessionAttribute);
			}
			if (result != Result.Success)
			{
				Log.Error($"[EOS] Failed getting session attribute {num}: {result.ToStringCached()}");
				return null;
			}
			AttributeData value = outSessionAttribute.Value.Data.Value;
			string text = value.Key;
			switch (value.Value.ValueType)
			{
			case AttributeType.Boolean:
				if (!gameServerInfo.Parse(text, value.Value.AsBool == true))
				{
					return null;
				}
				break;
			case AttributeType.Int64:
				if (!gameServerInfo.Parse(text, (int)value.Value.AsInt64.GetValueOrDefault()))
				{
					return null;
				}
				break;
			case AttributeType.String:
				if (text.EqualsCaseInsensitive("-BoolValues-"))
				{
					string text2 = value.Value.AsUtf8;
					if (text2 == "##EMPTY##")
					{
						text2 = "";
					}
					string[] array = text2.Split(',');
					foreach (string text3 in array)
					{
						if (text3.Length <= 0)
						{
							continue;
						}
						int num2 = text3.IndexOf('=');
						if (num2 <= 0 || num2 >= text3.Length - 1)
						{
							Log.Warning("Session attribute " + text + " has invalid content for bool set: '" + text3 + "' (total: '" + text2 + "')");
						}
						else
						{
							string key = text3.Substring(0, num2);
							bool value2 = text3[num2 + 1] == '1';
							if (!gameServerInfo.Parse(key, value2))
							{
								return null;
							}
						}
					}
				}
				else
				{
					string text4 = value.Value.AsUtf8;
					if (text4 == "##EMPTY##")
					{
						text4 = "";
					}
					int num3 = text4.IndexOf("~$#$~", StringComparison.Ordinal);
					if (num3 >= 0)
					{
						text4 = text4.Substring(0, num3);
					}
					if (!gameServerInfo.Parse(text, text4))
					{
						return null;
					}
				}
				break;
			case AttributeType.Double:
				Log.Error($"Session attribute '{value.Key}' is of unsupported type double ({value.Value.AsDouble})");
				return null;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		if (ServerInfoCache.Instance.IsFavorite(gameServerInfo))
		{
			gameServerInfo.IsFavorite = true;
		}
		gameServerInfo.LastPlayedLinux = (int)ServerInfoCache.Instance.IsHistory(gameServerInfo);
		return gameServerInfo;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool debugLogSessionInfo(uint _sessionIndex, SessionDetails _sessionDetails, SessionDetailsInfo _sessionDetailsInfo, bool _logAttributes, StringBuilder _sbDebugText, List<string> _foundKeys, List<Dictionary<string, string>> _sessions)
	{
		Dictionary<string, string> sessionValues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		SessionDetailsSettings value = _sessionDetailsInfo.Settings.Value;
		_sbDebugText.AppendLine($"Session {_sessionIndex}:");
		_sbDebugText.AppendLine("    Details:");
		_sbDebugText.AppendLine($"        Address: {_sessionDetailsInfo.HostAddress}");
		_sbDebugText.AppendLine($"        SessionId: {_sessionDetailsInfo.SessionId}");
		_sbDebugText.AppendLine(string.Format("        ClientId: {0}", _sessionDetailsInfo.OwnerServerClientId ?? ((Utf8String)"<null>")));
		_sbDebugText.AppendLine($"        NumPublicConnections: {value.NumPublicConnections}");
		_sbDebugText.AppendLine($"        NumOpenPublicConnections: {_sessionDetailsInfo.NumOpenPublicConnections}");
		_sbDebugText.AppendLine($"        InvitesAllowed: {value.InvitesAllowed}");
		_sbDebugText.AppendLine($"        PermissionLevel: {value.PermissionLevel}");
		_sbDebugText.AppendLine($"        SanctionsEnabled: {value.SanctionsEnabled}");
		AddKeyValue("HostAddress", _sessionDetailsInfo.HostAddress);
		AddKeyValue("ClientId", _sessionDetailsInfo.OwnerServerClientId ?? ((Utf8String)"<null>"));
		AddKeyValue("SessionId", _sessionDetailsInfo.SessionId);
		AddKeyValue("BucketId", value.BucketId);
		AddKeyValue("NumPublicConnections", value.NumPublicConnections.ToString());
		AddKeyValue("NumOpenPublicConnections", _sessionDetailsInfo.NumOpenPublicConnections.ToString());
		AddKeyValue("PermissionLevel", value.PermissionLevel.ToStringCached());
		AddKeyValue("SanctionsEnabled", value.SanctionsEnabled.ToString());
		AddKeyValue("InvitesAllowed", value.InvitesAllowed.ToString());
		AddKeyValue("AllowJoinInProgress", value.AllowJoinInProgress.ToString());
		SessionDetailsGetSessionAttributeCountOptions options = default;
		uint sessionAttributeCount;
		lock (AntiCheatCommon.LockObject)
		{
			sessionAttributeCount = _sessionDetails.GetSessionAttributeCount(ref options);
		}
		_sbDebugText.AppendLine($"    Attributes: {sessionAttributeCount}");
		for (uint num = 0u; num < sessionAttributeCount; num++)
		{
			SessionDetailsCopySessionAttributeByIndexOptions options2 = new SessionDetailsCopySessionAttributeByIndexOptions
			{
				AttrIndex = num
			};
			Result result;
			SessionDetailsAttribute? outSessionAttribute;
			lock (AntiCheatCommon.LockObject)
			{
				result = _sessionDetails.CopySessionAttributeByIndex(ref options2, out outSessionAttribute);
			}
			if (result != Result.Success)
			{
				Log.Error($"[EOS] Failed getting session {_sessionIndex} attribute {num}: {result.ToStringCached()}");
				return false;
			}
			AttributeData value2 = outSessionAttribute.Value.Data.Value;
			string text = value2.Key;
			string text2 = value2.Value.ValueType switch
			{
				AttributeType.Boolean => value2.Value.AsBool.ToString(), 
				AttributeType.Int64 => value2.Value.AsInt64.ToString(), 
				AttributeType.Double => value2.Value.AsDouble.ToString(), 
				AttributeType.String => (string)value2.Value.AsUtf8, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			AddKeyValue(text, text2);
			if (_logAttributes || text.ContainsCaseInsensitive(GameInfoBool.EACEnabled.ToStringCached()) || text.ContainsCaseInsensitive(GameInfoBool.SanctionsIgnored.ToStringCached()) || text.ContainsCaseInsensitive(GameInfoBool.IsPasswordProtected.ToStringCached()) || text.ContainsCaseInsensitive("-BoolValues-"))
			{
				_sbDebugText.AppendLine("    Attr " + text + ": " + text2);
			}
		}
		Log.Out(_sbDebugText.ToString());
		_sbDebugText.Clear();
		_sessions.Add(sessionValues);
		return true;
		[PublicizedFrom(EAccessModifier.Internal)]
		void AddKeyValue(string _key, string _value)
		{
			if (!_foundKeys.ContainsCaseInsensitive(_key))
			{
				_foundKeys.Add(_key);
			}
			sessionValues[_key] = _value;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static void debugWriteSessionsCsv(List<string> _foundKeys, List<Dictionary<string, string>> _sessions)
	{
		if (_foundKeys == null || _foundKeys.Count == 0 || _sessions == null)
		{
			return;
		}
		Log.Out($"Writing {_sessions.Count} sessions as CSV to log file");
		StringBuilder sb = new StringBuilder();
		foreach (string _foundKey in _foundKeys)
		{
			WriteCsvValue(_foundKey);
			sb.Append(",");
		}
		sb.Remove(sb.Length - 1, 1);
		sb.AppendLine();
		foreach (Dictionary<string, string> _session in _sessions)
		{
			foreach (string _foundKey2 in _foundKeys)
			{
				if (_session.TryGetValue(_foundKey2, out var value))
				{
					WriteCsvValue(value);
				}
				sb.Append(",");
			}
			sb.AppendLine();
		}
		Log.Out(sb.ToString());
		[PublicizedFrom(EAccessModifier.Internal)]
		void WriteCsvValue(string _val)
		{
			_val = _val.Replace("\n", "\\n");
			int num;
			if (_val.IndexOf('"') < 0)
			{
				num = ((_val.IndexOf(',') >= 0) ? 1 : 0);
				if (num == 0)
				{
					goto IL_0051;
				}
			}
			else
			{
				num = 1;
			}
			sb.Append('"');
			_val = _val.Replace("\"", "\"\"");
			goto IL_0051;
			IL_0051:
			sb.Append(_val);
			if (num != 0)
			{
				sb.Append('"');
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator getServerPingsCo()
	{
		pingCoroutineStarted = true;
		while (true)
		{
			if (pingRequestsInProgress < 8 && serverPingsToGet.Count > 0)
			{
				GameServerInfo gsi = serverPingsToGet.Dequeue();
				pingRequestsInProgress++;
				ServerInformationTcpClient.RequestRules(gsi, _ignoreTimeouts: true, serverPingCallback);
			}
			yield return null;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void serverPingCallback(bool _success, string _message, GameServerInfo _gsi)
	{
		pingRequestsInProgress--;
	}
}
