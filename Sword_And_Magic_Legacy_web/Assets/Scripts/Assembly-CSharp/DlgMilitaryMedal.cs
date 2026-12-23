using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DlgMilitaryMedal : DlgPanel
{
	public enum CheckType
	{
		QUALITY = 0,
		TYPE = 1,
		COUNT = 2
	}

	public DlgButton DeComposeBtn;

	public DlgCheckBox CheckBoxQuality;

	public DlgCheckBox CheckBoxType;

	public DlgScrollView CheckQualityView;

	public DlgScrollView CheckTypeView;

	public DlgButton LotteryBtn;

	public GameObject FirstNode;

	public GameObject EndNode;

	public DlgScrollView MedalView;

	public DlgButton UpgradeBtn;

	public UILabel UpgradeNeedMeritorious;

	public DlgContainer MedalAttrView;

	public DlgContainer NoMedalAttrView;

	public UILabel MedalName;

	public UILabel Meritorious;

	public DlgScrollTextView NowLevelAttributeView;

	public DlgScrollTextView NextLevelAttributeView;

	public UILabel NowLevel;

	public UILabel NextLevel;

	public GameObject MaxLevelAttributeView;

	public GameObject NotMaxLevelAttributeView;

	public UISprite MeritoriousSprite;

	public Transform EffectNode;

	public string DecomposeEffectPath = "Effect&UI&Prefabs&UI_ChongNeng_HuangSe";

	public Transform EffectNodeForver;

	public string ChongNengEffectPath = "Effect&UI&Prefabs&UI_ChongNengShuiJing_Huang";

	public int ChongNengEffectDepth = 4;

	private CheckType mCheckType;

	private Dictionary<int, int> mIndexToQualityDic;

	private Dictionary<int, int> mIndexToTypeDic;

	private List<MedalSelectInfo> mMedals;

	private int mShowTypeCount = 7;

	private int mShowQualityCount;

	private UECounter mtickCounter;

	private int mCheckAll = -1;

	private int mCheckErr = -2;

	private MedalSelectInfo mShowMedal;

	private UEMilitaryTitleMan mMilitaryTitleMan;

	private UECounter mCntFreshMeritorious;

	private bool mHaveEffectForever;

	private List<UIDataMilitaryMedalQualityFilter> mMilitaryMedalQualityFilter;

	public override void OnInit()
	{
		base.OnInit();
		mMedals = new List<MedalSelectInfo>();
		mMilitaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		if (mMilitaryTitleMan == null)
		{
			return;
		}
		mMilitaryMedalQualityFilter = mMilitaryTitleMan.GetMilitaryMedalQualityFilter();
		if (mMilitaryMedalQualityFilter != null)
		{
			mShowQualityCount = mMilitaryMedalQualityFilter.Count;
			InitDic();
			if (DeComposeBtn != null)
			{
				DeComposeBtn.SetOnClickCallback(OnClickDecompose);
			}
			if (UpgradeBtn != null)
			{
				UpgradeBtn.SetOnClickCallback(OnClickUpgrade);
			}
			if (CheckBoxQuality != null)
			{
				CheckBoxQuality.SetOnCheckCallback(OnCheckQuality);
			}
			if (LotteryBtn != null)
			{
				LotteryBtn.SetOnClickCallback(OnClickLotteryBtn);
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshView();
	}

	private void RefreshView()
	{
		if (CheckBoxType != null)
		{
			CheckBoxType.SetOnCheckCallback(OnCheckType);
		}
		if (CheckQualityView != null)
		{
			CheckQualityView.Init(GetCellCount(CheckType.QUALITY), OnCreateQualityCell, OnSelectQualityCell);
			CheckQualityView.UpdateView();
		}
		if (CheckTypeView != null)
		{
			CheckTypeView.Init(GetCellCount(CheckType.TYPE), OnCreateTypeCell, OnSelectTypeCell);
			CheckTypeView.UpdateView();
		}
		if (CheckBoxQuality != null)
		{
			CheckBoxQuality.SetChecked(true);
		}
		mCntFreshMeritorious = new UECounter();
		mCntFreshMeritorious.period = 1000u;
		mCntFreshMeritorious.Reset();
		mtickCounter = new UECounter();
		mtickCounter.period = 300u;
		RefreshArrow();
		RefreshMeritorious();
		InitEmpowerForver();
	}

	private void InitDic()
	{
		mIndexToQualityDic = new Dictionary<int, int>();
		if (mMilitaryMedalQualityFilter != null)
		{
			for (int i = 0; i < mMilitaryMedalQualityFilter.Count; i++)
			{
				mIndexToQualityDic.Add(i, mMilitaryMedalQualityFilter[i].quality);
			}
		}
		mIndexToTypeDic = new Dictionary<int, int>();
		mIndexToTypeDic.Add(0, mCheckAll);
		for (int j = 1; j <= mShowTypeCount; j++)
		{
			mIndexToTypeDic.Add(j, j);
		}
	}

	private void OnClickDecompose()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgMilitaryMedalDecompose>();
	}

	private void OnClickUpgrade()
	{
		if (mShowMedal != null)
		{
			if (mShowMedal.medal.IsMaxLevel())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MILITARY_UPGRADE_MAX_LEVEL"));
			}
			else if (!CheckUpgradeMaterial())
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MILITARY_UPGRADE_NOT_ENOUGH_MERITORIOUS"));
			}
			else
			{
				UEC2SCmd.MilitaryMedalUpgrade(mShowMedal.bigLevel, mShowMedal.Index, mShowMedal.medal.Tid);
			}
		}
	}

	private bool CheckUpgradeMaterial()
	{
		if (mShowMedal == null)
		{
			return false;
		}
		if (mShowMedal.medal.GetCurrentUpgradeMeritorious() > UEGlobal.GetHostMeritorious())
		{
			return false;
		}
		return true;
	}

	private void OnCheckQuality(bool check)
	{
		if (CheckBoxType != null)
		{
			CheckBoxType.SetChecked(!check, false);
		}
		if (check)
		{
			mCheckType = CheckType.QUALITY;
		}
		else
		{
			mCheckType = CheckType.TYPE;
		}
		FilterChange();
	}

	private void OnCheckType(bool check)
	{
		if (CheckBoxQuality != null)
		{
			CheckBoxQuality.SetChecked(!check, false);
		}
		if (check)
		{
			mCheckType = CheckType.TYPE;
		}
		else
		{
			mCheckType = CheckType.QUALITY;
		}
		FilterChange();
	}

	private void FilterChange()
	{
		if (mCheckType == CheckType.QUALITY)
		{
			if (CheckQualityView != null)
			{
				CheckQualityView.Show(true);
				CheckQualityView.SelectCell(0);
			}
			if (CheckTypeView != null)
			{
				CheckTypeView.Show(false);
			}
		}
		else
		{
			if (CheckTypeView != null)
			{
				CheckTypeView.Show(true);
				CheckTypeView.SelectCell(0);
			}
			if (CheckQualityView != null)
			{
				CheckQualityView.Show(false);
			}
		}
	}

	private int GetCellCount(CheckType type)
	{
		switch (type)
		{
		case CheckType.QUALITY:
			return mShowQualityCount;
		case CheckType.TYPE:
			return mShowTypeCount;
		default:
			return 0;
		}
	}

	private void OnCreateQualityCell(DlgGridCell cell, int index)
	{
		if (mMilitaryMedalQualityFilter != null)
		{
			UILabel cellComponent = cell.GetCellComponent<UILabel>(1);
			if (cellComponent != null)
			{
				string empty = string.Empty;
				empty = ((mMilitaryMedalQualityFilter[index].quality != mCheckAll) ? UEUtility.GetQualityName(mMilitaryMedalQualityFilter[index].quality) : UEGlobal.GetString("MEDAL_TYPE_0"));
				cellComponent.text = empty;
			}
		}
	}

	private void OnSelectQualityCell(DlgGridCell cell, int index)
	{
		GetPackMedal(CheckType.TYPE, index);
		RefreshMedalView();
	}

	private void OnCreateTypeCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(1);
		if (cellComponent != null)
		{
			cellComponent.text = UEGlobal.GetString("MEDAL_TYPE_" + index);
		}
	}

	private void OnSelectTypeCell(DlgGridCell cell, int index)
	{
		GetPackMedal(CheckType.TYPE, index);
		RefreshMedalView();
	}

	private void GetPackMedal(CheckType type, int index)
	{
		mMedals.Clear();
		if (mMilitaryTitleMan == null)
		{
			return;
		}
		List<MedalSelectInfo> hostMedals = mMilitaryTitleMan.GetHostMedals(true, true);
		if (hostMedals == null)
		{
			return;
		}
		UEIvtrMedal uEIvtrMedal = null;
		for (int i = 0; i < hostMedals.Count; i++)
		{
			uEIvtrMedal = hostMedals[i].medal;
			if (uEIvtrMedal != null && FilterMedal(uEIvtrMedal, index))
			{
				mMedals.Add(hostMedals[i]);
			}
		}
	}

	private bool FilterMedal(UEIvtrMedal medal, int index)
	{
		if (medal.isExperience)
		{
			return false;
		}
		if (mCheckType == CheckType.QUALITY)
		{
			int qualityByIndex = GetQualityByIndex(index);
			if (qualityByIndex == mCheckAll)
			{
				return true;
			}
			if (medal.Quality == qualityByIndex)
			{
				return true;
			}
			return false;
		}
		if (mCheckType == CheckType.TYPE)
		{
			int typeByIndex = GetTypeByIndex(index);
			if (typeByIndex == mCheckAll)
			{
				return true;
			}
			if (medal.medalType == typeByIndex)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private int GetQualityByIndex(int index)
	{
		int value = mCheckErr;
		if (mIndexToQualityDic != null && mIndexToQualityDic.ContainsKey(index))
		{
			mIndexToQualityDic.TryGetValue(index, out value);
		}
		return value;
	}

	private int GetTypeByIndex(int index)
	{
		int value = mCheckErr;
		if (mIndexToTypeDic != null && mIndexToTypeDic.ContainsKey(index))
		{
			mIndexToTypeDic.TryGetValue(index, out value);
		}
		return value;
	}

	private void RefreshMedalView()
	{
		if (mMedals != null && MedalView != null)
		{
			MedalView.Init(mMedals.Count, OnCreateMedalCell, OnSelectMedalCell);
			MedalView.UpdateView(0);
			MedalView.SetOnLongPressCallback(OnLongPressMedalCell);
		}
		if (mMedals.Count == 0)
		{
			mShowMedal = null;
		}
		RefreshUpgradeView();
	}

	private void OnCreateMedalCell(DlgGridCell cell, int index)
	{
		DlgMedalUpgradeCell dlgMedalUpgradeCell = cell as DlgMedalUpgradeCell;
		if (dlgMedalUpgradeCell != null)
		{
			dlgMedalUpgradeCell.SetMedalInfo(mMedals[index]);
		}
		DlgMedalItem cellComponent = cell.GetCellComponent<DlgMedalItem>(0);
		if (cellComponent != null)
		{
			cellComponent.Init(mMedals[index].medal);
		}
		Transform cellComponent2 = cell.GetCellComponent<Transform>(1);
		if (cellComponent2 != null)
		{
			cellComponent2.gameObject.SetActive(mMedals[index].bigLevel != -1);
		}
	}

	private void OnSelectMedalCell(DlgGridCell cell, int index)
	{
		mShowMedal = mMedals[index];
		RefreshUpgradeView();
	}

	private void OnLongPressMedalCell(DlgGridCell cell, int index)
	{
		if (index < mMedals.Count && mMedals[index].medal != null)
		{
			UIUtility.ShowIvtrItemHover(mMedals[index].medal);
		}
	}

	private void RefreshUpgradeView()
	{
		if (mShowMedal == null || mShowMedal.medal == null || mShowMedal.medal.DynaData == null)
		{
			ShowNoMedalUpgradeView();
		}
		else
		{
			ShowMedalUpgradeView();
		}
	}

	private void ShowNoMedalUpgradeView()
	{
		if (NoMedalAttrView != null)
		{
			NoMedalAttrView.Show();
		}
		if (MedalAttrView != null)
		{
			MedalAttrView.Show(false);
		}
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetEnable(false);
		}
		if (MedalName != null)
		{
			MedalName.text = UEGlobal.GetString("MEDAL");
		}
	}

	private void ShowMedalUpgradeView()
	{
		if (mMilitaryTitleMan == null)
		{
			return;
		}
		if (NoMedalAttrView != null)
		{
			NoMedalAttrView.Show(false);
		}
		if (MedalAttrView != null)
		{
			MedalAttrView.Show();
		}
		if (UpgradeBtn != null && !UpgradeBtn.IsEnable())
		{
			UpgradeBtn.SetEnable(true);
		}
		if (MedalName != null)
		{
			MedalName.text = mShowMedal.medal.Name;
		}
		if (NowLevel != null)
		{
			NowLevel.text = mShowMedal.medal.GetLevelStr();
		}
		if (UpgradeNeedMeritorious != null)
		{
			int currentUpgradeMeritorious = mShowMedal.medal.GetCurrentUpgradeMeritorious();
			UpgradeNeedMeritorious.text = currentUpgradeMeritorious.ToString();
			UpgradeNeedMeritorious.color = ((UEGlobal.GetHostMeritorious() < currentUpgradeMeritorious) ? Color.red : Color.white);
		}
		if (NowLevelAttributeView != null)
		{
			List<string> medalInfoPropsDesc = mMilitaryTitleMan.GetMedalInfoPropsDesc(mShowMedal.medal);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < medalInfoPropsDesc.Count; i++)
			{
				stringBuilder.Append(medalInfoPropsDesc[i]);
				if (i != medalInfoPropsDesc.Count - 1)
				{
					stringBuilder.AppendLine();
				}
			}
			NowLevelAttributeView.SetText(stringBuilder.ToString());
		}
		if (mShowMedal.medal.IsMaxLevel())
		{
			if (MaxLevelAttributeView != null)
			{
				MaxLevelAttributeView.SetActive(true);
			}
			if (NotMaxLevelAttributeView != null)
			{
				NotMaxLevelAttributeView.SetActive(false);
			}
			return;
		}
		if (MaxLevelAttributeView != null)
		{
			MaxLevelAttributeView.SetActive(false);
		}
		if (NotMaxLevelAttributeView != null)
		{
			NotMaxLevelAttributeView.SetActive(true);
		}
		if (NextLevel != null)
		{
			NextLevel.text = mShowMedal.medal.GetNextLevelStr();
		}
		if (!(NextLevelAttributeView != null))
		{
			return;
		}
		List<string> medalNextLevelInfoPropsDesc = mMilitaryTitleMan.GetMedalNextLevelInfoPropsDesc(mShowMedal.medal);
		StringBuilder stringBuilder2 = new StringBuilder();
		for (int j = 0; j < medalNextLevelInfoPropsDesc.Count; j++)
		{
			stringBuilder2.Append(medalNextLevelInfoPropsDesc[j]);
			if (j != medalNextLevelInfoPropsDesc.Count - 1)
			{
				stringBuilder2.AppendLine();
			}
		}
		NextLevelAttributeView.SetText(stringBuilder2.ToString());
	}

	private void OnClickLotteryBtn()
	{
		DlgLottery dlgLottery = UEGlobal.GetUIMan().OpenDialog<DlgLottery>();
		if (dlgLottery != null)
		{
			dlgLottery.ShowLotteryType(DlgLottery.SHOW_LOTTERY_TYPE.MEDAL);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mtickCounter != null)
		{
			uint cnt = (uint)(Time.deltaTime * 1000f);
			if (mtickCounter.IncCounter(cnt))
			{
				mtickCounter.Reset();
				RefreshArrow();
			}
		}
		if (mCntFreshMeritorious != null)
		{
			int cnt2 = (int)(Time.deltaTime * 1000f);
			mCntFreshMeritorious.IncCounter((uint)cnt2);
			if (mCntFreshMeritorious.IsFull())
			{
				RefreshMeritorious();
				mCntFreshMeritorious.Reset();
			}
		}
	}

	private void RefreshArrow()
	{
		bool flag = false;
		bool flag2 = false;
		if (CheckQualityView != null && CheckQualityView.IsShow())
		{
			DlgGridCell cell = CheckQualityView.GetCell(0);
			if (cell != null)
			{
				flag = CheckQualityView.IsCellInView(cell);
			}
			DlgGridCell cell2 = CheckQualityView.GetCell(CheckQualityView.GetCellCount() - 1);
			if (cell2 != null)
			{
				flag2 = CheckQualityView.IsCellInView(cell2);
			}
		}
		else if (CheckTypeView != null && CheckTypeView.IsShow())
		{
			DlgGridCell cell3 = CheckTypeView.GetCell(0);
			if (cell3 != null)
			{
				flag = CheckTypeView.IsCellInView(cell3);
			}
			DlgGridCell cell4 = CheckTypeView.GetCell(CheckTypeView.GetCellCount() - 1);
			if (cell4 != null)
			{
				flag2 = CheckTypeView.IsCellInView(cell4);
			}
		}
		if (FirstNode != null)
		{
			FirstNode.SetActive(!flag);
		}
		if (EndNode != null)
		{
			EndNode.SetActive(!flag2);
		}
	}

	private void RefreshMeritorious()
	{
		if (Meritorious != null)
		{
			Meritorious.text = UEGlobal.GetHostMeritorious().ToString();
		}
	}

	public void UpgradeMedalRe(int bigLevel, int index)
	{
		if (mShowMedal.bigLevel != bigLevel || mShowMedal.Index != index)
		{
			return;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("MEDAL_UPGRADE_SUC"));
		for (int i = 0; i < mMedals.Count; i++)
		{
			if (mShowMedal == mMedals[i])
			{
				DlgMedalUpgradeCell dlgMedalUpgradeCell = MedalView.GetCell(i) as DlgMedalUpgradeCell;
				if (dlgMedalUpgradeCell != null)
				{
					dlgMedalUpgradeCell.PlayEffect();
				}
				DlgMedalItem cellComponent = dlgMedalUpgradeCell.GetCellComponent<DlgMedalItem>(0);
				if (cellComponent != null)
				{
					cellComponent.Init(mMedals[i].medal);
				}
			}
		}
		RefreshMeritorious();
		ShowMedalUpgradeView();
		InitEmpowerForver();
	}

	public void PlayerDecomposeEffect()
	{
		if (EffectNode != null)
		{
			UEGlobal.AddUIEffect(DecomposeEffectPath, EffectNode);
		}
	}

	public void InitEmpowerForver()
	{
		if (EffectNodeForver != null && MeritoriousSprite != null)
		{
			if (UEGlobal.GetHostMeritorious() <= 0 != MeritoriousSprite.IsGray())
			{
				MeritoriousSprite.SetGray(UEGlobal.GetHostMeritorious() <= 0);
			}
			if (UEGlobal.GetHostMeritorious() > 0 && !mHaveEffectForever)
			{
				mHaveEffectForever = UEGlobal.AddUIEffect(ChongNengEffectPath, EffectNodeForver, null, null, ChongNengEffectDepth);
			}
			else if (UEGlobal.GetHostMeritorious() <= 0 && mHaveEffectForever)
			{
				UEMonoTools.DestroyAllChildren(EffectNodeForver.gameObject, false);
			}
		}
	}
}
