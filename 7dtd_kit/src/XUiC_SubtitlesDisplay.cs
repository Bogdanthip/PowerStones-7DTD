using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public class XUiC_SubtitlesDisplay : XUiController
{
	[PublicizedFrom(EAccessModifier.Private)]
	public const float MinDuration = 3f;

	[PublicizedFrom(EAccessModifier.Private)]
	public const float DurationAdd = 1f;

	[PublicizedFrom(EAccessModifier.Private)]
	public const int LabelPadding = 28;

	[XuiBindComponent("lblSpeaker", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Label speakerLabel;

	[XuiBindComponent("lblSubtitle", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Label subtitlesLabel;

	[PublicizedFrom(EAccessModifier.Private)]
	public float openTime;

	[PublicizedFrom(EAccessModifier.Private)]
	public float duration;

	[PublicizedFrom(EAccessModifier.Private)]
	public int targetHeight = 64;

	[PublicizedFrom(EAccessModifier.Private)]
	public bool pendingUpdate;

	[PublicizedFrom(EAccessModifier.Private)]
	public string pendingText = "";

	[PublicizedFrom(EAccessModifier.Private)]
	public NGUIText.Alignment alignment = NGUIText.Alignment.Left;

	[PublicizedFrom(EAccessModifier.Private)]
	public static bool isDisplaying;

	[PublicizedFrom(EAccessModifier.Private)]
	public static NGUIWindowManager _playerNguiWindowManager;

	public static NGUIWindowManager PlayerNguiWindowManager
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (_playerNguiWindowManager == null)
			{
				LocalPlayerUI uIForPrimaryPlayer = LocalPlayerUI.GetUIForPrimaryPlayer();
				if (uIForPrimaryPlayer != null)
				{
					_playerNguiWindowManager = uIForPrimaryPlayer.nguiWindowManager;
				}
			}
			return _playerNguiWindowManager;
		}
	}

	public static bool IsDisplaying
	{
		get
		{
			return isDisplaying;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			isDisplaying = value;
			if ((bool)PlayerNguiWindowManager)
			{
				GameManager.Instance.SetToolTipPause(PlayerNguiWindowManager, value);
			}
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void setSubtitle(string _speaker, string _content, float _duration, bool _centerAlign)
	{
		speakerLabel.Text = _speaker;
		subtitlesLabel.Text = _content;
		alignment = ((!_centerAlign) ? NGUIText.Alignment.Left : NGUIText.Alignment.Center);
		subtitlesLabel.Alignment = alignment;
		openTime = Time.time;
		duration = _duration;
		IsDisplaying = true;
	}

	public override void Update(float _dt)
	{
		base.Update(_dt);
		subtitlesLabel.Alignment = alignment;
		subtitlesLabel.Size = new Vector2i(610, subtitlesLabel.Size.y);
		if (Time.time - openTime >= duration)
		{
			xui.playerUI.windowManager.Close(windowGroup);
			IsDisplaying = false;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		IsDisplaying = false;
	}

	public static void DisplaySubtitle(XUi _xui, string _speakerText, string _contentText, float _duration = 3f, bool _centerAlign = false)
	{
		XUiC_SubtitlesDisplay instance = getInstance(_xui);
		if (instance != null)
		{
			_xui.playerUI.windowManager.Open(instance.windowGroup, _bModal: false);
			instance.setSubtitle(_speakerText, _contentText, Mathf.Max(_duration, 3f) + 1f, _centerAlign);
			if (PlayerNguiWindowManager != null)
			{
				GameManager.Instance.ClearCurrentTooltip(PlayerNguiWindowManager);
			}
		}
	}

	public static void Close(XUi _xui)
	{
		XUiC_SubtitlesDisplay instance = getInstance(_xui);
		if (instance != null)
		{
			_xui.playerUI.windowManager.Close(instance.windowGroup);
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static XUiC_SubtitlesDisplay getInstance(XUi _xui)
	{
		return _xui.GetChildByType<XUiC_SubtitlesDisplay>();
	}
}
