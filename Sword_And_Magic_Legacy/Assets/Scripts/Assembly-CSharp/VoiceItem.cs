using UEEngine;

public class VoiceItem
{
	public enum VoiceState
	{
		NONE = 0,
		NORMAL = 1,
		PRE_UPLOADING = 2,
		UPLOADING = 3,
		UPLOAD_FAIL = 4,
		DOWNLOADING = 5,
		DOWNLOAD_FAIL = 6,
		PLAYING = 7,
		NEW_MSG = 8,
		LAST_FRIEND_CHAT = 9
	}

	public string filePath;

	public string url;

	public uint duration;

	public VoiceState state;

	public UECounter playCnt = new UECounter();

	public UECounter downloadCnt = new UECounter();

	public UECounter uploadCnt = new UECounter();

	private ChatMsg owner;

	public VoiceItem(ChatMsg parent)
	{
		owner = parent;
		downloadCnt.period = 30000u;
		uploadCnt.period = 30000u;
	}

	public ChatMsg GetOwner()
	{
		return owner;
	}

	public void UploadCallBack(YunvaMan.ResultData data)
	{
		if (data.isSuccess)
		{
			url = data.url;
			UESpecialLogMan.LogError("UEChatMan.UploadCallBack url=" + data.url);
			state = VoiceState.NORMAL;
			if (owner == null)
			{
				return;
			}
			UELinkVoice uELinkVoice = UEEditItemBase.CreateItem(UEEditItemType.Voice) as UELinkVoice;
			if (uELinkVoice == null)
			{
				return;
			}
			UELogMan.LogMsg("yunva upload callback, url = " + url);
			uELinkVoice.filePath = url;
			uELinkVoice.duration = duration;
			uELinkVoice.CreateContent();
			string text = uELinkVoice.GetText();
			UEChatMan chatMan = UEGlobal.GetChatMan();
			if (chatMan != null)
			{
				if (chatMan.IsFriendMsg(owner.playerID, owner))
				{
					chatMan.SendPrivateMsg(text, owner.playerID, -1, -1);
				}
				else
				{
					chatMan.SendMsg(text, owner.channel, -1, -1);
				}
			}
		}
		else
		{
			state = VoiceState.UPLOAD_FAIL;
		}
	}

	public void DownloadCallBack(YunvaMan.ResultData data)
	{
		UELogMan.LogError("down load call back , issuccess " + data.isSuccess + " url " + data.url + " file path " + data.filePath);
		if (data.isSuccess)
		{
			state = VoiceState.NORMAL;
			filePath = data.filePath;
			YunvaMan._instance.AddPlayQueue(this);
		}
		else
		{
			state = VoiceState.DOWNLOAD_FAIL;
		}
	}

	public void HandleClickVoiceItem()
	{
		switch (state)
		{
		case VoiceState.DOWNLOAD_FAIL:
		case VoiceState.NEW_MSG:
		case VoiceState.LAST_FRIEND_CHAT:
			YunvaMan._instance.DownloadVoice(this);
			break;
		case VoiceState.NORMAL:
			YunvaMan._instance.PlayVoice(this);
			break;
		case VoiceState.PLAYING:
			YunvaMan._instance.StopPlayVoice();
			state = VoiceState.NORMAL;
			break;
		case VoiceState.UPLOAD_FAIL:
			YunvaMan._instance.UploadVoice(this);
			break;
		}
		UELogMan.LogError("click audio cell! state = " + state);
	}
}
