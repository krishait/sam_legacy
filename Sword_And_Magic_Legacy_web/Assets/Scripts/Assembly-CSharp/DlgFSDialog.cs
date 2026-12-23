using System.Collections.Generic;

public class DlgFSDialog : DlgPanel
{
	public List<string> emotionNames;

	public DlgBgRichLabel content2;

	public DlgFSViewPort viewPort;

	public UILabel content;

	public UILabel talkerNameLeft;

	public UILabel talkerNameRight;

	public UIPlayTween enter;

	public UIPlayTween[] tweenLeft;

	public UIPlayTween[] tweenRight;

	public DlgButton _endTalkBtn;

	private TALK_PROC curDialogTemplate;

	public override void OnInit()
	{
		base.OnInit();
		enter.Play(true);
		_endTalkBtn.SetOnClickCallback(EndTalkCallBack);
	}

	private void EndTalkCallBack()
	{
		UEDialogMan dialogMan = UEGlobal.GetDialogMan();
		if (dialogMan != null && curDialogTemplate != null)
		{
			dialogMan.EndTalk(curDialogTemplate.id_talk);
		}
	}

	public void ShowDialog(TALK_PROC dialog, bool isFirst)
	{
		if (dialog == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.IsAutoMoving())
		{
			hostPlayer.FSM.StopAutoMove(true);
		}
		UERobot robot = UEGlobal.GetRobot();
		if (robot != null && robot.IsRunning())
		{
			robot.SetRun(false);
		}
		if (dialog.modelDir == TALK_PROC.ModelDirType.LEFT)
		{
			talkerNameLeft.transform.parent.gameObject.SetActive(true);
			talkerNameRight.transform.parent.gameObject.SetActive(false);
			talkerNameLeft.text = UIUtility.ParseText(UEGlobal.GetDataMan().GetTalkTextByID(dialog.text_name));
		}
		else
		{
			talkerNameLeft.transform.parent.gameObject.SetActive(false);
			talkerNameRight.transform.parent.gameObject.SetActive(true);
			talkerNameRight.text = UIUtility.ParseText(UEGlobal.GetDataMan().GetTalkTextByID(dialog.text_name));
		}
		if (content2 != null)
		{
			string text = UIUtility.ParseText(UEGlobal.GetDataMan().GetTalkTextByID(dialog.text));
			string text2 = ChangeToRichText(text);
			content2.SetText(text2);
		}
		if (isFirst)
		{
			DATA_TYPE dt;
			TALK_PROC tALK_PROC = UEGlobal.GetDataMan().GetData(dialog.nextDialogID, ID_SPACE.ID_SPACE_TALK, out dt) as TALK_PROC;
			if (tALK_PROC != null && tALK_PROC.modelDir != dialog.modelDir)
			{
				viewPort.LoadModel(tALK_PROC.modelID, tALK_PROC.modelDir);
			}
		}
		viewPort.LoadModel(dialog.modelID, dialog.modelDir);
		curDialogTemplate = dialog;
	}

	private void OnClickDialog()
	{
		UEDialogMan dialogMan = UEGlobal.GetDialogMan();
		if (dialogMan != null && curDialogTemplate != null)
		{
			dialogMan.ClickDialog(curDialogTemplate.id_talk);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		SetLayer(DlgCamLayer.UI_2D_Top);
	}

	private string ChangeToRichText(string text)
	{
		string text2 = text;
		if (emotionNames != null)
		{
			for (int i = 0; i < emotionNames.Count; i++)
			{
				if (!string.IsNullOrEmpty(emotionNames[i]))
				{
					string text3 = GetText(emotionNames[i]);
					if (!string.IsNullOrEmpty(text3) && text2.Contains(text3))
					{
						string linkText = GetLinkText(emotionNames[i]);
						text2 = text2.Replace(text3, linkText);
					}
				}
			}
		}
		return text2;
	}

	private string GetText(string inputstr)
	{
		if (inputstr != null)
		{
			return string.Format("[{0}]", inputstr);
		}
		return null;
	}

	private string GetLinkText(string inputstr)
	{
		return "*#img=" + inputstr + "#*";
	}
}
