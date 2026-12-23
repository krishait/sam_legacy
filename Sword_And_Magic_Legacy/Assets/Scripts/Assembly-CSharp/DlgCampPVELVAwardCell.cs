using System.Collections.Generic;

public class DlgCampPVELVAwardCell : DlgGridCell
{
	public UILabel LvLabel;

	public DlgGridView AwardView;

	public DlgButton AwardBtn;

	public DlgContainer CanGetRoot;

	public DlgContainer FinishRoot;

	public DlgContainer NormalRoot;

	private int mCurLv;

	private List<UECampBattleMan.CampAward> mAwards;

	private UECampBattleMan mCampBattleMan;

	public void SetInfo(int lv, UECampBattleMan.CAMP_ENUM camp)
	{
		mCurLv = lv;
		if (LvLabel != null)
		{
			LvLabel.text = string.Format(UEGlobal.GetString("CAMP_PVE_AWARD_LV"), mCurLv);
		}
		mCampBattleMan = UEGlobal.GetCampBattleMan();
		if (mCampBattleMan != null)
		{
			mAwards = mCampBattleMan.GetPVELVAward(mCurLv, camp);
		}
		if (mAwards != null && AwardView != null)
		{
			AwardView.Init(mAwards.Count, AwardCellCreate);
			AwardView.UpdateView();
		}
		if (AwardBtn != null)
		{
			AwardBtn.SetOnClickCallback(OnAwardBtnClick);
		}
	}

	private void AwardCellCreate(DlgGridCell cell, int index)
	{
		DlgAwardCell dlgAwardCell = cell as DlgAwardCell;
		if (!(dlgAwardCell != null))
		{
			return;
		}
		if (mAwards[index].AType == AwardType.Exp)
		{
			if (mCampBattleMan != null)
			{
				dlgAwardCell.InitAward(mAwards[index].AType, mCampBattleMan.GetExpByLv(mAwards[index], UEGlobal.GetHostPlayerLevel()));
			}
		}
		else
		{
			dlgAwardCell.InitAward(mAwards[index].AType, mAwards[index].ItemNum, mAwards[index].ItemId);
		}
	}

	private void OnAwardBtnClick()
	{
		UEC2SCmd.GetCampWarLevelAward(mCurLv);
	}

	public int GetAwardLv()
	{
		return mCurLv;
	}

	public void SetAwardState(UECampBattleMan.CAMP_PVE_AWARD_STATE state)
	{
		if (CanGetRoot != null)
		{
			CanGetRoot.Show(state == UECampBattleMan.CAMP_PVE_AWARD_STATE.CAN_GET);
		}
		if (FinishRoot != null)
		{
			FinishRoot.Show(state == UECampBattleMan.CAMP_PVE_AWARD_STATE.GETTEN);
		}
		if (NormalRoot != null)
		{
			NormalRoot.Show(state == UECampBattleMan.CAMP_PVE_AWARD_STATE.NOT_REACH);
		}
	}
}
