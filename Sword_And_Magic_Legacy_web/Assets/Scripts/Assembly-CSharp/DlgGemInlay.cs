using System.Collections.Generic;
using UnityEngine;

public class DlgGemInlay : DlgPanel
{
	private struct GEM_INFO
	{
		public uint Slot;

		public UEIvtrGem Gem;
	}

	public DlgSimpleGridView EquipView;

	public DlgGridView GemSlotView;

	public DlgScrollView GemView;

	public DlgGemEquipItem EquipItem;

	public GameObject NoGemFlag;

	public UILabel EquipNameLabel;

	public GameObject NoGemSlotTip;

	public UILabel InlayCostLabel;

	public UILabel UnlayCostLabel;

	public UISprite tweenSp;

	public TweenPosition TweenPos;

	public int NormalTweenGroup;

	public int InlayTweenGroup;

	private List<GEM_INFO> mGemList = new List<GEM_INFO>();

	private List<DlgGemItem> mGemCellList = new List<DlgGemItem>();

	private List<UEIvtrGem> mAllGemList = new List<UEIvtrGem>();

	private UEIvtrEquip mCurSelectEquip;

	private int mCurSelectEquipIndex;

	private int mCurSlotIndex = -1;

	private int mInlayReEquipIndex;

	private int mInlayReGemIndex;

	private int mUnlayReEquipIndex;

	private int mUnlayReSlotIndex;

	private bool mIsInalyState;

	private int mInlayMoney;

	private int mUnlayMoney;

	private UECounter mRedCounter;

	private bool isLayTween;

	private bool[] IsShowRedPoint;

	public override void OnInit()
	{
		base.OnInit();
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			mInlayMoney = specialIDConfig.gem_inlay_money;
			mUnlayMoney = specialIDConfig.gem_unlay_money;
		}
		if (InlayCostLabel != null)
		{
			InlayCostLabel.text = mInlayMoney.ToString();
		}
		if (UnlayCostLabel != null)
		{
			UnlayCostLabel.text = mUnlayMoney.ToString();
		}
		if (EquipView != null)
		{
			mRedCounter = new UECounter();
			mRedCounter.period = 500u;
			mRedCounter.counter = 500u;
			mRedCounter.pause = false;
			IsShowRedPoint = new bool[EquipView.GetCellCount()];
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		UpdateShow();
	}

	public void UpdateShow()
	{
		if (EquipView != null)
		{
			EquipView.Init(EquipCreateCell, EquipSelectCell);
			int defaultSelectedIndex = mCurSelectEquipIndex;
			mCurSelectEquipIndex = -1;
			EquipView.UpdateView(defaultSelectedIndex);
		}
	}

	private void EquipCreateCell(DlgGridCell cell, int index)
	{
		UEIvtrItem uEIvtrItem = null;
		DlgGemEquipItem dlgGemEquipItem = null;
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		if (hostEquipment == null)
		{
			return;
		}
		uEIvtrItem = hostEquipment.GetItem(index);
		dlgGemEquipItem = cell.GetComponent<DlgGemEquipItem>();
		if (dlgGemEquipItem != null)
		{
			if (uEIvtrItem == null)
			{
				dlgGemEquipItem.SetItem(index, DlgInventoryItem.State.Empty);
			}
			else
			{
				dlgGemEquipItem.SetItem(index, DlgInventoryItem.State.Occupied, uEIvtrItem);
			}
		}
	}

	private void EquipSelectCell(DlgGridCell cell, int index)
	{
		if (mCurSelectEquipIndex == index)
		{
			return;
		}
		mCurSelectEquipIndex = index;
		UEIvtrItem uEIvtrItem = null;
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		if (hostEquipment != null)
		{
			uEIvtrItem = hostEquipment.GetItem(index);
			mCurSelectEquip = uEIvtrItem as UEIvtrEquip;
		}
		if (EquipNameLabel != null)
		{
			EquipNameLabel.text = string.Empty;
			if (uEIvtrItem != null)
			{
				EquipNameLabel.text = uEIvtrItem.Name.ToString();
				EquipNameLabel.color = UEUtility.GetQualityColor32(uEIvtrItem.Quality);
			}
		}
		mIsInalyState = false;
		mCurSlotIndex = -1;
		RefreshInlayInfo();
		RefreshGem();
	}

	public void RefreshInlayInfo()
	{
		if (EquipItem != null)
		{
			EquipItem.SetItem(mCurSelectEquip);
		}
		if (mCurSelectEquip == null || mCurSelectEquip.GetSlotNum() == 0)
		{
			if (NoGemSlotTip != null)
			{
				NoGemSlotTip.SetActive(mCurSelectEquip != null);
			}
			if (GemSlotView != null)
			{
				GemSlotView.Show(false);
			}
			return;
		}
		if (NoGemSlotTip != null)
		{
			NoGemSlotTip.SetActive(false);
		}
		if (GemSlotView != null)
		{
			GemSlotView.Show(true);
			GemSlotView.Init(mCurSelectEquip.GetSlotNum(), GemSlotCreate, GemSlotSelect);
			GemSlotView.UpdateView();
		}
	}

	private void GemSlotCreate(DlgGridCell cell, int index)
	{
		DlgGemSlotItem component = cell.GetComponent<DlgGemSlotItem>();
		if (component != null)
		{
			component.Init(index);
			uint[] inlayGem = mCurSelectEquip.GetInlayGem();
			if (inlayGem == null || ((index >= inlayGem.Length) ? true : false))
			{
				component.SetGemId(0u);
			}
			else
			{
				component.SetGemId(inlayGem[index]);
			}
			component.SetUnlayClickHandler(UnlayHandler);
		}
	}

	private void GemSlotSelect(DlgGridCell cell, int index)
	{
		if (mCurSlotIndex == index)
		{
			cell.OnSelected(false);
			DlgGemSlotItem component = cell.GetComponent<DlgGemSlotItem>();
			if (component != null)
			{
				component.SetInlayFlag(true);
			}
			if (mIsInalyState)
			{
				ChangeInlayState();
			}
			return;
		}
		DlgGridCell cell2 = GemSlotView.GetCell(mCurSlotIndex);
		if (cell2 != null)
		{
			DlgGemSlotItem component2 = cell2.GetComponent<DlgGemSlotItem>();
			if (component2 != null)
			{
				component2.SetInlayFlag(true);
			}
		}
		DlgGemSlotItem component3 = cell.GetComponent<DlgGemSlotItem>();
		if (component3 != null)
		{
			component3.SetInlayFlag(false);
		}
		mCurSlotIndex = index;
		if (!mIsInalyState)
		{
			ChangeInlayState();
		}
	}

	public void RefreshGem()
	{
		uint num = (uint)(1 << mCurSelectEquipIndex);
		mGemList.Clear();
		mAllGemList.Clear();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		for (int i = 0; i < hostPack.GetSize(); i++)
		{
			UEIvtrItem item = hostPack.GetItem(i);
			if (item != null && item is UEIvtrGem)
			{
				mAllGemList.Add(item as UEIvtrGem);
				if (((item as UEIvtrGem).GemPos & num) != 0)
				{
					GEM_INFO item2 = new GEM_INFO
					{
						Gem = (item as UEIvtrGem),
						Slot = (uint)i
					};
					mGemList.Add(item2);
				}
			}
		}
		mGemList.Sort(GemCompare);
		mGemCellList.Clear();
		if (GemView != null)
		{
			GemView.Init(mGemList.Count, GemCellCreate, GemCellSelect);
			GemView.UpdateView();
		}
		if (NoGemFlag != null)
		{
			NoGemFlag.SetActive(mGemList.Count == 0);
		}
	}

	private int GemCompare(GEM_INFO gem1, GEM_INFO gem2)
	{
		if (gem1.Gem.GemLevel > gem2.Gem.GemLevel)
		{
			return -1;
		}
		if (gem1.Gem.GemLevel < gem2.Gem.GemLevel)
		{
			return 1;
		}
		if (gem1.Slot > gem2.Slot)
		{
			return 1;
		}
		if (gem1.Slot < gem2.Slot)
		{
			return -1;
		}
		return 0;
	}

	private void GemCellCreate(DlgGridCell cell, int index)
	{
		DlgGemItem component = cell.GetComponent<DlgGemItem>();
		if (component != null)
		{
			component.SetItem(mGemList[index].Gem);
			mGemCellList.Add(component);
			if (mIsInalyState)
			{
				component.ShowInlayUI(CheckInlayCondition(mCurSelectEquip, mGemList[index].Gem));
			}
			else
			{
				component.HideInlayUI();
			}
		}
	}

	private void GemCellSelect(DlgGridCell cell, int index)
	{
		if (!mIsInalyState)
		{
			UIUtility.ShowIvtrItemHover(mGemList[index].Gem);
		}
		else
		{
			if (!CheckInlayCondition(mCurSelectEquip, mGemList[index].Gem, true))
			{
				return;
			}
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null && hostTreasure.CheckMoney(mInlayMoney, true))
			{
				if (!mGemList[index].Gem.IsBind())
				{
					string text = UEGlobal.GetString("GEM_INLAY_BIND_TIP");
					string tittle = UEGlobal.GetString("GEM_TITLE");
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text, tittle, InlayPopUpBack, mCurSelectEquipIndex, mGemList[index].Slot, mCurSlotIndex);
				}
				else
				{
					InlayConfirm((short)mCurSelectEquipIndex, (short)mGemList[index].Slot, mCurSlotIndex);
				}
			}
		}
	}

	private void InlayPopUpBack(DlgMsgBox.MB_BUTTON whichBtn, object info1, object info2, object info3)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int num = (int)info1;
			uint num2 = (uint)info2;
			int slotIndex = (int)info3;
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null && hostTreasure.CheckMoney(mInlayMoney))
			{
				InlayConfirm((short)num, (short)num2, slotIndex);
			}
		}
	}

	private void InlayConfirm(short equipIndex, short gemIndex, int slotIndex)
	{
		UEC2SCmd.GemInlay(IVTR_TYPE.IVTR_EQUIPMENT, equipIndex, gemIndex, slotIndex);
		ChangeInlayState();
		if (GemSlotView != null)
		{
			DlgGridCell cell = GemSlotView.GetCell(mCurSlotIndex);
			if (cell != null)
			{
				cell.OnSelected(false);
			}
		}
		mCurSlotIndex = -1;
	}

	private void ChangeInlayState()
	{
		mIsInalyState = !mIsInalyState;
		for (int i = 0; i < mGemCellList.Count; i++)
		{
			if (mIsInalyState)
			{
				UEIvtrGem gem = mGemCellList[i].IvtrItem as UEIvtrGem;
				mGemCellList[i].ShowInlayUI(CheckInlayCondition(mCurSelectEquip, gem));
			}
			else
			{
				mCurSlotIndex = -1;
				mGemCellList[i].HideInlayUI();
			}
		}
	}

	private void UnlayHandler(int slot)
	{
		if (mIsInalyState)
		{
			ChangeInlayState();
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null && hostTreasure.CheckMoney(mUnlayMoney, true))
		{
			UEC2SCmd.GemRemove(IVTR_TYPE.IVTR_EQUIPMENT, (short)mCurSelectEquipIndex, (byte)slot);
		}
	}

	public static bool CheckInlayCondition(UEIvtrEquip equip, UEIvtrGem gem, bool showErroMsg = false)
	{
		if (equip == null || gem == null)
		{
			return false;
		}
		if ((equip.EquipMask & gem.GemPos) == 0)
		{
			if (showErroMsg)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GEM_INLAY_ERRO_TYPE"));
			}
			return false;
		}
		if ((equip.GemTypeMask & (1 << gem.GemType)) != 0)
		{
			if (showErroMsg)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GEM_INLAY_ERRO_REPEAT"));
			}
			return false;
		}
		if (equip.GetLevelRequirement() > gem.InlayEquipLvUp || equip.GetLevelRequirement() < gem.InlayEquipLvDown)
		{
			if (showErroMsg)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("GEM_INLAY_ERRO_USE_LV"));
			}
			return false;
		}
		if (gem.InlayLvLimit > UEGlobal.GetHostPlayerLevel())
		{
			if (showErroMsg)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("GEM_INLAY_ERRO_LV"), gem.InlayLvLimit));
			}
			return false;
		}
		return true;
	}

	public void InlayResult(int equipIndex, int gemIndex, int slotIndex)
	{
		mInlayReEquipIndex = equipIndex;
		mInlayReGemIndex = gemIndex;
		Vector3 fromPos;
		Vector3 toPos;
		bool flag = CheckInlayTween(slotIndex, gemIndex, out fromPos, out toPos);
		if (tweenSp != null && tweenSp.transform.parent != null && TweenPos != null && flag)
		{
			for (int i = 0; i < mGemList.Count; i++)
			{
				if (mGemList[i].Slot == gemIndex)
				{
					if (mGemList[i].Gem != null)
					{
						UEUITools.SetSpriteName(tweenSp, mGemList[i].Gem.GetIconName());
					}
					break;
				}
			}
			tweenSp.gameObject.SetActive(true);
			Vector3 vector = tweenSp.transform.parent.InverseTransformPoint(fromPos);
			Vector3 to = tweenSp.transform.parent.InverseTransformPoint(toPos);
			tweenSp.transform.localPosition = vector;
			TweenPos.from = vector;
			TweenPos.to = to;
			UEUITools.PlayTween(this, NormalTweenGroup, true, "InlayResultUI");
			if (GemSlotView != null)
			{
				DlgGridCell cell = GemSlotView.GetCell(slotIndex);
				if (cell != null)
				{
					isLayTween = true;
					UEUITools.PlayTween(cell, InlayTweenGroup);
				}
			}
		}
		else
		{
			InlayResultUI();
		}
	}

	private void InlayResultUI()
	{
		isLayTween = false;
		if (tweenSp != null)
		{
			tweenSp.gameObject.SetActive(false);
		}
		ResultRefreshUI(mInlayReEquipIndex);
	}

	private bool CheckInlayTween(int slotIndex, int gemIndex, out Vector3 fromPos, out Vector3 toPos)
	{
		fromPos = Vector3.zero;
		toPos = Vector3.zero;
		if (mInlayReEquipIndex != mCurSelectEquipIndex)
		{
			return false;
		}
		if (GemView == null || GemSlotView == null)
		{
			return false;
		}
		for (int i = 0; i < mGemList.Count; i++)
		{
			if (mGemList[i].Slot == gemIndex)
			{
				DlgGridCell cell = GemView.GetCell(i);
				if (cell != null)
				{
					fromPos = cell.transform.position;
				}
				break;
			}
		}
		DlgGridCell cell2 = GemSlotView.GetCell(slotIndex);
		if (cell2 != null)
		{
			toPos = cell2.transform.position;
		}
		return true;
	}

	public void UnlayResult(int equipIndex, int slotIndex, int packIndex)
	{
		mUnlayReEquipIndex = equipIndex;
		mUnlayReSlotIndex = slotIndex;
		Vector3 fromPos = Vector3.zero;
		Vector3 toPos = Vector3.zero;
		bool flag = CheckUnlayTween(slotIndex, packIndex, out fromPos, out toPos);
		if (tweenSp != null && tweenSp.transform.parent != null && TweenPos != null && flag)
		{
			DlgGridCell cell = GemSlotView.GetCell(slotIndex);
			if (cell != null)
			{
				DlgGemSlotItem component = cell.GetComponent<DlgGemSlotItem>();
				if (component != null && component.IvtrItem != null)
				{
					UEUITools.SetSpriteName(tweenSp, component.IvtrItem.GetIconName());
				}
			}
			tweenSp.gameObject.SetActive(true);
			Vector3 vector = tweenSp.transform.parent.InverseTransformPoint(fromPos);
			Vector3 to = tweenSp.transform.parent.InverseTransformPoint(toPos);
			tweenSp.transform.localPosition = vector;
			TweenPos.from = vector;
			TweenPos.to = to;
			isLayTween = true;
			UEUITools.PlayTween(this, NormalTweenGroup, true, "UnlayResultUI");
		}
		else
		{
			UnlayResultUI();
		}
	}

	private void UnlayResultUI()
	{
		isLayTween = false;
		if (tweenSp != null)
		{
			tweenSp.gameObject.SetActive(false);
		}
		ResultRefreshUI(mUnlayReEquipIndex);
	}

	private bool CheckUnlayTween(int slotIndex, int packIndex, out Vector3 fromPos, out Vector3 toPos)
	{
		fromPos = Vector3.zero;
		toPos = Vector3.zero;
		if (mUnlayReEquipIndex != mCurSelectEquipIndex)
		{
			return false;
		}
		if (GemView == null || GemSlotView == null)
		{
			return false;
		}
		DlgGridCell cell = GemSlotView.GetCell(slotIndex);
		if (cell == null)
		{
			return false;
		}
		fromPos = cell.transform.position;
		DlgGemSlotItem component = cell.GetComponent<DlgGemSlotItem>();
		if (component == null)
		{
			return false;
		}
		UEIvtrGem uEIvtrGem = component.IvtrItem as UEIvtrGem;
		if (uEIvtrGem == null)
		{
			return false;
		}
		int num = -1;
		for (int i = 0; i < mGemList.Count; i++)
		{
			if ((mGemList[i].Slot >= packIndex && mGemList[i].Gem.GemLevel == uEIvtrGem.GemLevel) || mGemList[i].Gem.GemLevel < uEIvtrGem.GemLevel)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			toPos = GemView.GetNextPos(false);
		}
		else
		{
			DlgGridCell cell2 = GemView.GetCell(num);
			if (cell2 != null)
			{
				toPos = cell2.transform.position;
			}
		}
		return true;
	}

	private void ResultRefreshUI(int equipIndex)
	{
		if (EquipView != null)
		{
			DlgGridCell cell = EquipView.GetCell(equipIndex);
			if (cell != null)
			{
				DlgGemEquipItem component = cell.GetComponent<DlgGemEquipItem>();
				if (component != null)
				{
					component.RefreshGemSlot();
				}
			}
		}
		if (equipIndex == mCurSelectEquipIndex)
		{
			RefreshInlayInfo();
		}
		RefreshGem();
	}

	public void SelectEquip(int index)
	{
		if (EquipView != null && index >= 0 && index < EquipView.GetCellCount())
		{
			EquipView.SelectCell(index);
		}
	}

	private void RefreshRedPoint()
	{
		bool flag = false;
		if (EquipView == null)
		{
			return;
		}
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null)
		{
			flag = hostTreasure.CheckMoney(mInlayMoney);
		}
		mAllGemList.Clear();
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		for (int i = 0; i < hostPack.GetSize(); i++)
		{
			UEIvtrItem item = hostPack.GetItem(i);
			if (item != null && item is UEIvtrGem)
			{
				mAllGemList.Add(item as UEIvtrGem);
			}
		}
		bool flag2 = false;
		bool flag3 = false;
		UEIvtrEquip uEIvtrEquip = null;
		DlgGridCell dlgGridCell = null;
		hostPack = UEGlobal.GetHostEquipment();
		if (hostPack == null)
		{
			return;
		}
		for (int j = 0; j < hostPack.GetSize(); j++)
		{
			flag3 = false;
			uEIvtrEquip = hostPack.GetItem(j) as UEIvtrEquip;
			dlgGridCell = EquipView.GetCell(j);
			if (!(dlgGridCell != null))
			{
				continue;
			}
			if (flag)
			{
				for (int k = 0; k < mAllGemList.Count; k++)
				{
					if (CanInlay(uEIvtrEquip, mAllGemList[k]))
					{
						flag2 = true;
						flag3 = true;
						break;
					}
				}
			}
			dlgGridCell.ShowRedPoint(flag3);
			if (IsShowRedPoint != null && j < IsShowRedPoint.Length && IsShowRedPoint[j] != flag3)
			{
				IsShowRedPoint[j] = flag3;
				if (j == mCurSelectEquipIndex && !isLayTween)
				{
					ResultRefreshUI(j);
				}
			}
		}
		DlgEquipMain dialog = UEGlobal.GetUIMan().GetDialog<DlgEquipMain>();
		if (dialog != null)
		{
			DlgGridCell tabCell = dialog.GetTabCell(DlgEquipMain.ChildPanelEnum.gem);
			if (tabCell != null)
			{
				tabCell.ShowRedPoint(flag2);
			}
		}
		UERedPointGemInlay.GEM_INLAY_RED = flag2;
	}

	private bool CanInlay(UEIvtrEquip equip, UEIvtrGem gem)
	{
		if (equip == null || gem == null)
		{
			return false;
		}
		if (equip.GetSlotNum() == equip.GetNowGemNum())
		{
			return false;
		}
		if (!CheckInlayCondition(equip, gem))
		{
			return false;
		}
		return true;
	}

	protected override void Tick()
	{
		base.Tick();
		if (mRedCounter != null)
		{
			uint cnt = (uint)(Time.deltaTime * 1000f);
			if (mRedCounter.IncCounter(cnt))
			{
				RefreshRedPoint();
				mRedCounter.Reset();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mGemList.Clear();
		mGemList = null;
		mGemCellList.Clear();
		mGemCellList = null;
		mAllGemList.Clear();
		mAllGemList = null;
		IsShowRedPoint = null;
	}
}
