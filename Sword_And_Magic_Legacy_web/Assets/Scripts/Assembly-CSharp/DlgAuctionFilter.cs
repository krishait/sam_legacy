using System;
using System.Collections.Generic;
using GNET.Rpcdata;
using UnityEngine;

public class DlgAuctionFilter : DlgPanel
{
	public DlgScrollView TypeView;

	public DlgGridView AuctionView;

	public DlgButton SortBtn;

	public DlgButton DetailSearchBtn;

	public UILabel PageLabel;

	public DlgButton PageUpBtn;

	public DlgButton PageDownBtn;

	public DlgButton MailBtn;

	public UILabel SortLabel;

	public GameObject AscFlag;

	public GameObject DescFlag;

	public GameObject NoAuctionFlag;

	public UISlider _pageSlider;

	private bool isSliderOnceChangeFinish;

	private List<UIDataAuctionType> typeList;

	private List<AuctionDetail> mCurAuctionInfos;

	private UEAuctionMan mAuctionMan;

	private float PreRefreshTime;

	private float RefreshSpan = 10000f;

	private UECounter mCntFreshInfo;

	public int FRESH_DELTA_TIME = 500;

	public override void OnInit()
	{
		base.OnInit();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.period = (uint)FRESH_DELTA_TIME;
		mCntFreshInfo.Reset();
		if (UEGlobal.GetMailMan() != null)
		{
			UEGlobal.GetMailMan().RequestMailList();
		}
		mAuctionMan = UEGlobal.GetAuctionMan();
		typeList = UIDataUtil.GetLstAuctionType();
		if (typeList != null && TypeView != null)
		{
			TypeView.Init(typeList.Count, TypeCellCreate, TypeCellSelect);
			TypeView.UpdateView(0);
		}
		if (SortBtn != null)
		{
			SortBtn.SetOnClickCallback(SortClickHandler);
		}
		if (DetailSearchBtn != null)
		{
			DetailSearchBtn.SetOnClickCallback(DetailSearchClickHandler);
		}
		if (PageUpBtn != null)
		{
			PageUpBtn.SetOnClickCallback(PageUpClickHandler);
		}
		if (PageDownBtn != null)
		{
			PageDownBtn.SetOnClickCallback(PageDownClickHandler);
		}
		if (MailBtn != null)
		{
			MailBtn.SetOnClickCallback(MailClickHandler);
		}
		if (AuctionView != null)
		{
			AuctionView.Init(0, AuctionCellCreate, AuctionCellSelect);
			AuctionView.UpdateView();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		CheckAuctionMail();
		if (mAuctionMan != null)
		{
			string text = string.Empty;
			UEAuctionMan.SORT_TYPE sORT_TYPE = UEAuctionMan.SORT_TYPE.HIGHT_TO_LOW;
			switch (mAuctionMan.CurSortConditon.PriorType)
			{
			case UEAuctionMan.PRIOR_TYPE.PRICE:
				text = UEGlobal.GetString("AUCTION_PRIOR_PRICE");
				sORT_TYPE = mAuctionMan.CurSortConditon.Price_sort;
				break;
			case UEAuctionMan.PRIOR_TYPE.QUALITY:
				text = UEGlobal.GetString("AUCTION_PRIOR_QUALITY");
				sORT_TYPE = mAuctionMan.CurSortConditon.Quality_sort;
				break;
			case UEAuctionMan.PRIOR_TYPE.USE_LEVEL:
				text = UEGlobal.GetString("AUCTION_PRIOR_USE_LEVEL");
				sORT_TYPE = mAuctionMan.CurSortConditon.Use_level_sort;
				break;
			}
			if (SortLabel != null)
			{
				SortLabel.text = text;
			}
			if (AscFlag != null)
			{
				AscFlag.SetActive(sORT_TYPE == UEAuctionMan.SORT_TYPE.LOW_TO_HIGHT);
			}
			if (DescFlag != null)
			{
				DescFlag.SetActive(sORT_TYPE == UEAuctionMan.SORT_TYPE.HIGHT_TO_LOW);
			}
		}
	}

	private void UpdateSlider()
	{
		if (UICamera.hoveredObject == null || UICamera.hoveredObject != _pageSlider.thumb.gameObject || mAuctionMan == null)
		{
			_pageSlider.onChange.Clear();
			if (mAuctionMan.TotalPage > 1)
			{
				_pageSlider.value = (float)mAuctionMan.CurPage / (float)(mAuctionMan.TotalPage - 1);
			}
			else
			{
				_pageSlider.value = 0f;
			}
			_pageSlider.onDragFinished = SliderValueChange;
		}
	}

	private void SliderValueChange()
	{
		isSliderOnceChangeFinish = true;
		if (mAuctionMan != null)
		{
			mAuctionMan.CurPage = (uint)Math.Round(_pageSlider.value * (float)(mAuctionMan.TotalPage - 1));
		}
	}

	private void TypeCellCreate(DlgGridCell cell, int index)
	{
		DlgAuctionType component = cell.GetComponent<DlgAuctionType>();
		if (component != null)
		{
			component.InitInfo(typeList[index]);
		}
	}

	private void TypeCellSelect(DlgGridCell cell, int index)
	{
		DlgAuctionType component = cell.GetComponent<DlgAuctionType>();
		if (component != null)
		{
			component.Select();
		}
	}

	public void SetAuctionInfo(List<AuctionDetail> auctionIds)
	{
		if (mAuctionMan == null || auctionIds == null)
		{
			return;
		}
		PreRefreshTime = UETimeUtil.GetMilliSecond();
		mCurAuctionInfos = auctionIds;
		if (NoAuctionFlag != null)
		{
			NoAuctionFlag.SetActive(auctionIds.Count == 0);
		}
		if (AuctionView != null && mCurAuctionInfos != null)
		{
			AuctionView.Init(mCurAuctionInfos.Count, AuctionCellCreate, AuctionCellSelect);
			AuctionView.UpdateView();
		}
		if (PageUpBtn != null)
		{
			if (mAuctionMan.CurPage == 0)
			{
				PageUpBtn.SetEnable(false);
			}
			else
			{
				PageUpBtn.SetEnable(true);
			}
		}
		if (PageDownBtn != null)
		{
			if (mAuctionMan.CurPage >= mAuctionMan.TotalPage - 1 || mAuctionMan.TotalPage == 0)
			{
				PageDownBtn.SetEnable(false);
			}
			else
			{
				PageDownBtn.SetEnable(true);
			}
		}
		if (PageLabel != null)
		{
			if (mAuctionMan.TotalPage == 0)
			{
				PageLabel.text = "0/0";
			}
			else
			{
				PageLabel.text = mAuctionMan.CurPage + 1 + "/" + mAuctionMan.TotalPage;
			}
		}
		UpdateSlider();
	}

	private void AuctionCellCreate(DlgGridCell cell, int index)
	{
		DlgAuctionFilterCell component = cell.GetComponent<DlgAuctionFilterCell>();
		if (component != null)
		{
			component.SetAuctionInfo(mCurAuctionInfos[index]);
		}
	}

	private void AuctionCellSelect(DlgGridCell cell, int index)
	{
		DlgAuctionFilterCell component = cell.GetComponent<DlgAuctionFilterCell>();
		if (component != null)
		{
			component.Buy();
		}
	}

	private void SortClickHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgAuctionSortSetting>();
	}

	private void DetailSearchClickHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgAuctionSearch>();
	}

	private void PageUpClickHandler()
	{
		if (mAuctionMan != null && mAuctionMan.CurPage != 0)
		{
			mAuctionMan.CurPage--;
			mAuctionMan.AuctionSearch();
		}
	}

	private void PageDownClickHandler()
	{
		if (mAuctionMan != null && mAuctionMan.CurPage < mAuctionMan.TotalPage - 1)
		{
			mAuctionMan.CurPage++;
			mAuctionMan.AuctionSearch();
		}
	}

	public void BuyOk()
	{
		MailBtn.SetEnable(true);
		MailBtn.ShowSurroundEffect(true);
		MailBtn.SetGray(false);
	}

	private void MailClickHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgChatMain>();
		UEGlobal.GetUIMan().OpenDialog<DlgChatMail>();
		UEGlobal.GetUIMan().CloseDialog<DlgChatFriend>();
	}

	protected override void Tick()
	{
		base.Tick();
		float num = (float)UETimeUtil.GetMilliSecond() - PreRefreshTime;
		if (num > RefreshSpan)
		{
			PreRefreshTime = UETimeUtil.GetMilliSecond();
			UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
			if (auctionMan != null)
			{
				auctionMan.AuctionSearch();
			}
		}
		if (isSliderOnceChangeFinish && mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > FRESH_DELTA_TIME)
			{
				isSliderOnceChangeFinish = false;
				mAuctionMan.AuctionSearch();
				mCntFreshInfo.Reset();
			}
		}
	}

	public void CheckAuctionMail()
	{
		bool flag = false;
		UEMailMan mailMan = UEGlobal.GetMailMan();
		if (mailMan != null)
		{
			List<UEMailMan.MailInfo> mailList = mailMan.GetMailList();
			for (int i = 0; i < mailList.Count; i++)
			{
				if (mailList[i].header != null && mailList[i].header.sender_type == 1 && mailList[i].HasAttach())
				{
					flag = true;
					break;
				}
			}
		}
		if (MailBtn != null)
		{
			MailBtn.SetEnable(flag);
			MailBtn.ShowSurroundEffect(flag);
			MailBtn.SetGray(!flag);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		typeList = null;
		mCurAuctionInfos = null;
	}
}
