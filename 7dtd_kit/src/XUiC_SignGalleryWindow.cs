using System;
using System.Collections.Generic;
using Platform;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_SignGalleryWindow : XUiController
{
	public static string ID = "";

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Label resultCount;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignStackGrid signGrid;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_Paging pager;

	[PublicizedFrom(EAccessModifier.Private)]
	public int page;

	[PublicizedFrom(EAccessModifier.Private)]
	public int length;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool updateFilters;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool includeDefaultLibrary = true;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool includeOwnLibrary = true;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool includeAlliesLibrary = true;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool includePrefabLibrary = true;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool includeAllPrefabsLibrary = true;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool releaseLockOnClose = true;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TextInput txtInput;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnNew;

	[PublicizedFrom(EAccessModifier.Private)]
	public string lblTotal;

	[PublicizedFrom(EAccessModifier.Private)]
	public GlobalSignId currentSignId = GlobalSignId.InvalidId;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignInfoWindow infoWindow;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignInstanceWindow instanceWindow;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ConfirmationPrompt confirmationPrompt;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool overwriteWarningPending;

	[PublicizedFrom(EAccessModifier.Private)]
	public GlobalSignId pendingSelectSignId = GlobalSignId.InvalidId;

	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Button filterDefaultButton;

	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Button filterOwnButton;

	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Button filterAlliesButton;

	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Button filterPrefabButton;

	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_Button filterAllPrefabsButton;

	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<GlobalSignId> currentItems = new List<GlobalSignId>();

	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<GlobalSignId, string> signNamesById = new Dictionary<GlobalSignId, string>();

	[field: PublicizedFrom(EAccessModifier.Private)]
	public bool openedInEditMode
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[field: PublicizedFrom(EAccessModifier.Private)]
	public SignCanvas targetCanvas
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[field: PublicizedFrom(EAccessModifier.Private)]
	public TEFeatureCanvas targetEntity
	{
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	public int Page
	{
		get
		{
			return page;
		}
		set
		{
			if (page != value)
			{
				page = value;
				signGrid.Page = page;
				pager?.SetPage(page);
			}
		}
	}

	public override void Init()
	{
		base.Init();
		ID = WindowGroup.Id;
		resultCount = (XUiV_Label)GetChildById("resultCount").ViewComponent;
		pager = GetChildByType<XUiC_Paging>();
		if (pager != null)
		{
			pager.OnPageChanged += [PublicizedFrom(EAccessModifier.Private)] () =>
			{
				Page = pager.CurrentPageNumber;
			};
		}
		for (int num = 0; num < children.Count; num++)
		{
			children[num].OnScroll += HandleOnScroll;
		}
		OnScroll += HandleOnScroll;
		signGrid = Parent.GetChildByType<XUiC_SignStackGrid>();
		XUiC_SignStack[] childrenByType = signGrid.GetChildrenByType<XUiC_SignStack>();
		for (int num2 = 0; num2 < childrenByType.Length; num2++)
		{
			childrenByType[num2].OnScroll += HandleOnScroll;
			XUiC_SignStack obj = childrenByType[num2];
			obj.OnBecameSelected = (Action<XUiC_SignStack>)Delegate.Combine(obj.OnBecameSelected, new Action<XUiC_SignStack>(HandleOnSelect));
		}
		length = childrenByType.Length;
		txtInput = (XUiC_TextInput)windowGroup.Controller.GetChildById("searchInput");
		if (txtInput != null)
		{
			txtInput.OnChangeHandler += HandleOnChangedHandler;
			txtInput.Text = "";
		}
		btnNew = (XUiC_SimpleButton)GetChildById("btnNew");
		btnNew.OnPressed += BtnNew_OnPressed;
		infoWindow = windowGroup.Controller.GetChildByType<XUiC_SignInfoWindow>();
		instanceWindow = windowGroup.Controller.GetChildByType<XUiC_SignInstanceWindow>();
		confirmationPrompt = GetChildById("confirmation_prompt_controller") as XUiC_ConfirmationPrompt;
		XUiC_SignInfoWindow xUiC_SignInfoWindow = infoWindow;
		xUiC_SignInfoWindow.OnSignAddOrRemove = (Action)Delegate.Combine(xUiC_SignInfoWindow.OnSignAddOrRemove, new Action(MarkPrefabNeedsSaving));
		XUiC_SignInstanceWindow xUiC_SignInstanceWindow = instanceWindow;
		xUiC_SignInstanceWindow.OnSettingsChanged = (Action)Delegate.Combine(xUiC_SignInstanceWindow.OnSettingsChanged, new Action(HandleInstanceSettingsChanged));
		lblTotal = Localization.Get("lblTotalItems");
		XUiController childById = GetChildById("filterDefault");
		filterDefaultButton = childById.ViewComponent as XUiV_Button;
		childById.OnPress += BtnFilterDefault_OnPressed;
		XUiController childById2 = GetChildById("filterOwn");
		filterOwnButton = childById2.ViewComponent as XUiV_Button;
		childById2.OnPress += BtnFilterOwn_OnPressed;
		XUiController childById3 = GetChildById("filterAllies");
		filterAlliesButton = childById3.ViewComponent as XUiV_Button;
		childById3.OnPress += BtnFilterAllies_OnPressed;
		XUiController childById4 = GetChildById("filterPrefab");
		filterPrefabButton = childById4.ViewComponent as XUiV_Button;
		childById4.OnPress += BtnFilterPrefab_OnPressed;
		XUiController childById5 = GetChildById("filterAllPrefabs");
		filterAllPrefabsButton = childById5.ViewComponent as XUiV_Button;
		childById5.OnPress += BtnFilterAllPrefabs_OnPressed;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleInstanceSettingsChanged()
	{
		MarkPrefabNeedsSaving();
		targetEntity?.SetModified();
	}

	public static string GetCurrentSaveTargetLibraryName(bool openedInEditMode)
	{
		if (openedInEditMode)
		{
			return PrefabEditModeManager.Instance.LoadedPrefab.FileNameNoExtension;
		}
		return PlatformManager.InternalLocalUserIdentifier.CombinedString;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnNew_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (overwriteWarningPending)
		{
			confirmationPrompt.ShowPrompt(Localization.Get("lblSignOverwriteTitle"), Localization.Get("lblSignOverwriteMessage"), Localization.Get("xuiCancel"), Localization.Get("xuiConfirm"), OnNewSignOverwritePromptResult);
		}
		else
		{
			CreateNewSign();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnNewSignOverwritePromptResult(XUiC_ConfirmationPrompt.Result result)
	{
		if (result == XUiC_ConfirmationPrompt.Result.Confirmed)
		{
			overwriteWarningPending = false;
			CreateNewSign();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void CreateNewSign()
	{
		string currentSaveTargetLibraryName = GetCurrentSaveTargetLibraryName(openedInEditMode);
		SignData newSignData = SignData.GetNewSignData(Localization.Get("lblSignNewSign"));
		GlobalSignId newSignId = SignDataManager.Instance.AddSignToLibrary(currentSaveTargetLibraryName, newSignData);
		RefreshAndSelect(newSignId);
		MarkPrefabNeedsSaving();
		LaunchEditor();
	}

	public void LaunchEditor()
	{
		SignData signData;
		if (targetEntity != null)
		{
			releaseLockOnClose = false;
			XUiC_SignEditorWindow.Open(xui.playerUI, targetEntity);
		}
		else if (SignDataManager.Instance.TryGetSignData(currentSignId, out signData))
		{
			releaseLockOnClose = false;
			XUiC_SignEditorWindow.Open(xui.playerUI, signData, currentSignId);
		}
		else
		{
			Log.Error("Failed to launch Sign Editor; block entity reference is null and the debug fallback path failed to retrieve valid sign data.");
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnSelect(XUiC_SignStack _sender)
	{
		if (currentSignId != _sender.SignId)
		{
			if (overwriteWarningPending)
			{
				pendingSelectSignId = _sender.SignId;
				confirmationPrompt.ShowPrompt(Localization.Get("lblSignOverwriteTitle"), Localization.Get("lblSignOverwriteMessage"), Localization.Get("xuiCancel"), Localization.Get("xuiConfirm"), OnOverwritePromptResult);
				return;
			}
			ApplySelection(_sender.SignId);
		}
		infoWindow.SetSignInfo(_sender.SignId);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnOverwritePromptResult(XUiC_ConfirmationPrompt.Result result)
	{
		GlobalSignId globalSignId = pendingSelectSignId;
		pendingSelectSignId = GlobalSignId.InvalidId;
		switch (result)
		{
		case XUiC_ConfirmationPrompt.Result.Confirmed:
			overwriteWarningPending = false;
			ApplySelection(globalSignId);
			infoWindow.SetSignInfo(globalSignId);
			break;
		case XUiC_ConfirmationPrompt.Result.Cancelled:
			UpdateGrid(forceRefreshInfoPanel: true);
			break;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void ApplySelection(GlobalSignId signId)
	{
		currentSignId = signId;
		if (targetCanvas != null)
		{
			targetCanvas.SignId = currentSignId;
			HandleInstanceSettingsChanged();
		}
		instanceWindow.RefreshPreviewRenderers();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public bool ShouldWarnBeforeOverwrite()
	{
		if (targetCanvas == null || !currentSignId.IsValid)
		{
			return false;
		}
		if (!SignDataManager.IsPlayerLibraryId(currentSignId.libraryId) || currentSignId.libraryId == PlatformManager.InternalLocalUserIdentifier.CombinedString)
		{
			return false;
		}
		if (SignDataManager.IsLocalPlayerAlliedWith(currentSignId.libraryId))
		{
			return SignDataManager.Instance.GetEffectiveSharing(currentSignId) == SignData.SignSharing.Private;
		}
		return true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnChangedHandler(XUiController _sender, string _text, bool _changeFromCode)
	{
		Page = 0;
		RefreshItems(txtInput.Text);
		UpdateGrid(forceRefreshInfoPanel: false);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnScroll(XUiController _sender, float _delta)
	{
		if (_delta > 0f)
		{
			pager?.PageDown();
		}
		else
		{
			pager?.PageUp();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void RefreshItems(string _filter)
	{
		currentItems.Clear();
		length = signGrid.Length;
		Page = 0;
		if (includeDefaultLibrary)
		{
			SignDataManager.Instance.AddFilteredSignIdsToList("[D]", _filter, currentItems);
		}
		if (PrefabEditModeManager.Instance.IsActive())
		{
			if (includePrefabLibrary)
			{
				string fileNameNoExtension = PrefabEditModeManager.Instance.LoadedPrefab.FileNameNoExtension;
				if (fileNameNoExtension != null && SignDataManager.Instance.HasSignLibrary(fileNameNoExtension))
				{
					SignDataManager.Instance.AddFilteredSignIdsToList(fileNameNoExtension, _filter, currentItems);
				}
			}
		}
		else
		{
			HashSet<string> hashSet = new HashSet<string>();
			string combinedString = PlatformManager.InternalLocalUserIdentifier.CombinedString;
			if (includeOwnLibrary && combinedString != null && SignDataManager.Instance.HasSignLibrary(combinedString))
			{
				SignDataManager.Instance.AddFilteredSignIdsToList(combinedString, _filter, currentItems);
				hashSet.Add(combinedString);
			}
			if (includeAlliesLibrary)
			{
				foreach (PlatformUserIdentifierAbs item in GameManager.Instance.persistentPlayers.Allies.EnumerateAllies(GameManager.Instance.persistentLocalPlayer.PrimaryId))
				{
					string combinedString2 = item.CombinedString;
					if (!hashSet.Contains(combinedString2) && SignDataManager.Instance.HasSignLibrary(combinedString2))
					{
						SignDataManager.Instance.AddFilteredSignIdsToList(combinedString2, _filter, currentItems);
						hashSet.Add(combinedString2);
					}
				}
			}
			string text = GameManager.Instance.World.GetPrimaryPlayer()?.prefab?.location.FileNameNoExtension;
			if (includePrefabLibrary && text != null && SignDataManager.Instance.HasSignLibrary(text))
			{
				SignDataManager.Instance.AddFilteredSignIdsToList(text, _filter, currentItems);
				hashSet.Add(text);
			}
			if (includeAllPrefabsLibrary)
			{
				DynamicPrefabDecorator dynamicPrefabDecorator = GameManager.Instance.World?.ChunkCache.ChunkProvider.GetDynamicPrefabDecorator();
				if (dynamicPrefabDecorator != null)
				{
					List<PrefabInstance> list = new List<PrefabInstance>();
					dynamicPrefabDecorator.GetWorldPrefabs(list);
					foreach (PrefabInstance item2 in list)
					{
						string fileNameNoExtension2 = item2.location.FileNameNoExtension;
						if (!hashSet.Contains(fileNameNoExtension2) && SignDataManager.Instance.HasSignLibrary(fileNameNoExtension2))
						{
							SignDataManager.Instance.AddFilteredSignIdsToList(fileNameNoExtension2, _filter, currentItems);
							hashSet.Add(fileNameNoExtension2);
						}
					}
				}
			}
		}
		signNamesById.Clear();
		foreach (GlobalSignId currentItem in currentItems)
		{
			signNamesById[currentItem] = GetNiceName(currentItem);
		}
		currentItems.Sort([PublicizedFrom(EAccessModifier.Private)] (GlobalSignId a, GlobalSignId b) =>
		{
			int num = a.libraryId.CompareTo(b.libraryId);
			return (num != 0) ? num : string.Compare(signNamesById[a], signNamesById[b]);
		});
		pager?.SetLastPageByElementsAndPageLength(currentItems.Count, length);
		resultCount.Text = string.Format(lblTotal, currentItems.Count.ToString());
		[PublicizedFrom(EAccessModifier.Internal)]
		static string GetNiceName(GlobalSignId signId)
		{
			if (SignDataManager.Instance.TryGetSignData(signId, out var signData))
			{
				return signData.name;
			}
			Log.Error("Failed to retrieve sign data for global id: '" + signId.ToString() + "'.");
			return string.Empty;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		releaseLockOnClose = targetEntity != null;
		openedInEditMode = PrefabEditModeManager.Instance.IsActive();
		RefreshItems(txtInput.Text);
		IsDirty = true;
		if (targetCanvas != null)
		{
			currentSignId = targetCanvas.SignId;
		}
		else
		{
			currentSignId = GlobalSignId.InvalidId;
		}
		overwriteWarningPending = ShouldWarnBeforeOverwrite();
		pendingSelectSignId = GlobalSignId.InvalidId;
		AutoPage();
		UpdateGrid(forceRefreshInfoPanel: true);
		instanceWindow.InitialiseTo(targetEntity);
		RefreshFilterButtons();
		windowGroup.Controller.GetChildByType<XUiC_WindowNonPagingHeader>().SetHeader(Localization.Get("xuiSigns").ToUpper());
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void AutoPage()
	{
		int num = currentItems.IndexOf(currentSignId);
		if (num >= 0)
		{
			Page = num / signGrid.Length;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		openedInEditMode = false;
		if (xui.ToolTipWindow != null)
		{
			xui.ToolTipWindow.ToolTip = "";
		}
		if (xui.playerUI.windowManager.IsWindowOpen("windowpaging"))
		{
			xui.playerUI.windowManager.Close("windowpaging");
		}
		if (releaseLockOnClose)
		{
			targetEntity.ReleaseLock();
		}
		targetCanvas = null;
		targetEntity = null;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void MarkPrefabNeedsSaving()
	{
		if (openedInEditMode)
		{
			PrefabEditModeManager.Instance.NeedsSaving = true;
		}
	}

	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (viewComponent.IsVisible && IsDirty)
		{
			if (updateFilters)
			{
				RefreshFilterButtons();
				Page = 0;
				RefreshItems(txtInput.Text);
				UpdateGrid(forceRefreshInfoPanel: false);
				updateFilters = false;
			}
			RefreshBindings();
			signGrid.IsDirty = true;
			IsDirty = false;
		}
	}

	public static void Open(LocalPlayerUI _playerUi, TEFeatureCanvas _feature)
	{
		XUiC_SignGalleryWindow childByType = _playerUi.xui.FindWindowGroupByName(ID).GetChildByType<XUiC_SignGalleryWindow>();
		childByType.targetCanvas = _feature?.Canvas;
		childByType.targetEntity = _feature;
		_playerUi.windowManager.Open(ID, _bModal: true);
	}

	public void RefreshAndSelect(GlobalSignId newSignId)
	{
		RefreshItems(txtInput.Text);
		IsDirty = true;
		currentSignId = newSignId;
		if (targetCanvas != null)
		{
			targetCanvas.SignId = currentSignId;
			HandleInstanceSettingsChanged();
		}
		AutoPage();
		UpdateGrid(forceRefreshInfoPanel: true);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateGrid(bool forceRefreshInfoPanel)
	{
		signGrid.SetSignIds(currentItems, currentSignId);
		if (forceRefreshInfoPanel && !currentItems.Contains(currentSignId))
		{
			infoWindow.SetSignInfo(currentSignId);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void RefreshFilterButtons()
	{
		filterDefaultButton.Selected = includeDefaultLibrary;
		filterOwnButton.Selected = includeOwnLibrary && !openedInEditMode;
		filterOwnButton.IsVisible = !openedInEditMode;
		filterAlliesButton.Selected = includeAlliesLibrary && !openedInEditMode;
		filterAlliesButton.IsVisible = !openedInEditMode;
		filterPrefabButton.Selected = includePrefabLibrary;
		filterAllPrefabsButton.Selected = includeAllPrefabsLibrary && !openedInEditMode;
		filterAllPrefabsButton.IsVisible = !openedInEditMode;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnFilterDefault_OnPressed(XUiController _sender, int _mouseButton)
	{
		includeDefaultLibrary = !includeDefaultLibrary;
		updateFilters = true;
		IsDirty = true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnFilterPrefab_OnPressed(XUiController _sender, int _mouseButton)
	{
		includePrefabLibrary = !includePrefabLibrary;
		updateFilters = true;
		IsDirty = true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnFilterOwn_OnPressed(XUiController _sender, int _mouseButton)
	{
		includeOwnLibrary = !includeOwnLibrary;
		updateFilters = true;
		IsDirty = true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnFilterAllies_OnPressed(XUiController _sender, int _mouseButton)
	{
		includeAlliesLibrary = !includeAlliesLibrary;
		updateFilters = true;
		IsDirty = true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnFilterAllPrefabs_OnPressed(XUiController _sender, int _mouseButton)
	{
		includeAllPrefabsLibrary = !includeAllPrefabsLibrary;
		updateFilters = true;
		IsDirty = true;
	}
}
