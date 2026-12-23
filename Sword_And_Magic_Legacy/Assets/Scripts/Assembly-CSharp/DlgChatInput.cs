using System;
using UnityEngine;

public class DlgChatInput : DlgChild
{
	public const int MAX_EMOTION_COUNT = 3;

	public UIInput Input;

	public GameObject SendBtnObj;

	public DlgButton SendBtn;

	public DlgButton CrossSendBtn;

	public UILabel CrossSendCostLabel;

	public DlgButton ItemBtn;

	public DlgButton EmotionBtn;

	public DlgButton VoiceBtn;

	public DlgButton PosBtn;

	public DlgButton LeftTimeBtn;

	public DlgButton UnifiedBtn;

	public DlgButton FoldBtn;

	public DlgButton RedPacketBtn;

	public DlgButton ChatSkinBtn;

	public UILabel LeftTimeLabel;

	public GameObject BtnGroup;

	private DlgChatNormal mDlgChat;

	private int mLastSendLeftTime = -1;

	private static string msLastInputContent;

	private static UEEditInput mEditInput;

	private bool _DisplayBtns;

	public bool isRecording { get; private set; }

	public override void OnInit()
	{
		base.OnInit();
		mDlgChat = base.ParentPanel as DlgChatNormal;
		SendBtn.SetOnClickCallback(SendBtnOnClick);
		CrossSendBtn.SetOnClickCallback(CrossSendBtnOnClick);
		ItemBtn.SetOnClickCallback(ItemBtnOnClick);
		UnifiedBtn.SetOnClickCallback(ToggleDisplayBtns);
		FoldBtn.SetOnClickCallback(ToggleDisplayBtns);
		RedPacketBtn.SetOnClickCallback(OpenRedPacketDlg);
		ChatSkinBtn.SetOnClickCallback(OpenChatSkinDlg);
		EmotionBtn.SetOnClickCallback(EmotionBtnOnClick);
		if (BtnGroup != null)
		{
			BtnGroup.SetActive(false);
		}
		if (VoiceBtn != null)
		{
			VoiceBtn.SetOnPressDownCallback(OnPressDownVoiceBtn);
			VoiceBtn.SetOnPressUpCallback(OnPressUpVoiceBtn);
		}
		if (PosBtn != null)
		{
			PosBtn.SetOnClickCallback(PosBtnOnClick);
		}
		if (LeftTimeBtn != null)
		{
			LeftTimeBtn.SetOnClickCallback(LeftSecondBtnOnClick);
		}
		isRecording = false;
		if (mEditInput == null)
		{
			mEditInput = new UEEditInput(Input);
		}
		else
		{
			mEditInput.SetInput(Input);
		}
		if (!string.IsNullOrEmpty(msLastInputContent))
		{
			Input.value = msLastInputContent;
			Input.UpdateLabel();
		}
		if (CrossSendCostLabel != null && UEGlobal.GetChatMan() != null)
		{
			CrossSendCostLabel.text = UEGlobal.GetChatMan().GetCrossChatCostCash().ToString();
		}
	}

	private void LeftSecondBtnOnClick()
	{
		throw new NotImplementedException();
	}

	private void PosBtnOnClick()
	{
		if (UEGlobal.GetChatMan() != null)
		{
			if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
			{
				UEGlobal.GetChatMan().AddHomeInstanceCoord();
			}
			else
			{
				UEGlobal.GetChatMan().AddPlayerCoord();
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (UEGlobal.GetChatMan() == null)
		{
			return;
		}
		int sendLeftTime = UEGlobal.GetChatMan().GetSendLeftTime();
		if (LeftTimeLabel != null && mLastSendLeftTime != sendLeftTime)
		{
			mLastSendLeftTime = sendLeftTime;
			LeftTimeLabel.text = UIUtility.TimeToString2(sendLeftTime);
		}
		if (sendLeftTime > 0)
		{
			if (LeftTimeBtn != null)
			{
				LeftTimeBtn.Show(true);
				LeftTimeBtn.SetEnable(false);
			}
			if (VoiceBtn != null)
			{
				VoiceBtn.Show(false);
			}
			if (SendBtnObj != null)
			{
				SendBtnObj.SetActive(false);
			}
			return;
		}
		if (LeftTimeBtn != null)
		{
			LeftTimeBtn.Show(false);
		}
		if (mEditInput == null)
		{
			return;
		}
		if (VoiceBtn != null)
		{
			VoiceBtn.Show(mEditInput.IsEmpty() && UEDistrictConf.IsOpenYunvaVoice());
		}
		if (SendBtnObj != null)
		{
			SendBtnObj.SetActive(!mEditInput.IsEmpty());
		}
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (chatMan != null)
		{
			if (CrossSendBtn != null)
			{
				CrossSendBtn.Show(chatMan.GetCurUserChannel() == USER_CHANNEL_TYPE.CROSS);
			}
			if (SendBtn != null)
			{
				SendBtn.Show(chatMan.GetCurUserChannel() != USER_CHANNEL_TYPE.CROSS);
			}
		}
	}

	public bool AddEmotionInfo(string emotion, out int emotionCount)
	{
		emotionCount = mEditInput.GetItemCount(UEEditItemType.Emotion);
		if (string.IsNullOrEmpty(emotion))
		{
			return false;
		}
		if (emotionCount < 3)
		{
			UEEmotionItem uEEmotionItem = new UEEmotionItem();
			uEEmotionItem.Name = emotion;
			mEditInput.AddItem(uEEmotionItem);
			emotionCount++;
			return true;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_THREE_EMOTION_ONLY"));
		return false;
	}

	public void AddIvtrItemInfo(UEIvtrItem item, int slot, IVTR_TYPE ivtrType)
	{
		if (item != null)
		{
			if (mEditInput.GetAllLinkItemCount() < 1)
			{
				string strName;
				string color;
				UEChatMan.TransformItemColorName(item, out strName, out color);
				UELinkIvtrItem uELinkIvtrItem = new UELinkIvtrItem();
				uELinkIvtrItem.Name = strName;
				uELinkIvtrItem.Color = color;
				uELinkIvtrItem.SetItemInfo(ivtrType, slot);
				uELinkIvtrItem.CreateContent();
				AddLinkItem(uELinkIvtrItem);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_ONE_ITEM_ONLY"));
			}
		}
	}

	public void AddInstanceCoord(Vector3 moveDest, int instantId, int line = -1)
	{
		if (mEditInput.GetAllLinkItemCount() < 1)
		{
			UELinkCoordBase item = UELinkCoordBase.CreateLinkItem(UEEditItemType.InputCoord, moveDest, instantId, line);
			AddLinkItem(item);
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_ONE_ITEM_ONLY"));
		}
	}

	public void AddHomeInstanceCoord(Vector3 moveDest, int instantId, int line = -1)
	{
		if (mEditInput.GetAllLinkItemCount() < 1)
		{
			UELinkCoordBase item = UELinkCoordBase.CreateLinkItem(UEEditItemType.HomeInputCoord, moveDest, instantId, line);
			AddLinkItem(item);
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_ONE_ITEM_ONLY"));
		}
	}

	public void AddLinkItem(UEEditItemBase item)
	{
		if (item != null)
		{
			mEditInput.AddItem(item);
			FocusInput(true);
		}
	}

	public void FocusInput(bool isFocus)
	{
		mEditInput.SetFocus(isFocus);
	}

	private void SendChatMsg()
	{
		UEChatMan chatMan = UEGlobal.GetChatMan();
		if (chatMan == null)
		{
			Show(false);
			return;
		}
		UEGlobal.GetUIMan().CloseDialog<DlgChatEmotion>();
		if (chatMan.GetCurUserChannel() == USER_CHANNEL_TYPE.LEAGUE)
		{
			if (UEGlobal.GetHostLeague() == null)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_NOT_IN_LEAGUE"));
				return;
			}
		}
		else if (chatMan.GetCurUserChannel() == USER_CHANNEL_TYPE.TEAM && UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Team == null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_NOT_IN_TEAM"));
			return;
		}
		string text = string.Empty;
		string linkText = mEditInput.GetLinkText(ref text);
		if (string.IsNullOrEmpty(linkText))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_MSG_EMPTY"));
			return;
		}
		if (UEGlobal.GetClientSpecialConf() != null)
		{
			int chatMaxCharCount = UEChatMan.GetChatMaxCharCount(chatMan.GetCurUserChannel());
			if (text.Length > chatMaxCharCount)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("CHAT_MSG_TOO_LONG"), chatMaxCharCount));
				return;
			}
		}
		int num = -1;
		int num2 = -1;
		if (mEditInput.GetItemCount(UEEditItemType.IvtrItem) > 0)
		{
			string text2 = linkText;
			UELinkIvtrItem uELinkIvtrItem = (UELinkIvtrItem)UEEditItemBase.Unserialize(text2);
			if (uELinkIvtrItem != null)
			{
				num = (int)uELinkIvtrItem.type;
				num2 = uELinkIvtrItem.slot;
			}
			else
			{
				num = -1;
			}
		}
		DlgChatNormal dlgChatNormal = base.ParentPanel as DlgChatNormal;
		if (!(dlgChatNormal != null))
		{
			return;
		}
		UENetDef.ChatChannel curSpeakChannel = UEGlobal.GetChatMan().GetCurSpeakChannel();
		if (!chatMan.CheckChatChannel(curSpeakChannel))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_CHANNEL_ERRO"));
		}
		else if (dlgChatNormal.IsFriendChat)
		{
			if (UEGlobal.GetFriendMan() != null)
			{
				UEGlobal.GetFriendMan().AddRecentlyChatFriend(dlgChatNormal.Friend.id);
			}
			UEGlobal.GetChatMan().SendPrivateMsg(linkText, dlgChatNormal.Friend.id, num, num2);
			UEIvtrItem item = null;
			UEIvtrItem packItem = UEGlobal.GetPackItem((IVTR_TYPE)num, num2);
			if (packItem != null)
			{
				item = packItem.Clone();
			}
			UEGlobal.AddFriendChatMessage(linkText, MsgOrientation.OUT, dlgChatNormal.Friend.id, false, 0, item, -1L);
			UEGlobal.GetChatMan().RebuildFriendChatContent(dlgChatNormal.Friend.id);
			ClearInput();
		}
		else if (UEGlobal.GetChatMan().CanSendWorldMsg())
		{
			UEGlobal.GetChatMan().SendMsg(linkText, UEGlobal.GetChatMan().GetCurSpeakChannel(), num, num2);
		}
	}

	private void CrossSendBtnOnClick()
	{
		if (UEGlobal.GetHostTreasure() != null && UEGlobal.GetChatMan() != null)
		{
			long unbindcost = 0L;
			if (UEGlobal.GetHostTreasure().CheckCash(UEGlobal.GetChatMan().GetCrossChatCostCash(), ref unbindcost, false, true))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("CHAT_CROSS_COST_CASH"), UEGlobal.GetChatMan().GetCrossChatCostCash()), string.Empty, CallbackCrossSend);
			}
		}
	}

	private void CallbackCrossSend(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			SendChatMsg();
		}
	}

	private void SendBtnOnClick()
	{
		SendChatMsg();
	}

	public void ClearInput()
	{
		if (mEditInput != null)
		{
			mEditInput.Clear();
		}
		msLastInputContent = null;
	}

	public static void ClearInputInfo()
	{
		if (mEditInput != null)
		{
			mEditInput.Clear();
		}
		msLastInputContent = null;
	}

	private void ItemBtnOnClick()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgChatEmotion>();
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgInventory dlgInventory = UEGlobal.GetUIMan().OpenDialog<DlgInventory>();
		if (dlgInventory != null)
		{
			dlgInventory.SelectFrom = DlgInventory.SelectItemFrom.Chatting;
		}
	}

	private void EmotionBtnOnClick()
	{
		DlgChatEmotion dialog = UEGlobal.GetUIMan().GetDialog<DlgChatEmotion>();
		if (dialog != null && dialog.IsShow())
		{
			dialog.Close();
		}
		else
		{
			dialog = UEGlobal.GetUIMan().OpenDialog<DlgChatEmotion>();
		}
	}

	private void OnPressDownVoiceBtn()
	{
		if (UEGlobal.GetChatMan() == null)
		{
			return;
		}
		USER_CHANNEL_TYPE curUserChannel = UEGlobal.GetChatMan().GetCurUserChannel();
		if (curUserChannel == USER_CHANNEL_TYPE.LEAGUE && UEGlobal.GetHostLeague() == null)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_NOT_IN_LEAGUE"));
			return;
		}
		switch (curUserChannel)
		{
		case USER_CHANNEL_TYPE.TEAM:
			if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().Team == null)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_NOT_IN_TEAM"));
				return;
			}
			break;
		case USER_CHANNEL_TYPE.CROSS:
		{
			if (UEGlobal.GetHostTreasure() == null)
			{
				return;
			}
			long unbindcost = 0L;
			if (!UEGlobal.GetHostTreasure().CheckCash(UEGlobal.GetChatMan().GetCrossChatCostCash(), ref unbindcost, false, true))
			{
				return;
			}
			break;
		}
		}
		UENetDef.ChatChannel curSpeakChannel = UEGlobal.GetChatMan().GetCurSpeakChannel();
		if (!UEGlobal.GetChatMan().CheckChatChannel(curSpeakChannel))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("CHAT_CHANNEL_ERRO"));
		}
		else
		{
			if (!UEGlobal.GetChatMan().CanSendWorldMsg())
			{
				return;
			}
			if (!isRecording)
			{
				if (YunvaMan._instance.StartAudioRecord(RecrodOverCallBack))
				{
					isRecording = true;
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("VOICE_CANT_DO"));
			}
		}
	}

	private void OnPressUpVoiceBtn(bool isOnBtn)
	{
		if (isRecording)
		{
			if (isOnBtn)
			{
				YunvaMan._instance.StopAudioRecord(RecrodOverCallBack);
			}
			else
			{
				YunvaMan._instance.StopAudioRecord(null);
			}
			isRecording = false;
		}
		else
		{
			YunvaMan._instance.StopAudioRecord(null);
		}
	}

	private void OpenRedPacketDlg()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgRedPacketMain>();
		}
	}

	private void OpenChatSkinDlg()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			UEGlobal.GetUIMan().OpenDialog<DlgChatSkin>();
		}
	}

	public void StopRecording()
	{
		if (isRecording)
		{
			YunvaMan._instance.StopAudioRecord(null);
			isRecording = false;
		}
	}

	private void RecrodOverCallBack(bool isSuccess, uint duration, string filePath)
	{
		if (UEGlobal.GetChatMan() != null && UEGlobal.GetChatMan().GetCurSpeakChannel() == UENetDef.ChatChannel.CROSS)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("CHAT_CROSS_COST_CASH"), UEGlobal.GetChatMan().GetCrossChatCostCash()), string.Empty, (DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3) =>
			{
				if (whichBtn == DlgMsgBox.MB_BUTTON.OK && UEGlobal.GetHostTreasure() != null)
				{
					long unbindcost = 0L;
					if (UEGlobal.GetHostTreasure().CheckCash(UEGlobal.GetChatMan().GetCrossChatCostCash(), ref unbindcost, false, true))
					{
						YunvaMan.RecordOverCallBack(isSuccess, duration, filePath, false);
					}
				}
			});
		}
		else
		{
			YunvaMan.RecordOverCallBack(isSuccess, duration, filePath, false);
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		StopRecording();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (Input != null)
		{
			msLastInputContent = Input.value;
		}
	}

	private void ToggleDisplayBtns()
	{
		_DisplayBtns = !_DisplayBtns;
		if (!_DisplayBtns)
		{
			if (BtnGroup != null)
			{
				BtnGroup.SetActive(false);
			}
			if (UnifiedBtn != null && FoldBtn != null)
			{
				UnifiedBtn.gameObject.SetActive(true);
				FoldBtn.gameObject.SetActive(false);
			}
		}
		else
		{
			if (BtnGroup != null)
			{
				BtnGroup.SetActive(true);
			}
			if (UnifiedBtn != null && FoldBtn != null)
			{
				UnifiedBtn.gameObject.SetActive(false);
				FoldBtn.gameObject.SetActive(true);
			}
		}
	}
}
