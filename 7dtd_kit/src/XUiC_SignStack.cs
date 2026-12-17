using System;
using InControl;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

[UnityEngine.Scripting.Preserve]
public class XUiC_SignStack : XUiC_SelectableEntry
{
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOver;

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 currentColor;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite highlightOverlay;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite background;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Texture signMaterial;

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 libraryColor;

	public SignData signData;

	public string libraryName;

	public Action<XUiC_SignStack> OnBecameSelected;

	[PublicizedFrom(EAccessModifier.Private)]
	public GlobalSignId signId;

	[XuiXmlAttribute("select_color", false)]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public Color32 SelectColor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	[XuiXmlAttribute("background_color", false)]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public Color32 BackgroundColor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = new Color32(96, 96, 96, byte.MaxValue);

	[XuiXmlAttribute("highlight_color", false)]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public Color32 HighlightColor
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = new Color32(222, 206, 163, byte.MaxValue);

	[XuiXmlAttribute("lib_marker_color_default", false)]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public Color32 LibraryMarkerColorDefault
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[XuiXmlAttribute("lib_marker_color_own", false)]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public Color32 LibraryMarkerColorOwn
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[XuiXmlAttribute("lib_marker_color_allies", false)]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public Color32 LibraryMarkerColorAllies
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[XuiXmlAttribute("lib_marker_color_prefab", false)]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public Color32 LibraryMarkerColorPrefab
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	[XuiXmlAttribute("lib_marker_color_all_prefabs", false)]
	[field: PublicizedFrom(EAccessModifier.Private)]
	public Color32 LibraryMarkerColorAllPrefabs
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	public SignData SignData => signData;

	public string LibraryName => libraryName;

	public GlobalSignId SignId
	{
		get
		{
			return signId;
		}
		set
		{
			if (signId != value)
			{
				signId = value;
				IsDirty = true;
				if (!signId.IsValid)
				{
					SetItemNameText("");
					libraryColor = BackgroundColor;
				}
				else
				{
					libraryName = SignDataManager.GetLibraryNiceName(signId);
					if (!SignDataManager.Instance.TryGetSignData(signId, out signData))
					{
						SetItemNameText("");
						libraryColor = BackgroundColor;
						Log.Error("Failed to retrieve sign data for global id: '" + signId.ToString() + "'.");
					}
					else
					{
						SetItemNameText(signData.name + " (" + libraryName + ")");
						libraryColor = GetLibraryMarkerColor(signId.libraryId);
					}
				}
			}
			signMaterial.IsVisible = signId.IsValid;
			ViewComponent.Enabled = signId.IsValid;
			SetColor(libraryColor);
			RefreshBindings();
		}
	}

	public XUiC_SignStack()
	{
		IsDirty = true;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 GetLibraryMarkerColor(string libraryId)
	{
		if (libraryId == "[D]")
		{
			return LibraryMarkerColorDefault;
		}
		if (libraryId == "[U]" || libraryId == PlatformManager.InternalLocalUserIdentifier.CombinedString)
		{
			return LibraryMarkerColorOwn;
		}
		if (SignDataManager.IsPlayerLibraryId(libraryId))
		{
			return LibraryMarkerColorAllies;
		}
		if (!(libraryId == GetCurrentPrefabName()))
		{
			return LibraryMarkerColorAllPrefabs;
		}
		return LibraryMarkerColorPrefab;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static string GetCurrentPrefabName()
	{
		if (PrefabEditModeManager.Instance.IsActive())
		{
			return PrefabEditModeManager.Instance.LoadedPrefab.FileNameNoExtension;
		}
		return GameManager.Instance.World?.GetPrimaryPlayer()?.prefab?.location.FileNameNoExtension;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SelectedChanged(bool isSelected)
	{
		if (isSelected)
		{
			SetColor(SelectColor);
			OnBecameSelected?.Invoke(this);
		}
		else
		{
			SetColor(libraryColor);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void SetColor(Color32 color)
	{
		background.Color = color;
	}

	public override void Init()
	{
		base.Init();
		highlightOverlay = GetChildById("highlightOverlay").ViewComponent as XUiV_Sprite;
		background = GetChildById("background").ViewComponent as XUiV_Sprite;
		signMaterial = GetChildById("signMaterial").ViewComponent as XUiV_Texture;
		signMaterial.CreateMaterial("Game/SignTech/UI");
		XUiV_Texture xUiV_Texture = signMaterial;
		xUiV_Texture.OnRenderTexture = (UIDrawCall.OnRenderCallback)Delegate.Combine(xUiV_Texture.OnRenderTexture, new UIDrawCall.OnRenderCallback(OnWillRender));
		signMaterial.Texture = Texture2D.whiteTexture;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void OnWillRender(Material mat)
	{
		SignDataManager.Instance.TryApplyRenderingData(signId, 1f, mat);
	}

	public override void Update(float _dt)
	{
		base.Update(_dt);
		PlayerActionsGUI gUIActions = xui.playerUI.playerInput.GUIActions;
		if (WindowGroup.isShowing)
		{
			CursorControllerAbs cursorController = xui.playerUI.CursorController;
			_ = (Vector3)cursorController.GetScreenPosition();
			bool mouseButtonUp = cursorController.GetMouseButtonUp(UICamera.MouseButton.LeftButton);
			cursorController.GetMouseButtonDown(UICamera.MouseButton.LeftButton);
			cursorController.GetMouseButton(UICamera.MouseButton.LeftButton);
			cursorController.GetMouseButtonUp(UICamera.MouseButton.RightButton);
			cursorController.GetMouseButtonDown(UICamera.MouseButton.RightButton);
			cursorController.GetMouseButton(UICamera.MouseButton.RightButton);
			if (isOver && ViewComponent.UiTransformIsHovered && ViewComponent.EventOnPress)
			{
				if (gUIActions.LastInputType == BindingSourceType.DeviceBindingSource)
				{
					if (gUIActions.Submit.WasReleased)
					{
						_ = signId;
						IsSelected = true;
					}
				}
				else if (mouseButtonUp)
				{
					_ = signId;
					IsSelected = true;
				}
			}
			else
			{
				currentColor = libraryColor;
				if (highlightOverlay != null)
				{
					highlightOverlay.Color = BackgroundColor;
				}
				if (!IsSelected)
				{
					background.Color = currentColor;
				}
				if (isOver)
				{
					isOver = false;
				}
			}
		}
		if (IsDirty)
		{
			IsDirty = false;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void SetItemNameText(string name)
	{
		XUiView xUiView = viewComponent;
		_ = signId;
		xUiView.ToolTip = name;
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		isOver = _isOver;
		if (!IsSelected)
		{
			if (_isOver)
			{
				background.Color = HighlightColor;
			}
			else
			{
				background.Color = libraryColor;
			}
		}
		base.OnHovered(_isOver);
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		return base.GetBindingValueInternal(ref value, bindingName);
	}
}
