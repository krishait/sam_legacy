using System.Collections.Generic;

public class DlgEquipSoulReinforceSuc : DlgPanel
{
	public UILabel PreLvLabel;

	public UILabel CurLvLabel;

	public DlgEquipSoulPropCell BaseProp;

	public DlgGridView AddonPropView;

	private UEIvtrEquipSoul mSoul;

	private List<AddonProp> mPreAddonLst;

	public void SetInfo(UEIvtrEquipSoul soul, int preLv, AddonProp preBaseProp, List<AddonProp> preAddonLst)
	{
		if (soul != null)
		{
			mPreAddonLst = preAddonLst;
			mSoul = soul;
			if (PreLvLabel != null)
			{
				PreLvLabel.text = preLv.ToString();
			}
			if (CurLvLabel != null)
			{
				CurLvLabel.text = soul.GetReinforceLv().ToString();
			}
			if (BaseProp != null)
			{
				BaseProp.SetPropInfo(preBaseProp, soul.BaseAddonProp);
			}
			if (AddonPropView != null)
			{
				AddonPropView.Init(soul.AddonPropLst.Count, AddonPropCellCreate);
				AddonPropView.UpdateView();
			}
		}
	}

	private void AddonPropCellCreate(DlgGridCell cell, int index)
	{
		DlgEquipSoulPropCell cellComponent = cell.GetCellComponent<DlgEquipSoulPropCell>(0);
		if (cellComponent == null)
		{
			return;
		}
		AddonProp addonProp = null;
		bool flag = false;
		bool isNew = true;
		if (mPreAddonLst != null)
		{
			for (int i = 0; i < mPreAddonLst.Count; i++)
			{
				if (mPreAddonLst[i].refineAddonConf == null || mSoul.AddonPropLst[index].refineAddonConf == null || mPreAddonLst[i].refineAddonConf.id != mSoul.AddonPropLst[index].refineAddonConf.id)
				{
					continue;
				}
				isNew = false;
				if (mPreAddonLst[i].isInt)
				{
					if (mPreAddonLst[i].intValue == mSoul.AddonPropLst[index].intValue)
					{
						flag = true;
					}
				}
				else if (mPreAddonLst[i].floatValue == mSoul.AddonPropLst[index].floatValue)
				{
					flag = true;
				}
				if (!flag)
				{
					addonProp = mPreAddonLst[i];
				}
				break;
			}
		}
		if (addonProp != null)
		{
			cellComponent.SetPropInfo(addonProp, mSoul.AddonPropLst[index], isNew);
		}
		else
		{
			cellComponent.SetPropInfo(mSoul.AddonPropLst[index], null, isNew);
		}
	}
}
