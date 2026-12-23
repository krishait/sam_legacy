using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEDialogMan
{
	public List<UETalkParam> talkList = new List<UETalkParam>();

	private DlgFSDialog fsDialogUI;

	private DlgNoticeDialog noticeDialogUI;

	private DlgNormalDialog normalDialogUI;

	private string curAudioPath;

	public bool ShowTalk(uint talkStartTID, UETalkType dialogType, string dialogMsg = "")
	{
		UETalkParam uETalkParam = new UETalkParam();
		uETalkParam.talkType = dialogType;
		uETalkParam.curDialog.dialogTID = talkStartTID;
		uETalkParam.curDialog.dialogState = UEDialogParam.DialogShowState.NOT_SHOW;
		uETalkParam.curDialog.dialogMsg = dialogMsg;
		DATA_TYPE dt;
		uETalkParam.curDialog.dialogTem = UEGlobal.GetDataMan().GetData(talkStartTID, ID_SPACE.ID_SPACE_TALK, out dt) as TALK_PROC;
		if (uETalkParam.curDialog.dialogTem == null)
		{
			UELogMan.LogError("template cann't be found!");
			return false;
		}
		uETalkParam.curDialog.cnt.period = uETalkParam.curDialog.dialogTem.delayTime;
		uETalkParam.isFirst = true;
		talkList.Add(uETalkParam);
		return true;
	}

	public void Tick(uint delTime)
	{
		if (talkList.Count <= 0)
		{
			return;
		}
		UETalkParam uETalkParam = talkList[0];
		if (uETalkParam != null)
		{
			UEDialogParam curDialog = uETalkParam.curDialog;
			if (curDialog == null || curDialog.dialogTem == null)
			{
				UELogMan.LogError("dialog inner error!");
				DoThingsWhenTalkEnd(uETalkParam);
				return;
			}
			switch (curDialog.dialogState)
			{
			case UEDialogParam.DialogShowState.NOT_SHOW:
				if (!curDialog.cnt.IncCounter(delTime))
				{
					break;
				}
				if (curDialog != null)
				{
					UEHostUser hostUser = UEGlobal.GetHostUser();
					if (hostUser != null)
					{
						hostUser.HelpHintMan.OnHelpEvent(9, (int)curDialog.dialogTID);
					}
				}
				curDialog.cnt.period = curDialog.dialogTem.showTime;
				curDialog.cnt.Reset();
				curDialog.dialogState = UEDialogParam.DialogShowState.SHOW;
				RefreshDialog(curDialog, uETalkParam.isFirst);
				if (curDialog.dialogTem.audioPath != 0)
				{
					if (!string.IsNullOrEmpty(curAudioPath))
					{
						UEEngineRoot.SoundMan.StopSound(curAudioPath, UE_SOUND_TYPE.SOUND_QUEST);
					}
					curAudioPath = UEGlobal.GetDataMan().GetPathByID(curDialog.dialogTem.audioPath);
					if (!string.IsNullOrEmpty(curAudioPath))
					{
						UEEngineRoot.SoundMan.PlaySoundByType(curAudioPath, UE_SOUND_TYPE.SOUND_QUEST, Vector3.zero);
					}
				}
				if (uETalkParam.isFirst)
				{
					uETalkParam.isFirst = false;
				}
				break;
			case UEDialogParam.DialogShowState.SHOW:
				if (curDialog.cnt.IncCounter(delTime))
				{
					curDialog.dialogState = UEDialogParam.DialogShowState.FINISHED;
				}
				break;
			}
			if (curDialog.dialogState != UEDialogParam.DialogShowState.FINISHED)
			{
				return;
			}
			DisableDialog(curDialog);
			if (curDialog != null)
			{
				UEHostUser hostUser2 = UEGlobal.GetHostUser();
				if (hostUser2 != null)
				{
					hostUser2.HelpHintMan.OnHelpEvent(6, (int)curDialog.dialogTID);
				}
			}
			if (curDialog.dialogTem.nextDialogID < 1)
			{
				DoThingsWhenTalkEnd(uETalkParam);
				return;
			}
			UEDialogParam uEDialogParam = new UEDialogParam();
			uEDialogParam.dialogTID = curDialog.dialogTem.nextDialogID;
			uEDialogParam.dialogState = UEDialogParam.DialogShowState.NOT_SHOW;
			DATA_TYPE dt;
			uEDialogParam.dialogTem = UEGlobal.GetDataMan().GetData(uEDialogParam.dialogTID, ID_SPACE.ID_SPACE_TALK, out dt) as TALK_PROC;
			if (uEDialogParam.dialogTem == null)
			{
				UELogMan.LogError("template cann't be found!");
				DoThingsWhenTalkEnd(uETalkParam);
			}
			else
			{
				uEDialogParam.cnt.period = uEDialogParam.dialogTem.delayTime;
				uETalkParam.curDialog = uEDialogParam;
			}
		}
		else
		{
			talkList.Remove(uETalkParam);
		}
	}

	private void RefreshDialog(UEDialogParam dialog, bool isFirst)
	{
		switch (dialog.dialogTem.type)
		{
		case TALK_PROC.TalkType.FULL_SCREEN:
		{
			if (fsDialogUI == null)
			{
				fsDialogUI = UEGlobal.GetUIMan().OpenDialog<DlgFSDialog>();
			}
			if (fsDialogUI != null)
			{
				if (!fsDialogUI.IsShowInHierarchy())
				{
					fsDialogUI.Show();
				}
				fsDialogUI.ShowDialog(dialog.dialogTem, isFirst);
			}
			UECamera uECamera = UEEngineRoot.UECamera;
			if (uECamera != null)
			{
				uECamera.OnlyLookTerAndBlds();
			}
			break;
		}
		case TALK_PROC.TalkType.NORMAL:
			if (normalDialogUI == null)
			{
				normalDialogUI = UEGlobal.GetUIMan().OpenDialog<DlgNormalDialog>();
			}
			if (normalDialogUI != null)
			{
				normalDialogUI.SetInvisible(true);
				normalDialogUI.ShowDialog(dialog.dialogTem);
			}
			break;
		case TALK_PROC.TalkType.NOTICE_TEXT:
			if (noticeDialogUI == null)
			{
				noticeDialogUI = UEGlobal.GetUIMan().OpenDialog<DlgNoticeDialog>();
			}
			if (noticeDialogUI != null)
			{
				noticeDialogUI.ShowDialog(dialog.GetMsg());
				noticeDialogUI.SetInvisible(true);
			}
			break;
		case TALK_PROC.TalkType.NOTICE_NEW:
			if (noticeDialogUI == null)
			{
				noticeDialogUI = UEGlobal.GetUIMan().OpenDialog<DlgNoticeDialog>();
			}
			if (noticeDialogUI != null)
			{
				noticeDialogUI.ShowDialogNew(dialog.GetMsg());
				noticeDialogUI.SetInvisible(true);
			}
			break;
		}
	}

	private void DisableDialog(UEDialogParam dialog)
	{
		switch (dialog.dialogTem.type)
		{
		case TALK_PROC.TalkType.FULL_SCREEN:
			if (!IsNextDialogShowTypeSame(TALK_PROC.TalkType.FULL_SCREEN))
			{
				if (fsDialogUI != null)
				{
					fsDialogUI.Hide();
				}
				UECamera uECamera = UEEngineRoot.UECamera;
				if (uECamera != null)
				{
					uECamera.ResetCamLayers();
				}
			}
			break;
		case TALK_PROC.TalkType.NORMAL:
			if (!IsNextDialogShowTypeSame(TALK_PROC.TalkType.NORMAL) && normalDialogUI != null)
			{
				normalDialogUI.SetInvisible(false);
				normalDialogUI.Close();
			}
			break;
		case TALK_PROC.TalkType.NOTICE_TEXT:
			if (!IsNextDialogShowTypeSame(TALK_PROC.TalkType.NOTICE_TEXT) && noticeDialogUI != null)
			{
				noticeDialogUI.SetInvisible(false);
			}
			break;
		case TALK_PROC.TalkType.NOTICE_NEW:
			if (!IsNextDialogShowTypeSame(TALK_PROC.TalkType.NOTICE_NEW) && noticeDialogUI != null)
			{
				noticeDialogUI.SetInvisible(false);
			}
			break;
		}
	}

	private bool IsNextDialogShowTypeSame(TALK_PROC.TalkType type)
	{
		if (talkList.Count < 1)
		{
			return false;
		}
		if (talkList[0].curDialog.dialogTem.nextDialogID != 0)
		{
			DATA_TYPE dt;
			TALK_PROC tALK_PROC = UEGlobal.GetDataMan().GetData(talkList[0].curDialog.dialogTem.nextDialogID, ID_SPACE.ID_SPACE_TALK, out dt) as TALK_PROC;
			if (tALK_PROC != null && tALK_PROC.type == type)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private void DoThingsWhenTalkEnd(UETalkParam talk)
	{
		if (talk != null)
		{
			UETalkType talkType = talk.talkType;
			if (talkType == UETalkType.TASK_FINISH || talkType == UETalkType.TASK_SUB_TARGET_FINISH)
			{
				UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
				if (hostTaskMan != null)
				{
					hostTaskMan.canRefreshTaskUI = true;
				}
			}
		}
		talkList.Remove(talk);
		if (talkList.Count < 1)
		{
			if (fsDialogUI != null)
			{
				fsDialogUI.Close();
			}
			if (noticeDialogUI != null)
			{
				noticeDialogUI.SetInvisible(false);
			}
			if (normalDialogUI != null)
			{
				normalDialogUI.SetInvisible(false);
				normalDialogUI.Close();
			}
		}
	}

	public void EndTalk(uint dialogTID)
	{
		if (talkList.Count < 1)
		{
			return;
		}
		UETalkParam uETalkParam = talkList[0];
		if (uETalkParam == null || uETalkParam.curDialog == null || uETalkParam.curDialog.dialogTem == null || uETalkParam.curDialog.dialogTem.id_talk != dialogTID)
		{
			return;
		}
		DisableDialog(uETalkParam.curDialog);
		if (uETalkParam.curDialog != null)
		{
			UEHostUser hostUser = UEGlobal.GetHostUser();
			hostUser.HelpHintMan.OnHelpEvent(6, (int)uETalkParam.curDialog.dialogTID);
		}
		if (uETalkParam.curDialog.dialogTem.nextDialogID < 1)
		{
			DoThingsWhenTalkEnd(uETalkParam);
			return;
		}
		TALK_PROC tALK_PROC = uETalkParam.curDialog.dialogTem;
		TALK_PROC tALK_PROC2 = uETalkParam.curDialog.dialogTem;
		do
		{
			DATA_TYPE dt;
			tALK_PROC = UEGlobal.GetDataMan().GetData(tALK_PROC.nextDialogID, ID_SPACE.ID_SPACE_TALK, out dt) as TALK_PROC;
			if (tALK_PROC != null)
			{
				tALK_PROC2 = tALK_PROC;
			}
		}
		while (tALK_PROC != null);
		if (tALK_PROC2 != null)
		{
			UEHostUser hostUser2 = UEGlobal.GetHostUser();
			hostUser2.HelpHintMan.OnHelpEvent(6, (int)tALK_PROC2.id_talk);
		}
		DoThingsWhenTalkEnd(uETalkParam);
	}

	public void ClickDialog(uint dialogTID)
	{
		if (talkList.Count >= 1)
		{
			UETalkParam uETalkParam = talkList[0];
			if (uETalkParam != null && uETalkParam.curDialog != null && uETalkParam.curDialog.dialogTem != null && uETalkParam.curDialog.dialogTem.id_talk == dialogTID)
			{
				uETalkParam.curDialog.dialogState = UEDialogParam.DialogShowState.FINISHED;
			}
		}
	}

	public void OnJumpToInstance()
	{
		if (noticeDialogUI != null)
		{
			noticeDialogUI.Close();
		}
		if (normalDialogUI != null)
		{
			normalDialogUI.Close();
		}
		if (talkList != null)
		{
			List<UETalkParam> list = new List<UETalkParam>();
			for (int i = 0; i < talkList.Count; i++)
			{
				UETalkParam uETalkParam = talkList[i];
				if (uETalkParam != null && uETalkParam.curDialog.dialogTem != null && uETalkParam.curDialog.dialogTem.type == TALK_PROC.TalkType.FULL_SCREEN)
				{
					list.Add(uETalkParam);
				}
			}
			talkList.Clear();
			talkList = list;
		}
		if (!string.IsNullOrEmpty(curAudioPath) && (talkList == null || talkList.Count < 1 || talkList[0].curDialog.dialogTem == null || string.IsNullOrEmpty(UEGlobal.GetDataMan().GetPathByID(talkList[0].curDialog.dialogTem.audioPath)) || !curAudioPath.Equals(UEGlobal.GetDataMan().GetPathByID(talkList[0].curDialog.dialogTem.audioPath))))
		{
			UEEngineRoot.SoundMan.StopSound(curAudioPath, UE_SOUND_TYPE.SOUND_QUEST);
			curAudioPath = null;
		}
	}
}
