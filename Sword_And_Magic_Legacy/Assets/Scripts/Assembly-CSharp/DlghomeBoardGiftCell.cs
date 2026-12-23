using System.Collections.Generic;

public class DlghomeBoardGiftCell : DlgFoldingScrollCell
{
	public string Home_low_bag_ico = "Home_low_bag_ico";

	public string Home_middle_bag_ico = "Home_middle_bag_ico";

	public string Home_best_bag_ico = "Home_best_bag_ico";

	public UISprite sprite;

	public UILabel nameLabel;

	public UILabel countLabel;

	public DlgGridView dlgGridView;

	private List<uint> mInfos = new List<uint>();

	public void Init(int num, HOME_VISIT_CONFIG.GIFT_BAG_TYPE type, bool isHost)
	{
		if (sprite != null)
		{
			string spriteName = string.Empty;
			switch (type)
			{
			case HOME_VISIT_CONFIG.GIFT_BAG_TYPE.High:
				spriteName = Home_best_bag_ico;
				break;
			case HOME_VISIT_CONFIG.GIFT_BAG_TYPE.Middle:
				spriteName = Home_middle_bag_ico;
				break;
			case HOME_VISIT_CONFIG.GIFT_BAG_TYPE.Low:
				spriteName = Home_low_bag_ico;
				break;
			}
			UEUITools.SetSpriteName(sprite, spriteName);
		}
		if (nameLabel != null)
		{
			nameLabel.text = UEGlobal.GetString("HOME_BOARD_GIFTBAG_" + (int)type);
		}
		if (countLabel != null)
		{
			countLabel.text = num.ToString();
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			mInfos = homelandMan.GetHomeGiftBagItemByType(type, isHost);
		}
		if (dlgGridView != null)
		{
			dlgGridView.Init(mInfos.Count, CellCreate, OnSelectCell);
			dlgGridView.UpdateView();
		}
	}

	private void CellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem cellComponent = cell.GetCellComponent<DlgInventoryItem>(0);
		if (cellComponent != null && index < mInfos.Count)
		{
			cellComponent.SetItem(mInfos[index]);
		}
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		if (index < mInfos.Count)
		{
			UIUtility.ShowIvtrItemHover(mInfos[index]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mInfos = null;
	}
}
