public class DlgArena3V3Award : DlgPanel
{
	public DlgGridView MoneyGridView;

	public DlgGridView CashGridView;

	private ARENA_CONFIG mConfig;

	public override void OnInit()
	{
		base.OnInit();
		mConfig = UEDataUtil.GetArenaConfig();
		if (mConfig != null)
		{
			if (MoneyGridView != null)
			{
				MoneyGridView.Init(mConfig.moneyAwards.Length, MoneyCellCreate);
				MoneyGridView.UpdateView();
			}
			if (CashGridView != null)
			{
				CashGridView.Init(mConfig.cashAwards.Length, CashCellCreate);
				CashGridView.UpdateView();
			}
		}
	}

	private void MoneyCellCreate(DlgGridCell cell, int index)
	{
		DlgArena3V3AwardItem component = cell.GetComponent<DlgArena3V3AwardItem>();
		if (!(component != null))
		{
			return;
		}
		int num = mConfig.moneyAwards.Length - index - 1;
		component.SetInfo(mConfig.moneyAwards[num], num);
		if (component.Bg1 != null && component.Bg2 != null)
		{
			if (index % 2 == 0)
			{
				component.Bg1.SetActive(true);
				component.Bg1.SetActive(false);
			}
			else
			{
				component.Bg1.SetActive(false);
				component.Bg1.SetActive(true);
			}
		}
	}

	private void CashCellCreate(DlgGridCell cell, int index)
	{
		DlgArena3V3AwardItem component = cell.GetComponent<DlgArena3V3AwardItem>();
		if (!(component != null))
		{
			return;
		}
		int num = mConfig.cashAwards.Length - index - 1;
		component.SetInfo(mConfig.cashAwards[num], num);
		if (component.Bg1 != null && component.Bg2 != null)
		{
			if (index % 2 == 0)
			{
				component.Bg1.SetActive(true);
				component.Bg1.SetActive(false);
			}
			else
			{
				component.Bg1.SetActive(false);
				component.Bg1.SetActive(true);
			}
		}
	}
}
