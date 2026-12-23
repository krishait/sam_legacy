using System.Collections.Generic;
using UnityEngine;

public class DlgHundredTowerCell : DlgFoldingScrollCell
{
	public DlgObject cellGray_Node;

	public UITexture dungeonMap_Texture;

	public UILabel dungeonName_Label;

	public UILabel dungeonPassTimeSelf_Label;

	public UILabel dungeonNotPassSelf_Label;

	public UILabel dungeonPassTimeTop_Label;

	public UILabel dungeonPassTimeTopPlayerName_Label;

	public UISprite dungeonPassTimeTopPlayer_Icon;

	public UILabel recommandPowerPoint_Label;

	public GameObject[] stars_Nodes;

	public DlgGridView awards_Views;

	public UIWidget selectedUI;

	public DlgButton addFriend_Btn;

	public DlgButton observe_Btn;

	public DlgButton goToRank_Btn;

	public DlgButton challengeModeSwap_Btn;

	private DlgHundredTower.TowerPageDetailInfo pageInfo;

	private DlgHundredTower.TowerPageGeneralInfo generalInfo;

	private List<DYNAMIC_INSTANCE_CONFIG.RewardItem> AwardItems = new List<DYNAMIC_INSTANCE_CONFIG.RewardItem>();

	public int AWARDNUM = 4;

	public const uint TYPEBINDCASH = uint.MaxValue;

	public const uint TYPEMONEY = 4294967294u;

	public const uint TYPEXP = 4294967293u;

	public const uint TYPEREPU = 4294967292u;

	public override void OnInit()
	{
		base.OnInit();
		if (addFriend_Btn != null)
		{
			addFriend_Btn.SetOnClickCallback(OnAddFriendBtnClick);
		}
		if (observe_Btn != null)
		{
			observe_Btn.SetOnClickCallback(OnObserveBtnClick);
		}
		if (goToRank_Btn != null)
		{
			goToRank_Btn.SetOnClickCallback(OnGoToRankListBtnClick);
		}
		if (challengeModeSwap_Btn != null)
		{
			challengeModeSwap_Btn.SetOnClickCallback(OnChallengeModeSwapBtnClick);
		}
	}

	private void InitEmpty()
	{
		if (dungeonName_Label != null)
		{
			dungeonName_Label.text = null;
		}
		if (dungeonPassTimeSelf_Label != null)
		{
			dungeonPassTimeSelf_Label.gameObject.SetActive(true);
		}
		if (dungeonNotPassSelf_Label != null)
		{
			dungeonNotPassSelf_Label.gameObject.SetActive(true);
		}
		if (dungeonPassTimeTopPlayerName_Label != null)
		{
			dungeonPassTimeTopPlayerName_Label.text = string.Empty;
		}
		if (dungeonPassTimeTop_Label != null)
		{
			dungeonPassTimeTop_Label.text = string.Empty;
		}
		if (dungeonPassTimeTopPlayer_Icon != null)
		{
			dungeonPassTimeTopPlayer_Icon.gameObject.SetActive(false);
		}
		if (recommandPowerPoint_Label != null)
		{
			recommandPowerPoint_Label.text = string.Empty;
		}
		if (stars_Nodes != null)
		{
			for (int i = 0; i < stars_Nodes.Length; i++)
			{
				if (stars_Nodes[i] != null)
				{
					stars_Nodes[i].SetActive(false);
				}
			}
		}
		if (awards_Views != null)
		{
			awards_Views.gameObject.SetActive(false);
		}
		if (challengeModeSwap_Btn != null)
		{
			challengeModeSwap_Btn.Show(false);
		}
	}

	private void InitEmptyDetailData()
	{
		if (dungeonPassTimeTopPlayerName_Label != null)
		{
			dungeonPassTimeTopPlayerName_Label.text = string.Empty;
		}
		if (dungeonPassTimeTop_Label != null)
		{
			dungeonPassTimeTop_Label.text = string.Empty;
		}
		if (dungeonPassTimeTopPlayer_Icon != null)
		{
			dungeonPassTimeTopPlayer_Icon.gameObject.SetActive(false);
		}
	}

	public void InitData(DlgHundredTower.TowerPageGeneralInfo info)
	{
		if (info != null)
		{
			InitEmpty();
			generalInfo = info;
			InitCellWithConfig();
		}
	}

	private void InitCellWithConfig()
	{
		if (generalInfo == null || generalInfo.dungeonConf == null)
		{
			return;
		}
		if (challengeModeSwap_Btn != null)
		{
			if (generalInfo.isPass && generalInfo.towerMode == UEDungeon.DUNGEON_TOWER_MODE.Challenge)
			{
				challengeModeSwap_Btn.Show(true);
			}
			else
			{
				challengeModeSwap_Btn.Show(false);
			}
		}
		DYNAMIC_INSTANCE_CONFIG dungeonConf = generalInfo.dungeonConf;
		if (dungeonName_Label != null)
		{
			dungeonName_Label.text = dungeonConf.name;
		}
		if (null != dungeonMap_Texture)
		{
			UEGlobal.GetUIAsset(generalInfo.bgPath, MapTextureLoaded);
		}
		if (dungeonPassTimeSelf_Label != null && dungeonNotPassSelf_Label != null)
		{
			if (generalInfo.isPass)
			{
				dungeonPassTimeSelf_Label.text = string.Format(UEGlobal.GetString("TOWER_HOST_PASS_TIME"), UIUtility.TimeToString(generalInfo.hostPassTime));
				dungeonNotPassSelf_Label.text = string.Empty;
			}
			else
			{
				dungeonPassTimeSelf_Label.text = string.Empty;
				dungeonNotPassSelf_Label.text = UEGlobal.GetString("TOWER_NOT_PASS");
			}
		}
		if (generalInfo.isCanEnter)
		{
			if (cellGray_Node != null)
			{
				cellGray_Node.SetGray(false);
			}
		}
		else if (cellGray_Node != null)
		{
			cellGray_Node.SetGray(true);
		}
		if (recommandPowerPoint_Label != null)
		{
			recommandPowerPoint_Label.text = dungeonConf.min_fight_value.ToString();
		}
		if (stars_Nodes != null)
		{
			int starByInstanceID = UEGlobal.GetDungeon().GetStarByInstanceID((int)dungeonConf.id);
			for (int i = 0; i < stars_Nodes.Length; i++)
			{
				if (stars_Nodes[i] != null)
				{
					stars_Nodes[i].SetActive(false);
				}
			}
			for (int j = 0; j < starByInstanceID; j++)
			{
				if (stars_Nodes[j] != null)
				{
					stars_Nodes[j].SetActive(true);
				}
			}
		}
		InitAward();
	}

	private void InitCellWithDetailData()
	{
		if (pageInfo == null)
		{
			return;
		}
		if (dungeonPassTimeTopPlayerName_Label != null)
		{
			dungeonPassTimeTopPlayerName_Label.text = pageInfo.owner_name;
		}
		if (dungeonPassTimeTop_Label != null)
		{
			if (pageInfo.short_time <= 0)
			{
				dungeonPassTimeTop_Label.text = string.Empty;
			}
			else
			{
				dungeonPassTimeTop_Label.text = UIUtility.TimeToString(pageInfo.short_time);
			}
		}
		if (dungeonPassTimeTopPlayer_Icon != null)
		{
			string headIcon = UEPlayerUtil.GetHeadIcon(pageInfo.owner_prof, pageInfo.owner_gender);
			if (!string.IsNullOrEmpty(headIcon))
			{
				dungeonPassTimeTopPlayer_Icon.gameObject.SetActive(true);
				UEUITools.SetSpriteName(dungeonPassTimeTopPlayer_Icon, headIcon);
			}
			else
			{
				dungeonPassTimeTopPlayer_Icon.gameObject.SetActive(false);
			}
		}
	}

	public void SetDetailData(DlgHundredTower.TowerPageDetailInfo info)
	{
		pageInfo = info;
		InitCellWithDetailData();
	}

	private void OnAddFriendBtnClick()
	{
		if (pageInfo != null && pageInfo.isValid)
		{
			if (pageInfo.short_roleid == UEGlobal.GetHostPlayerID())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TOWER_CANNOT_ADDFRIEND"));
			}
			else if (pageInfo.short_roleid != 0)
			{
				UEC2SDlv.AddFriend(pageInfo.short_roleid);
			}
		}
	}

	private void OnObserveBtnClick()
	{
		if (pageInfo != null && pageInfo.short_roleid != 0)
		{
			UEObserveMan.Get().Name = pageInfo.owner_name;
			UEObserveMan.Get().ObservePlayerId = pageInfo.short_roleid;
			UEC2SCmd.CmdPlayerEquipDetail(pageInfo.short_roleid);
		}
	}

	private void OnGoToRankListBtnClick()
	{
		DlgRanksMain dlgRanksMain = UEGlobal.GetUIMan().OpenDialog<DlgRanksMain>();
		if (dlgRanksMain != null)
		{
			DlgRanksList dialog = UEGlobal.GetUIMan().GetDialog<DlgRanksList>();
			if (dialog != null)
			{
				dialog.SelectRank(DlgRanksList.RankType.TOWER_RANK);
			}
		}
	}

	private void InitAward()
	{
		if (generalInfo == null || generalInfo.dungeonConf == null)
		{
			return;
		}
		DYNAMIC_INSTANCE_CONFIG dungeonConf = generalInfo.dungeonConf;
		if (dungeonConf != null)
		{
			AwardItems.Clear();
			if (dungeonConf.first_3star_reward_item != null)
			{
				for (int i = 0; i < dungeonConf.first_3star_reward_item.Length; i++)
				{
					if (dungeonConf.first_3star_reward_item[i].count != 0 && dungeonConf.first_3star_reward_item[i].tid != 0)
					{
						AwardItems.Add(dungeonConf.first_3star_reward_item[i]);
					}
				}
			}
		}
		if (dungeonConf.first_3star_reward_bind_cash > 0)
		{
			DYNAMIC_INSTANCE_CONFIG.RewardItem rewardItem = new DYNAMIC_INSTANCE_CONFIG.RewardItem();
			rewardItem.tid = uint.MaxValue;
			rewardItem.count = dungeonConf.first_3star_reward_bind_cash;
			AwardItems.Add(rewardItem);
		}
		if (dungeonConf.first_3star_reward_bind_money > 0)
		{
			DYNAMIC_INSTANCE_CONFIG.RewardItem rewardItem2 = new DYNAMIC_INSTANCE_CONFIG.RewardItem();
			rewardItem2.tid = 4294967294u;
			rewardItem2.count = dungeonConf.first_3star_reward_bind_money;
			AwardItems.Add(rewardItem2);
		}
		if (dungeonConf.first_3star_reward_exp > 0)
		{
			DYNAMIC_INSTANCE_CONFIG.RewardItem rewardItem3 = new DYNAMIC_INSTANCE_CONFIG.RewardItem();
			rewardItem3.tid = 4294967293u;
			rewardItem3.count = dungeonConf.first_3star_reward_exp;
			AwardItems.Add(rewardItem3);
		}
		if (dungeonConf.first_3star_reward_repu_tid > 0 && dungeonConf.first_3star_reward_repu_amount > 0 && dungeonConf.first_3star_reward_repu_display_item_id > 0)
		{
			DYNAMIC_INSTANCE_CONFIG.RewardItem rewardItem4 = new DYNAMIC_INSTANCE_CONFIG.RewardItem();
			rewardItem4.tid = (uint)dungeonConf.first_3star_reward_repu_display_item_id;
			rewardItem4.count = dungeonConf.first_3star_reward_repu_amount;
			AwardItems.Add(rewardItem4);
		}
		while (AwardItems.Count > AWARDNUM)
		{
			AwardItems.RemoveAt(AwardItems.Count - 1);
		}
		if (awards_Views != null)
		{
			if (AwardItems != null && AwardItems.Count > 0)
			{
				awards_Views.gameObject.SetActive(true);
				awards_Views.Clear();
				awards_Views.Init(AwardItems.Count, CreateOneStarPrize, SelectOneStarPrice);
				awards_Views.UpdateView();
			}
			else
			{
				awards_Views.gameObject.SetActive(false);
			}
		}
	}

	private void CreateOneStarPrize(DlgGridCell cell, int index)
	{
		DlgTowerAwardCell dlgTowerAwardCell = cell as DlgTowerAwardCell;
		if (dlgTowerAwardCell != null && generalInfo != null)
		{
			dlgTowerAwardCell.SetData(AwardItems[index].tid, AwardItems[index].count, generalInfo.isPass);
		}
	}

	private void SelectOneStarPrice(DlgGridCell cell, int index)
	{
		DlgTowerAwardCell dlgTowerAwardCell = cell as DlgTowerAwardCell;
		if (dlgTowerAwardCell != null)
		{
			dlgTowerAwardCell.ShowItem();
		}
	}

	private void OnChallengeModeSwapBtnClick()
	{
		DlgHundredTower dialog = UEGlobal.GetUIMan().GetDialog<DlgHundredTower>();
		if (dialog != null && generalInfo != null)
		{
			dialog.ChallengeModeSwap(generalInfo.dungeonConf);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (dungeonMap_Texture != null && generalInfo != null)
		{
			dungeonMap_Texture.mainTexture = null;
			UEUITools.ReleaseAsset(generalInfo.bgPath, MapTextureLoaded);
		}
		pageInfo = null;
		generalInfo = null;
		AwardItems = null;
	}

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null && dungeonMap_Texture != null)
		{
			dungeonMap_Texture.mainTexture = obj as Texture;
		}
	}

	public void SetSelectedColor(Color tarCol)
	{
		if (selectedUI != null)
		{
			selectedUI.color = tarCol;
		}
	}
}
