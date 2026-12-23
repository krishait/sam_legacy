using System.Collections.Generic;
using UnityEngine;

public class DlgInviteMessage : DlgPanel
{
	public DlgInviteMessageCell _cell1;

	public DlgInviteMessageCell _cell2;

	public GameObject EffectNode;

	public string EffectPath = "Effect&UI&Prefabs&UI_JingYanHuoDe";

	public float FlyTime = 0.5f;

	private bool effectFly;

	private float beginTime;

	public override void OnInit()
	{
		base.OnInit();
		if (_cell1 != null)
		{
			_cell1.OnInit();
			_cell1.Hide();
		}
		if (_cell2 != null)
		{
			_cell2.OnInit();
			_cell2.Hide();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		effectFly = false;
	}

	public void AddMessage(UEMessageCenterMan.UEMessageProperty property)
	{
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter == null)
		{
			return;
		}
		List<UEMessageCenterMan.UEMessageProperty> invitePropertyList = messageCenter.InvitePropertyList;
		if (invitePropertyList.Count <= 2)
		{
			if (property.Type == UEMessageCenterMan.MessageType.Invite)
			{
				if (!_cell1.IsShow())
				{
					_cell1.ShowMessage(property);
					_cell1.Show();
				}
				else if (!_cell2.IsShow())
				{
					_cell2.ShowMessage(property);
					_cell2.Show();
				}
			}
		}
		else if (!effectFly)
		{
			FlyToMessageBall();
		}
	}

	public void FlyToMessageBall()
	{
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter == null)
		{
			return;
		}
		if (messageCenter.ContainType(UEMessageCenterMan.MessageType.Invite))
		{
			Close();
			return;
		}
		_cell1.Hide();
		_cell2.Hide();
		if (UEGlobal.GetUIMan() != null && EffectNode != null && !effectFly)
		{
			effectFly = true;
			UEGlobal.AddUIEffect(EffectPath, EffectNode.transform, EffectLoadback);
		}
	}

	private void EffectLoadback(UIEffect effect)
	{
		DlgMessageCenter dlgMessageCenter = UEGlobal.GetUIMan().OpenDialog<DlgMessageCenter>();
		if (dlgMessageCenter != null)
		{
			beginTime = UETimeUtil.GetMilliSecond();
			Vector3 position = EffectNode.transform.position;
			Vector3 nextBallPos = dlgMessageCenter.GetNextBallPos();
			Vector3 vector = nextBallPos - position;
			UEUITools.MoveOnRandomBezier(v3: new Vector3(0.5f * vector.x + position.x, position.y, 0f), v4: new Vector3(nextBallPos.x, position.y + 0.5f * vector.y, 0f), obj: EffectNode, fromPos: position, toPos: nextBallPos, flyTime: FlyTime);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter == null)
		{
			return;
		}
		if (effectFly)
		{
			float num = (float)UETimeUtil.GetMilliSecond() - beginTime;
			if (num >= FlyTime * 1000f)
			{
				effectFly = false;
				UEGlobal.GetUIMan().ReleaseEffect(EffectPath);
				List<UEMessageCenterMan.UEMessageProperty> invitePropertyList = messageCenter.InvitePropertyList;
				if (invitePropertyList != null && invitePropertyList.Count > 0)
				{
					messageCenter.AddMessageBall(invitePropertyList[0]);
				}
				Close();
			}
		}
		else
		{
			CheckClose();
		}
	}

	public void CheckClose()
	{
		if (!_cell1.IsShow() && !_cell2.IsShow())
		{
			Close();
		}
	}
}
