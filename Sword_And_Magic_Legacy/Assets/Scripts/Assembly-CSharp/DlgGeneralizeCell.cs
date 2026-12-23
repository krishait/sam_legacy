using System.Collections.Generic;
using GNET.Rpcdata;
using UEEngine;
using UnityEngine;

public class DlgGeneralizeCell : DlgScrollCell
{
	public UILabel PlayerNameLabel;

	public UILabel LeftTimeLabel;

	public UILabel LevelLabel;

	public UILabel FollowerNameLabel;

	public GameObject BeforeAwardRoot;

	public GameObject AfterAwardRoot;

	public UILabel StaticLabel;

	public UISprite[] VipIcon;

	public GameObject[] VipBeforeAwardRoot;

	public GameObject[] VipAfterAwardRoot;

	public UILabel[] VipDiamondValueLabel;

	public UILabel[] ReputationLabel;

	public GameObject[] VipRoot;

	public DlgButton ObserveBtn;

	public DlgButton ChatBtn;

	public DlgButton FriendBtn;

	public DlgButton TeamBtn;

	public DlgButton ItemBtn;

	public GameObject OnlineRoot;

	private SpreadMember mData;

	private List<int> OverVipList = new List<int>();

	public override void OnInit()
	{
		base.OnInit();
	}

	public void SetData(SpreadMember member, bool bOnline)
	{
		mData = member;
		OverVipList.Clear();
		for (int i = 0; i < UESpreadDef.SPREAD_AWARD_MASK_ARRAY.Length; i++)
		{
			if ((member.award_status & UESpreadDef.SPREAD_AWARD_MASK_ARRAY[i]) > 0)
			{
				OverVipList.Add(i + 1);
			}
		}
		if (ObserveBtn != null)
		{
			ObserveBtn.SetOnClickCallback(ObserveOnClicked);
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
		if (OnlineRoot != null)
		{
			OnlineRoot.SetActive(bOnline);
		}
		if (PlayerNameLabel != null)
		{
			PlayerNameLabel.text = member.name.getString("UNICODE");
		}
		if (LevelLabel != null)
		{
			LevelLabel.text = string.Format("Lv.{0}", member.level);
		}
		int val = member.timeout - UEGlobal.GetGame().GetServGMTTime();
		UEMathUtil.ClampFloor(ref val, 0);
		if (LeftTimeLabel != null)
		{
			LeftTimeLabel.text = string.Format(UEGlobal.GetString("GENERALIZE_EXPIRATION_DAY"), UIUtility.TimeLengthToString(val));
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		if (StaticLabel != null)
		{
			StaticLabel.text = string.Format("Lv.{0}", specialIDConfig.spread_award_level);
		}
		if (specialIDConfig.spread_award_level <= member.level)
		{
			if (BeforeAwardRoot != null)
			{
				BeforeAwardRoot.SetActive(false);
			}
			if (AfterAwardRoot != null)
			{
				AfterAwardRoot.SetActive(true);
			}
		}
		else
		{
			if (BeforeAwardRoot != null)
			{
				BeforeAwardRoot.SetActive(true);
			}
			if (AfterAwardRoot != null)
			{
				AfterAwardRoot.SetActive(false);
			}
			DlgInventoryItem componentInChildren = BeforeAwardRoot.GetComponentInChildren<DlgInventoryItem>();
			if (componentInChildren != null)
			{
				componentInChildren.SetItem((uint)specialIDConfig.spread_award_tid);
				if (componentInChildren._countLabel != null)
				{
					componentInChildren._countLabel.text = specialIDConfig.spread_award_count.ToString();
				}
			}
			if (ItemBtn != null)
			{
				ItemBtn.SetOnClickCallback(OnClickItemBtn);
			}
		}
		PROMOTION_AWARD_CONFIG promotionAwardConfig = UEDataUtil.GetPromotionAwardConfig();
		if (promotionAwardConfig == null)
		{
			return;
		}
		int num = 0;
		for (int j = 0; j < promotionAwardConfig.Vip_Data.Length; j++)
		{
			if (promotionAwardConfig.Vip_Data[j].cash <= 0)
			{
				continue;
			}
			if (OverVipList.Contains(j))
			{
				VipBeforeAwardRoot[num].SetActive(false);
				VipAfterAwardRoot[num].SetActive(true);
			}
			else
			{
				VipBeforeAwardRoot[num].SetActive(true);
				VipAfterAwardRoot[num].SetActive(false);
				VipDiamondValueLabel[num].text = promotionAwardConfig.Vip_Data[j].cash.ToString();
				ReputationLabel[num].text = promotionAwardConfig.Vip_Data[j].reverence_num.ToString();
			}
			if (j == 0)
			{
				if (VipIcon[num] != null)
				{
					VipIcon[num].gameObject.SetActive(false);
				}
			}
			else
			{
				if (VipIcon[num] != null)
				{
					VipIcon[num].gameObject.SetActive(true);
				}
				UEUITools.SetSpriteName(VipIcon[num], UIUtility.GetIconName((uint)vipConfig.level_conf[j].portrait_path));
			}
			num++;
		}
		int num2 = 0;
		bool flag = false;
		if (OverVipList.Count > 0)
		{
			for (int k = 0; k < promotionAwardConfig.Vip_Data.Length; k++)
			{
				if (promotionAwardConfig.Vip_Data[k].cash > 0)
				{
					if (OverVipList[0] == k)
					{
						flag = true;
						break;
					}
					num2++;
				}
			}
		}
		for (int l = 0; l < 5; l++)
		{
			if (flag)
			{
				if (l < num2)
				{
					VipRoot[l].SetActive(false);
				}
				else
				{
					VipRoot[l].SetActive(true);
				}
			}
			else
			{
				VipRoot[l].SetActive(true);
			}
		}
		UEFriendMan friendMan = UEGlobal.GetFriendMan();
		if (friendMan == null)
		{
			return;
		}
		if (friendMan.isFriend(member.roleid))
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
		if (bOnline)
		{
			if (PlayerNameLabel != null)
			{
				PlayerNameLabel.SetGray(false);
			}
			if (LevelLabel != null)
			{
				LevelLabel.SetGray(false);
			}
			if (FollowerNameLabel != null)
			{
				FollowerNameLabel.SetGray(false);
			}
		}
		else
		{
			if (PlayerNameLabel != null)
			{
				PlayerNameLabel.SetGray(true);
			}
			if (LevelLabel != null)
			{
				LevelLabel.SetGray(true);
			}
			if (FollowerNameLabel != null)
			{
				FollowerNameLabel.SetGray(true);
			}
		}
	}

	public void ObserveOnClicked()
	{
		UEObserveMan.Get().Name = mData.name.getString("UNICODE");
		UEObserveMan.Get().ObservePlayerId = mData.roleid;
		UEC2SCmd.CmdPlayerEquipDetail(mData.roleid);
	}

	public void ChatOnClicked()
	{
		if (mData.roleid <= 0)
		{
			return;
		}
		if (UEGlobal.GetFriendMan() != null && UEGlobal.GetFriendMan().GetFriendByID(mData.roleid) != null)
		{
			DlgChatMain.ChatWithFriend(mData.roleid);
			return;
		}
		UEC2SDlv.AddFriend(mData.roleid);
		if (UEGlobal.GetChatMan() != null)
		{
			UEGlobal.GetChatMan().WaitToPrivateChatRoleID = mData.roleid;
		}
	}

	public void FriendOnClicked()
	{
		UEC2SDlv.AddFriend(mData.roleid);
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
			UEC2SDlv.TeamInvite(mData.roleid);
		}
	}

	public void OnClickItemBtn()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			UIUtility.ShowIvtrItemHover((uint)specialIDConfig.spread_award_tid);
		}
	}
}
