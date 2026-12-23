public class DlgPlayerTransformRecord : DlgChild
{
	public UILabel KillLable;

	public UILabel DeathLabel;

	public UILabel PointLabel;

	public DlgButton CheckRecordBtn;

	public override void OnInit()
	{
		base.OnInit();
		SetRecordToEmpty();
		UpdateInfo();
		if (CheckRecordBtn != null)
		{
			CheckRecordBtn.SetOnClickCallback(CheckRecordClickHandler);
		}
	}

	private void SetRecordToEmpty()
	{
		if (KillLable != null)
		{
			KillLable.text = 0.ToString();
		}
		if (DeathLabel != null)
		{
			DeathLabel.text = 0.ToString();
		}
		if (PointLabel != null)
		{
			PointLabel.text = 0.ToString();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UpdateInfo();
	}

	private void CheckRecordClickHandler()
	{
		DlgBattleRank dlgBattleRank = UEGlobal.GetUIMan().OpenDialog<DlgBattleRank>();
		if (dlgBattleRank != null)
		{
			dlgBattleRank.RefreshInfoPlayerTransform();
		}
	}

	public void UpdateInfo()
	{
		UEPlayerTransformMan playerTransformMan = UEGlobal.GetPlayerTransformMan();
		if (playerTransformMan == null)
		{
			return;
		}
		UEPlayerTransformMan.PlayerScoreInfo hostScoreInfo = playerTransformMan.GetHostScoreInfo();
		if (hostScoreInfo == null)
		{
			return;
		}
		if (KillLable != null)
		{
			if (hostScoreInfo.kill_player_num >= 0)
			{
				KillLable.text = hostScoreInfo.kill_player_num.ToString();
			}
			else
			{
				KillLable.text = 0.ToString();
			}
		}
		if (DeathLabel != null)
		{
			if (hostScoreInfo.death_num >= 0)
			{
				DeathLabel.text = hostScoreInfo.death_num.ToString();
			}
			else
			{
				DeathLabel.text = 0.ToString();
			}
		}
		if (PointLabel != null)
		{
			if (hostScoreInfo.score >= 0)
			{
				PointLabel.text = hostScoreInfo.score.ToString();
			}
			else
			{
				PointLabel.text = 0.ToString();
			}
		}
	}
}
