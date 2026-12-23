public class DlgFightPointSubCategoryCell : DlgGridCell
{
	public UILabel _subCategoryName;

	public UISprite _subCategoryBg;

	public UISprite _subCategoryIcon;

	public UILabel _finishedState;

	public DlgFightPoint.FightPowerSubCategory _data;

	private UECounter mCntFreshInfo;

	public void Init(int index, DlgFightPoint.FightPowerSubCategory subCategory)
	{
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = 1000u;
		mCntFreshInfo.Reset();
		if (subCategory == null)
		{
			return;
		}
		base.Index = index;
		_data = subCategory;
		if (_subCategoryName != null)
		{
			_subCategoryName.text = _data.data.name;
		}
		if (_subCategoryIcon != null)
		{
			if (string.IsNullOrEmpty(_data.data.icon))
			{
				_subCategoryIcon.spriteName = string.Empty;
			}
			else
			{
				UEUITools.SetSpriteName(_subCategoryIcon, _data.data.icon);
			}
		}
		if (_finishedState != null)
		{
			_finishedState.text = string.Empty;
		}
	}
}
