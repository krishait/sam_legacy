public class DlgAutoMatchCell : DlgGridCell
{
	public DlgCheckBox checkBox;

	public UISprite IconSp;

	public UILabel NameLabel;

	public UILabel DescLabel;

	public DlgGridView StarGridView;

	private UIDataAutoMatch mData;

	private DYNAMIC_INSTANCE_CONFIG mDungeonConfig;

	public void SetInfo(UIDataAutoMatch data, bool prefSelect, bool PrefDelete)
	{
		mData = data;
		if (mData == null)
		{
			return;
		}
		mDungeonConfig = UEDataUtil.GetDungeonConfig(mData.DungeonId);
		if (mDungeonConfig == null)
		{
			return;
		}
		bool isChecked = false;
		if (!prefSelect && !PrefDelete)
		{
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (hostPlayerLevel >= mData.DefaultCheckMinLv && hostPlayerLevel <= mData.DefaultCheckMaxLv)
			{
				isChecked = true;
			}
		}
		else
		{
			isChecked = prefSelect;
		}
		if (checkBox != null)
		{
			checkBox.SetChecked(isChecked);
		}
		if (IconSp != null)
		{
			UEUITools.SetSpriteName(IconSp, UEDungeon.GetDungeonIcon((UEDungeon.DUNGEON_TYPE)mDungeonConfig.type, false));
		}
		if (NameLabel != null)
		{
			NameLabel.text = ((UEGlobal.GetDungeon() == null) ? string.Empty : UEGlobal.GetDungeon().GetNameWithDiffculty(mDungeonConfig));
		}
		if (DescLabel != null)
		{
			DescLabel.text = mData.Desc;
		}
		if (StarGridView != null)
		{
			StarGridView.Init(mData.StartNum, StarCellCreate);
			StarGridView.UpdateView();
		}
	}

	private void StarCellCreate(DlgGridCell cell, int index)
	{
	}

	public bool IsCheck()
	{
		if (checkBox != null)
		{
			return checkBox.IsChecked();
		}
		return false;
	}

	public uint GetDungeonId()
	{
		if (mDungeonConfig != null)
		{
			return mDungeonConfig.id;
		}
		return 0u;
	}

	public UEDungeon.DUNGEON_TYPE GetDungeonType()
	{
		if (mDungeonConfig != null)
		{
			return (UEDungeon.DUNGEON_TYPE)mDungeonConfig.type;
		}
		return UEDungeon.DUNGEON_TYPE.ERROR;
	}

	public void ChangeCheckState()
	{
		if (checkBox != null)
		{
			bool flag = checkBox.IsChecked();
			checkBox.SetChecked(!flag);
		}
	}
}
