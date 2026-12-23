using UnityEngine;

public class DlgVoiceItem : DlgButton
{
	public UILabel _duration;

	public GameObject _redPointObj;

	public GameObject _uploadingObj;

	public GameObject _downloadingObj;

	public GameObject _uploadFailObj;

	public GameObject _downloadFailObj;

	public GameObject _playingObj;

	private VoiceItem _voiceItem;

	private VoiceItem.VoiceState _lastState;

	public void Init(VoiceItem voiceItem)
	{
		if (voiceItem != null)
		{
			_voiceItem = voiceItem;
			_lastState = VoiceItem.VoiceState.NONE;
			Refresh();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		Refresh();
	}

	private void Refresh()
	{
		if (_voiceItem == null || _lastState == _voiceItem.state)
		{
			return;
		}
		string text = _voiceItem.duration.ToString();
		if (_duration != null && !_duration.text.Equals(text))
		{
			_duration.text = text + "\"";
		}
		if (_redPointObj != null)
		{
			_redPointObj.SetActive(false);
		}
		if (_uploadingObj != null)
		{
			_uploadingObj.SetActive(false);
		}
		if (_downloadingObj != null)
		{
			_downloadingObj.SetActive(false);
		}
		if (_uploadFailObj != null)
		{
			_uploadFailObj.SetActive(false);
		}
		if (_downloadFailObj != null)
		{
			_downloadFailObj.SetActive(false);
		}
		if (_playingObj != null)
		{
			_playingObj.SetActive(false);
		}
		switch (_voiceItem.state)
		{
		case VoiceItem.VoiceState.DOWNLOAD_FAIL:
			if (_downloadFailObj != null)
			{
				_downloadFailObj.SetActive(true);
			}
			break;
		case VoiceItem.VoiceState.DOWNLOADING:
			if (_downloadingObj != null)
			{
				_downloadingObj.SetActive(true);
			}
			break;
		case VoiceItem.VoiceState.NEW_MSG:
			if (_redPointObj != null)
			{
				_redPointObj.SetActive(true);
			}
			break;
		case VoiceItem.VoiceState.PLAYING:
			if (_playingObj != null)
			{
				_playingObj.SetActive(true);
			}
			break;
		case VoiceItem.VoiceState.UPLOAD_FAIL:
			if (_uploadFailObj != null)
			{
				_uploadFailObj.SetActive(true);
			}
			break;
		case VoiceItem.VoiceState.PRE_UPLOADING:
		case VoiceItem.VoiceState.UPLOADING:
			if (_uploadingObj != null)
			{
				_uploadingObj.SetActive(true);
			}
			break;
		}
		_lastState = _voiceItem.state;
	}
}
