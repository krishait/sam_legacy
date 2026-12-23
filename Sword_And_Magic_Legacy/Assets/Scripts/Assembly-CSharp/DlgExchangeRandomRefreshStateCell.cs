using UnityEngine;

public class DlgExchangeRandomRefreshStateCell : DlgGridCell
{
	public GameObject HaveObj;

	public GameObject haventObj;

	public GameObject LeftTimeObj;

	public UILabel LeftTimeLabel;

	private UECounter mCount;

	public override void OnInit()
	{
		base.OnInit();
		mCount = new UECounter();
		mCount.period = 1000u;
		RefreshTime();
	}

	protected override void Tick()
	{
		base.Tick();
		if (UEGlobal.GetExchangeRandomMan() == null)
		{
			return;
		}
		int leftSecond = UEGlobal.GetExchangeRandomMan().GetLeftSecond(base.Index);
		bool flag = leftSecond < 0;
		if (HaveObj != null)
		{
			HaveObj.SetActive(flag);
		}
		if (haventObj != null)
		{
			haventObj.SetActive(!flag);
		}
		if (flag)
		{
			return;
		}
		if (leftSecond > UEGlobal.GetExchangeRandomMan().GetRefreshInternal())
		{
			if (LeftTimeObj != null)
			{
				LeftTimeObj.SetActive(false);
			}
			if (LeftTimeLabel != null)
			{
				LeftTimeLabel.gameObject.SetActive(false);
			}
			return;
		}
		if (LeftTimeObj != null)
		{
			LeftTimeObj.SetActive(true);
		}
		if (LeftTimeLabel != null)
		{
			LeftTimeLabel.gameObject.SetActive(true);
		}
		if (mCount != null && mCount.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			RefreshTime();
		}
	}

	private void RefreshTime()
	{
		if (LeftTimeLabel != null)
		{
			int leftSecond = UEGlobal.GetExchangeRandomMan().GetLeftSecond(base.Index);
			LeftTimeLabel.text = UIUtility.TimeToString(leftSecond);
		}
	}
}
