using UnityEngine;

public class DlgAchievementGridCell : DlgGridCell
{
	public UILabel _subCategoryName;

	public UISprite _subCategoryBg;

	public UISprite _subCategoryIcon;

	public UILabel _finishedState;

	public DlgAdventureAchieve.SubCategory _data;

	private UECounter mCntFreshInfo;

	public void Init(int index, DlgAdventureAchieve.SubCategory subCategory)
	{
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 1000u;
		mCntFreshInfo.Reset();
		base.Index = index;
		_data = subCategory;
		if (_subCategoryName != null)
		{
			_subCategoryName.text = _data.name;
		}
		if (_subCategoryIcon != null)
		{
			UEUITools.SetSpriteName(_subCategoryIcon, subCategory.typeIcon);
		}
		if (_finishedState != null)
		{
			_finishedState.text = subCategory.curFinishedCount + "/" + subCategory.maxCount;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > 500)
			{
				Refresh();
				mCntFreshInfo.Reset();
			}
		}
	}

	public void Refresh()
	{
		bool isShow = false;
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan != null)
		{
			for (int i = 0; i < _data.achievementList.Count; i++)
			{
				if (hostTaskMan.CanGetTaskAward(_data.achievementList[i]))
				{
					isShow = true;
				}
			}
		}
		ShowRedPoint(isShow, RedPointType.Yellow);
	}
}
