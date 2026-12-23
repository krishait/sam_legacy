using UEServantDef;
using UnityEngine;

public class DlgServantStoneItemCell : DlgGridCell
{
	public DlgInventoryItem IvtrItem;

	public DlgButton UseBtn;

	public UILabel AddExpCountLabel;

	private DlgButton mIvtrItemBtn;

	private ExpStoneType mType;

	private bool mIsClick;

	public void Init(ExpStoneType type)
	{
		mType = type;
		if (UseBtn != null)
		{
			UseBtn.SetOnClickCallback(UseStoneBtnOnClick);
			UseBtn.SetKeepPressTickCallback(UseStoneBtnOnPress);
		}
		if (IvtrItem != null)
		{
			IvtrItem.SetItem(UEServantUitl.GetServantExpStoneID(type));
			mIvtrItemBtn = IvtrItem.GetComponent<DlgButton>();
			if (mIvtrItemBtn != null)
			{
				mIvtrItemBtn.SetOnClickCallback(IvtrItemOnClick);
			}
			if (AddExpCountLabel != null)
			{
				AddExpCountLabel.text = UIUtility.GetExpText(UEServantUitl.GetAddExp(type));
			}
		}
	}

	public void IvtrItemOnClick()
	{
		UIUtility.ShowIvtrItemHover(UEServantUitl.GetServantExpStoneID(mType));
	}

	private void UseStoneBtnOnClick()
	{
		mIsClick = true;
		UseStoneBtnOnPress();
	}

	private void UseStoneBtnOnPress()
	{
		DlgServantExpStone dialog = UEGlobal.GetUIMan().GetDialog<DlgServantExpStone>();
		if (dialog != null && dialog.ServantView != null)
		{
			DlgServantExpStoneCell dlgServantExpStoneCell = dialog.ServantView.GetSelectedCell() as DlgServantExpStoneCell;
			if (dlgServantExpStoneCell != null && dlgServantExpStoneCell.Item != null)
			{
				if (dlgServantExpStoneCell.Item.Level < dlgServantExpStoneCell.Item.GetMaxLevel())
				{
					int num = 0;
					long num2 = UEServantUitl.GetAddExp(mType);
					if (num2 != 0)
					{
						num = Mathf.CeilToInt((float)(dlgServantExpStoneCell.Item.GetMaxLevelExp() - dlgServantExpStoneCell.Item.Exp) / (float)num2);
					}
					int servantExpStoneCount = UEServantUitl.GetServantExpStoneCount(mType);
					if (num != 0 && servantExpStoneCount >= num && !mIsClick)
					{
						UEC2SCmd.CmdPlayerFeedServant(dlgServantExpStoneCell.Item.GetID(), num, UEServantUitl.GetServantExpStoneID(mType));
					}
					else if (servantExpStoneCount > 0 && !mIsClick)
					{
						UEC2SCmd.CmdPlayerFeedServant(dlgServantExpStoneCell.Item.GetID(), servantExpStoneCount, UEServantUitl.GetServantExpStoneID(mType));
					}
					else if (servantExpStoneCount > 0 && mIsClick)
					{
						UEC2SCmd.CmdPlayerFeedServant(dlgServantExpStoneCell.Item.GetID(), 1, UEServantUitl.GetServantExpStoneID(mType));
					}
					else
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_EXP_STONE_NOT_ENOUGH"));
					}
				}
				else
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("SERVANT_LEVEL_MAX"));
				}
			}
		}
		if (mIsClick)
		{
			mIsClick = false;
		}
	}
}
