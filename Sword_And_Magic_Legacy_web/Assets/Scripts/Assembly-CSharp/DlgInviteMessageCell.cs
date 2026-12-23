using UnityEngine;

public class DlgInviteMessageCell : DlgChild
{
	public DlgButton OkBtn;

	public DlgButton CancelBtn;

	public UILabel Label;

	public UILabel TweenLabel;

	public UEMessageCenterMan.MessageDelegate CallBack;

	private float mCurrentTime;

	private const float TOTAL_TIME = 10f;

	private const float ACCEPT_TIME = 5f;

	private UEMessageCenterMan.UEMessageProperty mProperty;

	public override void OnInit()
	{
		base.OnInit();
		if (OkBtn != null)
		{
			OkBtn.SetOnClickCallback(OnOkClickHandler);
		}
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(OnCancelHandler);
		}
	}

	private void OnOkClickHandler()
	{
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter != null)
		{
			messageCenter.ClickProperty(mProperty);
		}
		Hide();
		Clear();
	}

	private void OnCancelHandler()
	{
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter != null)
		{
			messageCenter.ClickProperty(mProperty, false);
		}
		Hide();
		Clear();
	}

	public void Clear()
	{
		CallBack = null;
		mProperty.clear();
		DlgInviteMessage dialog = UEGlobal.GetUIMan().GetDialog<DlgInviteMessage>();
		if (dialog != null)
		{
			dialog.CheckClose();
		}
	}

	public void ShowMessage(UEMessageCenterMan.UEMessageProperty property)
	{
		if (Label != null)
		{
			Label.text = property.Str;
		}
		if (TweenLabel != null)
		{
			TweenLabel.text = property.Str;
		}
		CallBack = null;
		CallBack = property.CallBack;
		mCurrentTime = 0f;
		mProperty = property;
		Show();
	}

	public override void OnShow()
	{
		base.OnShow();
		UEUITools.PlayTween(base.gameObject, 1);
	}

	protected override void Tick()
	{
		base.Tick();
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter == null)
		{
			return;
		}
		if (!messageCenter.HaveInviteProperty(mProperty.sid))
		{
			Hide();
			Clear();
			return;
		}
		mCurrentTime += Time.deltaTime;
		if (!(mCurrentTime >= 5f))
		{
			return;
		}
		UEMessageCenterMan.InviteInfo inviteInfo = mProperty.obj as UEMessageCenterMan.InviteInfo;
		if (inviteInfo != null)
		{
			if (inviteInfo.InvType == UEMessageCenterMan.InviteType.FriendInvite)
			{
				if (UEGlobal.GetConfig().GameSet.friendInvited)
				{
					mCurrentTime = 0f;
					OnOkClickHandler();
					return;
				}
			}
			else if ((inviteInfo.InvType == UEMessageCenterMan.InviteType.TeamInvite || inviteInfo.InvType == UEMessageCenterMan.InviteType.TeamApply || inviteInfo.InvType == UEMessageCenterMan.InviteType.TeamInviteSuggest) && UEGlobal.GetConfig().GameSet.teamInvited)
			{
				mCurrentTime = 0f;
				OnOkClickHandler();
				return;
			}
		}
		if (mCurrentTime >= 10f)
		{
			mCurrentTime = 0f;
			AddToMessageBall();
		}
	}

	public void AddToMessageBall()
	{
		if (!mProperty.isNull())
		{
			DlgInviteMessage dlgInviteMessage = base.ParentPanel as DlgInviteMessage;
			if (dlgInviteMessage != null)
			{
				dlgInviteMessage.FlyToMessageBall();
			}
		}
	}
}
