using UnityEngine;

public class DlgHomeAuctionMain : DlgPanel
{
	public DlgTabView main_Tab;

	private string[] tabNames;

	private const int tabNum = 2;

	public DlgHostTreasure treasure;

	public UILabel homeCash_Label;

	public DlgButton homeCash_Button;

	public UISprite homeCash_Sprite;

	private DlgPanel auctionFilter;

	private DlgPanel auctionFilter2;

	private UECounter fresh_counter;

	private const int FRESH_PERIOD = 1000;

	private int selected_Tab_Index;

	public override void OnInit()
	{
		base.OnInit();
		fresh_counter = new UECounter();
		fresh_counter.period = 1000u;
		fresh_counter.Reset();
		fresh_counter.pause = false;
		tabNames = new string[2];
		for (int i = 0; i < tabNames.Length; i++)
		{
			tabNames[i] = UEGlobal.GetString("HOME_AUCTION_TAB" + (i + 1));
		}
		if (main_Tab != null)
		{
			main_Tab.Init(tabNames, OnSelectTab);
			main_Tab.UpdateView(0);
		}
		if (homeCash_Button != null)
		{
			homeCash_Button.SetOnClickCallback(OnHomeCashButtionClick);
		}
		DATA_TYPE dt;
		DATA_ESSENCE dATA_ESSENCE = (DATA_ESSENCE)UEGlobal.GetDataMan().GetData(2523u, ID_SPACE.ID_SPACE_ESSENCE, out dt);
		if (dATA_ESSENCE != null && homeCash_Sprite != null)
		{
			UEUITools.SetSpriteName(homeCash_Sprite, UIUtility.GetIconName(dATA_ESSENCE.item_prop.icon_path));
		}
		selected_Tab_Index = 0;
		UpdateHomeCashInfo();
	}

	private void OnSelectTab(DlgGridCell item, int index)
	{
		switch (index)
		{
		case 0:
			if (auctionFilter2 != null)
			{
				auctionFilter2.Close();
			}
			if (auctionFilter == null)
			{
				auctionFilter = UIManager.Instance.OpenDialog<DlgHomeAuctionFilter>();
			}
			else if (!auctionFilter.IsShow())
			{
				auctionFilter.Show();
			}
			selected_Tab_Index = index;
			break;
		case 1:
			if (auctionFilter != null)
			{
				auctionFilter.Close();
			}
			if (auctionFilter2 == null)
			{
				auctionFilter2 = UIManager.Instance.OpenDialog<DlgHomeAuctionFilterBuy>();
			}
			else if (!auctionFilter2.IsShow())
			{
				auctionFilter2.Show();
			}
			selected_Tab_Index = index;
			break;
		}
		UpdateHomeCashInfo();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (main_Tab != null)
		{
			main_Tab.SelectCell(selected_Tab_Index);
		}
	}

	public override void Hide()
	{
		base.Hide();
		if (auctionFilter != null)
		{
			auctionFilter.Hide();
		}
		if (auctionFilter2 != null)
		{
			auctionFilter2.Hide();
		}
	}

	public override void Close()
	{
		base.Close();
		if (auctionFilter != null)
		{
			auctionFilter.Close();
		}
		if (auctionFilter2 != null)
		{
			auctionFilter2.Close();
		}
	}

	private void OnHomeCashButtionClick()
	{
		UEGlobal.GetLinkOperateMan().LinkOperate(UELinkOperateMan.LinkID.HomeWelfare);
	}

	private void UpdateHomeCashInfo()
	{
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		if (homeCash_Label != null)
		{
			homeCash_Label.text = itemNum.ToString();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (fresh_counter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			if (fresh_counter.IncCounter((uint)cnt))
			{
				UpdateHomeCashInfo();
				fresh_counter.Reset();
			}
		}
	}

	public void SelectTab(int index)
	{
		if (main_Tab != null && index >= 0 && index < main_Tab.GetCellCount())
		{
			main_Tab.SelectCell(index);
		}
	}
}
