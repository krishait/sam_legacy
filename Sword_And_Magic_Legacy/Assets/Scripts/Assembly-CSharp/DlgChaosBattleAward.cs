using System.Collections.Generic;

public class DlgChaosBattleAward : DlgPanel
{
	public class CHAOSWAR_AWARD_INFO
	{
		public int AwardRank;

		public int MinRank;

		public int MaxRank;

		public int ItemNum_Main;

		public uint ItemId_Main;

		public int ItemNum_Secondary;

		public uint ItemId_Secondary;
	}

	public DlgGridView gridView;

	public UILabel itemMainRemainLabel;

	private CHAOS_WAR_CONFIG mChaosWarConfig;

	private List<CHAOSWAR_AWARD_INFO> Awards = new List<CHAOSWAR_AWARD_INFO>();

	private uint mInstanceId;

	public override void OnInit()
	{
		base.OnInit();
		UEDungeon dungeon = UEGlobal.GetDungeon();
		CHAOS_WAR_CONFIG cHAOS_WAR_CONFIG = null;
		mInstanceId = 7250u;
		DATA_TYPE dt;
		DYNAMIC_INSTANCE_CONFIG dYNAMIC_INSTANCE_CONFIG = UEGlobal.GetDataMan().GetData(mInstanceId, ID_SPACE.ID_SPACE_CONFIG, out dt) as DYNAMIC_INSTANCE_CONFIG;
		if (dYNAMIC_INSTANCE_CONFIG != null)
		{
			cHAOS_WAR_CONFIG = UEGlobal.GetDataMan().GetData(7248u, ID_SPACE.ID_SPACE_CONFIG, out dt) as CHAOS_WAR_CONFIG;
		}
		Awards.Clear();
		if (cHAOS_WAR_CONFIG == null || cHAOS_WAR_CONFIG.awardInfos == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < cHAOS_WAR_CONFIG.awardInfos.Length; i++)
		{
			if (cHAOS_WAR_CONFIG.awardInfos[i].threshold != 0)
			{
				CHAOSWAR_AWARD_INFO cHAOSWAR_AWARD_INFO = new CHAOSWAR_AWARD_INFO();
				cHAOSWAR_AWARD_INFO.AwardRank = i + 1;
				cHAOSWAR_AWARD_INFO.MaxRank = cHAOS_WAR_CONFIG.awardInfos[i].threshold;
				cHAOSWAR_AWARD_INFO.MinRank = num + 1;
				cHAOSWAR_AWARD_INFO.ItemNum_Main = cHAOS_WAR_CONFIG.awardInfos[i].award_chaos_war_item_num;
				cHAOSWAR_AWARD_INFO.ItemId_Main = (uint)cHAOS_WAR_CONFIG.chaos_war_item_tid;
				cHAOSWAR_AWARD_INFO.ItemNum_Secondary = cHAOS_WAR_CONFIG.awardInfos[i].award_item_num;
				cHAOSWAR_AWARD_INFO.ItemId_Secondary = (uint)cHAOS_WAR_CONFIG.awardInfos[i].award_item_tid;
				Awards.Add(cHAOSWAR_AWARD_INFO);
				num = cHAOS_WAR_CONFIG.awardInfos[i].threshold;
			}
		}
		if (itemMainRemainLabel != null && UEGlobal.GetChaorsWarMan() != null)
		{
			itemMainRemainLabel.text = (cHAOS_WAR_CONFIG.chaos_war_item_max_num - UEGlobal.GetChaorsWarMan().GetTodayCommonAward(7248u)).ToString();
		}
		if (gridView != null)
		{
			gridView.Init(Awards.Count, grideViewCreate);
			gridView.UpdateView();
		}
	}

	public void setMainRemainLabel()
	{
		if (mChaosWarConfig != null && itemMainRemainLabel != null && UEGlobal.GetChaorsWarMan() != null)
		{
			itemMainRemainLabel.text = (mChaosWarConfig.chaos_war_item_max_num - UEGlobal.GetChaorsWarMan().GetTodayCommonAward(7248u)).ToString();
		}
	}

	private void grideViewCreate(DlgGridCell cell, int index)
	{
		DlgChaosWarAwardCell component = cell.GetComponent<DlgChaosWarAwardCell>();
		if (component != null)
		{
			component.SetInfo(Awards[index]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Awards = null;
	}
}
