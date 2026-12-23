using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DlgInventory : DlgPanel
{
	public class CurPackInfo
	{
		public int currentPage;

		public int maxStorage;

		public int currentSelectItemIndex;

		public CurPackInfo()
		{
			currentPage = 0;
			maxStorage = 0;
			currentSelectItemIndex = -1;
		}
	}

	public enum SelectItemFrom
	{
		Normal = 0,
		Chatting = 1,
		SendMail = 2
	}

	public const int PACK_NUM = 3;

	public const int PAGE_ITEM_NUM = 32;

	public int PACK_PAGE_NUM;

	public DlgButton _arrangeBtn;

	public DlgButton _useBtn;

	public DlgGridView _girdView;

	public DlgSimpleTabView _curPageView;

	public DlgGridView _tabView;

	public UIDragRelease _dragRelease;

	public DlgButton _decompseBtn;

	public DlgButton _mountdecompseBtn;

	public SelectItemFrom SelectFrom;

	public IVTR_TYPE CurPackType;

	private DlgInventoryItem[] mItemCells = new DlgInventoryItem[32];

	private Dictionary<IVTR_TYPE, CurPackInfo> mCurPackInfos;

	private int mShowTabIndex;

	public int CurPage
	{
		get
		{
			CurPackInfo curPackInfo = GetCurPackInfo(CurPackType);
			if (curPackInfo != null)
			{
				return curPackInfo.currentPage;
			}
			return -1;
		}
		set
		{
			CurPackInfo curPackInfo = GetCurPackInfo(CurPackType);
			if (curPackInfo != null)
			{
				curPackInfo.currentPage = value;
			}
		}
	}

	public int MaxStorage
	{
		get
		{
			CurPackInfo curPackInfo = GetCurPackInfo(CurPackType);
			if (curPackInfo != null)
			{
				return curPackInfo.maxStorage;
			}
			return -1;
		}
		set
		{
			CurPackInfo curPackInfo = GetCurPackInfo(CurPackType);
			if (curPackInfo != null)
			{
				curPackInfo.maxStorage = value;
			}
		}
	}

	public int CurSelectIndex
	{
		get
		{
			CurPackInfo curPackInfo = GetCurPackInfo(CurPackType);
			if (curPackInfo != null)
			{
				return curPackInfo.currentSelectItemIndex;
			}
			return -1;
		}
		set
		{
			CurPackInfo curPackInfo = GetCurPackInfo(CurPackType);
			if (curPackInfo != null)
			{
				curPackInfo.currentSelectItemIndex = value;
			}
		}
	}

	public override void OnInit()
	{
		base.OnInit();
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			PACK_PAGE_NUM = specialIDConfig.max_pack_size / 32;
		}
		InitCurPackInfo();
		CurPackType = IVTR_TYPE.IVTR_EQUIP_PACK;
		if (_arrangeBtn != null)
		{
			_arrangeBtn.SetOnClickCallback(OnArrangeBtnClick);
		}
		if (_useBtn != null)
		{
			_useBtn.SetOnClickCallback(OnUseBtnClick);
		}
		if (_decompseBtn != null)
		{
			_decompseBtn.SetOnClickCallback(OnDecomposeClick);
		}
		if (_mountdecompseBtn != null)
		{
			_mountdecompseBtn.SetOnClickCallback(OnMountSealDecomposeClick);
		}
		if (_dragRelease != null)
		{
			UIDragRelease dragRelease = _dragRelease;
			dragRelease._callback = (UIDragRelease.DelegateDragRelease)Delegate.Combine(dragRelease._callback, new UIDragRelease.DelegateDragRelease(DragReleaseCallback));
		}
		if (_girdView != null)
		{
			_girdView.Init(32, OnCellCreate, OnCellSelect);
			_girdView.UpdateView();
		}
		if (UEGlobal.GetConfig() != null)
		{
			mShowTabIndex = UEGlobal.GetConfig().GetDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGINVENTORY);
		}
		if (_tabView != null)
		{
			_tabView.Init(3, OnCreatedTabCell, OnSelectedTabCell);
			_tabView.UpdateView(mShowTabIndex);
		}
		if (_curPageView != null)
		{
			_curPageView.Init(OnSelectPageCallback);
			_curPageView.UpdateView(0);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshItemNum();
	}

	private void OnSelectPageCallback(DlgGridCell cell, int index)
	{
		if (index >= PACK_PAGE_NUM)
		{
			CurPage = PACK_PAGE_NUM - 1;
		}
		else if (index < 0)
		{
			CurPage = 0;
		}
		else
		{
			CurPage = index;
		}
		UpdateShow();
	}

	private void OnCreatedTabCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = UEGlobal.GetString("PACK_TAB" + (index + 1));
		}
	}

	private void OnSelectedTabCell(DlgGridCell cell, int index)
	{
		CurPackType = GetIvtrTypeByIndex(index);
		_curPageView.ForceSelectCell(0);
		mShowTabIndex = index;
	}

	private IVTR_TYPE GetIvtrTypeByIndex(int index)
	{
		switch (index)
		{
		case 0:
			return IVTR_TYPE.IVTR_EQUIP_PACK;
		case 1:
			return IVTR_TYPE.IVTR_MINION_PACK;
		case 2:
			return IVTR_TYPE.IVTR_NORMAL_PACK;
		default:
			return IVTR_TYPE.IVTR_INVALID;
		}
	}

	public int GetIndexByIvtrType(IVTR_TYPE type)
	{
		switch (type)
		{
		case IVTR_TYPE.IVTR_EQUIP_PACK:
			return 0;
		case IVTR_TYPE.IVTR_MINION_PACK:
			return 1;
		case IVTR_TYPE.IVTR_NORMAL_PACK:
			return 2;
		default:
			return -1;
		}
	}

	private void DragReleaseCallback(UIDragRelease.Direction dir)
	{
		switch (dir)
		{
		case UIDragRelease.Direction.Left:
			CurPage = (CurPage + PACK_PAGE_NUM + 1) % PACK_PAGE_NUM;
			UpdateShow();
			break;
		case UIDragRelease.Direction.Right:
			CurPage = (CurPage + PACK_PAGE_NUM - 1) % PACK_PAGE_NUM;
			UpdateShow();
			break;
		}
	}

	private void OnArrangeBtnClick()
	{
		if (UEGlobal.GetHostPackSet() != null)
		{
			UEGlobal.GetHostPackSet().ArrangeInventory(CurPackType);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (_arrangeBtn != null && UEGlobal.GetHostPackSet() != null)
		{
			bool flag = !UEGlobal.GetHostPackSet().IsArrangeCoolingdown();
			if (_arrangeBtn.IsEnable() != flag)
			{
				_arrangeBtn.SetEnable(flag);
			}
		}
	}

	private void OnUseBtnClick()
	{
		UEIvtrItem packItem = UEGlobal.GetPackItem(CurPackType, CurSelectIndex);
		if (packItem != null)
		{
			packItem.Use(CurPackType, CurSelectIndex);
		}
	}

	private void OnDecomposeClick()
	{
		Close();
		DlgEquipMain dlgEquipMain = UEGlobal.GetUIMan().OpenDialog<DlgEquipMain>();
		if (dlgEquipMain != null && dlgEquipMain.IsShow())
		{
			DlgEquipForge dlgEquipForge = dlgEquipMain.OpenChild(DlgEquipMain.ChildPanelEnum.forge) as DlgEquipForge;
			if (dlgEquipForge != null)
			{
				dlgEquipForge.ShowDecompose();
			}
		}
	}

	private void OnMountSealDecomposeClick()
	{
		Close();
		if (UEGlobal.GetMountSealMan() != null && UEGlobal.GetMountSealMan().GetFirstCanEquipMountId() >= 0)
		{
			DlgMountSealCompose dlgMountSealCompose = UEGlobal.GetUIMan().OpenDialog<DlgMountSealCompose>();
		}
	}

	private void OnCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		mItemCells[index] = component;
	}

	private void OnCellSelect(DlgGridCell cell, int index)
	{
		CurSelectIndex = index;
		UpdateShow();
		int num = index + CurPage * 32;
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null || num >= specialIDConfig.max_pack_size || !(mItemCells[index] != null))
		{
			return;
		}
		if (mItemCells[index].IvtrItem != null)
		{
			if (SelectFrom == SelectItemFrom.Normal)
			{
				mItemCells[index].IvtrItem.ShowNewTag = false;
				mItemCells[index].ReFreshFlag();
				UIUtility.ShowIvtrItemHover(mItemCells[index].IvtrItem, DlgEquipHover.From.EquipPack, EQUIPMENT_SLOT.INVALID, num);
			}
			else if (SelectFrom == SelectItemFrom.Chatting)
			{
				Close();
				if (UEGlobal.GetChatMan() != null)
				{
					UEGlobal.GetChatMan().AddIvtrItemInfo(mItemCells[index].IvtrItem, num, CurPackType);
				}
			}
			else if (SelectFrom == SelectItemFrom.SendMail && UEDistrictConf.IsMailSupportAddonAndMoney())
			{
				DlgMailEdit dialog = UEGlobal.GetUIMan().GetDialog<DlgMailEdit>();
				if (dialog != null && dialog.AddIvtrItemInfo(mItemCells[index].IvtrItem, num, CurPackType))
				{
					Close();
				}
			}
		}
		else
		{
			if (mItemCells[index].IvtrSlotState != DlgInventoryItem.State.Locked)
			{
				return;
			}
			UEInventory hostPack = UEGlobal.GetHostPack(CurPackType);
			int num2 = ((hostPack != null) ? hostPack.GetSize() : 0);
			if (specialIDConfig.max_pack_size - num2 > 0)
			{
				DlgInventoryUnlock dlgInventoryUnlock = UEGlobal.GetUIMan().OpenDialog<DlgInventoryUnlock>();
				if (dlgInventoryUnlock != null)
				{
					int buyCount = index + 1 + 32 * CurPage - hostPack.GetSize();
					dlgInventoryUnlock.InitData(specialIDConfig.max_pack_size - num2);
					dlgInventoryUnlock.CurPackType = CurPackType;
					dlgInventoryUnlock.setBuyCount(buyCount);
				}
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("PACK_EXTEND_MAX_LIMIT"));
			}
		}
	}

	private void InitCurPackInfo()
	{
		mCurPackInfos = new Dictionary<IVTR_TYPE, CurPackInfo>();
		mCurPackInfos.Add(IVTR_TYPE.IVTR_EQUIP_PACK, new CurPackInfo());
		mCurPackInfos.Add(IVTR_TYPE.IVTR_NORMAL_PACK, new CurPackInfo());
		mCurPackInfos.Add(IVTR_TYPE.IVTR_MINION_PACK, new CurPackInfo());
	}

	private CurPackInfo GetCurPackInfo(IVTR_TYPE packType)
	{
		CurPackInfo value = null;
		if (mCurPackInfos != null)
		{
			mCurPackInfos.TryGetValue(packType, out value);
		}
		return value;
	}

	public void UpdateShow()
	{
		UEIvtrItem uEIvtrItem = null;
		UEInventory hostPack = UEGlobal.GetHostPack(CurPackType);
		int num = ((hostPack != null) ? hostPack.GetSize() : 0);
		if (_mountdecompseBtn != null && _decompseBtn != null)
		{
			if (CurPackType == IVTR_TYPE.IVTR_NORMAL_PACK)
			{
				if (UEGlobal.GetMountSealMan() != null && UEGlobal.GetMountSealMan().GetFirstCanEquipMountId() >= 0)
				{
					_mountdecompseBtn.Show(true);
				}
				_decompseBtn.Show(false);
			}
			else
			{
				_mountdecompseBtn.Show(false);
				_decompseBtn.Show(true);
			}
		}
		MaxStorage = num;
		int num2 = CurPage * 32;
		int num3 = Mathf.Min((CurPage + 1) * 32, num);
		int num4 = num2;
		for (int i = 0; i < 32; i++)
		{
			if (num4 < num3)
			{
				uEIvtrItem = UEGlobal.GetPackItem(CurPackType, num4);
				if (uEIvtrItem == null)
				{
					mItemCells[i].SetItem(num4, DlgInventoryItem.State.Empty);
				}
				else
				{
					mItemCells[i].SetItem(num4, DlgInventoryItem.State.Occupied, uEIvtrItem);
				}
			}
			else
			{
				mItemCells[i].SetItem(num4, DlgInventoryItem.State.Locked);
			}
			num4++;
		}
		if (_curPageView != null)
		{
			_curPageView.SelectCell(CurPage, false);
		}
	}

	public void ChangeToPage(int nextPage)
	{
		if (nextPage >= 0 && nextPage < PACK_PAGE_NUM && CurPage != nextPage)
		{
			CurPage = nextPage;
			UpdateShow();
		}
	}

	public void ChangePack(IVTR_TYPE packType)
	{
		if (packType == IVTR_TYPE.IVTR_EQUIP_PACK || packType == IVTR_TYPE.IVTR_NORMAL_PACK || packType == IVTR_TYPE.IVTR_MINION_PACK)
		{
			CurPackType = packType;
			UpdateShow();
		}
	}

	public void RefreshItemNum()
	{
		List<DlgGridCell> cellList = _tabView.GetCellList();
		if (cellList == null)
		{
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			UILabel cellComponent = cellList[i].GetCellComponent<UILabel>(1);
			Transform cellComponent2 = cellList[i].GetCellComponent<Transform>(2);
			if (cellComponent != null && cellComponent2 != null)
			{
				IVTR_TYPE ivtrTypeByIndex = GetIvtrTypeByIndex(i);
				UEInventory hostPack = UEGlobal.GetHostPack(ivtrTypeByIndex);
				if (hostPack != null)
				{
					StringBuilder stringBuilder = new StringBuilder(hostPack.GetNonEmptySlotNum().ToString());
					stringBuilder.Append("/");
					stringBuilder.Append(hostPack.GetSize().ToString());
					cellComponent.text = stringBuilder.ToString();
					cellComponent2.gameObject.SetActive(hostPack.GetNonEmptySlotNum() == hostPack.GetSize());
				}
			}
		}
	}

	protected override void BackButtonOnClick()
	{
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		hostPack.RemoveAllitemNewTag();
		hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_MINION_PACK);
		hostPack.RemoveAllitemNewTag();
		hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		hostPack.RemoveAllitemNewTag();
		if (SelectFrom == SelectItemFrom.Normal)
		{
			base.BackButtonOnClick();
		}
		else
		{
			Close();
		}
	}

	public void OnGoldBtnClick()
	{
		Close();
		UEGlobal.GetUIMan().OpenDialog<DlgMidas>();
	}

	public override DlgCellBase GetCellByID(uint id)
	{
		IVTR_TYPE packType = IVTR_TYPE.IVTR_INVALID;
		int slot = -1;
		if (UEGlobal.GetHostPackSet() == null)
		{
			return null;
		}
		UEGlobal.GetHostPackSet().FindItem(id, out packType, out slot);
		if (packType == IVTR_TYPE.IVTR_INVALID)
		{
			return null;
		}
		ChangePack(packType);
		if (slot >= 0)
		{
			int nextPage = slot / 32;
			int index = slot % 32;
			if (IsShow())
			{
				ChangeToPage(nextPage);
			}
			return _girdView.GetCell(index);
		}
		return null;
	}

	public override void OnClose()
	{
		base.OnClose();
		if (UEGlobal.GetConfig() != null)
		{
			UEGlobal.GetConfig().SaveDlgIndexSetting(UEConfig.DlgSelectIndexEnum.CURINDEX_DLGINVENTORY, mShowTabIndex);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mItemCells = null;
		mCurPackInfos = null;
	}
}
