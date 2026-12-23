using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using TranslateResponseDate;
using UEEngine;
using UnityEngine;
using UnityEngine.Networking;

public class DlgChatOutputCell : DlgFitContentScrollCell
{
	[Serializable]
	public class ChannelColor
	{
		public UENetDef.ChatChannel channel;

		public string color;
	}

	[Serializable]
	public class ChatBackground
	{
		[Serializable]
		public class BgInfo
		{
			public string BgName;

			public Color BgColor;
		}

		public UISprite BgSprite;

		public BgInfo BgInfoNormal;

		public BgInfo[] BgInfos;
	}

	private class TranslateRequest
	{
		private static Dictionary<string, string> District_Langcode_Dict_;

		public static string StringToSend(string TextToTranslate)
		{
			string text = "en";
			if (District_Langcode_Dict_ != null && District_Langcode_Dict_.TryGetValue(Application.systemLanguage.ToString(), out string lang))
			{
				text = lang;
			}
			string pattern = "\\[url=[\\w\\W]*\\[\\/url\\]|\\*#img=[\\w\\W]*#\\*";
			return JSONstringToSend(Regex.Split(TextToTranslate, pattern), text);
		}

		private static string JSONstringToSend(string[] TextToTranslate, string dstLanguageCode)
		{
			var payload = new Dictionary<string, object>
			{
				{ "q", TextToTranslate },
				{ "target", dstLanguageCode }
			};
			return JsonConvert.SerializeObject(payload);
		}

		public static string[] parseJsonResult(string jsonResponse)
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(jsonResponse))
			{
				object obj = JsonConvert.DeserializeObject(jsonResponse, typeof(AllData_));
				if (obj is AllData_)
				{
					foreach (translateInfo_ translation in (obj as AllData_).data.translations)
					{
						list.Add(translation.translatedText);
					}
				}
			}
			return list.ToArray();
		}

		static TranslateRequest()
		{
			District_Langcode_Dict_ = new Dictionary<string, string>
			{
				{ "Arabic", "ar" },
				{ "Estonian", "et" },
				{ "Basque", "eu" },
				{ "Belarusian", "be" },
				{ "Bulgarian", "bg" },
				{ "Icelandic", "is" },
				{ "Polish", "pl" },
				{ "Danish", "da" },
				{ "German", "de" },
				{ "Russian", "ru" },
				{ "French", "fr" },
				{ "Finnish", "fi" },
				{ "Korean", "ko" },
				{ "Dutch", "nl" },
				{ "Catalan", "ca" },
				{ "Chinese Simplified", "zh" },
				{ "ChineseSimplified", "zh" },
				{ "Czech", "cs" },
				{ "Latvian", "lv" },
				{ "Lithuanian", "lt" },
				{ "Romanian", "ro" },
				{ "Afrikaans", "af" },
				{ "Norwegian", "no" },
				{ "Portuguese", "pt" },
				{ "Japanese", "ja" },
				{ "Swedish", "sv" },
				{ "Slovak", "sk" },
				{ "Slovenian", "sl" },
				{ "Thai", "th" },
				{ "Turkish", "tr" },
				{ "Unknown", "en" },
				{ "Ukrainian", "uk" },
				{ "Spanish", "es" },
				{ "Hebrew", "iw" },
				{ "Greek", "el" },
				{ "Hungarian", "hu" },
				{ "Italian", "it" },
				{ "Indonesian", "hi" },
				{ "English", "en" },
				{ "Vietnamese", "vi" },
				{ "Chinese Traditional", "zh-TW" },
				{ "ChineseTraditional", "zh-TW" },
				{ "Chinese", "zh" }
			};
		}
	}

	public DlgBgLabel BgLabelSelf;

	public DlgVoiceItem VoiceItemSelf;

	public UILabel NameSelf;

	public DlgContainer RootSelf;

	public DlgBgLabel BgLabelOther;

	public DlgVoiceItem VoiceItemOther;

	public UILabel NameOther;

	public GameObject WorldMarkObj;

	public DlgContainer RootOther;

	public LinkLabelClick LinkClickSelf;

	public LinkLabelClick LinkClickOther;

	public DlgButton SendFlowerBtn;

	public const string SystemBroadCastBgSpriteName = "Chat_friendtalk_manyline";

	public ChatBackground SelfBgSetting;

	public ChatBackground OtherBgSetting;

	public UILabel SelfVipLabel;

	public UISprite SelfVipIcon;

	public UILabel OtherVipLabel;

	public UISprite OtherVipIcon;

	public string[] VipIconNames;

	public UILabel SelfTimeLabel;

	public UILabel OtherTimeLabel;

	protected ChatMsg mMsg;

	protected string mChannelName;

	private static string key = "REMOVED";

	private static string googleTranslateUrl;

	private bool ShowTranslate;

	private string translatedText;

	private bool needRepositon = true;

	public DlgButton translateButton;

	public DlgFitContentScrollView chatScrollView;

	public virtual void Init(ChatMsg msg)
	{
		if (mMsg != null && mMsg == msg)
		{
			return;
		}
		mMsg = msg;
		if (string.IsNullOrEmpty(key))
		{
			StartCoroutine(FetchTranslateApiKey());
		}
		if (translateButton != null)
		{
			translateButton.Show(UEDistrictConf.IsShowChatTranslate());
			translateButton.SetOnClickCallback(toggleMsg);
		}
		if (mMsg != null)
		{
			mChannelName = UEChatMan.GetChannelName(msg.channel);
			RootSelf.Show(msg.isFromSelf);
			RootOther.Show(!msg.isFromSelf);
			if (msg.isFromSelf)
			{
				SetVip(SelfVipLabel, SelfVipIcon);
				SetTimeLabel(SelfTimeLabel);
				if (mMsg.voiceItem != null)
				{
					BgLabelSelf.Hide();
					if (VoiceItemSelf != null)
					{
						VoiceItemSelf.Show();
					}
					SetVoiceItem();
				}
				else
				{
					BgLabelSelf.Show();
					if (VoiceItemSelf != null)
					{
						VoiceItemSelf.Hide();
					}
					SetAnimDeltaTime(BgLabelSelf);
				}
				SetSelfContent();
				if (SendFlowerBtn != null)
				{
					SendFlowerBtn.Show(false);
				}
			}
			else
			{
				SetVip(OtherVipLabel, OtherVipIcon);
				SetTimeLabel(OtherTimeLabel);
				if (mMsg.voiceItem != null)
				{
					BgLabelOther.Hide();
					if (VoiceItemOther != null)
					{
						VoiceItemOther.Show();
					}
					SetVoiceItem();
				}
				else
				{
					BgLabelOther.Show();
					if (VoiceItemOther != null)
					{
						VoiceItemOther.Hide();
					}
					SetAnimDeltaTime(BgLabelOther);
				}
				SetOtherContent();
				if (SendFlowerBtn != null)
				{
					if (UENetDef.IsPlayerID(mMsg.playerID))
					{
						SendFlowerBtn.Show(true);
					}
					else
					{
						SendFlowerBtn.Show(false);
					}
				}
			}
		}
		LinkClickSelf.Init(OnClickLink);
		LinkClickOther.Init(OnClickLink);
		if (VoiceItemSelf != null)
		{
			VoiceItemSelf.SetOnClickCallback(OnClickVoiceItem);
		}
		if (VoiceItemOther != null)
		{
			VoiceItemOther.SetOnClickCallback(OnClickVoiceItem);
		}
		if (SendFlowerBtn != null)
		{
			SendFlowerBtn.SetOnClickCallback(SendFlowerBtnOnClick);
		}
		SetChatSkin();
	}

	private void SetTimeLabel(UILabel timeLabel)
	{
		if (timeLabel != null)
		{
			timeLabel.text = mMsg.GetTimeStr();
		}
	}

	private void SetVip(UILabel VipLabel, UISprite VipIcon)
	{
		if (VipLabel != null)
		{
			if (mMsg.vip > 0)
			{
				VipLabel.text = mMsg.vip.ToString();
			}
			else
			{
				VipLabel.text = string.Empty;
			}
		}
		if (VipIcon != null)
		{
			int num = mMsg.vip - 1;
			if (num >= 0 && num < VipIconNames.Length)
			{
				VipIcon.gameObject.SetActive(true);
				UEUITools.SetSpriteName(VipIcon, VipIconNames[num]);
			}
			else
			{
				VipIcon.gameObject.SetActive(false);
			}
		}
	}

	private void SendFlowerBtnOnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else if (mMsg != null && !mMsg.isFromSelf && UENetDef.IsPlayerID(mMsg.playerID))
		{
			UEGlobal.GetUIMan().OpenDialog<DlgFlowerGive>().SetTarget(mMsg.playerID, mMsg.playerName);
		}
	}

	public override void OnSelected(bool isSelected)
	{
		base.OnSelected(isSelected);
		if (isSelected && !mMsg.isFromSelf && (UEGlobal.GetChatMan() == null || (UEGlobal.GetChatMan().GetCurUserChannel() != USER_CHANNEL_TYPE.FRIEND && UEGlobal.GetChatMan().GetCurUserChannel() != USER_CHANNEL_TYPE.CROSS)) && !UEGlobal.IsServerCentral() && !UEPlayerUtil.IsHostInChaosMazeMap())
		{
			DlgFriendOperation.OperType type = DlgFriendOperation.OperType.None;
			if (UENetDef.IsPlayerID(mMsg.playerID) && !string.IsNullOrEmpty(mMsg.playerName))
			{
				type = DlgFriendOperation.OperType.Normal;
			}
			DlgChatNormal dialog = UEGlobal.GetUIMan().GetDialog<DlgChatNormal>();
			if (dialog != null && mMsg != null)
			{
				dialog.SetFriendOperation(type, mMsg.playerID, mMsg.playerName);
			}
		}
	}

	public void SetVoiceItem()
	{
		if (mMsg == null)
		{
			return;
		}
		if (mMsg.isFromSelf)
		{
			if (VoiceItemSelf != null)
			{
				VoiceItemSelf.Init(mMsg.voiceItem);
			}
		}
		else if (VoiceItemOther != null)
		{
			VoiceItemOther.Init(mMsg.voiceItem);
		}
	}

	protected virtual void SetSelfContent()
	{
		SetSelfContentProxy(mMsg);
	}

	private void SetSelfContentProxy(ChatMsg msg)
	{
		if (NameSelf != null && BgLabelSelf != null)
		{
			BgLabelSelf.SetText(msg.msg);
			NameSelf.text = GetSelfName();
		}
	}

	protected virtual void SetOtherContent()
	{
		SetOtherContentProxy(mMsg);
	}

	private void SetOtherContentProxy(ChatMsg msg)
	{
		if (msg == null)
		{
			return;
		}
		if (SendFlowerBtn != null)
		{
			if (!msg.isFromSelf && UENetDef.IsPlayerID(msg.playerID) && msg.channel != UENetDef.ChatChannel.CROSS)
			{
				SendFlowerBtn.Show(true);
			}
			else
			{
				SendFlowerBtn.Show(false);
			}
		}
		if (!(NameOther != null) || !(BgLabelOther != null))
		{
			return;
		}
		BgLabelOther.SetText(UEChatMan.GetChannelMsgWithColor(msg.channel, msg.msg));
		if (IsFriendChat())
		{
			NameOther.text = ((!string.IsNullOrEmpty(msg.playerName)) ? msg.GetShowPlayerName() : mChannelName);
			ShowOtherIcon(false);
			return;
		}
		string playerCasteName = GetPlayerCasteName();
		if (string.IsNullOrEmpty(playerCasteName))
		{
			playerCasteName = mChannelName;
		}
		NameOther.text = UEChatMan.GetChannelMsgWithColor(msg.channel, playerCasteName) + ((!string.IsNullOrEmpty(msg.playerName)) ? msg.GetShowPlayerName() : string.Empty);
		if (UEGlobal.GetChatMan() != null && UEGlobal.GetChatMan().GetCurUserChannel() == USER_CHANNEL_TYPE.COMPLEX && !UENetDef.IsPlayerID(msg.playerID))
		{
			ShowOtherIcon(true);
		}
		else
		{
			ShowOtherIcon(false);
		}
	}

	private void ShowOtherIcon(bool isShow)
	{
		if (WorldMarkObj != null)
		{
			WorldMarkObj.gameObject.SetActive(isShow);
		}
		if (NameOther != null)
		{
			NameOther.gameObject.SetActive(!isShow);
		}
	}

	protected string GetPlayerCasteName()
	{
		if (UEGlobal.GetChatMan().GetCurUserChannel() == USER_CHANNEL_TYPE.LEAGUE && UENetDef.IsPlayerID(mMsg.playerID) && UEGlobal.GetHostLeague() != null && UEGlobal.GetHostLeague().GetDetail() != null)
		{
			return string.Format(UEGlobal.GetString("CHAT_CASTE"), UEGlobal.GetHostLeague().GetDetail().GetCasteName(mMsg.caste));
		}
		return null;
	}

	protected bool IsFriendChat()
	{
		DlgChatNormal dialog = UEGlobal.GetUIMan().GetDialog<DlgChatNormal>();
		if (dialog != null)
		{
			return dialog.IsFriendChat;
		}
		return false;
	}

	protected virtual string GetSelfName()
	{
		if (mMsg != null)
		{
			return mMsg.GetShowPlayerName(true);
		}
		return string.Empty;
	}

	protected void OnClickVoiceItem()
	{
		UELogMan.LogError("click audio cell!  " + (mMsg != null) + (mMsg.voiceItem != null));
		if (mMsg != null && mMsg.voiceItem != null)
		{
			mMsg.voiceItem.HandleClickVoiceItem();
		}
	}

	protected void OnClickLink(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			OnClickNoLinkArea();
			return;
		}
		UEEditItemBase uEEditItemBase = UEEditItemBase.Unserialize(url, true);
		if (uEEditItemBase != null)
		{
			if (uEEditItemBase.EditType == UEEditItemType.IvtrItem)
			{
				UIUtility.ShowIvtrItemHover(mMsg.item);
			}
			else if (uEEditItemBase.EditType == UEEditItemType.PlayerName)
			{
				OnClickPlayerNameLink();
			}
			else
			{
				uEEditItemBase.DoLink();
			}
		}
	}

	protected virtual void OnClickNoLinkArea()
	{
	}

	protected virtual void OnClickPlayerNameLink()
	{
	}

	protected void SetAnimDeltaTime(DlgBgLabel bgLabel)
	{
		DlgBgRichLabel dlgBgRichLabel = bgLabel as DlgBgRichLabel;
		if (dlgBgRichLabel != null)
		{
			dlgBgRichLabel.SpriteAnimDeltaTime = 0.2f;
		}
	}

	protected string EndColor()
	{
		return "[-]";
	}

	protected override void OnDefaultTweenFinish()
	{
		base.OnDefaultTweenFinish();
		if (BgLabelOther != null)
		{
			BgLabelOther.Hide();
			BgLabelOther.Show();
		}
		if (BgLabelSelf != null)
		{
			BgLabelSelf.Hide();
			BgLabelSelf.Show();
		}
	}

	private void SetChatBg()
	{
		if (mMsg == null)
		{
			return;
		}
		ChatBackground chatBackground = ((!mMsg.isFromSelf) ? OtherBgSetting : SelfBgSetting);
		int rankIndex = UEChatMan.GetRankIndex(mMsg.GetSenderID());
		if (chatBackground != null && chatBackground.BgSprite != null)
		{
			if (chatBackground.BgInfos != null && rankIndex >= 0 && rankIndex < chatBackground.BgInfos.Length && !string.IsNullOrEmpty(chatBackground.BgInfos[rankIndex].BgName))
			{
				UEUITools.SetSpriteName(chatBackground.BgSprite, chatBackground.BgInfos[rankIndex].BgName);
				chatBackground.BgSprite.color = chatBackground.BgInfos[rankIndex].BgColor;
			}
			else if (!string.IsNullOrEmpty(chatBackground.BgInfoNormal.BgName))
			{
				UEUITools.SetSpriteName(chatBackground.BgSprite, chatBackground.BgInfoNormal.BgName);
				chatBackground.BgSprite.color = chatBackground.BgInfoNormal.BgColor;
			}
		}
	}

	private void SetChatSkin()
	{
		if (mMsg == null)
		{
			return;
		}
		if (mMsg.ChatSkin_ID <= 0)
		{
			UEHostUserChatSkin userChatSkin = UEGlobal.GetUserChatSkin();
			if (BgLabelSelf != null && BgLabelSelf._bg != null && userChatSkin != null)
			{
				UEUITools.SetSpriteName(BgLabelSelf._bg as UISprite, "Chat_friendtalk_manyline");
			}
			if (BgLabelOther != null && BgLabelOther._bg != null && userChatSkin != null)
			{
				UEUITools.SetSpriteName(BgLabelOther._bg as UISprite, "Chat_friendtalk_manyline");
			}
			return;
		}
		UEHostUserChatSkin userChatSkin2 = UEGlobal.GetUserChatSkin();
		if (BgLabelSelf != null && BgLabelSelf._bg != null && userChatSkin2 != null)
		{
			CHAT_SKIN_CONFIG config = userChatSkin2.GetConfig(mMsg.ChatSkin_ID);
			if (config != null)
			{
				string iconName = UIUtility.GetIconName((uint)config.skin_path2);
				UEUITools.SetSpriteName(BgLabelSelf._bg as UISprite, iconName);
			}
		}
		if (BgLabelOther != null && BgLabelOther._bg != null && userChatSkin2 != null)
		{
			CHAT_SKIN_CONFIG config2 = userChatSkin2.GetConfig(mMsg.ChatSkin_ID);
			if (config2 != null)
			{
				string iconName2 = UIUtility.GetIconName((uint)config2.skin_path2);
				UEUITools.SetSpriteName(BgLabelOther._bg as UISprite, iconName2);
			}
		}
	}

	private void toggleMsg()
	{
		ShowTranslate = !ShowTranslate;
		if (ShowTranslate)
		{
			translateMsg();
		}
		else
		{
			setOriginText();
		}
	}

	private void translateMsg()
	{
		translateButton.SetGray(true);
		StartCoroutine(TranslateMsg());
	}

	private IEnumerator TranslateMsg()
	{
		if (string.IsNullOrEmpty(key))
		{
			key = "REMOVED";
		}
		string text = TranslateRequest.StringToSend(mMsg.msg);
		if (string.IsNullOrEmpty(text))
		{
			translateButton.SetGray(false);
			yield break;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(text);
		using (UnityWebRequest www = new UnityWebRequest(googleTranslateUrl + key, "POST"))
		{
			www.uploadHandler = new UploadHandlerRaw(bytes);
			www.downloadHandler = new DownloadHandlerBuffer();
			www.SetRequestHeader("Content-Type", "application/json; charset=utf-8");
			www.SetRequestHeader("Accept", "application/json");
			yield return www.SendWebRequest();
			if (www.result != UnityWebRequest.Result.Success)
			{
				string errDetail = www.downloadHandler != null && !string.IsNullOrEmpty(www.downloadHandler.text) ? www.downloadHandler.text : www.error;
				translatedText = "NET_ERROR: " + errDetail;
				UELogMan.LogError("Translate error: " + errDetail);
				setTranslatedText();
				translateButton.SetGray(false);
				yield break;
			}
			string text2 = www.downloadHandler.text;
			if (string.IsNullOrEmpty(text2))
			{
				translatedText = "NET_ERROR: No response from server";
				setTranslatedText();
				translateButton.SetGray(false);
				yield break;
			}
			UEGame game = UEGlobal.GetGame();
			if (game != null && game.HtmlDecodeMap != null)
			{
				foreach (string decodeKey in game.HtmlDecodeMap.GetKeys())
				{
					text2 = text2.Replace(decodeKey, game.HtmlDecodeMap.GetString(decodeKey));
				}
			}
			string[] array = TranslateRequest.parseJsonResult(text2);
			string pattern = "\\[url=[\\w\\W]*\\[\\/url\\]|\\*#img=[\\w\\W]*#\\*";
			MatchCollection matchCollection = Regex.Matches(mMsg.msg, pattern);
			translatedText = string.Empty;
			for (int i = 0; i < array.Length; i++)
			{
				translatedText += array[i];
				if (i < matchCollection.Count)
				{
					translatedText += matchCollection[i].Value;
				}
			}
			setTranslatedText();
			translateButton.SetGray(false);
		}
	}

	private void setTranslatedText()
	{
		ChatMsg chatMsg = new ChatMsg(mMsg);
		chatMsg.msg = translatedText;
		SetSelfContentProxy(chatMsg);
		SetOtherContentProxy(chatMsg);
		needRepositon = true;
	}

	private void setOriginText()
	{
		SetSelfContentProxy(mMsg);
		SetOtherContentProxy(mMsg);
		needRepositon = true;
	}

	protected override void Tick()
	{
		base.Tick();
		if (needRepositon && chatScrollView != null)
		{
			chatScrollView.Reposition();
		}
	}

	static DlgChatOutputCell()
	{
		googleTranslateUrl = "https://translation.googleapis.com/language/translate/v2?key=";
	}

	private IEnumerator FetchTranslateApiKey()
	{
		string pathOrUrl = UEPlatform.SecurityConfig.TranslateKeyPath;
		string[] urls = UEPlatform.ServerChannelManager.GetApiHttpUrls(pathOrUrl);
		string[] domains = UEPlatform.ServerChannelManager.IsAbsoluteHttpUrl(pathOrUrl) ? null : UEPlatform.ServerChannelManager.GetCandidates(UEPlatform.ServerChannelKind.Api);
		string lastError = string.Empty;
		for (int i = 0; i < urls.Length; i++)
		{
			using (UnityWebRequest uwr = UnityWebRequest.Get(urls[i]))
			{
				uwr.timeout = 8;
				yield return uwr.SendWebRequest();
				string text = (uwr.downloadHandler != null && uwr.downloadHandler.text != null) ? uwr.downloadHandler.text.Trim() : string.Empty;
				if (uwr.result == UnityWebRequest.Result.Success && !string.IsNullOrEmpty(text) && !text.StartsWith("<"))
				{
					key = text;
					if (domains != null && i < domains.Length)
					{
						UEPlatform.ServerChannelManager.MarkSuccess(UEPlatform.ServerChannelKind.Api, domains[i]);
					}
					UELogMan.LogMsg("Successfully fetched API key: " + key);
					yield break;
				}
				lastError = uwr.error;
			}
		}
		UELogMan.LogWarning("Using embedded translate API key (fetch result: " + lastError + ")");
	}
}
