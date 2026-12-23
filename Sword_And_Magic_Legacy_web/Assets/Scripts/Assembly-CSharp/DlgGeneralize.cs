using System.Collections;
using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;
using UEEngine;
using UnityEngine;

public class DlgGeneralize : DlgPanel
{
	public class InfoComparer : IComparer
	{
		int IComparer.Compare(object i, object j)
		{
			return (((SpreadMember)i).timeout > ((SpreadMember)j).timeout) ? 1 : (-1);
		}
	}

	public GameObject WelfareRoot;

	public DlgScrollView ScrollView;

	public UILabel CodeLabel;

	public DlgButton GotoLeaderOrFollowesBtn;

	public UILabel GotoLeaderLabel;

	public UILabel GotoFollowersLabel;

	public DlgButton HelpBtn;

	public DlgButton CopyBtn;

	public DlgButton DetailBtn;

	public UILabel ReputationSpreadLabel;

	public UILabel NoOneTipLabel;

	public DlgButton AdventureNameBtn1;

	public DlgButton AdventureNameBtn2;

	public DlgButton AdventureNameBtn3;

	public GameObject NoCodeRoot;

	public GameObject MyCodeRoot;

	public DlgButton ShareBtn;

	private UeHostSpread hostSpread;

	private SpreadMember leader;

	private RpcDataVector<SpreadMember> followers = new RpcDataVector<SpreadMember>();

	private RpcDataVector<SpreadMember> followersOnline = new RpcDataVector<SpreadMember>();

	private RpcDataVector<SpreadMember> followersOffline = new RpcDataVector<SpreadMember>();

	private RpcDataVector<SpreadMember> okFollowers_Online = new RpcDataVector<SpreadMember>();

	private RpcDataVector<SpreadMember> LevelNotOkFollowers_Online = new RpcDataVector<SpreadMember>();

	private RpcDataVector<SpreadMember> VipNotOkFollowers_Online = new RpcDataVector<SpreadMember>();

	private RpcDataVector<SpreadMember> okFollowers_Offline = new RpcDataVector<SpreadMember>();

	private RpcDataVector<SpreadMember> LevelNotOkFollowers_Offline = new RpcDataVector<SpreadMember>();

	private RpcDataVector<SpreadMember> VipNotOkFollowers_Offline = new RpcDataVector<SpreadMember>();

	public const int LinkID = 137;

	public const int LinkAdventureNameID1 = 138;

	public const int LinkAdventureNameID2 = 139;

	public const int LinkAdventureNameID3 = 140;

	public UILabel ShowFllowersNumLabel;

	private int GotoLeaderOrFollowersNum;

	public override void OnInit()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (hostPlayer.Level < 35)
		{
			NoCodeRoot.SetActive(true);
			MyCodeRoot.SetActive(false);
		}
		else
		{
			NoCodeRoot.SetActive(false);
			MyCodeRoot.SetActive(true);
		}
		if (GotoLeaderOrFollowesBtn != null)
		{
			GotoLeaderOrFollowesBtn.SetOnClickCallback(GotoLeaderOrFollowers);
		}
		if (HelpBtn != null)
		{
			HelpBtn.SetOnClickCallback(HelpOnClicked);
		}
		if (CopyBtn != null)
		{
			CopyBtn.SetOnClickCallback(CopyOnClicked);
		}
		if (DetailBtn != null)
		{
			DetailBtn.SetOnClickCallback(DetailOnClicked);
		}
		if (AdventureNameBtn1 != null)
		{
			AdventureNameBtn1.SetOnClickCallback(AdventureNameOnClick1);
		}
		if (AdventureNameBtn2 != null)
		{
			AdventureNameBtn2.SetOnClickCallback(AdventureNameOnClick2);
		}
		if (AdventureNameBtn3 != null)
		{
			AdventureNameBtn3.SetOnClickCallback(AdventureNameOnClick3);
		}
		if (ShareBtn != null)
		{
			if (SDKMan.GetInstance().CanShare())
			{
				ShareBtn.gameObject.SetActive(true);
				ShareBtn.SetOnClickCallback(OnShareClicked);
			}
			else
			{
				ShareBtn.gameObject.SetActive(false);
			}
		}
		UpdateUI();
	}

	public void UpdateUI()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (ReputationSpreadLabel != null)
		{
			ReputationSpreadLabel.text = hostPlayer.GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_SPREAD).ToString();
		}
		hostSpread = UEGlobal.GetSpreadInfo();
		if (hostSpread == null)
		{
			return;
		}
		if (CodeLabel != null)
		{
			CodeLabel.text = hostPlayer.CID.ToString();
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		followers = hostSpread.GetFollowers();
		if (followers == null || followers.Count == 0)
		{
			if (WelfareRoot != null)
			{
				WelfareRoot.SetActive(true);
			}
			if (ScrollView != null)
			{
				ScrollView.gameObject.SetActive(false);
			}
			GotoLeaderOrFollowersNum = 0;
			NoOneTipLabel.gameObject.SetActive(false);
			if (ShowFllowersNumLabel != null)
			{
				ShowFllowersNumLabel.text = string.Format(UEGlobal.GetString("GENERALIZE_FOLLOWERS"), 0, specialIDConfig.spread_follower_count_max);
			}
		}
		else
		{
			FormatFollowers();
			InfoComparer comparer = new InfoComparer();
			VipNotOkFollowers_Online.Sort(comparer);
			LevelNotOkFollowers_Online.Sort(comparer);
			okFollowers_Online.Sort(comparer);
			VipNotOkFollowers_Offline.Sort(comparer);
			LevelNotOkFollowers_Offline.Sort(comparer);
			okFollowers_Offline.Sort(comparer);
			followers.Clear();
			followers.AddRange(VipNotOkFollowers_Online);
			followers.AddRange(LevelNotOkFollowers_Online);
			followers.AddRange(okFollowers_Online);
			followers.AddRange(VipNotOkFollowers_Offline);
			followers.AddRange(LevelNotOkFollowers_Offline);
			followers.AddRange(okFollowers_Offline);
			if (WelfareRoot != null)
			{
				WelfareRoot.SetActive(false);
			}
			if (ScrollView != null)
			{
				ScrollView.gameObject.SetActive(true);
			}
			if (ScrollView != null)
			{
				ScrollView.Clear();
				ScrollView.Init(followers.Count, OnCreateScrollCell);
				ScrollView.UpdateView();
			}
			GotoLeaderOrFollowersNum = 1;
			NoOneTipLabel.gameObject.SetActive(false);
			if (ShowFllowersNumLabel != null)
			{
				ShowFllowersNumLabel.text = string.Format(UEGlobal.GetString("GENERALIZE_FOLLOWERS"), followers.Count, specialIDConfig.spread_follower_count_max);
			}
		}
		if (GotoLeaderOrFollowersNum == 0)
		{
			if (GotoLeaderLabel != null)
			{
				GotoLeaderLabel.gameObject.SetActive(false);
			}
			if (GotoFollowersLabel != null)
			{
				GotoFollowersLabel.gameObject.SetActive(true);
			}
		}
		else if (GotoLeaderOrFollowersNum == 1)
		{
			if (GotoLeaderLabel != null)
			{
				GotoLeaderLabel.gameObject.SetActive(true);
			}
			if (GotoFollowersLabel != null)
			{
				GotoFollowersLabel.gameObject.SetActive(false);
			}
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgGeneralizeCell component = item.GetComponent<DlgGeneralizeCell>();
		if (component != null)
		{
			SpreadMember spreadMember = followers[index] as SpreadMember;
			bool bOnline = IsOnline(spreadMember.roleid);
			component.SetData(spreadMember, bOnline);
		}
	}

	public void GotoLeader()
	{
		if (WelfareRoot != null)
		{
			WelfareRoot.SetActive(true);
		}
		if (ScrollView != null)
		{
			ScrollView.gameObject.SetActive(false);
		}
	}

	public void GotoLeaderOrFollowers()
	{
		if (GotoLeaderOrFollowersNum == 0)
		{
			GotoLeaderOrFollowersNum = 1;
			if (GotoLeaderLabel != null)
			{
				GotoLeaderLabel.gameObject.SetActive(true);
			}
			if (GotoFollowersLabel != null)
			{
				GotoFollowersLabel.gameObject.SetActive(false);
			}
			if (WelfareRoot != null)
			{
				WelfareRoot.SetActive(false);
			}
			if (ScrollView != null)
			{
				ScrollView.gameObject.SetActive(true);
				if (followers == null || followers.Count == 0)
				{
					ScrollView.Init(0, OnCreateScrollCell);
				}
				else
				{
					ScrollView.Clear();
					ScrollView.Init(followers.Count, OnCreateScrollCell);
				}
				ScrollView.UpdateView();
			}
			if (followers == null || followers.Count == 0)
			{
				NoOneTipLabel.gameObject.SetActive(true);
			}
			else
			{
				NoOneTipLabel.gameObject.SetActive(false);
			}
		}
		else if (GotoLeaderOrFollowersNum == 1)
		{
			GotoLeaderOrFollowersNum = 0;
			if (GotoLeaderLabel != null)
			{
				GotoLeaderLabel.gameObject.SetActive(false);
			}
			if (GotoFollowersLabel != null)
			{
				GotoFollowersLabel.gameObject.SetActive(true);
			}
			if (WelfareRoot != null)
			{
				WelfareRoot.SetActive(true);
			}
			if (ScrollView != null)
			{
				ScrollView.gameObject.SetActive(false);
			}
			NoOneTipLabel.gameObject.SetActive(false);
		}
	}

	public void HelpOnClicked()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgGeneralizeHelp>();
	}

	public void CopyOnClicked()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			UEUITools.CopyText(hostPlayer.CID.ToString());
		}
	}

	public void DetailOnClicked()
	{
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(137, string.Empty);
		}
	}

	public void AdventureNameOnClick1()
	{
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(138, string.Empty);
		}
	}

	public void AdventureNameOnClick2()
	{
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(139, string.Empty);
		}
	}

	public void AdventureNameOnClick3()
	{
		if (UEGlobal.GetLinkOperateMan() != null)
		{
			UEGlobal.GetLinkOperateMan().LinkOperate(140, string.Empty);
		}
	}

	public void FormatFollowers()
	{
		VipNotOkFollowers_Online.Clear();
		LevelNotOkFollowers_Online.Clear();
		okFollowers_Online.Clear();
		VipNotOkFollowers_Offline.Clear();
		LevelNotOkFollowers_Offline.Clear();
		okFollowers_Offline.Clear();
		followersOnline.Clear();
		followersOffline.Clear();
		int num = 0;
		List<int> vipTarget = GetVipTarget();
		if (vipTarget.Count > 0)
		{
			num = vipTarget[vipTarget.Count - 1];
		}
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		for (int i = 0; i < followers.Count; i++)
		{
			SpreadMember spreadMember = followers[i] as SpreadMember;
			if (IsOnline(spreadMember.roleid))
			{
				followersOnline.Add(spreadMember);
			}
			else
			{
				followersOffline.Add(spreadMember);
			}
		}
		for (int j = 0; j < followersOnline.Count; j++)
		{
			SpreadMember spreadMember2 = followersOnline[j] as SpreadMember;
			if (spreadMember2.vip_level < num)
			{
				VipNotOkFollowers_Online.Add(spreadMember2);
			}
			else if (spreadMember2.level < specialIDConfig.spread_award_level)
			{
				LevelNotOkFollowers_Online.Add(spreadMember2);
			}
			else
			{
				okFollowers_Online.Add(spreadMember2);
			}
		}
		for (int k = 0; k < followersOffline.Count; k++)
		{
			SpreadMember spreadMember3 = followersOffline[k] as SpreadMember;
			if (spreadMember3.vip_level < num)
			{
				VipNotOkFollowers_Offline.Add(spreadMember3);
			}
			else if (spreadMember3.level < specialIDConfig.spread_award_level)
			{
				LevelNotOkFollowers_Offline.Add(spreadMember3);
			}
			else
			{
				okFollowers_Offline.Add(spreadMember3);
			}
		}
	}

	private List<int> GetVipTarget()
	{
		List<int> list = new List<int>();
		PROMOTION_AWARD_CONFIG promotionAwardConfig = UEDataUtil.GetPromotionAwardConfig();
		if (promotionAwardConfig == null)
		{
			return null;
		}
		for (int i = 0; i < promotionAwardConfig.Vip_Data.Length; i++)
		{
			if (promotionAwardConfig.Vip_Data[i].cash > 0)
			{
				list.Add(i);
			}
		}
		return list;
	}

	private bool IsOnline(long roleID)
	{
		bool result = false;
		for (int i = 0; i < hostSpread.GetOnlineMember().Count; i++)
		{
			if ((long)hostSpread.GetOnlineMember()[i] == roleID)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		followers = null;
		VipNotOkFollowers_Online = null;
		LevelNotOkFollowers_Online = null;
		okFollowers_Online = null;
		VipNotOkFollowers_Offline = null;
		LevelNotOkFollowers_Offline = null;
		okFollowers_Offline = null;
		followersOnline = null;
		followersOffline = null;
	}

	private void OnShareClicked()
	{
		UEUITools.CaptureScreenByWay(UEConfig.ScreenShotType.SST_FULL);
		string path;
		if (UEUITools.GetScreenShotPathByWay(UEConfig.ScreenShotType.SST_FULL, out path))
		{
			SDKMan.GetInstance().Share(string.Empty, string.Empty, path);
		}
		else
		{
			UELogMan.LogError("Cannot Find the Screen Shot File path of " + UEConfig.ScreenShotType.SST_FULL);
		}
	}
}
