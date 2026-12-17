using UnityEngine;

public class XUiV_ScrollBar : XUiView
{
	[PublicizedFrom(EAccessModifier.Private)]
	public UIScrollBar scrollBar;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite thumb;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite border;

	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite background;

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 thumbColorHover;

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 thumbColorActive;

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 thumbColorInactive;

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 borderColorActive;

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 borderColorInactive;

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 backgroundColorActive;

	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 backgroundColorInactive;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool barRequired;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool thumbHovered;

	[PublicizedFrom(EAccessModifier.Private)]
	public float onOpenValue;

	[PublicizedFrom(EAccessModifier.Private)]
	public int openFrame;

	public override UIRect UiRect
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return null;
		}
	}

	public UIScrollBar ScrollBar => scrollBar;

	[XuiXmlAttribute("thumb_color_hover", false)]
	public Color32 ThumbColorHover
	{
		get
		{
			return thumbColorHover;
		}
		set
		{
			if (!thumbColorHover.ColorEquals(value))
			{
				thumbColorHover = value;
				SetDirty();
			}
		}
	}

	[XuiXmlAttribute("thumb_color_active", false)]
	public Color32 ThumbColorActive
	{
		get
		{
			return thumbColorActive;
		}
		set
		{
			if (!thumbColorActive.ColorEquals(value))
			{
				thumbColorActive = value;
				SetDirty();
			}
		}
	}

	[XuiXmlAttribute("thumb_color_inactive", false)]
	public Color32 ThumbColorInactive
	{
		get
		{
			return thumbColorInactive;
		}
		set
		{
			if (!thumbColorInactive.ColorEquals(value))
			{
				thumbColorInactive = value;
				SetDirty();
			}
		}
	}

	[XuiXmlAttribute("border_color_active", false)]
	public Color32 BorderColorActive
	{
		get
		{
			return borderColorActive;
		}
		set
		{
			if (!borderColorActive.ColorEquals(value))
			{
				borderColorActive = value;
				SetDirty();
			}
		}
	}

	[XuiXmlAttribute("border_color_inactive", false)]
	public Color32 BorderColorInactive
	{
		get
		{
			return borderColorInactive;
		}
		set
		{
			if (!borderColorInactive.ColorEquals(value))
			{
				borderColorInactive = value;
				SetDirty();
			}
		}
	}

	[XuiXmlAttribute("background_color_active", false)]
	public Color32 BackgroundColorActive
	{
		get
		{
			return backgroundColorActive;
		}
		set
		{
			if (!backgroundColorActive.ColorEquals(value))
			{
				backgroundColorActive = value;
				SetDirty();
			}
		}
	}

	[XuiXmlAttribute("background_color_inactive", false)]
	public Color32 BackgroundColorInactive
	{
		get
		{
			return backgroundColorInactive;
		}
		set
		{
			if (!backgroundColorInactive.ColorEquals(value))
			{
				backgroundColorInactive = value;
				SetDirty();
			}
		}
	}

	public float ScrollPosition
	{
		get
		{
			return scrollBar.value;
		}
		set
		{
			scrollBar.value = value;
			SetDirty();
		}
	}

	public override Vector3[] WorldCorners
	{
		get
		{
			if (border == null)
			{
				return thumb?.WorldCorners;
			}
			return border.WorldCorners;
		}
	}

	public bool BarRequired
	{
		get
		{
			return barRequired;
		}
		set
		{
			if (barRequired != value)
			{
				barRequired = value;
				SetDirty();
			}
		}
	}

	public bool ThumbHovered
	{
		get
		{
			return thumbHovered;
		}
		set
		{
			if (thumbHovered != value)
			{
				thumbHovered = value;
				SetDirty();
			}
		}
	}

	public XUiV_ScrollBar(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		base.createComponents(_go);
		_go.AddComponent<UIScrollBar>();
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		scrollBar = uiTransform.gameObject.GetComponent<UIScrollBar>();
		scrollBar.value = 0f;
	}

	public override void InitView()
	{
		base.InitView();
		if (!Controller.TryGetChildView<XUiV_Sprite>("scrollbarthumb", out thumb))
		{
			Log.Error("[XUi] XUiV_ScrollBar without child sprite 'scrollbarthumb'. Hierarchy: " + GetXuiHierarchy());
			return;
		}
		if (!thumb.HasAnyEvent)
		{
			Log.Error("[XUi] XUiV_ScrollBar child sprite 'scrollbarthumb' has no events enabled. Hierarchy: " + GetXuiHierarchy());
			return;
		}
		if (Controller.TryGetChildView<XUiV_Sprite>("scrollbarborder", out border) && !border.HasAnyEvent)
		{
			Log.Out("[XUi] XUiV_ScrollBar child sprite 'scrollbarborder' has no events enabled. Hierarchy: " + GetXuiHierarchy());
		}
		thumb.Controller.OnHover += onHovered;
		if (border != null)
		{
			border.Controller.OnHover += onHovered;
		}
		Controller.TryGetChildView<XUiV_Sprite>("scrollbarbackground", out background);
		SetDirty();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void onHovered(XUiController _sender, bool _isOver)
	{
		ThumbHovered = _isOver;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		onOpenValue = scrollBar.value;
		openFrame = Time.frameCount;
	}

	public override void OnVisibilityChanged(bool _visibleInScene)
	{
		base.OnVisibilityChanged(_visibleInScene);
		if (_visibleInScene)
		{
			onOpenValue = scrollBar.value;
			openFrame = Time.frameCount;
		}
	}

	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (Time.frameCount <= openFrame + 1)
		{
			float value = scrollBar.value;
			if (!Mathf.Approximately(onOpenValue, value))
			{
				scrollBar.value = onOpenValue;
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		refreshBoxCollider();
		updateScrollColors();
		base.updateData();
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void updateScrollColors()
	{
		XUiV_Sprite xUiV_Sprite = thumb;
		Color32 color;
		if (BarRequired)
		{
			color = (ThumbHovered ? thumbColorHover : thumbColorActive);
		}
		else
		{
			color = thumbColorInactive;
		}
		xUiV_Sprite.Color = color;
		if (border != null)
		{
			border.Color = (BarRequired ? borderColorActive : borderColorInactive);
		}
		if (background != null)
		{
			background.Color = (BarRequired ? backgroundColorActive : backgroundColorInactive);
		}
	}

	public void Connect(XUiEvent_OnScrollEventHandler _onScrolled, EventDelegate.Callback scrollbarChanged)
	{
		EventDelegate.Add(scrollBar.onChange, scrollbarChanged);
		scrollBar.foregroundWidget = thumb.Sprite;
		thumb.Controller.OnScroll += _onScrolled;
		if (border != null)
		{
			scrollBar.backgroundWidget = border.Sprite;
			border.Controller.OnScroll += _onScrolled;
		}
	}
}
