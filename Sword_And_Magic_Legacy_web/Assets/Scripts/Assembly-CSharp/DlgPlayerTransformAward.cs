using System.Collections.Generic;

public class DlgPlayerTransformAward : DlgPanel
{
	public class PlAYER_TRANSFORM_AWARD_INFO
	{
		public int AwardRank;

		public int MinRank;

		public int MaxRank;

		public int ItemNum;

		public uint ItemId;
	}

	public DlgGridView gridView;

	private PLAYER_TRANSFORM_CONFIG mConfig;

	private List<PlAYER_TRANSFORM_AWARD_INFO> Awards = new List<PlAYER_TRANSFORM_AWARD_INFO>();

	private DATA_ESSENCE itemConfig;

	public override void OnInit()
	{
		base.OnInit();
		DATA_TYPE dt;
		mConfig = UEGlobal.GetDataMan().GetData(13810u, ID_SPACE.ID_SPACE_CONFIG, out dt) as PLAYER_TRANSFORM_CONFIG;
		Awards.Clear();
		if (mConfig == null || mConfig.award_infos == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < mConfig.award_infos.Length; i++)
		{
			if (mConfig.award_infos[i].threshold != 0)
			{
				PlAYER_TRANSFORM_AWARD_INFO plAYER_TRANSFORM_AWARD_INFO = new PlAYER_TRANSFORM_AWARD_INFO();
				plAYER_TRANSFORM_AWARD_INFO.AwardRank = i + 1;
				plAYER_TRANSFORM_AWARD_INFO.MaxRank = mConfig.award_infos[i].threshold;
				plAYER_TRANSFORM_AWARD_INFO.MinRank = num + 1;
				plAYER_TRANSFORM_AWARD_INFO.ItemNum = mConfig.award_infos[i].award_item_num;
				plAYER_TRANSFORM_AWARD_INFO.ItemId = (uint)mConfig.award_infos[i].award_item_tid;
				Awards.Add(plAYER_TRANSFORM_AWARD_INFO);
				num = mConfig.award_infos[i].threshold;
			}
		}
		if (gridView != null)
		{
			gridView.Init(Awards.Count, grideViewCreate);
			gridView.UpdateView();
		}
	}

	private void grideViewCreate(DlgGridCell cell, int index)
	{
		DlgPlayerTransformAwardCell dlgPlayerTransformAwardCell = cell as DlgPlayerTransformAwardCell;
		if (dlgPlayerTransformAwardCell != null)
		{
			dlgPlayerTransformAwardCell.SetInfo(Awards[index]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Awards = null;
	}
}
