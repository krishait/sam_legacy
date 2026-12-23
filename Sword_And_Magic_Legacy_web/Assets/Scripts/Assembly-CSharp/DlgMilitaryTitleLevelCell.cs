using UnityEngine;

public class DlgMilitaryTitleLevelCell : DlgScrollCell
{
	public UILabel MilitaryName;

	public UISprite MilitaryIcon;

	public GameObject SelectBg;

	public UISprite[] stars;

	private UECounter mCounterForRedPoint;

	private UEMilitaryTitleMan mMilitaryTitleMan;

	private UEMilitaryTitleMan.MilitaryTitleCell cellData;

	public void Init(UEMilitaryTitleMan.MilitaryTitleCell data)
	{
		mMilitaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		cellData = data;
		if (data != null)
		{
			if (MilitaryName != null)
			{
				MilitaryName.text = data.name;
			}
			if (MilitaryIcon != null)
			{
				UEUITools.SetSpriteName(MilitaryIcon, data.icon);
			}
			if (stars != null)
			{
				for (int i = 0; i < stars.Length; i++)
				{
					if (i < data.starLevel)
					{
						stars[i].active = true;
					}
					else
					{
						stars[i].active = false;
					}
				}
			}
		}
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
		CheckRedPoint();
	}

	public void SetCellGray(bool gray)
	{
		if (MilitaryName != null)
		{
			UEUITools.SetGameObjectGray(MilitaryName.gameObject, gray);
		}
		if (MilitaryIcon != null)
		{
			UEUITools.SetGameObjectGray(MilitaryIcon.gameObject, gray);
		}
	}

	public void OnShowSelectBg(bool show)
	{
		if (SelectBg != null && SelectBg.activeSelf != show)
		{
			SelectBg.SetActive(show);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounterForRedPoint != null && mCounterForRedPoint.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			CheckRedPoint();
			mCounterForRedPoint.Reset();
		}
	}

	private void CheckRedPoint()
	{
		if (mMilitaryTitleMan != null && cellData != null && UEGlobal.GetHostPlayer() != null)
		{
			bool isShow = false;
			if (mMilitaryTitleMan.HaveCanInalySlotInBigLevel(cellData.bigLevel))
			{
				isShow = true;
			}
			if (cellData.bigLevel == UEGlobal.GetHostPlayer().MilitaryTitleBigLevel && mMilitaryTitleMan.CheckCanUpgrade())
			{
				isShow = true;
			}
			if (mMilitaryTitleMan.HaveCanUnlockSlot(cellData.bigLevel))
			{
				isShow = true;
			}
			ShowRedPoint(isShow);
		}
	}
}
