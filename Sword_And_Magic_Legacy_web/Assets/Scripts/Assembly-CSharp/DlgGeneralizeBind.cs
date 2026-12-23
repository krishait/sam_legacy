using System.Collections.Generic;
using GNET.Rpcdata;
using UEEngine;
using UnityEngine;

public class DlgGeneralizeBind : DlgPanel
{
	public class AwardData
	{
		public int id;

		public int num;
	}

	public UIInput CodeInput;

	public DlgButton GetAwardBtn;

	public GameObject GotAwardRoot;

	public GameObject NotGotAwardRoot;

	public DlgGridView GridView;

	public UISprite HeadIco;

	public UILabel NameLabel;

	public UILabel ProfLabel;

	public UISprite VipIco;

	public DlgButton ViewBtn;

	public DlgButton ChatBtn;

	public DlgButton FriendBtn;

	public DlgButton TeamBtn;

	public UILabel LeftTimeLabel;

	public UILabel LevelLabel;

	private List<AwardData> mAwardList = new List<AwardData>();

	private SpreadMember LeaderData;

	public override void OnInit()
	{
		base.OnInit();
		if (GetAwardBtn != null)
		{
			GetAwardBtn.SetOnClickCallback(GetAward);
		}
		if (ViewBtn != null)
		{
			ViewBtn.SetOnClickCallback(ObserveOnClicked);
		}
		if (ChatBtn != null)
		{
			ChatBtn.SetOnClickCallback(ChatOnClicked);
		}
		if (FriendBtn != null)
		{
			FriendBtn.SetOnClickCallback(FriendOnClicked);
		}
		if (TeamBtn != null)
		{
			TeamBtn.SetOnClickCallback(TeamOnClicked);
		}
		UpdateUI();
	}

	private void GetAward()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (hostPlayerLevel > specialIDConfig.spread_follower_level_max)
		{
			UEGrowthyMan.SendGrowthySocialEvent(GROWTHY_SOCIAL_RSN.TRAINEE_REJECT, string.Empty);
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERALIZE_LEVELLIMIT"));
			return;
		}
		string text = string.Empty;
		if (CodeInput != null)
		{
			text = UEUITools.RemoveNewLine(CodeInput.value);
		}
		UeHostSpread spreadInfo = UEGlobal.GetSpreadInfo();
		if (spreadInfo == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(text))
		{
			UEGrowthyMan.SendGrowthySocialEvent(GROWTHY_SOCIAL_RSN.TRAINEE_REJECT, string.Empty);
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERALIZE_INPUT_NULL"));
			return;
		}
		spreadInfo.BindSpreadCode(text);
		if (GotAwardRoot != null)
		{
			GotAwardRoot.SetActive(true);
		}
		if (NotGotAwardRoot != null)
		{
			GotAwardRoot.SetActive(false);
		}
		spreadInfo.RequestInfo();
	}

	public void UpdateUI()
	{
		UeHostSpread spreadInfo = UEGlobal.GetSpreadInfo();
		if (spreadInfo == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (spreadInfo.mInfo != null && spreadInfo.mInfo.leader != null && spreadInfo.mInfo.leader.roleid != hostPlayer.CID && spreadInfo.mInfo.leader.roleid != 0)
		{
			LeaderData = spreadInfo.mInfo.leader;
			if (GotAwardRoot != null)
			{
				GotAwardRoot.SetActive(true);
			}
			if (NotGotAwardRoot != null)
			{
				NotGotAwardRoot.SetActive(false);
			}
			if (HeadIco != null)
			{
				UEUITools.SetSpriteName(HeadIco, UEPlayerUtil.GetHeadIcon(LeaderData.prof, LeaderData.gender));
			}
			if (NameLabel != null)
			{
				NameLabel.text = LeaderData.name.getString("UNICODE");
			}
			if (ProfLabel != null)
			{
				ProfLabel.text = UEPlayerUtil.GetProfessionName(LeaderData.prof);
			}
			if (LevelLabel != null)
			{
				LevelLabel.text = LeaderData.level.ToString();
			}
			if (VipIco != null)
			{
				if (LeaderData.vip_level <= 0)
				{
					VipIco.gameObject.SetActive(false);
				}
				else
				{
					VipIco.gameObject.SetActive(true);
					VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
					if (vipConfig == null)
					{
						return;
					}
					UEUITools.SetSpriteName(VipIco, UIUtility.GetIconName((uint)vipConfig.level_conf[LeaderData.vip_level].portrait_path));
				}
			}
			UEFriendMan friendMan = UEGlobal.GetFriendMan();
			if (friendMan == null)
			{
				return;
			}
			if (friendMan.isFriend(LeaderData.roleid))
			{
				if (ChatBtn != null)
				{
					ChatBtn.gameObject.SetActive(true);
				}
				if (FriendBtn != null)
				{
					FriendBtn.gameObject.SetActive(false);
				}
			}
			else
			{
				if (ChatBtn != null)
				{
					ChatBtn.gameObject.SetActive(false);
				}
				if (FriendBtn != null)
				{
					FriendBtn.gameObject.SetActive(true);
				}
			}
			int val = LeaderData.timeout - UEGlobal.GetGame().GetServGMTTime();
			UEMathUtil.ClampFloor(ref val, 0);
			if (LeftTimeLabel != null)
			{
				LeftTimeLabel.text = string.Format(UEGlobal.GetString("GENERALIZE_EXPIRATION_DAY"), UIUtility.TimeLengthToString(val));
			}
			return;
		}
		if (GotAwardRoot != null)
		{
			GotAwardRoot.SetActive(false);
		}
		if (NotGotAwardRoot != null)
		{
			NotGotAwardRoot.SetActive(true);
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		UIDataBatchAward uIDataBatchAward = new UIDataBatchAward();
		List<UIDataBatchAward> lstBatchAward = UIDataUtil.GetLstBatchAward();
		for (int i = 0; i < lstBatchAward.Count; i++)
		{
			if (lstBatchAward[i].id == specialIDConfig.spread_gift_id)
			{
				uIDataBatchAward = lstBatchAward[i];
				break;
			}
		}
		if (uIDataBatchAward != null)
		{
			int num = 5;
			if (uIDataBatchAward.awards.Count < num)
			{
				num = uIDataBatchAward.awards.Count;
			}
			for (int j = 0; j < num; j++)
			{
				if (uIDataBatchAward.awards[j].awardId != 0 && uIDataBatchAward.awards[j].mount > 0)
				{
					AwardData awardData = new AwardData();
					awardData.id = uIDataBatchAward.awards[j].awardId;
					awardData.num = uIDataBatchAward.awards[j].mount;
					mAwardList.Add(awardData);
				}
			}
		}
		if (GridView != null)
		{
			GridView.Init(mAwardList.Count, OnCreateAwardCell);
			GridView.UpdateView();
		}
	}

	public void OnCreateAwardCell(DlgGridCell item, int index)
	{
		DlgAwardCell component = item.GetComponent<DlgAwardCell>();
		if (component != null && mAwardList[index] != null)
		{
			AwardType type = AwardType.None;
			if (mAwardList[index].id == -2)
			{
				type = AwardType.Money;
			}
			else if (mAwardList[index].id == -1)
			{
				type = AwardType.BindCash;
			}
			else if (mAwardList[index].id > 0)
			{
				type = AwardType.Item;
			}
			component.InitAward(type, mAwardList[index].num, (uint)mAwardList[index].id);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mAwardList = null;
	}

	public void ObserveOnClicked()
	{
		UEObserveMan.Get().Name = LeaderData.name.getString("UNICODE");
		UEObserveMan.Get().ObservePlayerId = LeaderData.roleid;
		UEC2SCmd.CmdPlayerEquipDetail(LeaderData.roleid);
	}

	public void ChatOnClicked()
	{
		if (LeaderData.roleid <= 0)
		{
			return;
		}
		if (UEGlobal.GetFriendMan() != null && UEGlobal.GetFriendMan().GetFriendByID(LeaderData.roleid) != null)
		{
			DlgChatMain.ChatWithFriend(LeaderData.roleid);
			return;
		}
		UEC2SDlv.AddFriend(LeaderData.roleid);
		if (UEGlobal.GetChatMan() != null)
		{
			UEGlobal.GetChatMan().WaitToPrivateChatRoleID = LeaderData.roleid;
		}
	}

	public void FriendOnClicked()
	{
		UEC2SDlv.AddFriend(LeaderData.roleid);
	}

	public void TeamOnClicked()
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
			UEC2SDlv.TeamInvite(LeaderData.roleid);
		}
	}
}
