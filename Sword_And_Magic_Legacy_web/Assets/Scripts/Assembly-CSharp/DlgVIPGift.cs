using System.Collections.Generic;

public class DlgVIPGift : DlgPanel
{
	public enum CellState
	{
		State_Todo = 0,
		State_Buy = 1,
		State_Done = 2
	}

	public DlgScrollView ScrollView;

	private UEHostVip mVip;

	private List<int> mGiftID = new List<int>();

	private List<CellState> mGiftState = new List<CellState>();

	private int mScrollToIndex;

	public override void OnInit()
	{
		base.OnInit();
		UpDateUI();
	}

	public void UpDateUI()
	{
		if (UEGlobal.GetHostUser() == null)
		{
			return;
		}
		mVip = UEGlobal.GetHostUser().VipInfo;
		if (mVip == null)
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		mGiftState.Clear();
		for (int i = 1; i < vipConfig.level_conf.Length; i++)
		{
			if ((mVip.VipGiftReceived & (1 << i)) > 0)
			{
				mGiftState.Add(CellState.State_Done);
			}
			else if (i > mVip.VipLevel)
			{
				mGiftState.Add(CellState.State_Todo);
			}
			else
			{
				mGiftState.Add(CellState.State_Buy);
			}
		}
		mGiftID.Clear();
		for (int j = 1; j < vipConfig.level_conf.Length; j++)
		{
			mGiftID.Add(vipConfig.level_conf[j].award_content_id);
		}
		if (ScrollView != null)
		{
			ScrollView.Clear();
			if (mVip.VipLevel < 15)
			{
				ScrollView.Init(15, OnCreateScrollCell);
			}
			else
			{
				ScrollView.Init(vipConfig.level_conf.Length - 1, OnCreateScrollCell);
			}
			ScrollView.UpdateView();
			if (GetIndexForBuy() > 0)
			{
				mScrollToIndex = GetIndexForBuy() - 1;
				ScrollView._scrollTo = true;
			}
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgVipGiftCell component = item.GetComponent<DlgVipGiftCell>();
		if (component != null)
		{
			component.Init(mGiftID[index], index, mGiftState[index]);
		}
	}

	private int GetIndexForBuy()
	{
		int result = -1;
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return result;
		}
		if (UEGlobal.GetHostUser() == null)
		{
			return result;
		}
		mVip = UEGlobal.GetHostUser().VipInfo;
		if (mVip == null)
		{
			return result;
		}
		for (int i = 1; i < vipConfig.level_conf.Length; i++)
		{
			if ((mVip.VipGiftReceived & (1 << i)) == 0)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	protected override void Tick()
	{
		base.Tick();
		if (ScrollView != null && ScrollView._scrollTo)
		{
			ScrollView.ScrollToCell(mScrollToIndex);
			ScrollView._scrollTo = false;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mGiftID = null;
		mGiftState = null;
	}
}
