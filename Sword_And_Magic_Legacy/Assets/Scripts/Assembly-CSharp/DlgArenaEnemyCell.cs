using System;
using UEPlayerDef;

public class DlgArenaEnemyCell : DlgGridCell
{
	public UILabel _rank;

	public UILabel _name;

	public UILabel _leagueName;

	public UISprite _prof;

	public UILabel _lv;

	public UILabel _fightPower;

	public UISprite _icon;

	public DlgButton _challengeBtn;

	public UILabel _rewardLabel;

	private Action<long, int> _challengeCallBack;

	private DlgArenaOffLine.ArenaOffLineParam _data;

	public void Init(DlgArenaOffLine.ArenaOffLineParam param, Action<long, int> challengeCallBack)
	{
		_rank = UEMonoTools.GetComponentInChildrenByName<UILabel>(base.gameObject, "Competitor/Rank/RankVal");
		_name = UEMonoTools.GetComponentInChildrenByName<UILabel>(base.gameObject, "Competitor/Name");
		_leagueName = UEMonoTools.GetComponentInChildrenByName<UILabel>(base.gameObject, "Competitor/LeagueName");
		_prof = UEMonoTools.GetComponentInChildrenByName<UISprite>(base.gameObject, "Competitor/Prof");
		_lv = UEMonoTools.GetComponentInChildrenByName<UILabel>(base.gameObject, "Competitor/Level/LevelVal");
		_fightPower = UEMonoTools.GetComponentInChildrenByName<UILabel>(base.gameObject, "Competitor/FightPoint/FightPointVal");
		_icon = UEMonoTools.GetComponentInChildrenByName<UISprite>(base.gameObject, "Competitor/Ico");
		_challengeBtn = UEMonoTools.GetComponentInChildrenByName<DlgButton>(base.gameObject, "Competitor/DlgButtonChallenge");
		_rewardLabel = UEMonoTools.GetComponentInChildrenByName<UILabel>(base.gameObject, "Competitor/Reward/ScrollItem1/CellLabel");
		if (param == null)
		{
			return;
		}
		_data = param;
		_challengeCallBack = challengeCallBack;
		if (_name != null)
		{
			_name.text = _data.name;
		}
		if (_leagueName != null)
		{
			_leagueName.text = _data.leagueName;
		}
		if (_rank != null)
		{
			_rank.text = _data.rank.ToString();
		}
		if (_prof != null)
		{
			UEUITools.SetSpriteName(_prof, UEPlayerUtil.GetProfIcon(_data.prof));
		}
		if (_lv != null)
		{
			_lv.text = _data.lv.ToString();
		}
		if (_fightPower != null)
		{
			_fightPower.text = _data.fightPower.ToString();
		}
		if (_icon != null)
		{
			UEUITools.SetSpriteName(_icon, UEPlayerUtil.GetHeadIcon(_data.prof, _data.gender));
		}
		if (_challengeBtn != null)
		{
			_challengeBtn.SetOnClickCallback(ClickChallengeCallBack);
		}
		if (_rewardLabel != null)
		{
			if (_data.rewardCount < 1)
			{
				_rewardLabel.transform.parent.gameObject.SetActive(false);
				return;
			}
			_rewardLabel.transform.parent.gameObject.SetActive(true);
			_rewardLabel.text = _data.rewardCount.ToString();
		}
	}

	private void ClickChallengeCallBack()
	{
		if (_data == null || _challengeCallBack == null || _data.roleID <= 0 || _data.rank <= 0)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && hostPlayer.BindMode != BIND_MODE.BIND_NONE)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_BIND_MODE_ERROR"));
			return;
		}
		if (hostPlayer.IsInParade())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_ERR_PARADE"));
			return;
		}
		if ((UEGlobal.GetArenaMan() != null && UEGlobal.GetArenaMan().GetArenaState() != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister) || (UEGlobal.GetTeamDungeonMan() != null && !UEGlobal.GetTeamDungeonMan().IsAllUnRegister()))
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, UEGlobal.GetString("IN_TEAM_PLAY_SINGGLE_HINT"), string.Empty, _challenge, _data);
			return;
		}
		UEHostInteratorMan hostInteratorMan = UEGlobal.GetHostInteratorMan();
		if (hostInteratorMan == null || hostInteratorMan.IsInPVPInteraction())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_ERR_PVP"));
		}
		else
		{
			_challengeCallBack(_data.roleID, _data.rank);
		}
	}

	private void _challenge(DlgMsgBox.MB_BUTTON whichBtn, object Areadata = null, object info2 = null, object info3 = null)
	{
		if (whichBtn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		DlgArenaOffLine.ArenaOffLineParam arenaOffLineParam = (DlgArenaOffLine.ArenaOffLineParam)Areadata;
		if (arenaOffLineParam != null && arenaOffLineParam.roleID > 0 && arenaOffLineParam.rank > 0)
		{
			if (UEGlobal.GetHostPlayer() != null && UEGlobal.GetHostPlayer().BindMode != BIND_MODE.BIND_NONE)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_BIND_MODE_ERROR"));
			}
			else if ((UEGlobal.GetArenaMan() != null && UEGlobal.GetArenaMan().GetArenaState() != UETeamPlatformBaseMan.TeamPlatform_STATE.UnRegister) || (UEGlobal.GetTeamDungeonMan() != null && !UEGlobal.GetTeamDungeonMan().IsAllUnRegister()))
			{
				_challengeCallBack(arenaOffLineParam.roleID, arenaOffLineParam.rank);
			}
		}
	}
}
