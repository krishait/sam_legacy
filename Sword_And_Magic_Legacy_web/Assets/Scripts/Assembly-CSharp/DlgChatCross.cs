using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgChatCross : DlgChild
{
	public UISprite background;

	public DlgBgRichLabel bgRichLabel;

	public Vector3 fromPos;

	public float gap = 2f;

	public float time = 3f;

	public DlgVoiceItem dlgVoiceItem;

	public DlgButton openCrossBtn;

	public int tweenGroupID = 1;

	public GameObject tweenNode;

	private Vector3 mToPos;

	private float mStartTime;

	private float mPassTime;

	private bool mIsRunning;

	private Queue<ChatMsg> mMsgs = new Queue<ChatMsg>();

	private ChatMsg mCurMsg;

	public override void OnInit()
	{
		base.OnInit();
		if (dlgVoiceItem != null)
		{
			dlgVoiceItem.SetOnClickCallback(OnClickVoiceItem);
			dlgVoiceItem.Show(false);
		}
		if (openCrossBtn != null)
		{
			openCrossBtn.SetOnClickCallback(OpenCrossBtnOnClick);
		}
		ShowBackground(mIsRunning);
	}

	private void OpenCrossBtnOnClick()
	{
		DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
		if (dlgChatMain != null)
		{
			dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.CROSS);
		}
	}

	protected void OnClickVoiceItem()
	{
		UELogMan.LogError("click audio cell!  " + (mCurMsg != null) + (mCurMsg.voiceItem != null));
		if (mCurMsg != null && mCurMsg.voiceItem != null)
		{
			mCurMsg.voiceItem.HandleClickVoiceItem();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mIsRunning)
		{
			mPassTime = Time.realtimeSinceStartup - mStartTime;
			float num = Mathf.InverseLerp(0f, time, mPassTime);
			num = TrimNum(num, 0f, 1f);
			SetPos(Vector3.Lerp(fromPos, mToPos, num));
			if (num == 1f)
			{
				EndRun();
			}
		}
		else if (mMsgs.Count > 0)
		{
			mCurMsg = mMsgs.Dequeue();
			if (mCurMsg.voiceItem != null)
			{
				if (dlgVoiceItem != null)
				{
					dlgVoiceItem.Show();
				}
				if (dlgVoiceItem != null && mCurMsg != null)
				{
					dlgVoiceItem.Init(mCurMsg.voiceItem);
				}
			}
			else if (dlgVoiceItem != null)
			{
				dlgVoiceItem.Hide();
			}
			if (bgRichLabel != null)
			{
				if (mCurMsg.voiceItem != null)
				{
					bgRichLabel.SetText(UEChatMan.GetChannelMsgWithColor(mCurMsg.channel, UEChatMan.GetChannelName(mCurMsg.channel)) + mCurMsg.GetShowPlayerName() + ((!string.IsNullOrEmpty(mCurMsg.GetShowPlayerName())) ? ":" : string.Empty));
				}
				else
				{
					bgRichLabel.SetText(UEChatMan.GetChannelMsgWithColor(mCurMsg.channel, UEChatMan.GetChannelName(mCurMsg.channel)) + mCurMsg.GetShowPlayerName() + ((!string.IsNullOrEmpty(mCurMsg.GetShowPlayerName())) ? (":" + UEChatMan.GetChannelMsgWithColor(mCurMsg.channel, mCurMsg.msg)) : string.Empty));
				}
			}
			StartRun();
		}
		else
		{
			EndRun();
		}
	}

	private void StartRun()
	{
		mStartTime = Time.realtimeSinceStartup;
		if (bgRichLabel != null)
		{
			mToPos = fromPos - new Vector3((float)(bgRichLabel.Width + background.width) + gap, 0f, 0f);
		}
		SetPos(fromPos);
		mIsRunning = true;
		ShowBackground(true);
		if (tweenNode != null)
		{
			UEUITools.PlayTween(tweenNode, tweenGroupID);
		}
	}

	public void EndRun()
	{
		mIsRunning = false;
		SetPos(mToPos);
		ShowBackground(false);
		mCurMsg = null;
	}

	private void SetPos(Vector3 pos)
	{
		if (bgRichLabel != null)
		{
			bgRichLabel.transform.localPosition = pos;
		}
	}

	public void AddRunMessage(ChatMsg info)
	{
		if (mMsgs != null)
		{
			mMsgs.Enqueue(info);
		}
	}

	private float TrimNum(float num, float min, float max)
	{
		if (num < min)
		{
			return min;
		}
		if (num > max)
		{
			return max;
		}
		return num;
	}

	private void ShowBackground(bool isShow)
	{
		if (background != null)
		{
			background.gameObject.SetActive(isShow);
		}
	}
}
