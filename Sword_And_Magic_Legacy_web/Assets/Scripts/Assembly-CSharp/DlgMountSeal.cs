using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DlgMountSeal : DlgPanel
{
	public DlgScrollView LeftScrollView;

	public DlgGridView MountEquipSlotGridView;

	public GameObject UpgradeFull;

	public DlgButton UpgradeBtn;

	public UILabel UpgradeCostLabel;

	public UILabel TitleLabel;

	public GameObject EmpowerNode;

	public DlgButton ButtonLottery;

	public DlgButton EmPowerBtn;

	public UILabel MyPowerLabel;

	public UISprite CrystalSprite;

	public Transform EffectNode;

	public string UpgradeEffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public string ChongNengEffectPath = "Effect&UI&Prefabs&UI_ChongNeng";

	public float PlayEffectSlot = 0.5f;

	public float PlayEMEffectTime = 2f;

	public float PlayEMEffectAllTime = 2f;

	public Transform EffectNodeForver;

	public string ChongNengEffectForverPath = "Effect&UI&Prefabs&UI_chongnengshuijing";

	private UEHostMount mMount;

	private UEMountMan mountMan;

	private UEMountSealMan sealMan;

	private bool mHaveEffectForever;

	private UECounter mCounter;

	private int mCurSelMountID;

	private int mSlot;

	private bool PlayingMountEquipUpgradeEffect;

	private List<MountCell> typeMountData = new List<MountCell>();

	private MountDisPlayType cachedDisPlayType = MountDisPlayType.All;

	public override void OnInit()
	{
		base.OnInit();
		mMount = UEGlobal.GetHostMount();
		mountMan = UEGlobal.GetMountMan();
		sealMan = UEGlobal.GetMountSealMan();
		if (mMount != null && sealMan != null && mountMan != null)
		{
			mCounter = new UECounter();
			mCounter.period = 500u;
			if (UpgradeBtn != null)
			{
				UpgradeBtn.SetOnClickCallback(UpgradeBtnOnclick);
				UpgradeBtn.SetEnable(false);
			}
			if (EmPowerBtn != null)
			{
				EmPowerBtn.SetOnClickCallback(EmPowerBtnOnclick);
			}
			if (ButtonLottery != null)
			{
				ButtonLottery.SetOnClickCallback(OnButtonLotteryClick);
			}
		}
	}

	public void InitDisPlayDataAndPanel(MountDisPlayType disPlayType = MountDisPlayType.All)
	{
		mCurSelMountID = 0;
		mSlot = 0;
		RefreshCacheData(disPlayType);
		if (typeMountData == null)
		{
			return;
		}
		int count = typeMountData.Count;
		int num = GetFirstCanDo();
		if (LeftScrollView != null)
		{
			if (count <= 0)
			{
				LeftScrollView.Init(0, null);
				LeftScrollView.UpdateView();
			}
			else
			{
				LeftScrollView.Init(count, OnCreateScrollCell, OnSelectCell);
				if (num < 0 || num >= count)
				{
					num = 0;
				}
				LeftScrollView.UpdateView(num);
			}
		}
		InitView();
	}

	private void RefreshCacheData(MountDisPlayType disPlayType = MountDisPlayType.All)
	{
		if (mountMan == null || mountMan.cellData == null)
		{
			return;
		}
		mountMan.DataRefresh();
		mountMan.SortCellDataForSeal();
		List<UIDataMount> lstMount = UIDataUtil.GetLstMount();
		if (lstMount == null)
		{
			return;
		}
		cachedDisPlayType = disPlayType;
		List<MountCell> cellData = mountMan.cellData;
		typeMountData.Clear();
		MountCell mountCell = null;
		UIDataMount uIDataMount = null;
		if (disPlayType == MountDisPlayType.All)
		{
			int i = 0;
			for (int count = cellData.Count; i < count; i++)
			{
				typeMountData.Add(cellData[i]);
			}
			return;
		}
		int j = 0;
		for (int count2 = cellData.Count; j < count2; j++)
		{
			mountCell = cellData[j];
			int k = 0;
			for (int count3 = lstMount.Count; k < count3; k++)
			{
				uIDataMount = lstMount[k];
				if (uIDataMount.tid == mountCell.mountID && disPlayType == (MountDisPlayType)uIDataMount.disPlayType)
				{
					typeMountData.Add(cellData[j]);
				}
			}
		}
	}

	public int GetFirstCanDo()
	{
		UEMountMan uEMountMan = UEGlobal.GetMountMan();
		if (uEMountMan == null)
		{
			return -1;
		}
		if (sealMan == null)
		{
			return -1;
		}
		int firstCanEquipMountId = sealMan.GetFirstCanEquipMountId(cachedDisPlayType);
		if (firstCanEquipMountId > 0 && typeMountData != null)
		{
			for (int i = 0; i < typeMountData.Count; i++)
			{
				if (typeMountData[i] != null && typeMountData[i].mountID == firstCanEquipMountId)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgMountSealCell dlgMountSealCell = item as DlgMountSealCell;
		if (dlgMountSealCell != null && mountMan != null && typeMountData != null && index >= 0 && index < typeMountData.Count && typeMountData[index] != null)
		{
			dlgMountSealCell.Init(index, typeMountData[index]);
		}
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		if (mMount != null && sealMan != null && mountMan != null)
		{
			DlgMountEquipSelect dialog = UEGlobal.GetUIMan().GetDialog<DlgMountEquipSelect>();
			if ((!(dialog != null) || !dialog.IsShow() || !dialog.TweenPos.enabled) && typeMountData != null && typeMountData.Count > index && index >= 0 && typeMountData[index] != null)
			{
				mCurSelMountID = typeMountData[index].mountID;
				RefreshRightView();
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		InitView();
	}

	public void OnButtonLotteryClick()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return;
		}
		if (specialIDConfig.mount_equip_unlock_level <= UEGlobal.GetHostPlayerLevel())
		{
			DlgLottery dlgLottery = UEGlobal.GetUIMan().OpenDialog<DlgLottery>();
			if (dlgLottery != null)
			{
				dlgLottery.ShowLotteryType(DlgLottery.SHOW_LOTTERY_TYPE.MOUNT);
			}
		}
		else
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MOUNT_EQUIP_CANNOT_UNLOCK_LEVEL"), specialIDConfig.mount_equip_unlock_level));
		}
	}

	public void InitEmpowerForver()
	{
		if (EffectNodeForver != null && CrystalSprite != null)
		{
			if (mMount.MountequipPower == 0 != CrystalSprite.IsGray())
			{
				CrystalSprite.SetGray(mMount.MountequipPower == 0);
			}
			if (mMount.MountequipPower != 0 && !mHaveEffectForever)
			{
				mHaveEffectForever = UEGlobal.AddUIEffect(ChongNengEffectForverPath, EffectNodeForver);
			}
			else if (mMount.MountequipPower == 0 && mHaveEffectForever)
			{
				UEMonoTools.DestroyAllChildren(EffectNodeForver.gameObject, false);
			}
		}
	}

	public void PlayEmpowerEffect()
	{
		if (mMount != null && sealMan != null && mountMan != null)
		{
			sealMan.NeedPlayEmpowerEffect = false;
			if (UpgradeBtn != null)
			{
				UpgradeBtn.SetEnable(false);
			}
			UEGlobal.AddUIEffect(ChongNengEffectPath, EffectNode);
		}
		StartCoroutine(PlayEffectEMFinish());
	}

	private IEnumerator PlayEffectEMFinish()
	{
		yield return new WaitForSeconds(PlayEMEffectTime);
		SetUpgradeBtnState();
		PlayingMountEquipUpgradeEffect = false;
	}

	public void PlayMountEquipEffect()
	{
		if (mMount != null && sealMan != null && mountMan != null)
		{
			sealMan.NeedPlayEmpowerEffect = false;
			if (UpgradeBtn != null)
			{
				UpgradeBtn.SetEnable(false);
			}
			UEGlobal.AddUIEffect(UpgradeEffectPath, EffectNode);
		}
		StartCoroutine(PlaySlotEffect());
		StartCoroutine(PlayEffectAllFinish());
	}

	private IEnumerator PlaySlotEffect()
	{
		yield return new WaitForSeconds(PlayEMEffectAllTime - PlayEffectSlot);
		if (mMount != null && sealMan != null && mountMan != null && sealMan.effectInfo.mountId == mCurSelMountID)
		{
			DlgGridCell cell = MountEquipSlotGridView.GetCell(sealMan.effectInfo.slotIndex);
			DlgMountEquipSlotItem component = cell.GetComponent<DlgMountEquipSlotItem>();
			if (component != null)
			{
				component.PlayEffect();
			}
		}
	}

	private IEnumerator PlayEffectAllFinish()
	{
		yield return new WaitForSeconds(PlayEMEffectAllTime);
		SetUpgradeBtnState();
		PlayingMountEquipUpgradeEffect = false;
	}

	public void SetUpgradeBtnState()
	{
		if (!(UpgradeCostLabel != null) || !(UpgradeBtn != null) || !(UpgradeFull != null) || sealMan == null)
		{
			return;
		}
		int num = 0;
		if (MountEquipSlotGridView.CurSelectlIndex >= 0)
		{
			num = mMount.GetMountEquipIdBySlotPos(mCurSelMountID, mSlot);
		}
		if (num > 0)
		{
			UpgradeBtn.Show(sealMan.CanUpgradeByMountEquipLevel((uint)num));
			UpgradeBtn.SetEnable(true);
			UpgradeFull.SetActive(!sealMan.CanUpgradeByMountEquipLevel((uint)num));
			int nextLevelNeedPower = 0;
			sealMan.CanUpgradeMountEquip((uint)num, out nextLevelNeedPower);
			UpgradeCostLabel.text = nextLevelNeedPower.ToString();
			if (nextLevelNeedPower > mMount.MountequipPower)
			{
				UpgradeCostLabel.color = Color.red;
			}
			else
			{
				UpgradeCostLabel.color = Color.white;
			}
		}
		else
		{
			UpgradeBtn.Show(true);
			UpgradeBtn.SetEnable(false);
			UpgradeFull.SetActive(false);
			UpgradeCostLabel.text = "0";
		}
	}

	public void InitView()
	{
		if (EmpowerNode != null)
		{
			EmpowerNode.SetActive(true);
		}
		DlgMountEquipSelect dialog = UEGlobal.GetUIMan().GetDialog<DlgMountEquipSelect>();
		if (dialog != null)
		{
			dialog.Hide();
		}
		if (MountEquipSlotGridView != null)
		{
			MountEquipSlotGridView.UpdateView();
		}
		if (UpgradeCostLabel != null)
		{
			UpgradeCostLabel.text = "0";
			UpgradeCostLabel.color = Color.white;
		}
		if (UpgradeBtn != null)
		{
			UpgradeBtn.Show(true);
			UpgradeBtn.SetEnable(false);
		}
		if (UpgradeFull != null)
		{
			UpgradeFull.SetActive(false);
		}
		InitEmpowerForver();
	}

	public void RefreshView()
	{
		if (EmpowerNode != null)
		{
			EmpowerNode.SetActive(true);
		}
		DlgMountEquipSelect dialog = UEGlobal.GetUIMan().GetDialog<DlgMountEquipSelect>();
		if (dialog != null)
		{
			dialog.Hide();
		}
		if (UpgradeCostLabel != null)
		{
			UpgradeCostLabel.text = "0";
			UpgradeCostLabel.color = Color.white;
		}
		if (UpgradeBtn != null)
		{
			UpgradeBtn.Show(true);
			UpgradeBtn.SetEnable(false);
		}
		if (UpgradeFull != null)
		{
			UpgradeFull.SetActive(false);
		}
		InitEmpowerForver();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null && mCounter.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			RefreshNormal();
			mCounter.Reset();
		}
		if (mMount == null || sealMan == null || mountMan == null)
		{
			return;
		}
		if (sealMan.effectInfoList != null && sealMan.effectInfoList.Count > 0 && !PlayingMountEquipUpgradeEffect)
		{
			PlayingMountEquipUpgradeEffect = true;
			UEMountSealMan.UpgradeEffectInfo effectInfo = sealMan.effectInfoList.Dequeue();
			if (effectInfo.mountId == mCurSelMountID)
			{
				sealMan.effectInfo = effectInfo;
				PlayMountEquipEffect();
			}
			else
			{
				sealMan.effectInfo = default(UEMountSealMan.UpgradeEffectInfo);
			}
		}
		if (sealMan.NeedPlayEmpowerEffect)
		{
			PlayEmpowerEffect();
		}
	}

	public void RefreshNormal()
	{
		if (MyPowerLabel != null && mMount != null)
		{
			MyPowerLabel.text = mMount.MountequipPower.ToString();
		}
		if (ButtonLottery != null && UEGlobal.GetLottery() != null)
		{
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (specialIDConfig != null)
			{
				ButtonLottery.ShowRedPoint(specialIDConfig.mount_equip_unlock_level <= UEGlobal.GetHostPlayerLevel() && UEGlobal.GetLottery().CanFreeLotteryMount(), DlgButton.RedPointType.Yellow);
			}
		}
	}

	public void UpgradeBtnOnclick()
	{
		if (sealMan == null || mMount == null)
		{
			return;
		}
		int num = 0;
		if (MountEquipSlotGridView.CurSelectlIndex >= 0)
		{
			num = mMount.GetMountEquipIdBySlotPos(mCurSelMountID, mSlot);
		}
		if (num > 0)
		{
			int nextLevelNeedPower = 0;
			if (sealMan.CanUpgradeMountEquip((uint)num, out nextLevelNeedPower, true))
			{
				UEC2SCmd.MountEquipUpgrade(mCurSelMountID, mSlot);
			}
		}
	}

	public void EmPowerBtnOnclick()
	{
		DlgMountSealCompose dlgMountSealCompose = UEGlobal.GetUIMan().OpenDialog<DlgMountSealCompose>();
	}

	public void RefreshRightView()
	{
		InitView();
		if (TitleLabel != null)
		{
			TitleLabel.text = mMount.GetCellName(mCurSelMountID);
		}
		RefreshMountEquipSlot();
	}

	public void RefreshMountEquipSlot()
	{
		if (MountEquipSlotGridView != null)
		{
			MountEquipSlotGridView.Clear();
			int slotCount = (mMount != null && mMount.GetMountEquipSlotQuilty(mCurSelMountID) != null) ? mMount.GetMountEquipSlotQuilty(mCurSelMountID).Count : 5;
			MountEquipSlotGridView.Init(slotCount, OnCreateMountEquipSlotCell, OnSelectMountEquipSlotCell);
			MountEquipSlotGridView.SetOnLongPressCallback(OnLongSelectMountEquipSlotCell);
			MountEquipSlotGridView.UpdateView();
		}
	}

	public void OnRefreshSelectedMountEquip(int mountID, int slot)
	{
		int cellIndexByMountId = GetCellIndexByMountId(mountID);
		if (LeftScrollView != null)
		{
			DlgGridCell cell = LeftScrollView.GetCell(cellIndexByMountId);
			if (cell != null)
			{
				OnCreateScrollCell(cell, cellIndexByMountId);
				LeftScrollView.SelectCell(cellIndexByMountId);
			}
		}
		if (MountEquipSlotGridView != null)
		{
			MountEquipSlotGridView.UpdateView(slot);
		}
	}

	private int GetCellIndexByMountId(int mountID)
	{
		if (typeMountData != null)
		{
			for (int i = 0; i < typeMountData.Count; i++)
			{
				if (typeMountData[i] != null && mountID == typeMountData[i].mountID)
				{
					return i;
				}
			}
		}
		return 0;
	}

	public void OnCreateMountEquipSlotCell(DlgGridCell item, int index)
	{
		if (mMount == null || sealMan == null || mountMan == null)
		{
			return;
		}
		DlgMountEquipSlotItem component = item.GetComponent<DlgMountEquipSlotItem>();
		if (!(component != null) || mMount.GetMountEquipSlotQuilty(mCurSelMountID) == null || mMount.GetMountEquipSlotQuilty(mCurSelMountID).Count <= index)
		{
			return;
		}
		component.Init(index, (int)mMount.GetMountEquipSlotQuilty(mCurSelMountID)[index]);
		UEHostMount.MountInfo.UnLockMount unlockMountInfo = mMount.GetUnlockMountInfo(mCurSelMountID);
		if (unlockMountInfo != null)
		{
			component.SetGemId((uint)unlockMountInfo.MountEquipId[index]);
			if (unlockMountInfo.MountEquipId[index] <= 0)
			{
				item.ShowRedPoint(mountMan.CanEquipInMountAboutSlot(mCurSelMountID, false));
			}
			else
			{
				int nextLevelNeedPower;
				item.ShowRedPoint(sealMan.CanUpgradeMountEquip((uint)unlockMountInfo.MountEquipId[index], out nextLevelNeedPower));
			}
		}
		else
		{
			item.ShowRedPoint(false);
			component.SetGemId(0u);
		}
		component.SetInlayFlag(mountMan.CanEquipInMountAboutSlot(mCurSelMountID, false));
		component.SetUnlayClickHandler(UnlayHandler);
	}

	private void UnlayHandler(int slot)
	{
		UEC2SCmd.MountUnLoadEquip(mCurSelMountID, slot);
	}

	public void OnSelectMountEquipSlotCell(DlgGridCell item, int index)
	{
		if (mMount == null || sealMan == null || mountMan == null)
		{
			return;
		}
		DlgMountEquipSelect dialog = UEGlobal.GetUIMan().GetDialog<DlgMountEquipSelect>();
		if (dialog != null && dialog.IsShow() && dialog.TweenPos.enabled)
		{
			return;
		}
		mSlot = index;
		int mountEquipIdBySlotPos = mMount.GetMountEquipIdBySlotPos(mCurSelMountID, mSlot);
		SetUpgradeBtnState();
		if (mountEquipIdBySlotPos > 0)
		{
			if (dialog != null)
			{
				dialog.Hide();
			}
			if (EmpowerNode != null)
			{
				EmpowerNode.SetActive(mountEquipIdBySlotPos > 0);
			}
		}
		else if (mountMan.CanEquipInMountAboutSlot(mCurSelMountID))
		{
			if (dialog != null)
			{
				dialog.Init(index, mCurSelMountID);
				dialog.Show();
			}
			if (EmpowerNode != null)
			{
				EmpowerNode.SetActive(mountEquipIdBySlotPos > 0);
			}
		}
	}

	public void OnLongSelectMountEquipSlotCell(DlgGridCell item, int index)
	{
		if (mMount != null && sealMan != null && mountMan != null)
		{
			int mountEquipIdBySlotPos = mMount.GetMountEquipIdBySlotPos(mCurSelMountID, index);
			if (mountEquipIdBySlotPos > 0)
			{
				UIUtility.ShowIvtrItemHover((uint)mountEquipIdBySlotPos);
			}
		}
	}

	public void SelectSlot(int mountId, int slotIndex)
	{
		if (mountMan == null)
		{
			return;
		}
		int cellIndexByMountId = GetCellIndexByMountId(mountId);
		int cellCount = LeftScrollView.GetCellCount();
		if (cellIndexByMountId >= 0 && cellIndexByMountId < cellCount)
		{
			LeftScrollView.SelectCell(cellIndexByMountId);
			if (MountEquipSlotGridView != null && slotIndex >= 0 && slotIndex < MountEquipSlotGridView.GetCellCount())
			{
				MountEquipSlotGridView.SelectCell(slotIndex);
			}
		}
		else
		{
			LeftScrollView.SelectCell(0);
		}
	}
}
