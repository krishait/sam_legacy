using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgAuctionInquiry : DlgChild
{
	private enum AUCTION_LAYER
	{
		MAIN = 0,
		SUB = 1,
		LEAF = 2
	}

	public DlgButton CancelBtn;

	public DlgButton OkBtn;

	public DlgButton MainTypeBtn;

	public DlgButton SubTypeBtn;

	public DlgButton LeafTypeBtn;

	public UILabel MainTypeLabel;

	public UILabel SubTypeLabel;

	public UILabel LeafTypeLabel;

	public UILabel MinLevelLabel;

	public UILabel MaxLevelLabel;

	public UILabel MinQualityLabel;

	public UILabel MaxQualityLabel;

	public UISlider MinLevelSlider;

	public UISlider MaxLevelSlider;

	public UISlider MinQualitySlider;

	public UISlider MaxQualitySlider;

	public GameObject CateGoryRoot;

	public DlgScrollView CategoryView;

	public DlgButton CateGoryBtn;

	private UEAuctionConf mConfig;

	private List<UEAuctionConf.AuctionConfType> mCurMainConf = new List<UEAuctionConf.AuctionConfType>();

	private List<UEAuctionConf.AuctionConfType> mCurSubConf = new List<UEAuctionConf.AuctionConfType>();

	private List<UEAuctionConf.AuctionConfType> mCurLeafConf = new List<UEAuctionConf.AuctionConfType>();

	private int mCurMainType;

	private int mCurSubType;

	private int mCurLeafType;

	private int mCurMinLevel;

	private int mCurMaxLevel;

	private int mCurMinQuality;

	private int mCurMaxQuality;

	private AUCTION_LAYER mCurSelectType;

	public override void OnInit()
	{
		base.OnInit();
		mConfig = UEGlobal.GetXmlConfigMan().GetConfig<UEAuctionConf>(UEXmlConfigMan.ConfigType.Auction);
		if (MainTypeBtn != null)
		{
			MainTypeBtn.SetOnClickCallback(MainTypeClickHandler);
		}
		if (SubTypeBtn != null)
		{
			SubTypeBtn.SetOnClickCallback(SubTypeClickHandler);
		}
		if (LeafTypeBtn != null)
		{
			LeafTypeBtn.SetOnClickCallback(LeafTypeClickHandler);
		}
		if (CateGoryRoot != null)
		{
			CateGoryRoot.SetActive(false);
		}
		if (MinLevelSlider != null)
		{
			MinLevelSlider.onChange.Add(new EventDelegate(MinLevelSliderChange));
		}
		if (MaxLevelSlider != null)
		{
			MaxLevelSlider.onChange.Add(new EventDelegate(MaxLevelSliderChange));
		}
		if (MinQualitySlider != null)
		{
			MinQualitySlider.numberOfSteps = UEDataUtil.GetSpecialIDConfig().auction_filter_open_max_quality;
			MinQualitySlider.onChange.Add(new EventDelegate(MinQualitySliderChange));
		}
		if (MaxQualitySlider != null)
		{
			MaxQualitySlider.numberOfSteps = UEDataUtil.GetSpecialIDConfig().auction_filter_open_max_quality;
			MaxQualitySlider.onChange.Add(new EventDelegate(MaxQualitySliderChange));
		}
		if (CancelBtn != null)
		{
			CancelBtn.SetOnClickCallback(CancelClickHandler);
		}
		if (OkBtn != null)
		{
			OkBtn.SetOnClickCallback(OkClickHander);
		}
		if (CateGoryBtn != null)
		{
			CateGoryBtn.SetOnClickCallback(HideCateGoryView);
		}
		if (UEGlobal.GetAuctionMan() != null)
		{
			UEAuctionMan.LimitCondition curLimitConditon = UEGlobal.GetAuctionMan().CurLimitConditon;
			mCurMinLevel = curLimitConditon.Item_level_l;
			int playerMaxLevelLimit = UEGlobal.GetPlayerMaxLevelLimit();
			if (MinLevelSlider != null)
			{
				MinLevelSlider.value = (float)(int)curLimitConditon.Item_level_l / (float)playerMaxLevelLimit;
			}
			if (MinLevelLabel != null)
			{
				MinLevelLabel.text = UEGlobal.GetString("LEVEL") + mCurMinLevel;
			}
			mCurMaxLevel = curLimitConditon.Item_level_u;
			if (MaxLevelSlider != null)
			{
				MaxLevelSlider.value = (float)(int)curLimitConditon.Item_level_u / (float)playerMaxLevelLimit;
			}
			if (MaxLevelLabel != null)
			{
				MaxLevelLabel.text = UEGlobal.GetString("LEVEL") + mCurMaxLevel;
			}
			mCurMinQuality = curLimitConditon.Item_quality_l;
			if (MinQualitySlider != null)
			{
				MinQualitySlider.value = GetPercentByQuality(curLimitConditon.Item_quality_l);
			}
			if (MinQualityLabel != null)
			{
				MinQualityLabel.text = UEUtility.GetQualityName(mCurMinQuality);
			}
			mCurMaxQuality = curLimitConditon.Item_quality_u;
			if (MaxQualitySlider != null)
			{
				MaxQualitySlider.value = GetPercentByQuality(curLimitConditon.Item_quality_u);
			}
			if (MaxQualityLabel != null)
			{
				MaxQualityLabel.text = UEUtility.GetQualityName(mCurMaxQuality);
			}
			ReSetMainConf();
			SelectAuctionType(AUCTION_LAYER.MAIN, UEGlobal.GetAuctionMan().CacheMainType);
			ReSetSubConf();
			SelectAuctionType(AUCTION_LAYER.SUB, UEGlobal.GetAuctionMan().CacheSubType);
			ReSetLeafConf();
			SelectAuctionType(AUCTION_LAYER.LEAF, UEGlobal.GetAuctionMan().CacheLeafType);
		}
	}

	private float GetPercentByQuality(byte quality)
	{
		float value = (float)(quality - 1) / (float)(UEDataUtil.GetSpecialIDConfig().auction_filter_open_max_quality - 1);
		return Mathf.Clamp01(value);
	}

	private int GetQualityByPercent(float percent)
	{
		float num = (float)(UEDataUtil.GetSpecialIDConfig().auction_filter_open_max_quality - 1) * percent + 1f;
		return (int)Math.Round(num);
	}

	private void MainTypeClickHandler()
	{
		if (mCurMainConf.Count != 0)
		{
			mCurSelectType = AUCTION_LAYER.MAIN;
			if (CateGoryRoot != null)
			{
				CateGoryRoot.SetActive(true);
			}
			if (CategoryView != null)
			{
				CategoryView.Init(mCurMainConf.Count, CategoryCreate, CategorySelect);
				CategoryView.UpdateView();
			}
		}
	}

	private void SubTypeClickHandler()
	{
		if (mCurSubConf.Count != 0)
		{
			mCurSelectType = AUCTION_LAYER.SUB;
			if (CateGoryRoot != null)
			{
				CateGoryRoot.SetActive(true);
			}
			if (CategoryView != null)
			{
				CategoryView.Init(mCurSubConf.Count, CategoryCreate, CategorySelect);
				CategoryView.UpdateView();
			}
		}
	}

	private void LeafTypeClickHandler()
	{
		if (mCurLeafConf.Count != 0)
		{
			mCurSelectType = AUCTION_LAYER.LEAF;
			if (CateGoryRoot != null)
			{
				CateGoryRoot.SetActive(true);
			}
			if (CategoryView != null)
			{
				CategoryView.Init(mCurLeafConf.Count, CategoryCreate, CategorySelect);
				CategoryView.UpdateView();
			}
		}
	}

	private void CategoryCreate(DlgGridCell cell, int index)
	{
		List<UEAuctionConf.AuctionConfType> list = null;
		switch (mCurSelectType)
		{
		case AUCTION_LAYER.MAIN:
			list = mCurMainConf;
			break;
		case AUCTION_LAYER.SUB:
			list = mCurSubConf;
			break;
		case AUCTION_LAYER.LEAF:
			list = mCurLeafConf;
			break;
		}
		if (list != null && index < list.Count)
		{
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = list[index].name;
			}
		}
	}

	private void CategorySelect(DlgGridCell cell, int index)
	{
		List<UEAuctionConf.AuctionConfType> list = null;
		switch (mCurSelectType)
		{
		case AUCTION_LAYER.MAIN:
			list = mCurMainConf;
			break;
		case AUCTION_LAYER.SUB:
			list = mCurSubConf;
			break;
		case AUCTION_LAYER.LEAF:
			list = mCurLeafConf;
			break;
		}
		if (list != null && index < list.Count)
		{
			switch (mCurSelectType)
			{
			case AUCTION_LAYER.MAIN:
				mCurMainType = list[index].id;
				MainTypeLabel.text = list[index].name;
				ReSetSubConf();
				ReSetLeafConf();
				break;
			case AUCTION_LAYER.SUB:
				mCurSubType = list[index].id;
				SubTypeLabel.text = list[index].name;
				ReSetLeafConf();
				break;
			case AUCTION_LAYER.LEAF:
				mCurLeafType = list[index].id;
				LeafTypeLabel.text = list[index].name;
				break;
			}
		}
		if (CateGoryRoot != null)
		{
			CateGoryRoot.SetActive(false);
		}
	}

	private void ReSetMainConf()
	{
		mCurMainConf.Clear();
		if (mConfig != null)
		{
			for (int i = 0; i < mConfig.DataList.Count; i++)
			{
				mCurMainConf.Add(mConfig.DataList[i]);
			}
		}
		if (mCurMainConf.Count > 0)
		{
			mCurMainType = mCurMainConf[0].id;
			if (MainTypeLabel != null)
			{
				MainTypeLabel.text = mCurMainConf[0].name;
			}
			if (MainTypeBtn != null)
			{
				MainTypeBtn.Show(true);
			}
		}
		else
		{
			mCurMainType = 0;
			if (MainTypeLabel != null)
			{
				MainTypeLabel.text = string.Empty;
			}
			if (MainTypeBtn != null)
			{
				MainTypeBtn.Show(false);
			}
		}
	}

	private void ReSetSubConf()
	{
		mCurSubConf.Clear();
		for (int i = 0; i < mConfig.DataList.Count; i++)
		{
			if (mConfig.DataList[i].id == mCurMainType)
			{
				mCurSubConf.AddRange(mConfig.DataList[i].subList);
				break;
			}
		}
		if (mCurSubConf.Count > 0)
		{
			mCurSubType = mCurSubConf[0].id;
			if (SubTypeLabel != null)
			{
				SubTypeLabel.text = mCurSubConf[0].name;
			}
			if (SubTypeBtn != null)
			{
				SubTypeBtn.Show(true);
			}
		}
		else
		{
			mCurSubType = 0;
			if (SubTypeLabel != null)
			{
				SubTypeLabel.text = string.Empty;
			}
			if (SubTypeBtn != null)
			{
				SubTypeBtn.Show(false);
			}
		}
	}

	private void ReSetLeafConf()
	{
		mCurLeafConf.Clear();
		for (int i = 0; i < mCurSubConf.Count; i++)
		{
			if (mCurSubConf[i].id == mCurSubType)
			{
				mCurLeafConf.AddRange(mCurSubConf[i].subList);
			}
		}
		if (mCurLeafConf.Count > 0)
		{
			mCurLeafType = mCurLeafConf[0].id;
			if (LeafTypeLabel != null)
			{
				LeafTypeLabel.text = mCurLeafConf[0].name;
			}
			if (LeafTypeBtn != null)
			{
				LeafTypeBtn.Show(true);
			}
		}
		else
		{
			mCurLeafType = 0;
			if (LeafTypeLabel != null)
			{
				LeafTypeLabel.text = string.Empty;
			}
			if (LeafTypeBtn != null)
			{
				LeafTypeBtn.Show(false);
			}
		}
	}

	private void SelectAuctionType(AUCTION_LAYER layer, int type)
	{
		List<UEAuctionConf.AuctionConfType> list = null;
		UILabel uILabel = null;
		int num = -1;
		switch (layer)
		{
		case AUCTION_LAYER.MAIN:
			list = mCurMainConf;
			uILabel = MainTypeLabel;
			break;
		case AUCTION_LAYER.SUB:
			list = mCurSubConf;
			uILabel = SubTypeLabel;
			break;
		case AUCTION_LAYER.LEAF:
			list = mCurLeafConf;
			uILabel = LeafTypeLabel;
			break;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].id == type)
			{
				num = list[i].id;
				if (uILabel != null)
				{
					uILabel.text = list[i].name;
				}
			}
		}
		if (num > 0 && layer == AUCTION_LAYER.MAIN)
		{
			mCurMainType = num;
		}
		if (num > 0 && layer == AUCTION_LAYER.SUB)
		{
			mCurSubType = num;
		}
		if (num > 0 && layer == AUCTION_LAYER.LEAF)
		{
			mCurLeafType = num;
		}
	}

	private void MinLevelSliderChange()
	{
		int playerMaxLevelLimit = UEGlobal.GetPlayerMaxLevelLimit();
		float num = (float)playerMaxLevelLimit * MinLevelSlider.value;
		int num2 = (int)Math.Round(num);
		if (num2 == 0)
		{
			num2 = 1;
		}
		if (num2 != mCurMinLevel)
		{
			mCurMinLevel = num2;
			if (mCurMinLevel > mCurMaxLevel && MaxLevelSlider != null)
			{
				MaxLevelSlider.value = MinLevelSlider.value;
				MaxLevelSliderChange();
			}
			if (MinLevelLabel != null)
			{
				MinLevelLabel.text = UEGlobal.GetString("LEVEL") + mCurMinLevel;
			}
		}
	}

	private void MaxLevelSliderChange()
	{
		int playerMaxLevelLimit = UEGlobal.GetPlayerMaxLevelLimit();
		float num = (float)playerMaxLevelLimit * MaxLevelSlider.value;
		int num2 = (int)Math.Round(num);
		if (num2 == 0)
		{
			num2 = 1;
		}
		if (num2 != mCurMaxLevel)
		{
			mCurMaxLevel = num2;
			if (mCurMinLevel > mCurMaxLevel && MaxLevelSlider != null)
			{
				MinLevelSlider.value = MaxLevelSlider.value;
				MinLevelSliderChange();
			}
			if (MaxLevelLabel != null)
			{
				MaxLevelLabel.text = UEGlobal.GetString("LEVEL") + mCurMaxLevel;
			}
		}
	}

	private void MinQualitySliderChange()
	{
		int qualityByPercent = GetQualityByPercent(MinQualitySlider.value);
		if (qualityByPercent != mCurMinQuality)
		{
			mCurMinQuality = qualityByPercent;
			if (mCurMinQuality > mCurMaxQuality && MaxQualitySlider != null)
			{
				MaxQualitySlider.value = MinQualitySlider.value;
				MaxQualitySliderChange();
			}
			if (MinQualityLabel != null)
			{
				MinQualityLabel.text = UEUtility.GetQualityName(mCurMinQuality);
			}
		}
	}

	private void MaxQualitySliderChange()
	{
		int qualityByPercent = GetQualityByPercent(MaxQualitySlider.value);
		mCurMaxQuality = qualityByPercent;
		if (mCurMinQuality > mCurMaxQuality && MinQualitySlider != null)
		{
			MinQualitySlider.value = MaxQualitySlider.value;
			MinQualitySliderChange();
		}
		if (MaxQualityLabel != null)
		{
			MaxQualityLabel.text = UEUtility.GetQualityName(mCurMaxQuality);
		}
	}

	private void CancelClickHandler()
	{
		UEGlobal.GetUIMan().CloseDialog<DlgAuctionSearch>();
	}

	private void OkClickHander()
	{
		UEAuctionMan auctionMan = UEGlobal.GetAuctionMan();
		if (auctionMan != null)
		{
			auctionMan.CacheMainType = mCurMainType;
			auctionMan.CacheSubType = mCurSubType;
			auctionMan.CacheLeafType = mCurLeafType;
			auctionMan.CurMainType = mCurMainType;
			auctionMan.CurSubType = mCurSubType;
			auctionMan.CurLeafType = mCurLeafType;
			auctionMan.CurLimitConditon.Item_level_l = (byte)mCurMinLevel;
			auctionMan.CurLimitConditon.Item_level_u = (byte)mCurMaxLevel;
			auctionMan.CurLimitConditon.Item_quality_l = (byte)mCurMinQuality;
			auctionMan.CurLimitConditon.Item_quality_u = (byte)mCurMaxQuality;
			auctionMan.CurPage = 0u;
			auctionMan.CurSearchType = UEAuctionMan.SearchType.Condition;
			auctionMan.AuctionSearch();
		}
		UEGlobal.GetUIMan().CloseDialog<DlgAuctionSearch>();
	}

	private void HideCateGoryView()
	{
		if (CateGoryRoot != null)
		{
			CateGoryRoot.SetActive(false);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mCurMainConf = null;
		mCurSubConf = null;
		mCurLeafConf = null;
	}
}
