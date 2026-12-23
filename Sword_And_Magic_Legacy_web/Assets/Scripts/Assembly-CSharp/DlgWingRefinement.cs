using System;
using System.Collections;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgWingRefinement : DlgPanel
{
	[Serializable]
	public class AttrColor
	{
		public QuenchingPointAttr attr;

		public Color color;
	}

	public enum NextOperationAfterGiveUpSaveResult
	{
		None = 0,
		NextPoint = 1,
		PrePoint = 2,
		SwitchWing = 3,
		SwitchTab = 4,
		MinionBack = 5,
		MinionClose = 6,
		MinionTab = 7,
		Close = 8
	}

	public DlgScrollView ScrollView;

	public DlgWingViewPort WingViewPort;

	public DlgButton Help_Btn;

	public GameObject QuenchingPointParent_Node;

	public GameObject QuenchingPointPrefab_Prefab;

	private List<GameObject> QuenchingPoints_Nodes = new List<GameObject>();

	public GameObject QuenchingAttr_TopNode;

	public UILabel WingLevel_Label;

	public GameObject[] QuenchingAttr_Nodes;

	public UILabel[] QuenchingAttrName_Labels;

	public UILabel[] QuenchingAttrValue_Labels;

	public DlgButton ActiveWing;

	public UILabel Actived_Label;

	public UILabel Active_Label;

	public GameObject WingQuenching_Node;

	public DlgWingQuenchingPoint SelectedQuenchingPoint;

	public Transform QuenchingSuccessEffect_Node;

	public DlgSimpleGridView ItemGridView;

	public List<DlgInventoryItem> QuenchingMaterial_Icons;

	public List<DlgInventoryItem> QuenchingTweenMaterial_Icons;

	public GameObject SwitchBtns_Node;

	public DlgButton NextQuenchingPoint_Btn;

	public DlgButton PreQuenchingPoint_Btn;

	public List<GameObject> QuenchingMaterialOperationBtns_Nodes;

	public List<DlgButton> FastBuyMaterial_Btns;

	public List<DlgButton> IncreaseMaterial_Btns;

	public List<DlgButton> ReduceMaterial_Btns;

	public UILabel[] QuenchingMaterialNum_Labels;

	public List<Transform> QuenchingMaterialEffect_Nodes;

	public UIProgressBar QuenchingPercent_Bar;

	public UILabel QuenchingPercent_Label;

	public GameObject QuenchingCompare_Node;

	public UILabel QuenchingBeforeAttrName_Label;

	public UILabel QuenchingBeforeAttrValue_Label;

	public UILabel QuenchingBeforeNoAttr_Label;

	public GameObject QuenchingBeforeLock_Node;

	public UILabel QuenchingAfterAttrName_Label;

	public UILabel QuenchingAfterAttrValue_Label;

	public UILabel QuenchingAfterNoAttr_Label;

	public UILabel QuenchingAfteResultMax_Label;

	public GameObject QuenchingAfterLock_Node;

	public GameObject QuenchingChange_Node;

	public GameObject QuenchingIncrease_Node;

	public GameObject QuenchingDecrease_Node;

	public GameObject NotRefinementButton_Node;

	public GameObject AfterRefinementButton_Node;

	public DlgButton QuenchingReturn_Btn;

	public DlgButton Quenching_Btn;

	public UILabel Quechning_Fee;

	public DlgButton QuenchingItemAdd_Btn;

	public UILabel QuenchingItemNum_label;

	public UISprite QuenchingItem_Icon;

	public DlgButton QuenchingItem_Btn;

	public DlgButton QuenchingResultSave_Btn;

	public DlgButton QuenchingResultGiveUp_Btn;

	public DlgCheckBox QuenchingOnlyType_CheckBox;

	public List<Color> QualityColors;

	public string QuenchingMaterialEffect = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public string QuenchingSuccessEffect1 = string.Empty;

	public string QuenchingSuccessEffect2 = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private float SuccessEffect1Time;

	public string QuenchingResultMaxEffect = "Effect&UI&Prefabs&UI_MoLingXiLian";

	public AttrColor[] AttrColors;

	private UEHostWing mHostWing;

	private UEHostWing.WingInfo mWing;

	private List<UIDataWing> mWingXml;

	private List<WingCell> cellData = new List<WingCell>();

	private NextOperationAfterGiveUpSaveResult mNextOperation;

	private UECounter refreshCounter = new UECounter();

	private const int DATA_FRESH_PERIOD = 500;

	private int mCurSelWingID;

	private int mCurSelWingID2;

	private int preID;

	private WING_QUENCHING_CONFIG mCurQuenchingConf;

	private int selectItemIndex;

	private int mCurSelQuenchingPointIndex;

	private bool mIsTypeOnly;

	private bool isNeedConfirmResult;

	private UEGSS2CWingQuenchRe mCurQuenchingResultInfo;

	private int[] materialIDs = new int[5] { 1881, 1882, 1883, 1884, 1885 };

	private int[] materialInput = new int[5];

	private bool isMaterialSet;

	private WING_UI_TYPE cachedDisPlayType = WING_UI_TYPE.All;

	private UEHostWing.WingInfo.UnLock mCurrentInfo
	{
		get
		{
			if (mHostWing != null && mHostWing.mInfo != null)
			{
				return mHostWing.mInfo.GetWingInfo(mCurSelWingID);
			}
			return null;
		}
	}

	private bool isTypeOnly
	{
		get
		{
			bool flag = false;
			if (QuenchingOnlyType_CheckBox != null)
			{
				if (mCurrentInfo != null && mCurQuenchingConf != null)
				{
					flag = mCurSelQuenchingPointIndex < mCurrentInfo.quench_point_conut && mCurSelQuenchingPointIndex >= 0;
				}
				return mIsTypeOnly && flag;
			}
			return mIsTypeOnly;
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		SelectedQuenchingPoint.Init(this, -1);
		refreshCounter.period = 500u;
		refreshCounter.pause = false;
		refreshCounter.Reset();
		mWingXml = UIDataUtil.GetLstWing();
		if (UEGlobal.GetHostUser() != null && UEGlobal.GetHostUser().HostWing != null)
		{
			mHostWing = UEGlobal.GetHostUser().HostWing;
			mWing = UEGlobal.GetHostUser().HostWing.mInfo;
			if (mWingXml == null)
			{
				UELogMan.LogError("Can Not Get Wing Data by UIDataUtil.GetLstWing()");
				return;
			}
			if (mWing == null)
			{
				UELogMan.LogError("Can Not Get UEHostWing.mInfo or mQuenchingInfo");
				return;
			}
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig == null || specialIDConfig.element_wing_tid == null || specialIDConfig.element_wing_tid.Length != 5)
			{
				UELogMan.LogError("Can not get speical ID config or the element_wing_tid in the speical ID Config");
			}
			else
			{
				InitButtonCallBack();
			}
		}
		else
		{
			UELogMan.LogError("Can Not Get HostUser or UEHostWing");
		}
	}

	public void InitWingDisPlayType(WING_UI_TYPE type = WING_UI_TYPE.All, bool isCheckUnSavedResult = true)
	{
		InitDisplayData(type);
		if (cellData != null)
		{
			mCurSelWingID = 0;
			mCurSelWingID2 = 0;
			preID = 0;
			selectItemIndex = 0;
			mCurSelQuenchingPointIndex = 0;
			mIsTypeOnly = false;
			isNeedConfirmResult = false;
			mCurQuenchingResultInfo = null;
			isMaterialSet = false;
			mCurQuenchingConf = null;
			int firstCanDo = GetFirstCanDo();
			if (ScrollView != null)
			{
				ScrollView.Init(cellData.Count, OnCreateScrollCell, OnSelectScrollCell);
				ScrollView.UpdateView();
				ScrollView.SelectAndScrollToCell(firstCanDo);
			}
			if (ItemGridView != null)
			{
				ItemGridView.Init(null, OnItemCallBack);
			}
			if (isCheckUnSavedResult)
			{
				CheckLastResultUnSaved();
			}
		}
	}

	private void InitDisplayData(WING_UI_TYPE type = WING_UI_TYPE.All)
	{
		if (mHostWing == null)
		{
			return;
		}
		List<WingCell> allCanQuenchingCellData = mHostWing.GetAllCanQuenchingCellData();
		if (mWingXml == null || allCanQuenchingCellData == null)
		{
			return;
		}
		cachedDisPlayType = type;
		cellData.Clear();
		if (type == WING_UI_TYPE.All)
		{
			cellData = allCanQuenchingCellData;
			return;
		}
		int i = 0;
		for (int count = allCanQuenchingCellData.Count; i < count; i++)
		{
			int j = 0;
			for (int count2 = mWingXml.Count; j < count2; j++)
			{
				if (mWingXml[j] != null && allCanQuenchingCellData != null && allCanQuenchingCellData[i].wingID == mWingXml[j].tid)
				{
					allCanQuenchingCellData[i].uiData = mWingXml[j];
					if (mWingXml[j].disPlayType == (int)type)
					{
						cellData.Add(allCanQuenchingCellData[i]);
					}
				}
			}
		}
	}

	private int GetFirstCanDo()
	{
		List<UIDataWing> lstWing = UIDataUtil.GetLstWing();
		int num = -1;
		int num2 = -1;
		int num3 = 0;
		if (cellData != null)
		{
			for (int i = 0; i < cellData.Count; i++)
			{
				if (cellData[i] == null || cellData[i].state != WING_STATE.WING_STATE_OK)
				{
					continue;
				}
				for (int j = 0; j < lstWing.Count; j++)
				{
					if (lstWing[j].tid == cellData[i].wingID && lstWing[j].level != 0 && lstWing[j].level > num2)
					{
						UEHostWing.WingInfo.UnLock wingInfo = mHostWing.GetWingInfo(cellData[i].wingID);
						WING_QUENCHING_CONFIG wingQuenchingConfig = UEDataUtil.GetWingQuenchingConfig((uint)cellData[i].wingID);
						if (wingInfo != null && wingQuenchingConfig != null && wingInfo.quench_point_conut < wingQuenchingConfig.quench_point_count)
						{
							num2 = (int)lstWing[j].level;
							num = i;
						}
					}
				}
				num3 = i;
			}
		}
		if (num == -1)
		{
			num = num3;
		}
		return num;
	}

	private void InitButtonCallBack()
	{
		if (FastBuyMaterial_Btns != null && FastBuyMaterial_Btns.Count == 5)
		{
			FastBuyMaterial_Btns[0].SetOnClickCallback(FastBuyMaterial1Btn_OnClick);
			FastBuyMaterial_Btns[1].SetOnClickCallback(FastBuyMaterial2Btn_OnClick);
			FastBuyMaterial_Btns[2].SetOnClickCallback(FastBuyMaterial3Btn_OnClick);
			FastBuyMaterial_Btns[3].SetOnClickCallback(FastBuyMaterial4Btn_OnClick);
			FastBuyMaterial_Btns[4].SetOnClickCallback(FastBuyMaterial5Btn_OnClick);
		}
		if (IncreaseMaterial_Btns != null && IncreaseMaterial_Btns.Count == 5)
		{
			IncreaseMaterial_Btns[0].SetOnClickCallback(IncreaseMaterial1Btn_OnClick);
			IncreaseMaterial_Btns[1].SetOnClickCallback(IncreaseMaterial2Btn_OnClick);
			IncreaseMaterial_Btns[2].SetOnClickCallback(IncreaseMaterial3Btn_OnClick);
			IncreaseMaterial_Btns[3].SetOnClickCallback(IncreaseMaterial4Btn_OnClick);
			IncreaseMaterial_Btns[4].SetOnClickCallback(IncreaseMaterial5Btn_OnClick);
			IncreaseMaterial_Btns[0].SetKeepPressTickCallback(IncreaseMaterial1Btn_OnKeepPress);
			IncreaseMaterial_Btns[1].SetKeepPressTickCallback(IncreaseMaterial2Btn_OnKeepPress);
			IncreaseMaterial_Btns[2].SetKeepPressTickCallback(IncreaseMaterial3Btn_OnKeepPress);
			IncreaseMaterial_Btns[3].SetKeepPressTickCallback(IncreaseMaterial4Btn_OnKeepPress);
			IncreaseMaterial_Btns[4].SetKeepPressTickCallback(IncreaseMaterial5Btn_OnKeepPress);
		}
		if (ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
		{
			ReduceMaterial_Btns[0].SetOnClickCallback(DecreaseMaterial1Btn_OnClick);
			ReduceMaterial_Btns[1].SetOnClickCallback(DecreaseMaterial2Btn_OnClick);
			ReduceMaterial_Btns[2].SetOnClickCallback(DecreaseMaterial3Btn_OnClick);
			ReduceMaterial_Btns[3].SetOnClickCallback(DecreaseMaterial4Btn_OnClick);
			ReduceMaterial_Btns[4].SetOnClickCallback(DecreaseMaterial5Btn_OnClick);
			ReduceMaterial_Btns[0].SetKeepPressTickCallback(DecreaseMaterial1Btn_OnKeepPress);
			ReduceMaterial_Btns[1].SetKeepPressTickCallback(DecreaseMaterial2Btn_OnKeepPress);
			ReduceMaterial_Btns[2].SetKeepPressTickCallback(DecreaseMaterial3Btn_OnKeepPress);
			ReduceMaterial_Btns[3].SetKeepPressTickCallback(DecreaseMaterial4Btn_OnKeepPress);
			ReduceMaterial_Btns[4].SetKeepPressTickCallback(DecreaseMaterial5Btn_OnKeepPress);
		}
		if (QuenchingOnlyType_CheckBox != null)
		{
			QuenchingOnlyType_CheckBox.SetOnCheckCallback(UpdateTypeOnlyCheckBoxOnCheck);
		}
		if (NextQuenchingPoint_Btn != null)
		{
			NextQuenchingPoint_Btn.SetOnClickCallback(NextQuenchingPointBtnOnClick);
		}
		if (QuenchingItem_Btn != null)
		{
			QuenchingItem_Btn.SetOnClickCallback(OnQuenchingItemClick);
		}
		if (PreQuenchingPoint_Btn != null)
		{
			PreQuenchingPoint_Btn.SetOnClickCallback(PreQuenchingPointBtnOnClick);
		}
		if (Help_Btn != null)
		{
			Help_Btn.SetOnClickCallback(OnHelpBtnClick);
		}
		if (QuenchingReturn_Btn != null)
		{
			QuenchingReturn_Btn.SetOnClickCallback(OnQuenchingReturnClick);
		}
		if (Quenching_Btn != null)
		{
			Quenching_Btn.SetOnClickCallback(OnQuenchingClick);
		}
		if (QuenchingItemAdd_Btn != null)
		{
			QuenchingItemAdd_Btn.SetOnClickCallback(OnQuenchingItemAddClick);
		}
		if ((bool)ActiveWing)
		{
			ActiveWing.SetOnClickCallback(OnActiveButtonClick);
		}
		if (QuenchingResultGiveUp_Btn != null)
		{
			QuenchingResultGiveUp_Btn.SetOnClickCallback(OnQuenchingGiveUpClick);
		}
		if (QuenchingResultSave_Btn != null)
		{
			QuenchingResultSave_Btn.SetOnClickCallback(OnQuenchingSaveClick);
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgWingQuenchingCell component = item.GetComponent<DlgWingQuenchingCell>();
		if (!(component != null))
		{
			return;
		}
		for (int i = 0; i < mWingXml.Count; i++)
		{
			if (cellData[index].wingID == mWingXml[i].tid)
			{
				cellData[index].name = mWingXml[i].name;
				break;
			}
		}
		for (int j = 0; j < cellData.Count; j++)
		{
			if (cellData[j].wingID == UEGlobal.GetHostPlayer().WingID && mHostWing.CanCurWingBeCalled(cellData[j].wingID))
			{
				cellData[j].isActive = true;
			}
			else
			{
				cellData[j].isActive = false;
			}
			cellData[j].isTimeActive = false;
		}
		component.Init(index, cellData[index]);
	}

	public void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		if (cellData == null || cellData.Count <= index || index < 0)
		{
			return;
		}
		preID = mCurSelWingID;
		mCurSelWingID2 = cellData[index].wingID;
		if (CheckNeedToSave(NextOperationAfterGiveUpSaveResult.SwitchWing))
		{
			return;
		}
		mCurSelWingID = mCurSelWingID2;
		if (mCurSelWingID != preID)
		{
			mCurQuenchingConf = UEDataUtil.GetWingQuenchingConfig((uint)mCurSelWingID);
			if (preID != mCurSelWingID)
			{
				UpdateViewPort();
			}
			DisPlayGeneralPage(true);
			DisPlaySelectedPage(false);
		}
	}

	public void UpdateViewPort()
	{
		if (!(WingViewPort != null))
		{
			return;
		}
		for (int i = 0; i < mWingXml.Count; i++)
		{
			if (mWingXml[i].tid == mCurSelWingID)
			{
				WingViewPort.SetWingID(mCurSelWingID, mWingXml[i].scale, mWingXml[i].yOffset);
				break;
			}
		}
	}

	public void SelectWing(int wingID)
	{
		if (ScrollView == null)
		{
			return;
		}
		if (cellData != null)
		{
			for (int i = 0; i < cellData.Count; i++)
			{
				if (cellData[i] != null && cellData[i].wingID == wingID)
				{
					ScrollView.SelectCell(i);
					return;
				}
			}
			ScrollView.SelectCell(0);
		}
		else
		{
			ScrollView.SelectCell(0);
		}
	}

	private void OnHelpBtnClick()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgWingHelp>();
	}

	public override void OnShow()
	{
		base.OnShow();
		UpdateAllMaterailNumLabel();
		UpdateQuenchingMoneyAndItem();
	}

	protected override void Tick()
	{
		base.Tick();
		if (refreshCounter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			if (refreshCounter.IncCounter((uint)cnt))
			{
				ReFreshRedPoint();
				refreshCounter.Reset();
			}
		}
	}

	private void ReFreshRedPoint()
	{
		if (cellData == null || mHostWing == null || !(ScrollView != null))
		{
			return;
		}
		for (int i = 0; i < cellData.Count; i++)
		{
			if (cellData[i] == null)
			{
				continue;
			}
			UEHostWing.WingInfo.UnLock wingInfo = mHostWing.GetWingInfo(cellData[i].wingID);
			WING_QUENCHING_CONFIG wingQuenchingConfig = UEDataUtil.GetWingQuenchingConfig((uint)cellData[i].wingID);
			if (wingInfo == null || wingQuenchingConfig == null)
			{
				continue;
			}
			DlgGridCell cell = ScrollView.GetCell(i);
			if (wingInfo.quench_point_conut == 0 && wingInfo.quench_point_conut <= wingQuenchingConfig.quench_point_count)
			{
				if (cell != null)
				{
					cell.ShowRedPoint(true, DlgButton.RedPointType.Yellow);
				}
			}
			else if (cell != null)
			{
				cell.ShowRedPoint(false, DlgButton.RedPointType.Yellow);
			}
		}
	}

	private void CheckLastResultUnSaved()
	{
		if (mHostWing == null)
		{
			return;
		}
		UEGSS2CWingQuenchRe info = null;
		if (!mHostWing.IsQuenchingResultUnSaved(ref info) || info == null)
		{
			return;
		}
		UIDataWing wingUIData = GetWingUIData(info.wing_tid);
		if (wingUIData == null)
		{
			return;
		}
		if (wingUIData.disPlayType == (int)cachedDisPlayType)
		{
			bool flag = false;
			if (cellData != null)
			{
				for (int i = 0; i < cellData.Count; i++)
				{
					if (cellData[i] != null && cellData[i].wingID == info.wing_tid)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				mHostWing.ClearQuenchingUnSavedresult();
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("WINGQUENCHING_UNSAVE"), string.Empty, ContinoeConfirm, info);
			}
		}
		else
		{
			DlgWingMain dialog = UIManager.Instance.GetDialog<DlgWingMain>();
			if (dialog != null && mHostWing != null && wingUIData != null && wingUIData.disPlayType >= 0 && wingUIData.disPlayType < 2)
			{
				dialog.SelectPanel(wingUIData.disPlayType, 1);
			}
		}
	}

	private void ContinoeConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEGSS2CWingQuenchRe uEGSS2CWingQuenchRe = info1 as UEGSS2CWingQuenchRe;
			if (uEGSS2CWingQuenchRe != null)
			{
				SetPanelToUnSavedWingQuenching(uEGSS2CWingQuenchRe);
			}
		}
	}

	public void SetPanelToUnSavedWingQuenching(UEGSS2CWingQuenchRe info)
	{
		if (info == null || !(ScrollView != null) || cellData == null)
		{
			return;
		}
		bool flag = false;
		int index = 0;
		for (int i = 0; i < cellData.Count; i++)
		{
			WingCell wingCell = cellData[i];
			if (wingCell != null && wingCell.wingID == info.wing_tid)
			{
				index = i;
				flag = true;
			}
		}
		if (flag)
		{
			ScrollView.SelectCell(index);
			OnQuenchingPointClick(info.pointIndex);
			info.success = 0;
			isNeedConfirmResult = true;
			mCurQuenchingResultInfo = info;
			QuechingResultCompareWithCur((QuenchingPointAttr)info.type, info.value, true);
			ShowQuenchingButtons(true);
			UpdateSelectedQuenchingPoint((QuenchingPointAttr)info.type);
			ResetQuenchingInputState();
			ActiveSwitchButtons(false);
		}
	}

	private UIDataWing GetWingUIData(int winId)
	{
		if (mWingXml != null)
		{
			int i = 0;
			for (int count = mWingXml.Count; i < count; i++)
			{
				if (mWingXml[i] != null && mWingXml[i].tid == winId)
				{
					return mWingXml[i];
				}
			}
		}
		return null;
	}

	public void UpdateLeftScroll()
	{
		int curSelectIndex = GetCurSelectIndex();
		if (ScrollView != null)
		{
			ScrollView.Init(cellData.Count, OnCreateScrollCell, OnSelectScrollCell);
			ScrollView.UpdateView(curSelectIndex);
			ScrollView.ScrollToCell(curSelectIndex);
		}
		UpdateLabel();
	}

	public int GetCurSelectIndex()
	{
		InitDisplayData(cachedDisPlayType);
		for (int i = 0; i < cellData.Count; i++)
		{
			if (mCurSelWingID == cellData[i].wingID)
			{
				return i;
			}
		}
		return 0;
	}

	private void UpdateLabel()
	{
		if (mCurSelWingID == UEGlobal.GetHostPlayer().WingID)
		{
			if (Actived_Label != null)
			{
				Actived_Label.gameObject.SetActive(true);
			}
			if (Active_Label != null)
			{
				Active_Label.gameObject.SetActive(false);
			}
			if (ActiveWing != null)
			{
				ActiveWing.SetEnable(false);
			}
			return;
		}
		if (Actived_Label != null)
		{
			Actived_Label.gameObject.SetActive(false);
		}
		if (Active_Label != null)
		{
			Active_Label.gameObject.SetActive(true);
		}
		WingCell wingCellData = GetWingCellData(mCurSelWingID);
		if (ActiveWing != null)
		{
			if (wingCellData != null && wingCellData.state == WING_STATE.WING_STATE_OK)
			{
				ActiveWing.SetEnable(true);
			}
			else
			{
				ActiveWing.SetEnable(false);
			}
		}
	}

	private void DisPlayGeneralPage(bool isDisplay)
	{
		DisPlayQuenchingPoints(isDisplay);
		DisPlayQuenchingInfo(isDisplay);
		if (ActiveWing != null)
		{
			ActiveWing.gameObject.SetActive(isDisplay);
		}
		UpdateLabel();
		UEUITools.ResetTween(this, 5, true);
		UEUITools.PlayTween(this, 5);
	}

	private WingCell GetWingCellData(int id)
	{
		if (cellData != null)
		{
			for (int i = 0; i < cellData.Count; i++)
			{
				if (cellData[i] != null && cellData[i].wingID == id)
				{
					return cellData[i];
				}
			}
		}
		return null;
	}

	private void DisPlayQuenchingPoints(bool isDisplay)
	{
		WingCell wingCellData = GetWingCellData(mCurSelWingID);
		if (isDisplay && wingCellData != null && wingCellData.state == WING_STATE.WING_STATE_OK)
		{
			int num = mCurrentInfo.quench_point_conut - 1;
			if (mCurrentInfo != null && mCurQuenchingConf != null && mCurQuenchingConf.quenchingScreenPoints != null)
			{
				int quench_point_count = mCurQuenchingConf.quench_point_count;
				int num2 = quench_point_count - QuenchingPoints_Nodes.Count;
				if (num2 <= 0)
				{
					for (int i = 0; i < QuenchingPoints_Nodes.Count; i++)
					{
						if (i < quench_point_count)
						{
							WING_QUENCHING_CONFIG.QuenchingPointPosition quenchingPointPosition = mCurQuenchingConf.quenchingScreenPoints[i];
							GameObject quenchingPoint = GetQuenchingPoint(i);
							if (!(quenchingPoint != null))
							{
								continue;
							}
							Transform transform = quenchingPoint.transform;
							quenchingPoint.SetActive(true);
							if (QuenchingPointParent_Node != null)
							{
								quenchingPoint.transform.parent = QuenchingPointParent_Node.transform;
							}
							DlgWingQuenchingPoint component = quenchingPoint.GetComponent<DlgWingQuenchingPoint>();
							if (i <= num)
							{
								if (i >= 0)
								{
									component.SetPointEffect((QuenchingPointAttr)mCurrentInfo.quenchingInfos[i].type);
									component.StopTween();
								}
							}
							else if (i == num + 1)
							{
								component.SetPointLock(false);
								component.PlayTween();
							}
							else
							{
								component.SetPointLock(true);
								component.StopTween();
							}
							transform.localPosition = new Vector3(quenchingPointPosition.x, quenchingPointPosition.y);
						}
						else
						{
							GameObject quenchingPoint2 = GetQuenchingPoint(i);
							DlgWingQuenchingPoint component2 = quenchingPoint2.GetComponent<DlgWingQuenchingPoint>();
							if (component2 != null)
							{
								component2.RemoveEffect();
								component2.StopTween();
							}
							quenchingPoint2.SetActive(false);
						}
					}
					return;
				}
				for (int j = 0; j < quench_point_count; j++)
				{
					WING_QUENCHING_CONFIG.QuenchingPointPosition quenchingPointPosition2 = mCurQuenchingConf.quenchingScreenPoints[j];
					GameObject quenchingPoint3 = GetQuenchingPoint(j);
					if (!(quenchingPoint3 != null))
					{
						continue;
					}
					Transform transform2 = quenchingPoint3.transform;
					quenchingPoint3.SetActive(true);
					if (QuenchingPointParent_Node != null)
					{
						quenchingPoint3.transform.parent = QuenchingPointParent_Node.transform;
					}
					transform2.localPosition = new Vector3(quenchingPointPosition2.x, quenchingPointPosition2.y);
					DlgWingQuenchingPoint component3 = quenchingPoint3.GetComponent<DlgWingQuenchingPoint>();
					if (j <= num)
					{
						if (j >= 0)
						{
							component3.SetPointEffect((QuenchingPointAttr)mCurrentInfo.quenchingInfos[j].type);
							component3.StopTween();
						}
					}
					else if (j == num + 1)
					{
						component3.SetPointLock(false);
						component3.PlayTween();
					}
					else
					{
						component3.SetPointLock(true);
						component3.StopTween();
					}
				}
				return;
			}
			for (int k = 0; k < QuenchingPoints_Nodes.Count; k++)
			{
				if (QuenchingPoints_Nodes[k] != null)
				{
					DlgWingQuenchingPoint component4 = QuenchingPoints_Nodes[k].GetComponent<DlgWingQuenchingPoint>();
					if (component4 != null)
					{
						component4.RemoveEffect();
						component4.StopTween();
					}
					QuenchingPoints_Nodes[k].gameObject.SetActive(false);
				}
			}
			return;
		}
		if (wingCellData != null && wingCellData.state != WING_STATE.WING_STATE_OK)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_NOTUNLOCK"));
		}
		for (int l = 0; l < QuenchingPoints_Nodes.Count; l++)
		{
			if (QuenchingPoints_Nodes[l] != null)
			{
				DlgWingQuenchingPoint component5 = QuenchingPoints_Nodes[l].GetComponent<DlgWingQuenchingPoint>();
				if (component5 != null)
				{
					component5.RemoveEffect();
					component5.StopTween();
				}
				QuenchingPoints_Nodes[l].gameObject.SetActive(false);
			}
		}
	}

	private void DisPlayQuenchingInfo(bool isDisplay)
	{
		WingCell wingCellData = GetWingCellData(mCurSelWingID);
		if (isDisplay && wingCellData != null && wingCellData.state == WING_STATE.WING_STATE_OK)
		{
			WING_QUENCHING_CONFIG wingQuenchingConfig = UEDataUtil.GetWingQuenchingConfig((uint)mCurSelWingID);
			if (wingQuenchingConfig != null)
			{
				int quench_point_count = wingQuenchingConfig.quench_point_count;
				if (QuenchingAttr_TopNode != null)
				{
					QuenchingAttr_TopNode.gameObject.SetActive(true);
				}
				if (WingLevel_Label != null)
				{
					if (mWingXml != null)
					{
						for (int i = 0; i < mWingXml.Count; i++)
						{
							if (mWingXml[i] != null && mWingXml[i].tid == mCurSelWingID)
							{
								WingLevel_Label.text = UEHostWing.GetWingStageString(mWingXml[i].level);
								WingLevel_Label.gameObject.SetActive(true);
								break;
							}
						}
					}
					else
					{
						WingLevel_Label.text = null;
					}
				}
				if (QuenchingAttr_Nodes == null)
				{
					return;
				}
				for (int j = 0; j < QuenchingAttr_Nodes.Length; j++)
				{
					if (!(QuenchingAttr_Nodes[j] != null))
					{
						continue;
					}
					if (j < quench_point_count)
					{
						QuenchingAttr_Nodes[j].gameObject.SetActive(true);
						if (QuenchingAttrName_Labels != null && QuenchingAttrName_Labels.Length > j && QuenchingAttrName_Labels[j] != null)
						{
							if (mCurrentInfo != null && mCurrentInfo.quench_point_conut > j)
							{
								QuenchingAttrName_Labels[j].color = GetColorCode(mCurrentInfo.quenchingInfos[j].value);
								QuenchingAttrName_Labels[j].text = GetAttrName((QuenchingPointAttr)mCurrentInfo.quenchingInfos[j].type);
							}
							else
							{
								QuenchingAttrName_Labels[j].color = Color.gray;
								QuenchingAttrName_Labels[j].text = UEGlobal.GetString("WINGQUENCHING_NO_ATTR");
							}
						}
						if (QuenchingAttrValue_Labels == null || QuenchingAttrValue_Labels.Length <= j || !(QuenchingAttrValue_Labels[j] != null))
						{
							continue;
						}
						if (mCurrentInfo != null && mCurrentInfo.quench_point_conut > j)
						{
							string text = null;
							int upperLimit = wingQuenchingConfig.quenchingQualities[wingQuenchingConfig.quenchingQualities.Length - 1].upperLimit;
							if (mCurrentInfo.quenchingInfos[j].value == upperLimit)
							{
								text = UEGlobal.GetString("WINGQUENCHING_MAXVALUE");
							}
							QuenchingAttrValue_Labels[j].color = GetColorCode(mCurrentInfo.quenchingInfos[j].value);
							QuenchingAttrValue_Labels[j].text = mCurrentInfo.quenchingInfos[j].value + text;
						}
						else
						{
							QuenchingAttrValue_Labels[j].color = Color.gray;
							QuenchingAttrValue_Labels[j].text = null;
						}
					}
					else
					{
						QuenchingAttr_Nodes[j].gameObject.SetActive(false);
					}
				}
			}
			else if (QuenchingAttr_TopNode != null)
			{
				QuenchingAttr_TopNode.gameObject.SetActive(false);
			}
		}
		else if (QuenchingAttr_TopNode != null)
		{
			QuenchingAttr_TopNode.gameObject.SetActive(false);
		}
	}

	private GameObject GetQuenchingPoint(int index)
	{
		if (QuenchingPoints_Nodes != null && index >= 0)
		{
			if (index < QuenchingPoints_Nodes.Count)
			{
				return QuenchingPoints_Nodes[index];
			}
			int num = index - QuenchingPoints_Nodes.Count + 1;
			int count = QuenchingPoints_Nodes.Count;
			for (int i = 0; i < num; i++)
			{
				AddANewQuenchingPoint(count + i);
			}
			return QuenchingPoints_Nodes[index];
		}
		return null;
	}

	private void AddANewQuenchingPoint(int index)
	{
		if (QuenchingPointPrefab_Prefab == null || QuenchingPoints_Nodes == null)
		{
			return;
		}
		GameObject gameObject = UEMonoTools.CreateChild(QuenchingPointParent_Node, QuenchingPointPrefab_Prefab);
		if (gameObject != null)
		{
			DlgWingQuenchingPoint component = gameObject.GetComponent<DlgWingQuenchingPoint>();
			if (component != null)
			{
				component.Init(this, index);
			}
			gameObject.SetActive(false);
			gameObject.name = QuenchingPointPrefab_Prefab.name + index.ToString("d2");
			QuenchingPoints_Nodes.Add(gameObject);
		}
	}

	public void OnQuenchingPointClick(int index)
	{
		if (IsPointCanQuenching(index))
		{
			mCurSelQuenchingPointIndex = index;
			DisPlayGeneralPage(false);
			DisPlaySelectedPage(true);
		}
	}

	private bool IsPointCanQuenching(int index, bool shownotify = true)
	{
		int num = ((mCurrentInfo != null) ? mCurrentInfo.quench_point_conut : 0);
		int num2 = ((mCurQuenchingConf != null) ? mCurQuenchingConf.quench_point_count : 0);
		if (index <= num && index < num2 && index >= 0)
		{
			return true;
		}
		UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_CUR_NOT_UNLOCK"));
		return false;
	}

	public void OnActiveButtonClick()
	{
		if (mCurSelWingID != UEGlobal.GetHostPlayer().WingID)
		{
			UEHostUser hostUser = UEGlobal.GetHostUser();
			if (hostUser != null)
			{
				hostUser.HostWing.RequestWing(1, mCurSelWingID);
			}
		}
	}

	private void DisPlaySelectedPage(bool isDisplay)
	{
		SetQuenchingMaterialIcons();
		DisplayQuenchingOperationUI(isDisplay);
		ResetQuenchingInputState();
		DisPlayQuenchingCompare(isDisplay);
		UpdateQuenchingMoneyAndItem();
		ShowQuenchingButtons(false);
		SelectMost();
		ActiveSwitchButtons(true);
		UEUITools.ResetTween(this, 4, true);
		UEUITools.PlayTween(this, 4);
	}

	private void SelectMost()
	{
		if (materialIDs == null)
		{
			return;
		}
		int num = 0;
		int index = 0;
		int num2 = 0;
		for (int i = 0; i < materialIDs.Length; i++)
		{
			num2 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)materialIDs[i]) : 0);
			if (num2 > num)
			{
				num = num2;
				index = i;
			}
		}
		if (ItemGridView != null)
		{
			ItemGridView.SelectCell(index);
		}
	}

	private void SetQuenchingMaterialIcons()
	{
		if (isMaterialSet)
		{
			return;
		}
		isMaterialSet = true;
		if (QuenchingMaterial_Icons != null)
		{
			for (int i = 0; i < QuenchingMaterial_Icons.Count; i++)
			{
				if (QuenchingMaterial_Icons[i] != null && i < materialIDs.Length)
				{
					QuenchingMaterial_Icons[i].SetItem((uint)materialIDs[i]);
				}
			}
		}
		if (QuenchingTweenMaterial_Icons == null)
		{
			return;
		}
		for (int j = 0; j < QuenchingTweenMaterial_Icons.Count; j++)
		{
			if (QuenchingTweenMaterial_Icons[j] != null && j < materialIDs.Length)
			{
				QuenchingTweenMaterial_Icons[j].SetItem((uint)materialIDs[j]);
			}
		}
	}

	private void DisplayQuenchingOperationUI(bool isDisplay)
	{
		if (WingQuenching_Node != null)
		{
			WingQuenching_Node.SetActive(isDisplay);
		}
		if (SelectedQuenchingPoint != null)
		{
			SelectedQuenchingPoint.gameObject.SetActive(isDisplay);
		}
		if (isDisplay)
		{
			UpdateSelectedQuenchingPoint();
		}
		else
		{
			RemoveSelectedPointEffect();
		}
	}

	private void UpdateSelectedQuenchingPoint(QuenchingPointAttr type, bool isLock = false, bool isHaveType = true)
	{
		if (!(SelectedQuenchingPoint == null))
		{
			if (isLock)
			{
				SelectedQuenchingPoint.SetPointLock(true);
			}
			else if (!isLock && !isHaveType)
			{
				SelectedQuenchingPoint.SetPointLock(false);
			}
			else if (!isLock && isHaveType)
			{
				SelectedQuenchingPoint.SetPointEffect(type);
			}
		}
	}

	private void UpdateSelectedQuenchingPoint()
	{
		if (mCurrentInfo == null || !(SelectedQuenchingPoint != null))
		{
			return;
		}
		if (mCurSelQuenchingPointIndex < mCurrentInfo.quench_point_conut)
		{
			if (mCurSelQuenchingPointIndex >= 0)
			{
				SelectedQuenchingPoint.SetPointEffect((QuenchingPointAttr)mCurrentInfo.quenchingInfos[mCurSelQuenchingPointIndex].type);
			}
		}
		else if (mCurSelQuenchingPointIndex == mCurrentInfo.quench_point_conut)
		{
			SelectedQuenchingPoint.SetPointLock(false);
		}
		else
		{
			SelectedQuenchingPoint.SetPointLock(true);
		}
	}

	private void RemoveSelectedPointEffect()
	{
		if (SelectedQuenchingPoint != null)
		{
			SelectedQuenchingPoint.RemoveEffect();
		}
	}

	private void ResetQuenchingInputState(bool isResetCheckState = false)
	{
		if (materialInput != null)
		{
			for (int i = 0; i < materialInput.Length; i++)
			{
				materialInput[i] = 0;
			}
		}
		InitMaterialBtnState();
		UpdateAllMaterailNumLabel();
		UpdateQuenchingPercent();
		InitQuenchingSwitchButton();
		InitTypeOnlyCheckBox(isResetCheckState);
	}

	private void ResetQuenchingInputState2(bool isResetCheckState = false)
	{
		UpdateAllMaterailNumLabel();
		UpdateQuenchingPercent();
		InitQuenchingSwitchButton();
		InitTypeOnlyCheckBox(isResetCheckState);
	}

	private void UpdateAllMaterailNumLabel()
	{
		if (QuenchingMaterialNum_Labels == null)
		{
			return;
		}
		for (int i = 0; i < QuenchingMaterialNum_Labels.Length; i++)
		{
			if (QuenchingMaterialNum_Labels[i] != null)
			{
				if (i < materialIDs.Length && i < materialInput.Length)
				{
					int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)materialIDs[i]) : 0);
					QuenchingMaterialNum_Labels[i].text = materialInput[i] + "/" + num;
				}
				else
				{
					QuenchingMaterialNum_Labels[i].text = null;
				}
			}
		}
	}

	private void UpdateMaterialNumLabel(int index)
	{
		if (QuenchingMaterialNum_Labels != null && index >= 0 && index < QuenchingMaterialNum_Labels.Length && QuenchingMaterialNum_Labels[index] != null)
		{
			if (index < materialIDs.Length && index < materialInput.Length)
			{
				int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)materialIDs[index]) : 0);
				QuenchingMaterialNum_Labels[index].text = materialInput[index] + "/" + num;
			}
			else
			{
				QuenchingMaterialNum_Labels[index].text = null;
			}
		}
	}

	private void UpdateQuenchingPercent()
	{
		float curQuenchingPercent = GetCurQuenchingPercent();
		int num = 0;
		if (curQuenchingPercent <= 2E-05f)
		{
			num = 0;
		}
		else if (curQuenchingPercent < 0.5f)
		{
			num = (int)Mathf.Ceil(curQuenchingPercent * 100f);
		}
		else if (curQuenchingPercent < 1f)
		{
			num = (int)(curQuenchingPercent * 100f);
		}
		else if (curQuenchingPercent >= 1f)
		{
			num = 100;
		}
		if (QuenchingPercent_Label != null)
		{
			QuenchingPercent_Label.text = string.Format(UEGlobal.GetString("WINGQUENCHING_PERCENT"), num.ToString());
		}
		if (QuenchingPercent_Bar != null)
		{
			if (num >= 100)
			{
				QuenchingPercent_Bar.value = 1f;
			}
			else if (num <= 0)
			{
				QuenchingPercent_Bar.value = 0f;
			}
			else
			{
				QuenchingPercent_Bar.value = curQuenchingPercent;
			}
		}
	}

	private float GetCurQuenchingPercent()
	{
		if (materialInput == null || mCurQuenchingConf == null)
		{
			return -1f;
		}
		bool flag = true;
		for (int i = 0; i < materialInput.Length; i++)
		{
			if (materialInput[i] > 0)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return -1f;
		}
		float num = 0f;
		if (materialInput != null && mCurQuenchingConf != null)
		{
			float num2 = ((!isTypeOnly) ? mCurQuenchingConf.suc_prob_uint : mCurQuenchingConf.type_only_suc_prob_uint);
			for (int j = 0; j < materialInput.Length; j++)
			{
				num += (float)materialInput[j] * num2;
			}
		}
		num += 2E-05f;
		if (num < 0f)
		{
			return -1f;
		}
		if (num > 1f)
		{
			return 1.00002f;
		}
		return num;
	}

	private void ActiveSwitchButtons(bool isActive)
	{
		if (SwitchBtns_Node != null)
		{
			SwitchBtns_Node.SetActive(isActive);
		}
	}

	private void InitQuenchingSwitchButton()
	{
		int num = ((mCurrentInfo != null) ? mCurrentInfo.quench_point_conut : 0);
		int num2 = ((mCurQuenchingConf != null) ? mCurQuenchingConf.quench_point_count : 0);
		if (mCurSelQuenchingPointIndex == num2 - 1 && num2 > 0)
		{
			if (NextQuenchingPoint_Btn != null)
			{
				NextQuenchingPoint_Btn.Hide();
			}
		}
		else if (num2 == 0)
		{
			if (NextQuenchingPoint_Btn != null)
			{
				NextQuenchingPoint_Btn.Hide();
			}
		}
		else if (NextQuenchingPoint_Btn != null)
		{
			NextQuenchingPoint_Btn.Show();
		}
		if (mCurSelQuenchingPointIndex >= num && NextQuenchingPoint_Btn != null)
		{
			NextQuenchingPoint_Btn.Hide();
		}
		if (mCurSelQuenchingPointIndex <= 0)
		{
			if (PreQuenchingPoint_Btn != null)
			{
				PreQuenchingPoint_Btn.Hide();
			}
		}
		else if (PreQuenchingPoint_Btn != null)
		{
			PreQuenchingPoint_Btn.Show();
		}
	}

	private void PreQuenchingPointBtnOnClick()
	{
		if (!CheckNeedToSave(NextOperationAfterGiveUpSaveResult.PrePoint))
		{
			GoToPrePoint();
		}
	}

	private void NextQuenchingPointBtnOnClick()
	{
		if (!CheckNeedToSave(NextOperationAfterGiveUpSaveResult.NextPoint))
		{
			GoToNextPoint();
		}
	}

	private void GoToNextPoint()
	{
		int num = ((mCurrentInfo != null) ? mCurrentInfo.quench_point_conut : 0);
		int num2 = ((mCurQuenchingConf != null) ? mCurQuenchingConf.quench_point_count : 0);
		if (mCurSelQuenchingPointIndex < num && mCurSelQuenchingPointIndex + 1 < num2 && num > 0)
		{
			mCurSelQuenchingPointIndex++;
		}
		else if (mCurSelQuenchingPointIndex >= num || num == 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_NOT_UNLOCK"));
			return;
		}
		if (mCurSelQuenchingPointIndex == 1 && PreQuenchingPoint_Btn != null)
		{
			PreQuenchingPoint_Btn.Show();
		}
		if (mCurSelQuenchingPointIndex >= num || num == 0)
		{
			NextQuenchingPoint_Btn.Hide();
		}
		if (mCurSelQuenchingPointIndex == num2 - 1 && num2 > 0 && NextQuenchingPoint_Btn != null)
		{
			NextQuenchingPoint_Btn.Hide();
		}
		UpdateQuenchingPointValue();
		ResetQuenchingInputState2();
		UpdateQuenchingMoneyAndItem();
		UpdateSelectedQuenchingPoint();
		ShowQuenchingButtons(false);
	}

	private void GoToPrePoint()
	{
		int num = ((mCurrentInfo != null) ? mCurrentInfo.quench_point_conut : 0);
		int num2 = ((mCurQuenchingConf != null) ? mCurQuenchingConf.quench_point_count : 0);
		if (mCurSelQuenchingPointIndex > 0)
		{
			mCurSelQuenchingPointIndex--;
		}
		if (mCurSelQuenchingPointIndex == 0 && PreQuenchingPoint_Btn != null)
		{
			PreQuenchingPoint_Btn.Hide();
		}
		if (mCurSelQuenchingPointIndex == num - 1 && num < num2 && num > 0 && NextQuenchingPoint_Btn != null)
		{
			NextQuenchingPoint_Btn.Show();
		}
		if (mCurSelQuenchingPointIndex == num2 - 2 && NextQuenchingPoint_Btn != null)
		{
			NextQuenchingPoint_Btn.Show();
		}
		UpdateQuenchingPointValue();
		ResetQuenchingInputState2();
		UpdateQuenchingMoneyAndItem();
		ShowQuenchingButtons(false);
		UpdateSelectedQuenchingPoint();
	}

	public void OnItemCallBack(DlgGridCell cell, int index)
	{
		if (!isNeedConfirmResult)
		{
			ShowOperationBtns(true, index);
			selectItemIndex = index;
			UEUITools.ResetTween(this, 3, true);
			UEUITools.PlayTween(this, 3);
		}
	}

	private void InitMaterialBtnState()
	{
		if (ReduceMaterial_Btns != null && IncreaseMaterial_Btns != null && materialIDs != null)
		{
			for (int i = 0; i < ReduceMaterial_Btns.Count; i++)
			{
				if (ReduceMaterial_Btns[i] != null)
				{
					ReduceMaterial_Btns[i].SetEnable(false);
				}
			}
			for (int j = 0; j < IncreaseMaterial_Btns.Count; j++)
			{
				if (IncreaseMaterial_Btns[j] != null && materialIDs.Length > j)
				{
					IncreaseMaterial_Btns[j].SetEnable(true);
				}
			}
		}
		if (QuenchingMaterialOperationBtns_Nodes != null)
		{
			for (int k = 0; k < QuenchingMaterialOperationBtns_Nodes.Count; k++)
			{
				if (QuenchingMaterialOperationBtns_Nodes[k] != null)
				{
					QuenchingMaterialOperationBtns_Nodes[k].gameObject.SetActive(false);
				}
			}
		}
		if (!(ItemGridView != null))
		{
			return;
		}
		ItemGridView.UnSelectCell();
		List<DlgGridCell> cellList = ItemGridView.GetCellList();
		if (cellList == null)
		{
			return;
		}
		for (int l = 0; l < cellList.Count; l++)
		{
			DlgGridCell dlgGridCell = cellList[l];
			if (dlgGridCell != null)
			{
				BoxCollider component = dlgGridCell.GetComponent<BoxCollider>();
				if (component != null && !component.enabled)
				{
					component.enabled = !isNeedConfirmResult;
				}
			}
		}
	}

	private void FastBuyMaterial1Btn_OnClick()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			dlgGeneralItemBuy.InitData((uint)materialIDs[0]);
		}
	}

	private void IncreaseMaterial1Btn_OnClick()
	{
		int hosthave;
		if (CanIncreaseMaterial(0, out hosthave))
		{
			if (materialInput[0] == 1 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[0].SetEnable(true);
			}
			UpdateMaterialAddBtn(0);
		}
	}

	private void DecreaseMaterial1Btn_OnClick()
	{
		int hosthave;
		if (CanDecreaseMaterial(0, out hosthave))
		{
			if (materialInput[0] == 0 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[0].SetEnable(false);
			}
			UpdateMaterialAddBtn(0);
		}
	}

	private void IncreaseMaterial1Btn_OnKeepPress()
	{
		int hosthave;
		if (CanIncreaseMaterial(0, out hosthave, false))
		{
			if (materialInput[0] == 1 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[0].SetEnable(true);
			}
			UpdateMaterialAddBtn(0);
		}
	}

	private void DecreaseMaterial1Btn_OnKeepPress()
	{
		int hosthave;
		if (CanDecreaseMaterial(0, out hosthave, false))
		{
			if (materialInput[0] == 0 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[0].SetEnable(false);
			}
			UpdateMaterialAddBtn(0);
		}
	}

	private void FastBuyMaterial2Btn_OnClick()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			dlgGeneralItemBuy.InitData((uint)materialIDs[1]);
		}
	}

	private void IncreaseMaterial2Btn_OnClick()
	{
		int hosthave;
		if (CanIncreaseMaterial(1, out hosthave))
		{
			if (materialInput[1] == 1 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[1].SetEnable(true);
			}
			UpdateMaterialAddBtn(1);
		}
	}

	private void DecreaseMaterial2Btn_OnClick()
	{
		int hosthave;
		if (CanDecreaseMaterial(1, out hosthave))
		{
			if (materialInput[1] == 0 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[1].SetEnable(false);
			}
			UpdateMaterialAddBtn(1);
		}
	}

	private void IncreaseMaterial2Btn_OnKeepPress()
	{
		int hosthave;
		if (CanIncreaseMaterial(1, out hosthave, false))
		{
			if (materialInput[1] == 1 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[1].SetEnable(true);
			}
			UpdateMaterialAddBtn(1);
		}
	}

	private void DecreaseMaterial2Btn_OnKeepPress()
	{
		int hosthave;
		if (CanDecreaseMaterial(1, out hosthave, false))
		{
			if (materialInput[1] == 0 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[1].SetEnable(false);
			}
			UpdateMaterialAddBtn(1);
		}
	}

	private void FastBuyMaterial3Btn_OnClick()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			dlgGeneralItemBuy.InitData((uint)materialIDs[2]);
		}
	}

	private void IncreaseMaterial3Btn_OnClick()
	{
		int hosthave;
		if (CanIncreaseMaterial(2, out hosthave))
		{
			if (materialInput[2] == 1 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[2].SetEnable(true);
			}
			UpdateMaterialAddBtn(2);
		}
	}

	private void DecreaseMaterial3Btn_OnClick()
	{
		int hosthave;
		if (CanDecreaseMaterial(2, out hosthave))
		{
			if (materialInput[2] == 0 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[2].SetEnable(false);
			}
			UpdateMaterialAddBtn(2);
		}
	}

	private void IncreaseMaterial3Btn_OnKeepPress()
	{
		int hosthave;
		if (CanIncreaseMaterial(2, out hosthave, false))
		{
			if (materialInput[2] == 1 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[2].SetEnable(true);
			}
			UpdateMaterialAddBtn(2);
		}
	}

	private void DecreaseMaterial3Btn_OnKeepPress()
	{
		int hosthave;
		if (CanDecreaseMaterial(2, out hosthave, false))
		{
			if (materialInput[2] == 0 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[2].SetEnable(false);
			}
			UpdateMaterialAddBtn(2);
		}
	}

	private void FastBuyMaterial4Btn_OnClick()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			dlgGeneralItemBuy.InitData((uint)materialIDs[3]);
		}
	}

	private void IncreaseMaterial4Btn_OnClick()
	{
		int hosthave;
		if (CanIncreaseMaterial(3, out hosthave))
		{
			if (materialInput[3] == 1 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[3].SetEnable(true);
			}
			UpdateMaterialAddBtn(3);
		}
	}

	private void DecreaseMaterial4Btn_OnClick()
	{
		int hosthave;
		if (CanDecreaseMaterial(3, out hosthave))
		{
			if (materialInput[3] == 0 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[3].SetEnable(false);
			}
			UpdateMaterialAddBtn(3);
		}
	}

	private void IncreaseMaterial4Btn_OnKeepPress()
	{
		int hosthave;
		if (CanIncreaseMaterial(3, out hosthave, false))
		{
			if (materialInput[3] == 1 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[3].SetEnable(true);
			}
			UpdateMaterialAddBtn(3);
		}
	}

	private void DecreaseMaterial4Btn_OnKeepPress()
	{
		int hosthave;
		if (CanDecreaseMaterial(3, out hosthave, false))
		{
			if (materialInput[3] == 0 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[3].SetEnable(false);
			}
			UpdateMaterialAddBtn(3);
		}
	}

	private void FastBuyMaterial5Btn_OnClick()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null)
		{
			dlgGeneralItemBuy.InitData((uint)materialIDs[4]);
		}
	}

	private void IncreaseMaterial5Btn_OnClick()
	{
		int hosthave;
		if (CanIncreaseMaterial(4, out hosthave))
		{
			if (materialInput[4] == 1 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[4].SetEnable(true);
			}
			UpdateMaterialAddBtn(4);
		}
	}

	private void DecreaseMaterial5Btn_OnClick()
	{
		int hosthave;
		if (CanDecreaseMaterial(4, out hosthave))
		{
			if (materialInput[4] == 0 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[4].SetEnable(false);
			}
			UpdateMaterialAddBtn(4);
		}
	}

	private void IncreaseMaterial5Btn_OnKeepPress()
	{
		int hosthave;
		if (CanIncreaseMaterial(4, out hosthave, false))
		{
			if (materialInput[4] == 1 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[4].SetEnable(true);
			}
			UpdateMaterialAddBtn(4);
		}
	}

	private void DecreaseMaterial5Btn_OnKeepPress()
	{
		int hosthave;
		if (CanDecreaseMaterial(4, out hosthave, false))
		{
			if (materialInput[4] == 0 && ReduceMaterial_Btns != null && ReduceMaterial_Btns.Count == 5)
			{
				ReduceMaterial_Btns[4].SetEnable(false);
			}
			UpdateMaterialAddBtn(4);
		}
	}

	private bool CanIncreaseMaterial(int index, out int hosthave, bool isShowNotify = true, bool updatePercentIfCan = true)
	{
		if (materialIDs != null && index < materialIDs.Length && materialInput != null && index < materialInput.Length && index >= 0)
		{
			hosthave = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)materialIDs[index]) : 0);
			float curQuenchingPercent = GetCurQuenchingPercent();
			if (materialInput[index] >= hosthave)
			{
				if (isShowNotify)
				{
					UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)materialIDs[index]);
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("WINGQUENCHING_ELEMENTWING_NOTENOUGH"), ivrtInfo.Name));
				}
				return false;
			}
			if (curQuenchingPercent >= 1f)
			{
				if (isShowNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_PERCENT_MAX"));
				}
				return false;
			}
			materialInput[index]++;
			UpdateMaterialNumLabel(index);
			UpdateQuenchingPercent();
			return true;
		}
		hosthave = 0;
		return false;
	}

	private bool CanDecreaseMaterial(int index, out int hosthave, bool isShowNotify = true, bool updatePercentIfCan = true)
	{
		if (materialIDs != null && index < materialIDs.Length && materialInput != null && index < materialInput.Length && index >= 0)
		{
			hosthave = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)materialIDs[index]) : 0);
			if (materialInput[index] > 0)
			{
				materialInput[index]--;
				UpdateMaterialNumLabel(index);
				UpdateQuenchingPercent();
				return true;
			}
			return false;
		}
		hosthave = 0;
		return false;
	}

	private void ShowOperationBtns(bool isShow, int index)
	{
		if (QuenchingMaterialOperationBtns_Nodes == null)
		{
			return;
		}
		if (QuenchingMaterialOperationBtns_Nodes != null)
		{
			for (int i = 0; i < QuenchingMaterialOperationBtns_Nodes.Count; i++)
			{
				if (QuenchingMaterialOperationBtns_Nodes[i] != null)
				{
					QuenchingMaterialOperationBtns_Nodes[i].gameObject.SetActive(false);
				}
			}
		}
		if (isShow && index >= 0 && QuenchingMaterialOperationBtns_Nodes.Count > index)
		{
			if (QuenchingMaterialOperationBtns_Nodes[index] != null)
			{
				QuenchingMaterialOperationBtns_Nodes[index].gameObject.SetActive(true);
			}
			UpdateMaterialAddBtn(index);
		}
	}

	private void UpdateMaterialAddBtn(int index)
	{
		if (materialInput == null || materialIDs == null || FastBuyMaterial_Btns == null || FastBuyMaterial_Btns.Count < 5 || materialInput.Length != 5 || materialIDs.Length != 5 || index < 0 || index > 4)
		{
			return;
		}
		int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)materialIDs[index]) : 0);
		if (!(FastBuyMaterial_Btns[index] != null))
		{
			return;
		}
		if (num == materialInput[index])
		{
			if (!FastBuyMaterial_Btns[index].gameObject.activeSelf)
			{
				FastBuyMaterial_Btns[index].gameObject.SetActive(true);
				UEUITools.ResetTween(FastBuyMaterial_Btns[index].gameObject, 3, true);
				UEUITools.PlayTween(FastBuyMaterial_Btns[index].gameObject, 3);
			}
		}
		else if (FastBuyMaterial_Btns[index].gameObject.activeSelf)
		{
			FastBuyMaterial_Btns[index].gameObject.SetActive(false);
		}
	}

	private void InitTypeOnlyCheckBox(bool isResetCheckState = false)
	{
		if (!(QuenchingOnlyType_CheckBox == null))
		{
			int num = ((mCurrentInfo != null) ? mCurrentInfo.quench_point_conut : 0);
			int num2 = ((mCurQuenchingConf != null) ? mCurQuenchingConf.quench_point_count : 0);
			if (isResetCheckState)
			{
				UpdateTypeOnlyCheckBoxOnCheck(false);
			}
			if (mCurSelQuenchingPointIndex >= num || isNeedConfirmResult)
			{
				QuenchingOnlyType_CheckBox.gameObject.SetActive(false);
				UpdateQuenchingPercent();
				UpdateQuenchingMoneyAndItem();
			}
			else
			{
				QuenchingOnlyType_CheckBox.gameObject.SetActive(true);
				UpdateQuenchingPercent();
				UpdateQuenchingMoneyAndItem();
			}
		}
	}

	private void UpdateTypeOnlyCheckBoxOnCheck(bool isCheck)
	{
		mIsTypeOnly = isCheck;
		UpdateQuenchingPercent();
		UpdateQuenchingMoneyAndItem();
		UpdateQuenchingPointValue();
	}

	private void ShowQuenchingButtons(bool isAfterGetResult)
	{
		if (isAfterGetResult)
		{
			if (AfterRefinementButton_Node != null)
			{
				AfterRefinementButton_Node.gameObject.SetActive(true);
			}
			if (NotRefinementButton_Node != null)
			{
				NotRefinementButton_Node.gameObject.SetActive(false);
			}
			if (QuenchingResultSave_Btn != null)
			{
				QuenchingResultSave_Btn.ShowSurroundEffect(true);
			}
			if (QuenchingResultGiveUp_Btn != null)
			{
				QuenchingResultGiveUp_Btn.ShowSurroundEffect(true);
			}
		}
		else
		{
			if (AfterRefinementButton_Node != null)
			{
				AfterRefinementButton_Node.gameObject.SetActive(false);
			}
			if (NotRefinementButton_Node != null)
			{
				NotRefinementButton_Node.gameObject.SetActive(true);
			}
			if (QuenchingResultSave_Btn != null)
			{
				QuenchingResultSave_Btn.ShowSurroundEffect(false);
			}
			if (QuenchingResultGiveUp_Btn != null)
			{
				QuenchingResultGiveUp_Btn.ShowSurroundEffect(false);
			}
		}
	}

	private void UpdateQuenchingMoneyAndItem()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		DATA_ESSENCE dATA_ESSENCE = null;
		if (mCurQuenchingConf != null)
		{
			num = GetQuenchingMoneyCost();
			num3 = mCurQuenchingConf.consumeItemNum;
			num2 = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mCurQuenchingConf.consumeItemTid) : 0);
			DATA_TYPE dt;
			dATA_ESSENCE = UEGlobal.GetDataMan().GetData((uint)mCurQuenchingConf.consumeItemTid, ID_SPACE.ID_SPACE_ESSENCE, out dt) as MINION_MATERIAL_ESSENCE;
		}
		if (Quechning_Fee != null)
		{
			Quechning_Fee.text = num.ToString();
		}
		if (QuenchingItemNum_label != null)
		{
			QuenchingItemNum_label.text = num2.ToString() + "/" + num3;
		}
		if (QuenchingItem_Icon != null)
		{
			if (dATA_ESSENCE != null)
			{
				UEUITools.SetSpriteName(QuenchingItem_Icon, UIUtility.GetIconName(dATA_ESSENCE.item_prop.icon_path));
			}
			else
			{
				QuenchingItem_Icon.spriteName = null;
			}
		}
		if (num2 >= num3)
		{
			QuenchingItemAdd_Btn.gameObject.SetActive(false);
		}
		else
		{
			QuenchingItemAdd_Btn.gameObject.SetActive(true);
		}
	}

	private void OnQuenchingItemAddClick()
	{
		if (mCurQuenchingConf != null)
		{
			DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
			if (dlgGeneralItemBuy != null)
			{
				dlgGeneralItemBuy.InitData((uint)mCurQuenchingConf.consumeItemTid);
			}
		}
	}

	private void OnQuenchingItemClick()
	{
		if (mCurQuenchingConf != null)
		{
			UIUtility.ShowIvtrItemHover((uint)mCurQuenchingConf.consumeItemTid);
		}
	}

	private int GetQuenchingMoneyCost()
	{
		if (mCurQuenchingConf == null)
		{
			return 0;
		}
		int num = 0;
		return (!isTypeOnly) ? mCurQuenchingConf.fee : mCurQuenchingConf.type_only_fee;
	}

	private void OnQuenchingReturnClick()
	{
		DisPlayGeneralPage(true);
		DisPlaySelectedPage(false);
	}

	private void OnQuenchingClick()
	{
		if (materialInput == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < materialInput.Length; i++)
		{
			num += materialInput[i];
		}
		if (num == 0)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_NOINPUT"));
			return;
		}
		if (!IsHostHaveEnoughMoneyQuenching())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_MONEY_NOTENOUGH"));
			return;
		}
		if (!IsHostHaveEnoughItemQuenching())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_ITEM_NOTENOUGH"));
			return;
		}
		if (GetCurQuenchingPercent() < 0.5f)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("WINGQUENCHING_PERCENT_LOW"), string.Empty, QuenchingConfirm);
			return;
		}
		if (ItemGridView != null)
		{
			List<DlgGridCell> cellList = ItemGridView.GetCellList();
			if (cellList != null)
			{
				for (int j = 0; j < cellList.Count; j++)
				{
					DlgGridCell dlgGridCell = cellList[j];
					if (dlgGridCell != null)
					{
						BoxCollider component = dlgGridCell.GetComponent<BoxCollider>();
						if (component != null && component.enabled)
						{
							component.enabled = false;
						}
					}
				}
			}
		}
		QuenchingAnimationAndEffect();
		UEC2SCmd.WingQuenchingApply(mCurSelWingID, mCurSelQuenchingPointIndex, materialInput, isTypeOnly);
	}

	private bool IsHostHaveEnoughMoneyQuenching()
	{
		if (mCurQuenchingConf == null)
		{
			return false;
		}
		int num = ((!isTypeOnly) ? mCurQuenchingConf.fee : mCurQuenchingConf.type_only_fee);
		long num2 = ((UEGlobal.GetHostTreasure() == null) ? 0 : UEGlobal.GetHostTreasure().Money);
		if (num > num2)
		{
			return false;
		}
		return true;
	}

	private bool IsHostHaveEnoughItemQuenching()
	{
		if (mCurQuenchingConf == null)
		{
			return false;
		}
		int consumeItemNum = mCurQuenchingConf.consumeItemNum;
		int num = ((UEGlobal.GetHostPackSet() != null) ? UEGlobal.GetHostPackSet().GetItemNum((uint)mCurQuenchingConf.consumeItemTid) : 0);
		if (consumeItemNum > num)
		{
			return false;
		}
		return true;
	}

	private void QuenchingConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			UEC2SCmd.WingQuenchingApply(mCurSelWingID, mCurSelQuenchingPointIndex, materialInput, isTypeOnly);
			QuenchingAnimationAndEffect();
		}
	}

	private void OnQuenchingGiveUpClick()
	{
		UEC2SCmd.WingQuenchingResultConfirm(mCurSelWingID, mCurSelQuenchingPointIndex, false);
	}

	private void OnQuenchingSaveClick()
	{
		if (mCurQuenchingResultInfo != null && mCurrentInfo != null && mCurSelQuenchingPointIndex < mCurrentInfo.quenchingInfos.Count && mCurQuenchingResultInfo.value < mCurrentInfo.quenchingInfos[mCurSelQuenchingPointIndex].value)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("WINGQUENCHING_SAVE_CONFIRM"), string.Empty, SaveConfirm);
			return;
		}
		if (mHostWing != null)
		{
			mHostWing.SetNeedToConfirmResult(mCurQuenchingResultInfo);
		}
		UEC2SCmd.WingQuenchingResultConfirm(mCurSelWingID, mCurSelQuenchingPointIndex, true);
	}

	private void SaveConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			if (mHostWing != null)
			{
				mHostWing.SetNeedToConfirmResult(mCurQuenchingResultInfo);
			}
			UEC2SCmd.WingQuenchingResultConfirm(mCurSelWingID, mCurSelQuenchingPointIndex, true);
		}
	}

	private void DisPlayQuenchingCompare(bool isDisplay)
	{
		if (isDisplay)
		{
			if (QuenchingCompare_Node != null)
			{
				QuenchingCompare_Node.SetActive(true);
			}
			UpdateQuenchingPointValue();
		}
		else if (QuenchingCompare_Node != null)
		{
			QuenchingCompare_Node.SetActive(false);
		}
	}

	private void UpdateQuenchingPointValue()
	{
		if (mCurrentInfo != null && mCurSelQuenchingPointIndex < mCurrentInfo.quenchingInfos.Count)
		{
			ShowQuenchingCompare((QuenchingPointAttr)mCurrentInfo.quenchingInfos[mCurSelQuenchingPointIndex].type, mCurrentInfo.quenchingInfos[mCurSelQuenchingPointIndex].value, QuenchingPointAttr.None, 0);
		}
		else
		{
			ShowQuenchingCompare(QuenchingPointAttr.None, 0, QuenchingPointAttr.None, 0);
		}
	}

	private void QuechingResultCompareWithCur(QuenchingPointAttr afterAttr, int afterValue, bool isPlayAnim = false)
	{
		if (mCurrentInfo != null && mCurSelQuenchingPointIndex < mCurrentInfo.quenchingInfos.Count)
		{
			ShowQuenchingCompare((QuenchingPointAttr)mCurrentInfo.quenchingInfos[mCurSelQuenchingPointIndex].type, mCurrentInfo.quenchingInfos[mCurSelQuenchingPointIndex].value, afterAttr, afterValue, isPlayAnim);
		}
		else
		{
			ShowQuenchingCompare(QuenchingPointAttr.None, 0, afterAttr, afterValue, isPlayAnim);
		}
	}

	private void ShowQuenchingCompare(QuenchingPointAttr beforeAttr, int beforeValue, QuenchingPointAttr afterAttr, int afterValue, bool isPlayAnim = false)
	{
		if (mCurQuenchingConf == null)
		{
			return;
		}
		int upperLimit = mCurQuenchingConf.quenchingQualities[mCurQuenchingConf.quenchingQualities.Length - 1].upperLimit;
		if (beforeAttr == QuenchingPointAttr.None || beforeValue == 0)
		{
			if (beforeAttr == QuenchingPointAttr.None)
			{
				beforeValue = int.MinValue;
			}
			if (QuenchingBeforeAttrName_Label != null)
			{
				QuenchingBeforeAttrName_Label.gameObject.SetActive(false);
			}
			if (QuenchingBeforeAttrValue_Label != null)
			{
				QuenchingBeforeAttrValue_Label.gameObject.SetActive(false);
			}
			if (QuenchingBeforeNoAttr_Label != null)
			{
				QuenchingBeforeNoAttr_Label.gameObject.SetActive(true);
			}
			if (QuenchingBeforeLock_Node != null)
			{
				QuenchingBeforeLock_Node.SetActive(false);
			}
		}
		else
		{
			if (QuenchingBeforeAttrName_Label != null)
			{
				QuenchingBeforeAttrName_Label.gameObject.SetActive(true);
				QuenchingBeforeAttrName_Label.text = GetAttrName(beforeAttr);
				QuenchingBeforeAttrName_Label.color = GetColorCode(beforeValue);
			}
			if (QuenchingBeforeAttrValue_Label != null)
			{
				string text = null;
				if (beforeValue == upperLimit)
				{
					text = UEGlobal.GetString("WINGQUENCHING_MAXVALUE");
				}
				QuenchingBeforeAttrValue_Label.gameObject.SetActive(true);
				QuenchingBeforeAttrValue_Label.text = beforeValue + text;
				QuenchingBeforeAttrValue_Label.color = GetColorCode(beforeValue);
			}
			if (QuenchingBeforeNoAttr_Label != null)
			{
				QuenchingBeforeNoAttr_Label.gameObject.SetActive(false);
			}
			if (QuenchingBeforeLock_Node != null)
			{
				QuenchingBeforeLock_Node.SetActive(isTypeOnly);
			}
		}
		bool flag = false;
		if (afterAttr == QuenchingPointAttr.None || afterValue == 0)
		{
			if (QuenchingAfterAttrName_Label != null)
			{
				QuenchingAfterAttrName_Label.gameObject.SetActive(false);
			}
			if (QuenchingAfterAttrValue_Label != null)
			{
				QuenchingAfterAttrValue_Label.gameObject.SetActive(false);
			}
			if (QuenchingAfterNoAttr_Label != null)
			{
				QuenchingAfterNoAttr_Label.gameObject.SetActive(true);
				int num = 0;
				int num2 = 0;
				if (mCurQuenchingConf != null && mCurQuenchingConf.quenchingQualities != null)
				{
					if (mCurQuenchingConf.quenchingQualities.Length > 0)
					{
						num = mCurQuenchingConf.quenchingQualities[0].lowerLimit;
						num2 = mCurQuenchingConf.quenchingQualities[mCurQuenchingConf.quenchingQualities.Length - 1].upperLimit;
						QuenchingAfterNoAttr_Label.text = string.Format(UEGlobal.GetString("WINGQUENCHING_PREDICT"), num, num2);
					}
					else
					{
						QuenchingAfterNoAttr_Label.text = null;
					}
				}
				else
				{
					QuenchingAfterNoAttr_Label.text = null;
				}
			}
			if (QuenchingChange_Node != null)
			{
				QuenchingChange_Node.gameObject.SetActive(false);
			}
			if (QuenchingAfteResultMax_Label != null)
			{
				QuenchingAfteResultMax_Label.gameObject.SetActive(false);
			}
			if (QuenchingAfterLock_Node != null)
			{
				QuenchingAfterLock_Node.SetActive(false);
			}
		}
		else
		{
			if (QuenchingChange_Node != null)
			{
				QuenchingChange_Node.gameObject.SetActive(true);
			}
			if (QuenchingAfterAttrName_Label != null)
			{
				QuenchingAfterAttrName_Label.gameObject.SetActive(true);
				QuenchingAfterAttrName_Label.text = GetAttrName(afterAttr);
				QuenchingAfterAttrName_Label.color = GetColorCode(afterValue);
			}
			if (QuenchingAfterLock_Node != null)
			{
				QuenchingAfterLock_Node.SetActive(isTypeOnly);
			}
			if (QuenchingAfterAttrValue_Label != null)
			{
				if (afterValue == upperLimit)
				{
					flag = true;
					if (isPlayAnim)
					{
						QuenchingAfteResultMax_Label.gameObject.SetActive(true);
						QuenchingAfteResultMax_Label.color = GetColorCode(afterValue);
						PlayQuenchingResultMaxEffectAndAnim();
					}
					else
					{
						UEUITools.ResetTween(QuenchingAfteResultMax_Label.gameObject, 7, false);
						QuenchingAfteResultMax_Label.gameObject.SetActive(true);
						QuenchingAfteResultMax_Label.color = GetColorCode(afterValue);
					}
				}
				else
				{
					QuenchingAfteResultMax_Label.gameObject.SetActive(false);
				}
				QuenchingAfterAttrValue_Label.gameObject.SetActive(true);
				QuenchingAfterAttrValue_Label.text = afterValue.ToString();
				QuenchingAfterAttrValue_Label.color = GetColorCode(afterValue);
			}
			if (QuenchingAfterNoAttr_Label != null)
			{
				QuenchingAfterNoAttr_Label.gameObject.SetActive(false);
			}
		}
		if (afterAttr != QuenchingPointAttr.None && afterValue > beforeValue && afterValue != 0)
		{
			if (QuenchingIncrease_Node != null)
			{
				if (!flag)
				{
					QuenchingIncrease_Node.gameObject.SetActive(true);
				}
				else
				{
					QuenchingIncrease_Node.gameObject.SetActive(false);
				}
			}
			if (QuenchingDecrease_Node != null)
			{
				QuenchingDecrease_Node.gameObject.SetActive(false);
			}
		}
		else if (afterAttr != QuenchingPointAttr.None && afterValue < beforeValue && afterValue != 0)
		{
			if (QuenchingIncrease_Node != null)
			{
				QuenchingIncrease_Node.gameObject.SetActive(false);
			}
			if (QuenchingDecrease_Node != null)
			{
				QuenchingDecrease_Node.gameObject.SetActive(true);
			}
		}
		else
		{
			if (QuenchingIncrease_Node != null)
			{
				QuenchingIncrease_Node.gameObject.SetActive(false);
			}
			if (QuenchingDecrease_Node != null)
			{
				QuenchingDecrease_Node.gameObject.SetActive(false);
			}
		}
	}

	private Color GetColorCode(int value)
	{
		if (mCurQuenchingConf == null || mCurQuenchingConf.quenchingQualities == null || value < 0)
		{
			return Color.white;
		}
		int num = 0;
		for (int i = 0; i < mCurQuenchingConf.quenchingQualities.Length; i++)
		{
			if (value <= mCurQuenchingConf.quenchingQualities[i].upperLimit)
			{
				num = i;
				break;
			}
		}
		if (num == 0 && value >= mCurQuenchingConf.quenchingQualities[mCurQuenchingConf.quenchingQualities.Length - 1].upperLimit)
		{
			num = mCurQuenchingConf.quenchingQualities.Length - 1;
		}
		if (QualityColors != null && num < QualityColors.Count)
		{
			return QualityColors[num];
		}
		return Color.white;
	}

	private string GetAttrName(QuenchingPointAttr attr)
	{
		switch (attr)
		{
		case QuenchingPointAttr.Fire:
			return UEGlobal.GetString("WINGQUENCHING_ATTR_FIRE");
		case QuenchingPointAttr.Dark:
			return UEGlobal.GetString("WINGQUENCHING_ATTR_DARK");
		case QuenchingPointAttr.Light:
			return UEGlobal.GetString("WINGQUENCHING_ATTR_LIGHT");
		case QuenchingPointAttr.Water:
			return UEGlobal.GetString("WINGQUENCHING_ATTR_WATER");
		case QuenchingPointAttr.Wind:
			return UEGlobal.GetString("WINGQUENCHING_ATTR_WIND");
		default:
			return null;
		}
	}

	private void QuenchingAnimationAndEffect()
	{
		if (QuenchingTweenMaterial_Icons == null || materialInput == null)
		{
			return;
		}
		for (int i = 0; i < QuenchingTweenMaterial_Icons.Count; i++)
		{
			if (i < materialInput.Length && materialInput[i] > 0 && QuenchingTweenMaterial_Icons[i] != null)
			{
				UEUITools.ResetTween(QuenchingTweenMaterial_Icons[i], 1, true);
				UEUITools.PlayTween(QuenchingTweenMaterial_Icons[i], 1);
				PlayQuenchingMaterialEffect(i);
			}
		}
	}

	public void OnWingQuenchReCmd(UEGSS2CWingQuenchRe cmd)
	{
		if (cmd == null)
		{
			return;
		}
		if (cmd.success == 1)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_FAIL"));
			ResetQuenchingInputState();
			if (ItemGridView != null)
			{
				ItemGridView.SelectCell(selectItemIndex);
			}
		}
		else if (cmd.success == 0)
		{
			PlayQuenchingSuccessEffect();
			UEGlobal.ShowNotify(UEGlobal.GetString("WINGQUENCHING_SUCCESS"), DlgTipMan.MessageType.SPECIAL);
			isNeedConfirmResult = true;
			mCurQuenchingResultInfo = cmd;
			QuechingResultCompareWithCur((QuenchingPointAttr)cmd.type, cmd.value, true);
			ShowQuenchingButtons(true);
			UpdateSelectedQuenchingPoint((QuenchingPointAttr)cmd.type);
			ActiveSwitchButtons(false);
			ResetQuenchingInputState();
		}
	}

	public void OnWingQuenchResultConfirmCmd(UEGSS2CWingQuenchResultConfirmRe cmd)
	{
		if (cmd == null)
		{
			return;
		}
		UpdateSelectedQuenchingPoint();
		isNeedConfirmResult = false;
		ResetQuenchingInputState();
		UpdateQuenchingMoneyAndItem();
		UpdateQuenchingPointValue();
		ShowQuenchingButtons(false);
		ActiveSwitchButtons(true);
		if (cmd.isSave)
		{
			if (mCurQuenchingResultInfo != null && cmd.type == mCurQuenchingResultInfo.type && cmd.value == mCurQuenchingResultInfo.value && cmd.wing_tid == mCurQuenchingResultInfo.wing_tid && cmd.pointIndex == mCurQuenchingResultInfo.pointIndex)
			{
				mHostWing.UpdateWingQuenchingPointInfo(cmd.wing_tid, cmd.pointIndex, cmd.type, cmd.value);
			}
			if (mCurrentInfo != null && mCurQuenchingConf != null && mCurrentInfo.quench_point_conut < mCurQuenchingConf.quench_point_count)
			{
				DisPlayGeneralPage(true);
				DisPlaySelectedPage(false);
			}
			else if (ItemGridView != null)
			{
				ItemGridView.SelectCell(selectItemIndex);
			}
		}
		else if (ItemGridView != null)
		{
			ItemGridView.SelectCell(selectItemIndex);
		}
	}

	public bool CheckNeedToSave(NextOperationAfterGiveUpSaveResult operation, object arg1 = null, object arg2 = null)
	{
		mNextOperation = operation;
		if (isNeedConfirmResult)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("WINGQUENCHING_RESULT_GIVEUP"), string.Empty, CancelConfirm, arg1, arg2);
			return true;
		}
		return false;
	}

	private void CancelConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		isNeedConfirmResult = false;
		switch (mNextOperation)
		{
		case NextOperationAfterGiveUpSaveResult.None:
			break;
		case NextOperationAfterGiveUpSaveResult.NextPoint:
			GoToNextPoint();
			break;
		case NextOperationAfterGiveUpSaveResult.PrePoint:
			GoToPrePoint();
			break;
		case NextOperationAfterGiveUpSaveResult.SwitchWing:
			mCurSelWingID = mCurSelWingID2;
			if (mCurSelWingID != preID)
			{
				mCurQuenchingConf = UEDataUtil.GetWingQuenchingConfig((uint)mCurSelWingID);
				if (preID != mCurSelWingID)
				{
					UpdateViewPort();
				}
				DisPlayGeneralPage(true);
				DisPlaySelectedPage(false);
				UpdateLabel();
			}
			break;
		case NextOperationAfterGiveUpSaveResult.Close:
			base.Close();
			break;
		case NextOperationAfterGiveUpSaveResult.MinionBack:
		{
			DlgMinionMain dialog2 = UIManager.Instance.GetDialog<DlgMinionMain>();
			if (dialog2 != null)
			{
				dialog2.ForceClickBakcButton();
			}
			break;
		}
		case NextOperationAfterGiveUpSaveResult.MinionClose:
		{
			DlgMinionMain dialog3 = UIManager.Instance.GetDialog<DlgMinionMain>();
			if (dialog3 != null)
			{
				dialog3.ForceClickCloseButton();
			}
			break;
		}
		case NextOperationAfterGiveUpSaveResult.SwitchTab:
		{
			DlgWingMain dialog = UIManager.Instance.GetDialog<DlgWingMain>();
			if (dialog != null && info1 != null && info2 != null && info1 is int && info2 is int)
			{
				int firstLevelIndex = (int)info1;
				int secondLevelIndex = (int)info2;
				dialog.SelectPanel(firstLevelIndex, secondLevelIndex);
			}
			break;
		}
		case NextOperationAfterGiveUpSaveResult.MinionTab:
			ResetQuenchingInputState();
			UpdateQuenchingMoneyAndItem();
			UpdateQuenchingPointValue();
			ShowQuenchingButtons(false);
			break;
		}
	}

	public override void Close()
	{
		if (!CheckNeedToSave(NextOperationAfterGiveUpSaveResult.Close))
		{
			base.Close();
		}
	}

	private void PlayQuenchingMaterialEffect(int index)
	{
		if (QuenchingMaterialEffect_Nodes != null && index >= 0 && QuenchingMaterialEffect_Nodes.Count > index && QuenchingMaterialEffect_Nodes[index] != null)
		{
			UEMonoTools.DestroyAllChildren(QuenchingMaterialEffect_Nodes[index].gameObject, false);
			UEGlobal.AddUIEffect(QuenchingMaterialEffect, QuenchingMaterialEffect_Nodes[index]);
		}
	}

	private void PlayQuenchingSuccessEffect()
	{
		if (QuenchingSuccessEffect_Node != null)
		{
			UEMonoTools.DestroyAllChildren(QuenchingSuccessEffect_Node.gameObject, false);
			UEGlobal.AddUIEffect(QuenchingSuccessEffect1, QuenchingSuccessEffect_Node);
			StartCoroutine(PlayQuenchingSuccessEffect2());
		}
	}

	private IEnumerator PlayQuenchingSuccessEffect2()
	{
		yield return new WaitForSeconds(SuccessEffect1Time);
		UEGlobal.AddUIEffect(QuenchingSuccessEffect2, QuenchingSuccessEffect_Node);
	}

	private void PlayQuenchingResultMaxEffectAndAnim()
	{
		UEUITools.ResetTween(QuenchingAfteResultMax_Label.gameObject, 7, true);
		UEUITools.PlayTween(QuenchingAfteResultMax_Label.gameObject, 7);
	}

	public Color GetBranchEffect(QuenchingPointAttr attr)
	{
		if (AttrColors != null)
		{
			for (int i = 0; i < AttrColors.Length; i++)
			{
				if (AttrColors[i] != null && AttrColors[i].attr == attr)
				{
					return AttrColors[i].color;
				}
			}
		}
		return Color.white;
	}
}
