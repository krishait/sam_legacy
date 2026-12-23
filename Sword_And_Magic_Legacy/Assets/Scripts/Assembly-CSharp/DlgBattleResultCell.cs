using UnityEngine;

public class DlgBattleResultCell : MonoBehaviour
{
	public UISprite RankSp1;

	public UISprite RankSp2;

	public UILabel RankLabel;

	public UISprite Icon;

	public UILabel ServerNameLabel;

	public UILabel PlayerNameLabel;

	public UILabel KillNumLabel;

	public UILabel PointNumLabel;

	public UILabel ExpLabel;

	public UILabel ReputationLabel;

	public GameObject SelfFlag;

	public DlgInventoryItem AwardItem;

	public DlgButton AwardItem_Btn;

	private UEIvtrItem AwardItemInfo;

	public void Init(UEGSS2CBattleResult.battle_info info, int index)
	{
		if (RankSp1 != null)
		{
			UEUITools.SetSpriteName(RankSp1, UEPlayerUtil.GetRankSprite(index + 1));
		}
		if (RankSp2 != null)
		{
			UEUITools.SetSpriteName(RankSp2, UEPlayerUtil.GetRankSprite(index + 1));
		}
		if (RankLabel != null)
		{
			RankLabel.text = (index + 1).ToString();
		}
		if (Icon != null)
		{
			UEUITools.SetSpriteName(Icon, UEPlayerUtil.GetHeadIcon(info.prof, info.gender));
		}
		if (ServerNameLabel != null)
		{
			UEServerMan serverListMan = UEGlobal.GetServerListMan();
			UEServerInfo uEServerInfo = null;
			if (serverListMan != null)
			{
				int origclusterid = (int)(info.roleId & 0xFFFF);
				uEServerInfo = serverListMan.GetServerInfoByOriginalClusterID(origclusterid, false);
			}
			if (uEServerInfo != null)
			{
				ServerNameLabel.text = uEServerInfo.ServerName;
			}
			else
			{
				ServerNameLabel.text = string.Empty;
			}
		}
		if (PlayerNameLabel != null)
		{
			PlayerNameLabel.text = info.name;
		}
		if (KillNumLabel != null)
		{
			KillNumLabel.text = info.kill_player_num.ToString();
		}
		if (PointNumLabel != null)
		{
			PointNumLabel.text = info.score.ToString();
		}
		if (ExpLabel != null)
		{
			ExpLabel.text = info.exp.ToString();
		}
		if (ReputationLabel != null)
		{
			ReputationLabel.gameObject.SetActive(true);
			ReputationLabel.text = info.item_num.ToString();
		}
		if (SelfFlag != null)
		{
			SelfFlag.SetActive(info.roleId == UEGlobal.GetHostPlayerID());
		}
		if (AwardItem != null)
		{
			AwardItem.gameObject.SetActive(false);
		}
		AwardItemInfo = null;
		if (AwardItem_Btn != null)
		{
			AwardItem_Btn.SetOnClickCallback(null);
		}
	}

	public void InitPlayerTransform(UEPlayerTransformMan.PlayerScoreInfo info, int index)
	{
		if (info == null || !info.IsPlayerInfoValid())
		{
			return;
		}
		if (RankSp1 != null)
		{
			UEUITools.SetSpriteName(RankSp1, UEPlayerUtil.GetRankSprite(index + 1));
		}
		if (RankSp2 != null)
		{
			UEUITools.SetSpriteName(RankSp2, UEPlayerUtil.GetRankSprite(index + 1));
		}
		if (RankLabel != null)
		{
			RankLabel.text = (index + 1).ToString();
		}
		if (Icon != null)
		{
			UEUITools.SetSpriteName(Icon, UEPlayerUtil.GetHeadIcon(info.prof, info.gender));
		}
		if (ServerNameLabel != null)
		{
			UEServerMan serverListMan = UEGlobal.GetServerListMan();
			UEServerInfo uEServerInfo = null;
			if (serverListMan != null)
			{
				int origclusterid = (int)(info.roleId & 0xFFFF);
				uEServerInfo = serverListMan.GetServerInfoByOriginalClusterID(origclusterid, false);
			}
			if (uEServerInfo != null)
			{
				ServerNameLabel.text = uEServerInfo.ServerName;
			}
			else
			{
				ServerNameLabel.text = string.Empty;
			}
		}
		if (PlayerNameLabel != null)
		{
			PlayerNameLabel.text = info.name;
		}
		if (KillNumLabel != null)
		{
			KillNumLabel.text = info.kill_player_num.ToString();
		}
		if (PointNumLabel != null)
		{
			PointNumLabel.text = info.score.ToString();
		}
		if (ExpLabel != null)
		{
			ExpLabel.text = info.death_num.ToString();
		}
		if (ReputationLabel != null)
		{
			ReputationLabel.gameObject.SetActive(false);
		}
		if (SelfFlag != null)
		{
			SelfFlag.SetActive(info.roleId == UEGlobal.GetHostPlayerID());
		}
		UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
		PLAYER_TRANSFORM_CONFIG.Player_Transform_AwardInfo player_Transform_AwardInfo = null;
		if (playerTransformMan != null)
		{
			player_Transform_AwardInfo = playerTransformMan.GetPlayerTransformAwardInfoByRank(index + 1);
		}
		if (!(AwardItem != null))
		{
			return;
		}
		if (player_Transform_AwardInfo != null)
		{
			AwardItem.gameObject.SetActive(true);
			AwardItemInfo = UEIvtrItem.CreateItem((uint)player_Transform_AwardInfo.award_item_tid, 0u, player_Transform_AwardInfo.award_item_num);
			AwardItem.SetItem(AwardItemInfo);
			if (AwardItem_Btn != null)
			{
				AwardItem_Btn.SetOnClickCallback(OnAwardItemClick);
			}
		}
		else
		{
			AwardItem.gameObject.SetActive(false);
			AwardItemInfo = null;
			if (AwardItem_Btn != null)
			{
				AwardItem_Btn.SetOnClickCallback(null);
			}
		}
	}

	public void OnAwardItemClick()
	{
		if (AwardItemInfo != null)
		{
			UIUtility.ShowIvtrItemHover(AwardItemInfo);
		}
	}
}
