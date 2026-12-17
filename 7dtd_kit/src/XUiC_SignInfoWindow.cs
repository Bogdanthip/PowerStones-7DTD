using System;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_SignInfoWindow : XUiController
{
	[PublicizedFrom(EAccessModifier.Private)]
	public GlobalSignId signId = GlobalSignId.InvalidId;

	[PublicizedFrom(EAccessModifier.Private)]
	public SignData signData;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Texture signMaterial;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnEdit;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnDuplicate;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnDelete;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnExport;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SimpleButton btnSharing;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignGalleryWindow galleryWindow;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ConfirmationPrompt confirmationPrompt;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_SignSharingPrompt sharingPrompt;

	public Action OnSignAddOrRemove;

	[XuiXmlBinding("signname")]
	public string SignName
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (!signId.IsValid)
			{
				return Localization.Get("lblSignNone");
			}
			if (signData == null)
			{
				return string.Format(Localization.Get("lblSignMissing"), signId.signGuid.ToString());
			}
			return signData.name;
		}
	}

	[XuiXmlBinding("libraryname")]
	public string LibraryName
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return SignDataManager.GetLibraryNiceName(signId);
		}
	}

	[XuiXmlBinding("lastmodified")]
	public string LastModified
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (!signId.IsValid || signData == null)
			{
				return "-";
			}
			return signData.lastModified.ToString("g");
		}
	}

	[XuiXmlBinding("showsharing")]
	public bool ShowSharing
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (signId.IsValid && signData != null)
			{
				return SignDataManager.IsPlayerLibraryId(signId.libraryId);
			}
			return false;
		}
	}

	[XuiXmlBinding("sharinglevel")]
	public string SharingLevel
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (!ShowSharing)
			{
				return "-";
			}
			return Localization.Get("lblSignSharing" + SignDataManager.Instance.GetEffectiveSharing(signId).ToStringCached());
		}
	}

	public override void Init()
	{
		base.Init();
		signMaterial = GetChildById("signMaterial").ViewComponent as XUiV_Texture;
		signMaterial.CreateMaterial("Game/SignTech/UI");
		XUiV_Texture xUiV_Texture = signMaterial;
		xUiV_Texture.OnRenderTexture = (UIDrawCall.OnRenderCallback)Delegate.Combine(xUiV_Texture.OnRenderTexture, new UIDrawCall.OnRenderCallback(OnWillRender));
		signMaterial.Texture = Texture2D.whiteTexture;
		btnEdit = (XUiC_SimpleButton)GetChildById("btnEdit");
		btnDuplicate = (XUiC_SimpleButton)GetChildById("btnDuplicate");
		btnDelete = (XUiC_SimpleButton)GetChildById("btnDelete");
		btnExport = (XUiC_SimpleButton)GetChildById("btnExport");
		btnEdit.OnPressed += BtnEdit_OnPressed;
		btnDuplicate.OnPressed += [PublicizedFrom(EAccessModifier.Private)] (XUiController _, int _) =>
		{
			DuplicateSign();
		};
		btnDelete.OnPressed += [PublicizedFrom(EAccessModifier.Private)] (XUiController _, int _) =>
		{
			DeleteSign();
		};
		btnExport.OnPressed += BtnExport_OnPressed;
		btnSharing = (XUiC_SimpleButton)GetChildById("btnSharing");
		btnSharing.OnPressed += BtnSharing_OnPressed;
		confirmationPrompt = GetChildById("confirmation_prompt_controller") as XUiC_ConfirmationPrompt;
		sharingPrompt = GetChildByType<XUiC_SignSharingPrompt>();
		galleryWindow = windowGroup.Controller.GetChildByType<XUiC_SignGalleryWindow>();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnExport_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (signId.IsValid && signData != null && CheckCopyAllowed(signId))
		{
			string text = SignTextureExporter.Instance.ExportSignToTexture(signData.name, signId);
			Log.Out("Sign png saved to: " + text);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnEdit_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (!CheckEditsAllowed(signId))
		{
			Log.Error($"Failed to edit sign with ID: {signId}. Local user does not have permission over this sign.");
		}
		else
		{
			galleryWindow.LaunchEditor();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnSharing_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (signData != null && CheckEditsAllowed(signId) && SignDataManager.IsPlayerLibraryId(signId.libraryId))
		{
			sharingPrompt.ShowPrompt(SignDataManager.Instance.GetEffectiveSharing(signId), OnSharingPromptResult);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnSharingPromptResult(XUiC_SignSharingPrompt.Result _result, SignData.SignSharing _sharing)
	{
		if (_result == XUiC_SignSharingPrompt.Result.Saved && signData.sharing != _sharing)
		{
			signData.sharing = _sharing;
			signData.lastModified = DateTime.Now;
			SignDataManager.Instance.MarkSignDirty(signId);
			RefreshBindings();
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void DuplicateSign()
	{
		if (!CheckCopyAllowed(signId))
		{
			Log.Error($"Failed to duplicate sign with ID: {signId}. Local user does not have permission to copy this sign.");
			return;
		}
		string currentSaveTargetLibraryName = XUiC_SignGalleryWindow.GetCurrentSaveTargetLibraryName(galleryWindow.openedInEditMode);
		SignDataManager.Instance.CopySignToLibrary(signData, currentSaveTargetLibraryName, out var newId);
		OnSignAddOrRemove?.Invoke();
		galleryWindow.RefreshAndSelect(newId);
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void DeleteSign()
	{
		if (!CheckEditsAllowed(signId))
		{
			Log.Error($"Failed to delete sign with ID: {signId}. Local user does not have permission over this sign.");
		}
		else
		{
			confirmationPrompt.ShowPrompt(Localization.Get("lblSignDeleteTitle"), Localization.Get("lblSignDeleteMessage"), Localization.Get("xuiCancel"), Localization.Get("xuiConfirm"), OnDeletionPromptResult);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDeletionPromptResult(XUiC_ConfirmationPrompt.Result result)
	{
		if (result != XUiC_ConfirmationPrompt.Result.Cancelled && result == XUiC_ConfirmationPrompt.Result.Confirmed)
		{
			if (!SignDataManager.Instance.TryDeleteSign(signId))
			{
				Log.Error($"Failed to delete sign with ID: {signId}");
				return;
			}
			OnSignAddOrRemove?.Invoke();
			galleryWindow.RefreshAndSelect(SignData.defaultSignDataID);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnWillRender(Material mat)
	{
		SignDataManager.Instance.TryApplyRenderingData(signId, 1f, mat);
	}

	public override void Update(float _dt)
	{
		base.Update(_dt);
		UpdateInputs();
		if (IsDirty && ViewComponent.IsVisible)
		{
			IsDirty = false;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateInputs()
	{
		if (!confirmationPrompt.IsVisible && !sharingPrompt.IsVisible && signData != null)
		{
			if (InputUtils.ControlKeyPressed && Input.GetKeyDown(KeyCode.D))
			{
				DuplicateSign();
			}
			if (Input.GetKeyDown(KeyCode.Delete))
			{
				DeleteSign();
			}
		}
	}

	public void SetSignInfo(GlobalSignId signId)
	{
		bool flag = SignDataManager.Instance.TryGetSignData(signId, out var signData);
		this.signId = signId;
		this.signData = signData;
		signMaterial.IsVisible = signId.IsValid & flag;
		bool flag2 = flag && CheckEditsAllowed(signId);
		btnEdit.Enabled = flag2;
		btnDelete.Enabled = flag2;
		bool enabled = flag && CheckCopyAllowed(signId);
		btnDuplicate.Enabled = enabled;
		btnExport.Enabled = enabled;
		bool flag3 = flag && SignDataManager.IsPlayerLibraryId(signId.libraryId);
		btnSharing.Enabled = flag2 & flag3;
		RefreshBindings();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool CheckEditsAllowed(GlobalSignId signId)
	{
		if (!signId.IsValid)
		{
			return false;
		}
		if (signId.libraryId == "[D]")
		{
			return false;
		}
		if (SignDataManager.localLibraryIds.Contains(signId.libraryId))
		{
			return false;
		}
		if (SignDataManager.IsPlayerLibraryId(signId.libraryId))
		{
			return IsLocallyOwned(signId);
		}
		return PrefabEditModeManager.Instance.IsActive();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool CheckCopyAllowed(GlobalSignId signId)
	{
		if (!signId.IsValid)
		{
			return false;
		}
		if (SignDataManager.localLibraryIds.Contains(signId.libraryId))
		{
			return false;
		}
		if (!SignDataManager.IsPlayerLibraryId(signId.libraryId))
		{
			return true;
		}
		if (IsLocallyOwned(signId))
		{
			return true;
		}
		if (SignDataManager.Instance.GetEffectiveSharing(signId) == SignData.SignSharing.Copyable)
		{
			return SignDataManager.IsLocalPlayerAlliedWith(signId.libraryId);
		}
		return false;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool IsLocallyOwned(GlobalSignId signId)
	{
		return signId.libraryId == PlatformManager.InternalLocalUserIdentifier.CombinedString;
	}
}
