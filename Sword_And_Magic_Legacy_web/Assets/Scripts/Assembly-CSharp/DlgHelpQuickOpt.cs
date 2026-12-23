public class DlgHelpQuickOpt : DlgPanel
{
	public DlgInventoryItem _itemDlg;

	public DlgButton _putOnBtn;

	public UILabel _optTitle;

	public UILabel _optDesc;

	private UEIvtrItem mOptItem;

	public override void OnInit()
	{
		base.OnInit();
		if (_putOnBtn != null)
		{
			_putOnBtn.SetOnClickCallback(PutOnBtnOnClick);
		}
	}

	public void Init(int itemId, string optDesc)
	{
		mOptItem = UEIvtrItem.CreateItem((uint)itemId, 0u, 1);
		if (_itemDlg != null)
		{
			_itemDlg.SetItem(mOptItem);
			_optTitle.text = mOptItem.GetNameDesc();
			_optDesc.text = optDesc;
		}
	}

	private void PutOnBtnOnClick()
	{
		Close();
		if (mOptItem != null)
		{
			int slot = UEGlobal.GetHostEquipPack().FindItem(mOptItem.Tid);
			mOptItem.Use(IVTR_TYPE.IVTR_EQUIP_PACK, slot);
		}
	}

	public void SetOptItem(int itemId)
	{
		mOptItem = UEIvtrItem.CreateItem((uint)itemId, 0u, 1);
		if (mOptItem != null)
		{
			mOptItem.GetDetailDataFromLocal();
		}
	}
}
