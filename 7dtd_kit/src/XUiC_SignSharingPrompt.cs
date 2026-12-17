using System;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_SignSharingPrompt : XUiController
{
	public enum Result
	{
		Cancelled,
		Saved
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ComboBoxEnum<SignData.SignSharing> cbxSharing;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_Button btnCancel;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_Button btnSave;

	[PublicizedFrom(EAccessModifier.Private)]
	public SignData.SignSharing previewedSharing;

	[PublicizedFrom(EAccessModifier.Private)]
	public Action<Result, SignData.SignSharing> resultHandler;

	public bool IsVisible => viewComponent.IsVisible;

	public override void Init()
	{
		base.Init();
		cbxSharing = GetChildById("cbxSharing").GetChildByType<XUiC_ComboBoxEnum<SignData.SignSharing>>();
		cbxSharing.OnValueChanged += CbxSharing_OnValueChanged;
		btnCancel = (XUiC_Button)GetChildById("btnPromptCancel");
		btnSave = (XUiC_Button)GetChildById("btnPromptSave");
		btnCancel.OnPress += BtnCancel_OnPress;
		btnSave.OnPress += BtnSave_OnPress;
		viewComponent.IsVisible = false;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		viewComponent.IsVisible = false;
	}

	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (XUiUtils.HotkeysAllowedFor(viewComponent) && xui.playerUI.playerInput.PermanentActions.Cancel.WasReleased)
		{
			ThreadManager.RunTaskAfterFrames(Cancel);
		}
		handleDirtyUpdateDefault();
	}

	public void ShowPrompt(SignData.SignSharing _currentSharing, Action<Result, SignData.SignSharing> _callback)
	{
		previewedSharing = _currentSharing;
		cbxSharing.Value = _currentSharing;
		resultHandler = _callback;
		viewComponent.IsVisible = true;
		xui.playerUI.CursorController.SetNavigationLockView(viewComponent, btnCancel.ViewComponent);
		IsDirty = true;
	}

	public void Save()
	{
		if (IsVisible)
		{
			ClosePrompt();
			resultHandler?.Invoke(Result.Saved, previewedSharing);
		}
	}

	public void Cancel()
	{
		if (IsVisible)
		{
			ClosePrompt();
			resultHandler?.Invoke(Result.Cancelled, previewedSharing);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnSave_OnPress(XUiController _sender, int _mouseButton)
	{
		Save();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCancel_OnPress(XUiController _sender, int _mouseButton)
	{
		Cancel();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void CbxSharing_OnValueChanged(XUiController _sender, SignData.SignSharing _oldValue, SignData.SignSharing _newValue)
	{
		previewedSharing = _newValue;
		IsDirty = true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void ClosePrompt()
	{
		xui.playerUI.CursorController.SetNavigationLockView(null);
		viewComponent.IsVisible = false;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (bindingName == "sharingdescription")
		{
			value = Localization.Get("lblSignSharingDesc" + previewedSharing.ToStringCached());
			return true;
		}
		return base.GetBindingValueInternal(ref value, bindingName);
	}
}
