using GNET;
using GNET.Rpcdata;
using UnityEngine;

public class DlgHomeBoard : DlgPanel
{
	public enum OpenType
	{
		ByHomeInfoBtn = 0,
		ByPushBtn = 1
	}

	public GameObject noMsgObject;

	public DlgScrollView scrollView;

	public GameObject hostGameObj;

	public DlgButton friendBtn;

	public DlgButton worldBtn;

	public DlgButton leagueBtn;

	public DlgButton getGiftBtn;

	public DlgFoldingScrollView dlgFoldingScrollView;

	public int leaveMsgNumLimit = 3;

	private HomeGetVisitorMessage_Re msg;

	private OpenType mType;

	public void Init(OpenType type)
	{
		mType = type;
	}

	public void Refresh(HomeGetVisitorMessage_Re re)
	{
		if (re == null || re.message_vector == null)
		{
			return;
		}
		msg = re;
		if (noMsgObject != null)
		{
			noMsgObject.SetActive(msg.message_vector.Count == 0);
		}
		if (scrollView != null)
		{
			scrollView.Init(msg.message_vector.Count, CellCreate);
			scrollView.UpdateView(0);
		}
		if (friendBtn != null)
		{
			friendBtn.SetOnClickCallback(FriendBtnOnClick);
		}
		if (worldBtn != null)
		{
			worldBtn.SetOnClickCallback(WorldBtnOnClick);
		}
		if (leagueBtn != null)
		{
			leagueBtn.SetOnClickCallback(LeagueBtnOnClick);
		}
		if (getGiftBtn != null)
		{
			getGiftBtn.SetOnClickCallback(GetGiftBtnOnClick);
		}
		bool flag = false;
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			if (homelandMan.IsInHomeInstance() && homelandMan.CurrentHouseOwnerId != UEGlobal.GetHostPlayerID())
			{
				flag = true;
			}
			if (mType == OpenType.ByHomeInfoBtn)
			{
				flag = false;
			}
			DlgHomeBoardGuest dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeBoardGuest>();
			if (dialog != null)
			{
				dialog.Init(DlgHomeBoardGuest.OpenType.Normal, GetHostLeaveMsgNum() >= leaveMsgNumLimit);
				dialog.Show(flag);
			}
			if (hostGameObj != null)
			{
				hostGameObj.SetActive(!flag);
			}
			if (dlgFoldingScrollView != null)
			{
				dlgFoldingScrollView.Init(3, OnCreateScrollCell, OnSelectScrollCell);
				dlgFoldingScrollView.UpdateView();
			}
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlghomeBoardGiftCell dlghomeBoardGiftCell = item as DlghomeBoardGiftCell;
		if (dlghomeBoardGiftCell != null)
		{
			switch (index)
			{
			case 0:
				dlghomeBoardGiftCell.Init(msg.low, HOME_VISIT_CONFIG.GIFT_BAG_TYPE.Low, true);
				break;
			case 1:
				dlghomeBoardGiftCell.Init(msg.middle, HOME_VISIT_CONFIG.GIFT_BAG_TYPE.Middle, true);
				break;
			case 2:
				dlghomeBoardGiftCell.Init(msg.high, HOME_VISIT_CONFIG.GIFT_BAG_TYPE.High, true);
				break;
			}
		}
	}

	public void OnSelectScrollCell(DlgGridCell item, int index)
	{
	}

	private void CellCreate(DlgGridCell cell, int index)
	{
		DlgHomeBoardCell dlgHomeBoardCell = cell as DlgHomeBoardCell;
		if (dlgHomeBoardCell != null && msg != null && msg.message_vector != null && msg.message_vector.Count > index)
		{
			VisitorMessage message = msg.message_vector[index] as VisitorMessage;
			dlgHomeBoardCell.Init(message);
		}
	}

	public void FriendBtnOnClick()
	{
		DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
		if (dlgChatMain != null)
		{
			dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.FRIEND);
		}
	}

	public void WorldBtnOnClick()
	{
		DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
		if (dlgChatMain != null)
		{
			dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.COMPLEX);
		}
		if (UEGlobal.GetChatMan() != null && UEGlobal.GetHomelandMan() != null)
		{
			UEGlobal.GetChatMan().AddHomeInstanceCoord();
		}
	}

	public void LeagueBtnOnClick()
	{
		DlgChatMain dlgChatMain = UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
		if (dlgChatMain != null)
		{
			dlgChatMain.SelectUserChannel(USER_CHANNEL_TYPE.LEAGUE);
		}
		if (UEGlobal.GetChatMan() != null && UEGlobal.GetHomelandMan() != null)
		{
			UEGlobal.GetChatMan().AddHomeInstanceCoord();
		}
	}

	private int GetHostLeaveMsgNum()
	{
		int num = 0;
		if (msg != null && msg.message_vector != null)
		{
			for (int i = 0; i < msg.message_vector.Count; i++)
			{
				VisitorMessage visitorMessage = msg.message_vector[i] as VisitorMessage;
				if (visitorMessage != null && visitorMessage.roleid == UEGlobal.GetHostPlayerID())
				{
					num++;
				}
			}
		}
		return num;
	}

	public void GetGiftBtnOnClick()
	{
		UEC2SCmd.HomeOwnerGetAllGift();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		msg = null;
	}
}
