using System.Collections.Generic;

public class DlgBattleAward : DlgPanel
{
	public struct AWARD_INFO
	{
		public int AwardRank;

		public int MinRank;

		public int MaxRank;

		public int Exp;

		public int ItemNum;

		public uint ItemId;
	}

	public DlgGridView WinGridView;

	public DlgGridView FailGirdView;

	private BATTLE_FIELD_CONFIG mFieldConfig;

	private TASK_FIX_CONFIG mFixConfig;

	private List<AWARD_INFO> WinAwards = new List<AWARD_INFO>();

	private List<AWARD_INFO> FailAwards = new List<AWARD_INFO>();

	public void SetInfo(uint configId)
	{
		UEBattleMan battleMan = UEGlobal.GetBattleMan();
		if (battleMan == null)
		{
			return;
		}
		mFieldConfig = battleMan.GetBattleFieldConfig(configId);
		if (mFieldConfig == null)
		{
			return;
		}
		DATA_TYPE dt;
		mFixConfig = UEGlobal.GetDataMan().GetData((uint)mFieldConfig.exp_fix_config, ID_SPACE.ID_SPACE_CONFIG, out dt) as TASK_FIX_CONFIG;
		if (mFieldConfig == null)
		{
			return;
		}
		float num = 0f;
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		if (mFixConfig != null && hostPlayerLevel > 0 && hostPlayerLevel <= mFixConfig.task_factor.Length)
		{
			num = mFixConfig.task_factor[hostPlayerLevel - 1];
		}
		WinAwards.Clear();
		int num2 = 0;
		for (int i = 0; i < mFieldConfig.award_infos.Length; i++)
		{
			if (mFieldConfig.award_infos[i].threshold != 0)
			{
				AWARD_INFO item = new AWARD_INFO
				{
					AwardRank = i + 1,
					MaxRank = mFieldConfig.award_infos[i].threshold,
					MinRank = num2 + 1,
					ItemNum = (int)((float)mFieldConfig.award_infos[i].award_item_num * mFieldConfig.win_item_coef),
					Exp = (int)((float)mFieldConfig.base_exp * mFieldConfig.win_exp_coef * num),
					ItemId = (uint)mFieldConfig.award_item_tid
				};
				WinAwards.Add(item);
				num2 = mFieldConfig.award_infos[i].threshold;
			}
		}
		FailAwards.Clear();
		num2 = 0;
		for (int j = 0; j < mFieldConfig.award_infos.Length; j++)
		{
			if (mFieldConfig.award_infos[j].threshold != 0)
			{
				AWARD_INFO item2 = new AWARD_INFO
				{
					AwardRank = j + 1,
					MaxRank = mFieldConfig.award_infos[j].threshold,
					MinRank = num2 + 1,
					ItemNum = (int)((float)mFieldConfig.award_infos[j].award_item_num * mFieldConfig.lose_item_coef),
					Exp = (int)((float)mFieldConfig.base_exp * mFieldConfig.lose_exp_coef * num),
					ItemId = (uint)mFieldConfig.award_item_tid
				};
				FailAwards.Add(item2);
				num2 = mFieldConfig.award_infos[j].threshold;
			}
		}
		if (WinGridView != null)
		{
			WinGridView.Init(WinAwards.Count, WinCellCreate);
			WinGridView.UpdateView();
		}
		if (FailGirdView != null)
		{
			FailGirdView.Init(FailAwards.Count, FailCellCreate);
			FailGirdView.UpdateView();
		}
	}

	private void WinCellCreate(DlgGridCell cell, int index)
	{
		DlgBattleAwardCell component = cell.GetComponent<DlgBattleAwardCell>();
		if (component != null)
		{
			component.SetInfo(WinAwards[index]);
		}
	}

	private void FailCellCreate(DlgGridCell cell, int index)
	{
		DlgBattleAwardCell component = cell.GetComponent<DlgBattleAwardCell>();
		if (component != null)
		{
			component.SetInfo(FailAwards[index]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		WinAwards.Clear();
		WinAwards = null;
		FailAwards.Clear();
		FailAwards = null;
	}
}
