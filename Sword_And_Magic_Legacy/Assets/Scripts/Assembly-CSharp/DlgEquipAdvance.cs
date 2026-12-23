using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgEquipAdvance : DlgEquipmentPanel
{
	public enum EquipState
	{
		NotValid = 0,
		NoEquipSelected = 1,
		CanNotAdvance = 2,
		NotStarNotStep = 3,
		FullStarNotStepNotBlessing = 4,
		NotStarFullStep = 5,
		FullStarFullStep = 6
	}

	private enum PageState
	{
		InitEmptyState = 0,
		UpgradeStarState = 1,
		BreakStepState = 2
	}

	private enum PageMessageType
	{
		TrainSuccess = 0,
		TrainFail = 1,
		BreakSuccess = 2,
		BreakFail = 3
	}

	public class EquipStarCellInfo
	{
		public int refineId;

		public int star;

		public float baseRatio;

		public float addRatio;

		public bool isActive;

		public int openLevel;

		public bool isDisPlay;

		public int starLimit;

		public EquipStarCellInfo()
		{
			DefaultValue();
		}

		public void DefaultValue()
		{
			refineId = 0;
			star = 0;
			baseRatio = 0f;
			addRatio = 0f;
			isActive = false;
			openLevel = 0;
			isDisPlay = false;
			starLimit = 0;
		}
	}

	public GameObject Common_Node;

	public GameObject UpgradeStar_Node;

	public GameObject BreakStep_Node;

	public DlgInventoryItem UpgradeStar_EquipItem;

	public GameObject UpgradeStarItem_Node;

	public DlgButton UpgradeStarItemBuy_Btn;

	public UISprite UpgradeStarItem_Icon;

	public UILabel UpgradeStarItemNum_Label;

	public DlgButton UpgradeStarItem_Btn;

	public DlgButton UpgradeStar_Btn;

	public UILabel UpgradeStarGoldNum_Label;

	public DlgCheckBox AutoUpgradeCheckBox;

	public GameObject UpgradeFull_Node;

	public UILabel UpgradeStar_CurStep_Label;

	public DlgGridView UpgradeStar_CurStepInfo_Grid;

	public UILabel AdvanceInfo_Label;

	public DlgGridView StarGridView;

	public UILabel AdvanceLevel_Label;

	public DlgGridView AdvanceStrengthenInfo_GridView;

	public GameObject BreakItem_Node;

	public DlgButton BreakItemBuy_Btn;

	public UISprite BreakItem_Icon;

	public UILabel BreakItemNum_Label;

	public DlgButton BreakItem_Btn;

	public DlgButton Break_Btn;

	public UILabel BreakGoldNum_Label;

	public DlgGridView Break_CurStepInfo_Grid;

	public DlgGridView Break_NewStepInfo_Grid;

	public UILabel Break_BlessValue_Label;

	public UIProgressBar Break_ProgressBar;

	public DlgInventoryItem Break_EquipItem;

	public UILabel OldAdvanceLevelInfo_Label;

	public UILabel NewAdvanceLevelInfo_Label;

	public DlgGridView OldAdvanceStrengthenInfo_GridView;

	public DlgGridView NewAdvanceStrengthenInfo_GridView;

	public GameObject EffectNode;

	public GameObject EffectNodeProgressBar;

	private string BLESSEFFECT = "Effect&UI&Prefabs&UI_JingDuTiao";

	private string JINGYANEFFECT = "Effect&UI&Prefabs&UI_JingYanHuoDe";

	private GameObject mBreakEffectNodeBegin;

	private GameObject mBreakEffectNodeEnd;

	private GameObject mBreakEffectNodeEndSecond;

	public GameObject AttrAddListRoot;

	public const int fullStarTweenID = 9;

	public const int BreakOkTweenID = 10;

	public float MOUNTAUTOUPGRADETIME = 0.2f;

	private IVTR_TYPE preBagType = IVTR_TYPE.IVTR_INVALID;

	private int preItemInBagIndex = -1;

	private UEIvtrEquip curEquipInfo;

	private UEIvtrEquipAdvance curEquipAdvanceInfo;

	private EquipState curEquipState;

	private EquipState preEquipState;

	private int curEquipPropLimit;

	private int curEquipPropOpenNum;

	private EQUIP_TRAIN_CONFIG curEquipTrainConfig;

	private EQUIP_TRAIN_CONFIG curEquipNextTrainConfig;

	private EquipStarCellInfo[] curEquipStarInfo = new EquipStarCellInfo[5];

	private int curEquipStarLimit;

	private int curEquipblessingValue;

	private int curEquipMaxBlessingValue;

	private float mLastBless;

	private float mLastAutoUpgrade;

	private PageState curPageState;

	private bool mProgressInrc;

	private float mFlyBegin;

	private bool mFireSecond;

	private float mBlessDelta;

	private Vector3 mDeltaEffectPos = Vector3.zero;

	private bool mFireBreak;

	private float mFireBreakTime;

	private UECounter refreshCounter = new UECounter();

	private const int RefreshPeriod = 4000;

	public bool FireEffect { get; set; }

	public override void OnInit()
	{
		base.OnInit();
		refreshCounter.period = 4000u;
		refreshCounter.Reset();
		InitUIConfig();
		InitUIEmpty();
	}

	private void InitUIConfig()
	{
		if (UpgradeStarItemBuy_Btn != null)
		{
			UpgradeStarItemBuy_Btn.SetOnClickCallback(OnUpgradeStarItemBuyBtnClick);
			UpgradeStarItemBuy_Btn.Show(false);
		}
		if (UpgradeStar_Btn != null)
		{
			UpgradeStar_Btn.SetOnClickCallback(OnUpgradeStarBtnClick);
		}
		if (BreakItemBuy_Btn != null)
		{
			BreakItemBuy_Btn.SetOnClickCallback(OnBreakItemBuyBtnClick);
			BreakItemBuy_Btn.Show(false);
		}
		if (Break_Btn != null)
		{
			Break_Btn.SetOnClickCallback(OnBreakBtnClick);
		}
		if (AutoUpgradeCheckBox != null)
		{
			AutoUpgradeCheckBox.SetOnCheckCallback(OnAutoUpgradeChecked);
		}
		if (curEquipStarInfo == null)
		{
			curEquipStarInfo = new EquipStarCellInfo[5];
		}
		for (int i = 0; i < curEquipStarInfo.Length; i++)
		{
			if (curEquipStarInfo[i] != null)
			{
				curEquipStarInfo[i].DefaultValue();
			}
			else
			{
				curEquipStarInfo[i] = new EquipStarCellInfo();
			}
		}
		if (UpgradeStarItem_Btn != null)
		{
			UpgradeStarItem_Btn.SetOnClickCallback(OnUpgradeStarItemBtnClick);
		}
		if (BreakItem_Btn != null)
		{
			BreakItem_Btn.SetOnClickCallback(OnBreakItemBtnClick);
		}
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null && EffectNode != null && JINGYANEFFECT != null)
		{
			mBreakEffectNodeBegin = UEMonoTools.NewGameObject();
			mBreakEffectNodeBegin.transform.parent = EffectNode.transform;
			mBreakEffectNodeBegin.transform.localPosition = Vector3.zero;
			mBreakEffectNodeBegin.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeBegin.layer = 16;
			mBreakEffectNodeEnd = UEMonoTools.NewGameObject();
			mBreakEffectNodeEnd.transform.parent = Break_ProgressBar.transform;
			mBreakEffectNodeEnd.transform.localPosition = Vector3.zero;
			mBreakEffectNodeEnd.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeEnd.layer = 16;
			mBreakEffectNodeEndSecond = UEMonoTools.NewGameObject();
			mBreakEffectNodeEndSecond.transform.parent = Break_ProgressBar.transform;
			mBreakEffectNodeEndSecond.transform.localPosition = Vector3.zero;
			mBreakEffectNodeEndSecond.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeEndSecond.layer = 16;
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.EQUIPADVANCE))
			{
				uIMan.AddEffect(JINGYANEFFECT, mBreakEffectNodeBegin.transform);
			}
			mBreakEffectNodeBegin.SetActive(false);
		}
		mLastBless = 0f;
	}

	private void InitUIEmpty()
	{
		if (BreakStep_Node != null)
		{
			BreakStep_Node.SetActive(false);
		}
		if (UpgradeStar_Node != null)
		{
			UpgradeStar_Node.SetActive(false);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (FireEffect)
		{
			if (Time.realtimeSinceStartup - mFlyBegin > 0.25f && Time.realtimeSinceStartup - mFlyBegin <= 0.45f)
			{
				mProgressInrc = true;
				mFireSecond = true;
			}
			else if (Time.realtimeSinceStartup - mFlyBegin > 0.45f)
			{
				mProgressInrc = false;
				mFireSecond = false;
				FireEffect = false;
				if (mBreakEffectNodeBegin != null)
				{
					mBreakEffectNodeBegin.SetActive(false);
					mBreakEffectNodeBegin.transform.position = EffectNode.transform.position;
					Break_ProgressBar.value = mLastBless;
				}
			}
			else
			{
				mProgressInrc = false;
			}
			if (mProgressInrc)
			{
				Break_ProgressBar.value += mBlessDelta * Time.deltaTime;
				if (mFireSecond)
				{
					iTween.MoveTo(mBreakEffectNodeBegin, mBreakEffectNodeEndSecond.transform.position, 0.2f);
					if (EffectNodeProgressBar != null)
					{
						EffectNodeProgressBar.SetActive(true);
					}
				}
			}
		}
		if (mFireBreak && Time.realtimeSinceStartup - mFireBreakTime > 2f)
		{
			mFireBreak = false;
			mFireBreakTime = 0f;
		}
		if (AutoUpgradeCheckBox != null && AutoUpgradeCheckBox.IsChecked() && UEEngineRoot.RealTime.RealTime - mLastAutoUpgrade > MOUNTAUTOUPGRADETIME)
		{
			OnAutoUpgradeChecked(true);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		OnSelectEquipItem();
		RefreshPage();
	}

	public override void SelectItem()
	{
		base.SelectItem();
		OnSelectEquipItem();
		RefreshPage();
	}

	private void OnSelectEquipItem()
	{
		curEquipInfo = mSelectItem;
		if (curEquipInfo != null && curEquipInfo.CanEquipAdvance())
		{
			curEquipAdvanceInfo = curEquipInfo.GetEquipAdvanceInfo();
		}
		else
		{
			curEquipAdvanceInfo = null;
		}
		preEquipState = curEquipState;
		curEquipState = EquipState.NotValid;
		curEquipPropLimit = 0;
		curEquipPropOpenNum = 0;
		curEquipTrainConfig = null;
		curEquipNextTrainConfig = null;
		if (curEquipInfo == null)
		{
			curEquipState = EquipState.NoEquipSelected;
		}
		else if (!curEquipInfo.CanEquipAdvance() || curEquipAdvanceInfo == null)
		{
			curEquipState = EquipState.CanNotAdvance;
		}
		else
		{
			curEquipPropLimit = curEquipAdvanceInfo.GetCurrentEquipPropLimit();
			curEquipPropOpenNum = curEquipAdvanceInfo.GetCurrentEquipPropOpenNum();
			curEquipTrainConfig = curEquipAdvanceInfo.GetCurEquipAdvanceLevelStarConfig();
			curEquipNextTrainConfig = curEquipAdvanceInfo.GetCurEquipNextAdvanceLevelStarConfig();
			bool flag = curEquipAdvanceInfo.IsEquipAdvanceCurFullStar();
			bool flag2 = curEquipAdvanceInfo.IsEquipReachAdvanceMaxLevel();
			if (!flag && !flag2)
			{
				curEquipState = EquipState.NotStarNotStep;
			}
			else if (!flag && flag2)
			{
				curEquipState = EquipState.NotStarFullStep;
			}
			else if (flag && !flag2)
			{
				curEquipState = EquipState.FullStarNotStepNotBlessing;
			}
			else if (flag && flag2)
			{
				curEquipState = EquipState.FullStarFullStep;
			}
		}
		RefreshSelectEquipStarInfo();
		RefreshSelectEquipBlessingInfo();
		RefreshUIBaseOnSelectChange();
	}

	private void RefreshSelectEquipStarInfo()
	{
		EquipAdvanceProp[] array = null;
		if (curEquipState != EquipState.NoEquipSelected && curEquipState != EquipState.CanNotAdvance && curEquipState != EquipState.NotValid && curEquipInfo != null && curEquipAdvanceInfo != null)
		{
			array = curEquipAdvanceInfo.GetCurrentEquipAdvanceStarsInfo();
			curEquipStarLimit = curEquipAdvanceInfo.GetCurEquipStarLimit();
		}
		else
		{
			for (int i = 0; i < curEquipStarInfo.Length; i++)
			{
				if (curEquipStarInfo[i] != null)
				{
					curEquipStarInfo[i].DefaultValue();
				}
				else
				{
					curEquipStarInfo[i] = new EquipStarCellInfo();
				}
			}
			curEquipStarLimit = 0;
		}
		if (curEquipStarInfo == null)
		{
			curEquipStarInfo = new EquipStarCellInfo[5];
			for (int j = 0; j < curEquipStarInfo.Length; j++)
			{
				if (curEquipStarInfo[j] != null)
				{
					curEquipStarInfo[j].DefaultValue();
				}
				else
				{
					curEquipStarInfo[j] = new EquipStarCellInfo();
				}
			}
		}
		if (curEquipState == EquipState.NoEquipSelected || curEquipState == EquipState.NotValid || curEquipState == EquipState.CanNotAdvance || array == null || curEquipStarInfo == null || curEquipAdvanceInfo == null)
		{
			return;
		}
		for (int k = 0; k < curEquipStarInfo.Length; k++)
		{
			if (curEquipStarInfo[k] == null)
			{
				curEquipStarInfo[k] = new EquipStarCellInfo();
			}
			if (k < curEquipPropOpenNum)
			{
				if (array[k] != null)
				{
					curEquipStarInfo[k].refineId = array[k].RefineId;
					curEquipStarInfo[k].star = array[k].stars;
					curEquipStarInfo[k].baseRatio = array[k].ratio_pervious;
					curEquipStarInfo[k].addRatio = array[k].ratio_present;
					curEquipStarInfo[k].isActive = true;
					curEquipStarInfo[k].openLevel = curEquipAdvanceInfo.GetPropOpenLevel(k + 1);
					curEquipStarInfo[k].starLimit = curEquipStarLimit;
					curEquipStarInfo[k].isDisPlay = true;
				}
				else
				{
					curEquipStarInfo[k].DefaultValue();
				}
			}
			else if (k >= curEquipPropOpenNum && k < curEquipPropLimit)
			{
				if (array[k] != null)
				{
					curEquipStarInfo[k].refineId = array[k].RefineId;
					curEquipStarInfo[k].star = 0;
					curEquipStarInfo[k].baseRatio = 0f;
					curEquipStarInfo[k].addRatio = 0f;
					curEquipStarInfo[k].isActive = false;
					curEquipStarInfo[k].openLevel = curEquipAdvanceInfo.GetPropOpenLevel(k + 1);
					curEquipStarInfo[k].starLimit = curEquipStarLimit;
					curEquipStarInfo[k].isDisPlay = true;
				}
				else
				{
					curEquipStarInfo[k].DefaultValue();
				}
			}
			else
			{
				curEquipStarInfo[k].DefaultValue();
			}
		}
	}

	private void RefreshSelectEquipBlessingInfo()
	{
		curEquipblessingValue = 0;
		curEquipMaxBlessingValue = 0;
		mLastBless = 0f;
		if (curEquipState == EquipState.CanNotAdvance || curEquipState == EquipState.NotValid || curEquipState == EquipState.NoEquipSelected || curEquipAdvanceInfo == null || curEquipInfo == null)
		{
			return;
		}
		curEquipblessingValue = curEquipAdvanceInfo.GetCurrentEquipBlessingValue();
		curEquipMaxBlessingValue = curEquipAdvanceInfo.GetCurrentEquipBlessingValueLimit();
		if (curEquipblessingValue <= 0 || curEquipMaxBlessingValue <= 0)
		{
			mLastBless = 0f;
			return;
		}
		mLastBless = (float)curEquipblessingValue / (float)curEquipMaxBlessingValue;
		if (mLastBless > 1f)
		{
			mLastBless = 1f;
		}
	}

	private void RefreshUIBaseOnSelectChange()
	{
		UITweenPlay(curEquipState, preEquipState);
		UEMonoTools.DestroyAllChildren(EffectNode, false);
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null && EffectNode != null && JINGYANEFFECT != null)
		{
			mBreakEffectNodeBegin = UEMonoTools.NewGameObject();
			mBreakEffectNodeBegin.transform.parent = EffectNode.transform;
			mBreakEffectNodeBegin.transform.localPosition = Vector3.zero;
			mBreakEffectNodeBegin.transform.localScale = new Vector3(1f, 1f, 1f);
			mBreakEffectNodeBegin.layer = 16;
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.EQUIPADVANCE))
			{
				uIMan.AddEffect(JINGYANEFFECT, mBreakEffectNodeBegin.transform);
			}
			mBreakEffectNodeBegin.SetActive(false);
		}
		if (AutoUpgradeCheckBox != null && AutoUpgradeCheckBox.IsChecked())
		{
			AutoUpgradeCheckBox.SetChecked(false, false);
		}
		FireEffect = false;
	}

	public void RefreshPage()
	{
		switch (curEquipState)
		{
		case EquipState.CanNotAdvance:
			SwitchPageState(PageState.UpgradeStarState);
			break;
		case EquipState.NotStarNotStep:
			SwitchPageState(PageState.UpgradeStarState);
			break;
		case EquipState.FullStarNotStepNotBlessing:
			SwitchPageState(PageState.BreakStepState);
			break;
		case EquipState.NotStarFullStep:
			SwitchPageState(PageState.UpgradeStarState);
			break;
		case EquipState.FullStarFullStep:
			SwitchPageState(PageState.UpgradeStarState);
			break;
		default:
			SwitchPageState(PageState.InitEmptyState);
			break;
		}
		UpdatePage();
	}

	private void SwitchPageState(PageState targetState)
	{
		switch (targetState)
		{
		case PageState.UpgradeStarState:
			SetPageToUpgradeStarState();
			break;
		case PageState.BreakStepState:
			SetPageToBreakStepState();
			break;
		default:
			SetPageToUpgradeStarState();
			break;
		}
		curPageState = targetState;
	}

	private void SetPageToUpgradeStarState()
	{
		if (UpgradeStar_Node != null)
		{
			UpgradeStar_Node.gameObject.SetActive(true);
		}
		if (BreakStep_Node != null)
		{
			BreakStep_Node.gameObject.SetActive(false);
		}
	}

	private void SetPageToBreakStepState()
	{
		if (UpgradeStar_Node != null)
		{
			UpgradeStar_Node.gameObject.SetActive(false);
		}
		if (BreakStep_Node != null)
		{
			BreakStep_Node.gameObject.SetActive(true);
		}
	}

	public void UpdatePage()
	{
		RefreshGeneralInfo();
		RefreshStarInfo();
		RefreshAdvanceLevelInfo();
		RefreshBlessingAndAdvanceCompareInfo();
		RefreshItemInfo();
	}

	private void RefreshGeneralInfo()
	{
		if (UpgradeStar_EquipItem != null)
		{
			UpgradeStar_EquipItem.SetItem(mSelectItem);
		}
		if (Break_EquipItem != null)
		{
			Break_EquipItem.SetItem(mSelectItem);
		}
	}

	private void RefreshStarInfo()
	{
		if (!(StarGridView == null) && !(AdvanceInfo_Label == null))
		{
			if (curEquipState == EquipState.NotValid)
			{
				StarGridView.Clear();
				StarGridView.Init(0, null);
				StarGridView.UpdateView();
				AdvanceInfo_Label.text = string.Empty;
			}
			else if (curEquipState == EquipState.CanNotAdvance)
			{
				StarGridView.Clear();
				StarGridView.Init(0, null);
				StarGridView.UpdateView();
				AdvanceInfo_Label.text = UEGlobal.GetString("EQUIPADVANCE_CANNOT_ADVANCE");
			}
			else if (curEquipState == EquipState.NoEquipSelected)
			{
				StarGridView.Clear();
				StarGridView.Init(0, null);
				StarGridView.UpdateView();
				AdvanceInfo_Label.text = UEGlobal.GetString("EQUIPADVANCE_NO_ITEM_SELECT");
			}
			else
			{
				StarGridView.Clear();
				StarGridView.Init(curEquipPropLimit, OnCreateStarGridCell);
				StarGridView.UpdateView();
				AdvanceInfo_Label.text = string.Empty;
			}
		}
	}

	private void RefreshAdvanceLevelInfo()
	{
		if (!(AdvanceStrengthenInfo_GridView == null) && !(AdvanceLevel_Label == null))
		{
			if (curEquipState == EquipState.NotValid)
			{
				AdvanceStrengthenInfo_GridView.Clear();
				AdvanceStrengthenInfo_GridView.Init(0, null);
				AdvanceStrengthenInfo_GridView.UpdateView();
				AdvanceLevel_Label.text = string.Empty;
			}
			else if (curEquipState == EquipState.CanNotAdvance)
			{
				AdvanceStrengthenInfo_GridView.Clear();
				AdvanceStrengthenInfo_GridView.Init(0, null);
				AdvanceStrengthenInfo_GridView.UpdateView();
				AdvanceLevel_Label.text = string.Empty;
			}
			else if (curEquipState == EquipState.NoEquipSelected)
			{
				AdvanceStrengthenInfo_GridView.Clear();
				AdvanceStrengthenInfo_GridView.Init(0, null);
				AdvanceStrengthenInfo_GridView.UpdateView();
				AdvanceLevel_Label.text = string.Empty;
			}
			else if (curEquipAdvanceInfo != null && curEquipInfo != null)
			{
				AdvanceStrengthenInfo_GridView.Clear();
				AdvanceStrengthenInfo_GridView.Init(3, OnCreateEquipCurEquipAdvanceLevelInfoCell);
				AdvanceStrengthenInfo_GridView.UpdateView();
				AdvanceLevel_Label.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_EQUIP_CUR_ADVANCELEVEL"), curEquipAdvanceInfo.GetCurrentEquipAdvanceLevel().ToString());
			}
		}
	}

	private void RefreshBlessingAndAdvanceCompareInfo()
	{
		if (curEquipState == EquipState.FullStarNotStepNotBlessing)
		{
			if (Break_ProgressBar != null)
			{
				float num = 0f;
				num = ((curEquipblessingValue <= 0) ? 0f : ((curEquipMaxBlessingValue <= 0) ? 0f : ((curEquipMaxBlessingValue > curEquipblessingValue) ? ((float)curEquipblessingValue / (float)curEquipMaxBlessingValue) : 1f)));
				if (Break_ProgressBar != null && !FireEffect)
				{
					Break_ProgressBar.value = num;
				}
			}
			if (Break_BlessValue_Label != null)
			{
				Break_BlessValue_Label.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_BLESS"), curEquipblessingValue, curEquipMaxBlessingValue);
			}
		}
		else
		{
			if (Break_ProgressBar != null)
			{
				Break_ProgressBar.value = 0f;
			}
			if (Break_BlessValue_Label != null)
			{
				Break_BlessValue_Label.text = string.Empty;
			}
		}
		if (!(OldAdvanceStrengthenInfo_GridView == null) && !(NewAdvanceStrengthenInfo_GridView == null) && !(OldAdvanceLevelInfo_Label == null) && !(NewAdvanceLevelInfo_Label == null))
		{
			if (curEquipState == EquipState.NotValid)
			{
				OldAdvanceStrengthenInfo_GridView.Clear();
				OldAdvanceStrengthenInfo_GridView.Init(0, null);
				OldAdvanceStrengthenInfo_GridView.UpdateView();
				NewAdvanceStrengthenInfo_GridView.Clear();
				NewAdvanceStrengthenInfo_GridView.Init(0, null);
				NewAdvanceStrengthenInfo_GridView.UpdateView();
				OldAdvanceLevelInfo_Label.text = string.Empty;
				NewAdvanceLevelInfo_Label.text = string.Empty;
			}
			else if (curEquipState == EquipState.CanNotAdvance)
			{
				OldAdvanceStrengthenInfo_GridView.Clear();
				OldAdvanceStrengthenInfo_GridView.Init(0, null);
				OldAdvanceStrengthenInfo_GridView.UpdateView();
				NewAdvanceStrengthenInfo_GridView.Clear();
				NewAdvanceStrengthenInfo_GridView.Init(0, null);
				NewAdvanceStrengthenInfo_GridView.UpdateView();
				OldAdvanceLevelInfo_Label.text = string.Empty;
				NewAdvanceLevelInfo_Label.text = string.Empty;
			}
			else if (curEquipState == EquipState.NoEquipSelected)
			{
				OldAdvanceStrengthenInfo_GridView.Clear();
				OldAdvanceStrengthenInfo_GridView.Init(0, null);
				OldAdvanceStrengthenInfo_GridView.UpdateView();
				NewAdvanceStrengthenInfo_GridView.Clear();
				NewAdvanceStrengthenInfo_GridView.Init(0, null);
				NewAdvanceStrengthenInfo_GridView.UpdateView();
				OldAdvanceLevelInfo_Label.text = string.Empty;
				NewAdvanceLevelInfo_Label.text = string.Empty;
			}
			else if (curEquipAdvanceInfo != null && curEquipInfo != null && curEquipState == EquipState.FullStarNotStepNotBlessing)
			{
				OldAdvanceStrengthenInfo_GridView.Clear();
				OldAdvanceStrengthenInfo_GridView.Init(3, OnCreateEquipCurEquipAdvanceLevelInfoCell);
				OldAdvanceStrengthenInfo_GridView.UpdateView();
				NewAdvanceStrengthenInfo_GridView.Clear();
				NewAdvanceStrengthenInfo_GridView.Init(3, OnCreateEquipCurEquipNextAdvanceLevelInfoCell);
				NewAdvanceStrengthenInfo_GridView.UpdateView();
				OldAdvanceLevelInfo_Label.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_ADVANCE_CURLEVEL"), curEquipAdvanceInfo.GetCurrentEquipAdvanceLevel());
				NewAdvanceLevelInfo_Label.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_ADVANCE_NEXTLEVEL"), curEquipAdvanceInfo.GetCurrentEquipAdvanceLevel() + 1);
			}
			else
			{
				OldAdvanceStrengthenInfo_GridView.Clear();
				OldAdvanceStrengthenInfo_GridView.Init(0, null);
				OldAdvanceStrengthenInfo_GridView.UpdateView();
				NewAdvanceStrengthenInfo_GridView.Clear();
				NewAdvanceStrengthenInfo_GridView.Init(0, null);
				NewAdvanceStrengthenInfo_GridView.UpdateView();
				OldAdvanceLevelInfo_Label.text = string.Empty;
				NewAdvanceLevelInfo_Label.text = string.Empty;
			}
		}
	}

	private void RefreshItemInfo()
	{
		if (curEquipState == EquipState.CanNotAdvance || curEquipState == EquipState.NotValid || curEquipState == EquipState.NoEquipSelected)
		{
			if (UpgradeStarItem_Node != null && UpgradeStarItem_Node.activeSelf)
			{
				UpgradeStarItem_Node.gameObject.SetActive(false);
			}
			if (BreakItem_Node != null && BreakItem_Node.activeSelf)
			{
				BreakItem_Node.gameObject.SetActive(false);
			}
			if (UpgradeFull_Node != null && UpgradeFull_Node.gameObject.activeSelf)
			{
				UpgradeFull_Node.gameObject.SetActive(false);
			}
			if (AutoUpgradeCheckBox != null)
			{
				AutoUpgradeCheckBox.gameObject.SetActive(false);
			}
			return;
		}
		if (curEquipState == EquipState.FullStarFullStep)
		{
			if (UpgradeStarItem_Node != null && UpgradeStarItem_Node.activeSelf)
			{
				UpgradeStarItem_Node.gameObject.SetActive(false);
			}
			if (BreakItem_Node != null && BreakItem_Node.activeSelf)
			{
				BreakItem_Node.gameObject.SetActive(false);
			}
			if (AutoUpgradeCheckBox != null)
			{
				AutoUpgradeCheckBox.gameObject.SetActive(false);
			}
			if (UpgradeStarItemBuy_Btn != null)
			{
				UpgradeStarItemBuy_Btn.Show(false);
			}
			if (BreakItemBuy_Btn != null)
			{
				BreakItemBuy_Btn.Show(false);
			}
			if (UpgradeFull_Node != null && !UpgradeFull_Node.gameObject.activeSelf)
			{
				UpgradeFull_Node.gameObject.SetActive(true);
			}
			return;
		}
		if (UpgradeFull_Node != null && UpgradeFull_Node.gameObject.activeSelf)
		{
			UpgradeFull_Node.gameObject.SetActive(false);
		}
		if (UpgradeStarItem_Node != null && !UpgradeStarItem_Node.activeSelf)
		{
			UpgradeStarItem_Node.gameObject.SetActive(true);
		}
		if (BreakItem_Node != null && !BreakItem_Node.activeSelf)
		{
			BreakItem_Node.gameObject.SetActive(true);
		}
		if (UpgradeStarItemBuy_Btn != null)
		{
			UpgradeStarItemBuy_Btn.Show(false);
		}
		if (BreakItemBuy_Btn != null)
		{
			BreakItemBuy_Btn.Show(false);
		}
		if (AutoUpgradeCheckBox != null)
		{
			AutoUpgradeCheckBox.gameObject.SetActive(true);
		}
		if (curEquipAdvanceInfo == null)
		{
			return;
		}
		EQUIP_TRAIN_CONFIG curEquipAdvanceLevelStarConfig = curEquipAdvanceInfo.GetCurEquipAdvanceLevelStarConfig();
		if (curEquipAdvanceLevelStarConfig == null)
		{
			return;
		}
		int train_req_item_id = curEquipAdvanceLevelStarConfig.train_req_item_id;
		int train_req_item_num = curEquipAdvanceLevelStarConfig.train_req_item_num;
		int train_req_money = curEquipAdvanceLevelStarConfig.train_req_money;
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)train_req_item_id);
		UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem((uint)train_req_item_id, 0u, 0);
		if (UpgradeStarItem_Icon != null)
		{
			UEUITools.SetSpriteName(UpgradeStarItem_Icon, uEIvtrItem.GetIconName());
		}
		if (UpgradeStarItemNum_Label != null)
		{
			UpgradeStarItemNum_Label.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_ITEM_NUM"), itemNum.ToString(), train_req_item_num.ToString());
			if (train_req_item_num <= itemNum)
			{
				UpgradeStarItemNum_Label.color = Color.white;
			}
			else
			{
				UpgradeStarItemNum_Label.color = Color.red;
			}
		}
		if (UpgradeStarGoldNum_Label != null)
		{
			UpgradeStarGoldNum_Label.text = train_req_money.ToString();
		}
		if (UpgradeStarItemBuy_Btn != null)
		{
			UpgradeStarItemBuy_Btn.Show(false);
		}
		train_req_item_id = curEquipAdvanceLevelStarConfig.advance_req_item_id;
		train_req_item_num = curEquipAdvanceLevelStarConfig.advance_req_item_num;
		train_req_money = curEquipAdvanceLevelStarConfig.advance_req_money;
		itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)train_req_item_id);
		uEIvtrItem = UEIvtrItem.CreateItem((uint)train_req_item_id, 0u, 0);
		if (BreakItem_Icon != null)
		{
			UEUITools.SetSpriteName(BreakItem_Icon, uEIvtrItem.GetIconName());
		}
		if (BreakItemNum_Label != null)
		{
			if (train_req_item_num <= itemNum)
			{
				BreakItemNum_Label.color = Color.white;
			}
			else
			{
				BreakItemNum_Label.color = Color.red;
			}
			BreakItemNum_Label.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_ITEM_NUM"), itemNum.ToString(), train_req_item_num.ToString());
		}
		if (BreakGoldNum_Label != null)
		{
			BreakGoldNum_Label.text = train_req_money.ToString();
		}
		if (itemNum < train_req_item_num && train_req_item_num > 0)
		{
			if (BreakItemBuy_Btn != null)
			{
				BreakItemBuy_Btn.Show(true);
			}
		}
		else if (BreakItemBuy_Btn != null)
		{
			BreakItemBuy_Btn.Show(false);
		}
	}

	public void OnCreateStarGridCell(DlgGridCell item, int index)
	{
		DlgEquipAdvanceStarCell dlgEquipAdvanceStarCell = item as DlgEquipAdvanceStarCell;
		if (dlgEquipAdvanceStarCell != null && curEquipStarInfo != null && curEquipStarInfo.Length > 0 && index >= 0 && index < curEquipStarInfo.Length)
		{
			dlgEquipAdvanceStarCell.Init(index, curEquipStarInfo[index]);
		}
	}

	public void OnCreateEquipCurEquipAdvanceLevelInfoCell(DlgGridCell item, int index)
	{
		if (!(item != null))
		{
			return;
		}
		UILabel cellComponent = item.GetCellComponent<UILabel>(0);
		if (cellComponent != null && curEquipTrainConfig != null)
		{
			switch (index)
			{
			case 0:
				cellComponent.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_STRENGTHEN_EFFECT1"), UEMathUtil.FloatToInt(curEquipTrainConfig.reinforce_prop_add * 100f).ToString());
				break;
			case 1:
				cellComponent.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_STRENGTHEN_EFFECT2"), UEMathUtil.FloatToInt(curEquipTrainConfig.gem_prop_add * 100f).ToString());
				break;
			case 2:
				cellComponent.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_STRENGTHEN_EFFECT3"), UEMathUtil.FloatToInt(curEquipTrainConfig.refine_prop_add * 100f).ToString());
				break;
			}
		}
		else if (cellComponent != null)
		{
			cellComponent.text = string.Empty;
		}
	}

	public void OnCreateEquipCurEquipNextAdvanceLevelInfoCell(DlgGridCell item, int index)
	{
		if (!(item != null))
		{
			return;
		}
		UILabel cellComponent = item.GetCellComponent<UILabel>(0);
		if (cellComponent != null && curEquipNextTrainConfig != null)
		{
			switch (index)
			{
			case 0:
				cellComponent.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_STRENGTHEN_EFFECT1"), UEMathUtil.FloatToInt(curEquipNextTrainConfig.reinforce_prop_add * 100f).ToString());
				break;
			case 1:
				cellComponent.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_STRENGTHEN_EFFECT2"), UEMathUtil.FloatToInt(curEquipNextTrainConfig.gem_prop_add * 100f).ToString());
				break;
			case 2:
				cellComponent.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_STRENGTHEN_EFFECT3"), UEMathUtil.FloatToInt(curEquipNextTrainConfig.refine_prop_add * 100f).ToString());
				break;
			}
		}
		else if (cellComponent != null)
		{
			cellComponent.text = string.Empty;
		}
	}

	public void OnCmdAdvance(UEGSS2CEquipAdvanceRe cmd)
	{
		if (cmd != null)
		{
			if (cmd.retcode == 0)
			{
				OnSelectEquipItem();
				RefreshPage();
				ShowBreakSuccessEffect();
			}
			else if (mSelectItem != null && mSelectItem.Tid == cmd.tid && mSelectIvtrType == (IVTR_TYPE)cmd.location && mSelectSlot == cmd.index)
			{
				FireBreakEffect();
				EffectFly(curEquipAdvanceInfo.GetCurrentEquipBlessingValue());
				RefreshSelectEquipBlessingInfo();
				RefreshBlessingAndAdvanceCompareInfo();
				RefreshItemInfo();
				ShowMsgTip(PageMessageType.BreakFail);
			}
		}
	}

	public void OnCmdTrainStar(UEGSS2CEquipTrainRe cmd)
	{
		if (cmd == null)
		{
			return;
		}
		if (cmd.retcode == 0)
		{
			if (mSelectItem == null || mSelectItem.Tid != cmd.tid || mSelectIvtrType != (IVTR_TYPE)cmd.location || mSelectSlot != cmd.index)
			{
				return;
			}
			int num = -1;
			EquipAdvanceProp[] array = null;
			if (curEquipState != EquipState.NoEquipSelected && curEquipState != EquipState.CanNotAdvance && curEquipState != EquipState.NotValid && curEquipInfo != null && curEquipAdvanceInfo != null)
			{
				array = curEquipAdvanceInfo.GetCurrentEquipAdvanceStarsInfo();
			}
			if (curEquipPropOpenNum > 0 && curEquipStarInfo != null && curEquipStarInfo.Length >= curEquipPropOpenNum && array != null && array.Length >= curEquipPropOpenNum)
			{
				for (int i = 0; i < curEquipPropOpenNum; i++)
				{
					if (curEquipStarInfo[i] != null && array[i] != null && curEquipStarInfo[i].star < array[i].stars)
					{
						curEquipStarInfo[i].refineId = array[i].RefineId;
						curEquipStarInfo[i].star = array[i].stars;
						curEquipStarInfo[i].baseRatio = array[i].ratio_pervious;
						curEquipStarInfo[i].addRatio = array[i].ratio_present;
						curEquipStarInfo[i].isActive = true;
						curEquipStarInfo[i].openLevel = curEquipAdvanceInfo.GetPropOpenLevel(i + 1);
						curEquipStarInfo[i].starLimit = curEquipStarLimit;
						curEquipStarInfo[i].isDisPlay = true;
						num = i;
						break;
					}
				}
			}
			if (curEquipAdvanceInfo.IsEquipAdvanceCurFullStar())
			{
				FireEffect = false;
				OnSelectEquipItem();
				RefreshPage();
			}
			else
			{
				RefreshItemInfo();
			}
			ShowMsgTip(PageMessageType.TrainSuccess);
			if (num >= 0)
			{
				FireUpgradeEffect(num);
			}
		}
		else if (mSelectItem != null && mSelectItem.Tid == cmd.tid && mSelectIvtrType == (IVTR_TYPE)cmd.location && mSelectSlot == cmd.index)
		{
			RefreshItemInfo();
			ShowMsgTip(PageMessageType.TrainFail);
		}
	}

	public void FireUpgradeEffect(int index)
	{
		if (StarGridView == null)
		{
			return;
		}
		List<DlgGridCell> cellList = StarGridView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgEquipAdvanceStarCell component = cellList[i].GetComponent<DlgEquipAdvanceStarCell>();
			if (component != null && component.Index == index && curEquipStarInfo != null && curEquipStarInfo.Length > 0 && index >= 0 && index < curEquipStarInfo.Length)
			{
				component.Init(index, curEquipStarInfo[index]);
				component.FreeEffect();
				component.FireStarEffect();
			}
		}
	}

	public void ShowBreakSuccessEffect()
	{
		if (EffectNode != null)
		{
			UIManager uIMan = UEGlobal.GetUIMan();
			if (uIMan != null)
			{
				PlayTweenBack();
				ShowMsgTip(PageMessageType.BreakSuccess);
				mFireBreakTime = Time.realtimeSinceStartup;
				mFireBreak = true;
			}
		}
	}

	private void PlayTweenBack()
	{
	}

	public void EffectFly(int bless)
	{
		if (curEquipState != EquipState.FullStarNotStepNotBlessing || curEquipInfo == null || curEquipAdvanceInfo == null)
		{
			return;
		}
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.EQUIPADVANCE))
			{
				uIMan.AddEffect(BLESSEFFECT, EffectNodeProgressBar.transform);
			}
			float num = 0f;
			if (curEquipMaxBlessingValue > 0)
			{
				num = (float)bless / (float)curEquipMaxBlessingValue;
			}
			if (num > 1f)
			{
				num = 0f;
			}
			EffectNodeProgressBar.SetActive(false);
			FireEffect = true;
			mBreakEffectNodeBegin.SetActive(true);
			mBreakEffectNodeEnd.transform.localPosition = new Vector3((mLastBless - 0.5f) * (float)Break_ProgressBar.foregroundWidget.width + Break_ProgressBar.transform.localPosition.x, Break_ProgressBar.transform.localPosition.y, 0f);
			Vector3 position = mBreakEffectNodeBegin.transform.position;
			Vector3 position2 = mBreakEffectNodeEnd.transform.position;
			Vector3 vector = position2 - position;
			UEUITools.MoveOnRandomBezier(v3: new Vector3(0.5f * vector.x + position.x, position.y, 0f), v4: new Vector3(position2.x, position.y + 0.5f * vector.y, 0f), obj: mBreakEffectNodeBegin, fromPos: position, toPos: position2, flyTime: 0.25f);
			mFlyBegin = Time.realtimeSinceStartup;
			mBreakEffectNodeEndSecond.transform.localPosition = new Vector3((num - 0.5f) * (float)Break_ProgressBar.foregroundWidget.width + Break_ProgressBar.transform.localPosition.x, Break_ProgressBar.transform.localPosition.y, 0f);
			mBlessDelta = (num - mLastBless) / 0.2f;
		}
	}

	public void FireBreakEffect()
	{
	}

	public void UITweenPlay(EquipState nowState, EquipState preState)
	{
		if (nowState == EquipState.FullStarNotStepNotBlessing && preState != EquipState.FullStarNotStepNotBlessing)
		{
			UEUITools.PlayTween(this, 9);
		}
		else if (nowState != EquipState.FullStarNotStepNotBlessing && preState == EquipState.FullStarNotStepNotBlessing)
		{
			UEUITools.PlayTween(this, 9, false);
		}
	}

	private void ShowMsgTip(PageMessageType type)
	{
		switch (type)
		{
		case PageMessageType.BreakFail:
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIPADVANCE_BREAK_FAIL"), DlgTipMan.MessageType.SUCCES);
			break;
		case PageMessageType.BreakSuccess:
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIPADVANCE_BREAK_SUCCEED"), DlgTipMan.MessageType.SPECIAL);
			break;
		case PageMessageType.TrainFail:
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIPADVANCE_UPGRADE_FAIL"));
			break;
		case PageMessageType.TrainSuccess:
			UEGlobal.ShowNotify(UEGlobal.GetString("EQUIPADVANCE_UPGRADE_SUCCEED"), DlgTipMan.MessageType.SUCCES);
			break;
		}
	}

	public void OnAutoUpgradeChecked(bool isChecked)
	{
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure == null)
		{
			return;
		}
		UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
		if (hostPackSet == null || AutoUpgradeCheckBox == null || !isChecked)
		{
			return;
		}
		if (curEquipState == EquipState.NotStarFullStep || curEquipState == EquipState.NotStarNotStep)
		{
			if (curEquipTrainConfig != null && curEquipInfo != null && curEquipAdvanceInfo != null)
			{
				int train_req_item_id = curEquipTrainConfig.train_req_item_id;
				int train_req_item_num = curEquipTrainConfig.train_req_item_num;
				long num = curEquipTrainConfig.train_req_money;
				int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)train_req_item_id);
				long money = UEGlobal.GetHostTreasure().Money;
				UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem((uint)curEquipTrainConfig.train_req_item_id, 0u, 1);
				if (train_req_item_num > itemNum && train_req_item_num > 0 && uEIvtrItem != null)
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EQUIPADVANCE_TRAIN_ITEM_NOTENOUGH"), uEIvtrItem.Name));
					AutoUpgradeCheckBox.SetChecked(false, false);
					mLastAutoUpgrade = 0f;
				}
				else if (num > money)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("EQUIPADVANCE_TRAIN_MONEY_NOTENOUGH"));
					AutoUpgradeCheckBox.SetChecked(false, false);
					mLastAutoUpgrade = 0f;
				}
				else
				{
					UEC2SCmd.EquipTrain(IVTR_TYPE.IVTR_EQUIPMENT, (ushort)mSelectSlot, (int)curEquipInfo.Tid);
					mLastAutoUpgrade = UEEngineRoot.RealTime.RealTime;
				}
			}
		}
		else
		{
			AutoUpgradeCheckBox.SetChecked(false, false);
			mLastAutoUpgrade = 0f;
		}
	}

	private void OnUpgradeStarItemBuyBtnClick()
	{
		if ((curEquipState == EquipState.NotStarNotStep || curEquipState == EquipState.NotStarFullStep) && curEquipInfo != null && curEquipAdvanceInfo != null && curEquipTrainConfig != null)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData((uint)curEquipTrainConfig.train_req_item_id);
			}
		}
	}

	private void OnBreakItemBuyBtnClick()
	{
		if (curEquipState == EquipState.FullStarNotStepNotBlessing && curEquipInfo != null && curEquipAdvanceInfo != null && curEquipTrainConfig != null)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData((uint)curEquipTrainConfig.advance_req_item_id);
			}
		}
	}

	private void OnUpgradeStarBtnClick()
	{
		if ((curEquipState == EquipState.NotStarFullStep || curEquipState == EquipState.NotStarNotStep) && curEquipTrainConfig != null && curEquipInfo != null && curEquipAdvanceInfo != null)
		{
			int train_req_item_id = curEquipTrainConfig.train_req_item_id;
			int train_req_item_num = curEquipTrainConfig.train_req_item_num;
			long num = curEquipTrainConfig.train_req_money;
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)train_req_item_id);
			long money = UEGlobal.GetHostTreasure().Money;
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem((uint)curEquipTrainConfig.train_req_item_id, 0u, 1);
			if (train_req_item_num > itemNum && train_req_item_num > 0 && uEIvtrItem != null)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EQUIPADVANCE_TRAIN_ITEM_NOTENOUGH"), uEIvtrItem.Name));
			}
			else if (num > money)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EQUIPADVANCE_TRAIN_MONEY_NOTENOUGH"));
			}
			else
			{
				UEC2SCmd.EquipTrain(IVTR_TYPE.IVTR_EQUIPMENT, (ushort)mSelectSlot, (int)curEquipInfo.Tid);
			}
		}
	}

	private void OnBreakBtnClick()
	{
		if (curEquipState == EquipState.FullStarNotStepNotBlessing && curEquipTrainConfig != null && curEquipInfo != null && curEquipAdvanceInfo != null)
		{
			int advance_req_item_id = curEquipTrainConfig.advance_req_item_id;
			int advance_req_item_num = curEquipTrainConfig.advance_req_item_num;
			long num = curEquipTrainConfig.advance_req_money;
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)advance_req_item_id);
			long money = UEGlobal.GetHostTreasure().Money;
			UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem((uint)curEquipTrainConfig.advance_req_item_id, 0u, 1);
			if (advance_req_item_num > itemNum && advance_req_item_num > 0 && uEIvtrItem != null)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EQUIPADVANCE_ADVANCE_ITEM_NOTENOUGH"), uEIvtrItem.Name));
			}
			else if (num > money)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EQUIPADVANCE_TRAIN_MONEY_NOTENOUGH"));
			}
			else
			{
				UEC2SCmd.EquipAdvance(IVTR_TYPE.IVTR_EQUIPMENT, (ushort)mSelectSlot, (int)curEquipInfo.Tid);
			}
		}
	}

	private void OnUpgradeStarItemBtnClick()
	{
		if ((curEquipState == EquipState.NotStarFullStep || curEquipState == EquipState.NotStarNotStep) && curEquipInfo != null && curEquipAdvanceInfo != null && curEquipTrainConfig != null && curEquipTrainConfig.train_req_item_id > 0)
		{
			UIUtility.ShowIvtrItemHover((uint)curEquipTrainConfig.train_req_item_id);
		}
	}

	private void OnBreakItemBtnClick()
	{
		if (curEquipState == EquipState.FullStarNotStepNotBlessing && curEquipInfo != null && curEquipAdvanceInfo != null && curEquipTrainConfig != null && curEquipTrainConfig.advance_req_item_id > 0)
		{
			UIUtility.ShowIvtrItemHover((uint)curEquipTrainConfig.advance_req_item_id);
		}
	}
}
