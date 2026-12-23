using UnityEngine;

public class DlgMountSealCompose : DlgPanel
{
	public DlgScrollView dlgScrollView;

	public UILabel powerLabel;

	public DlgCheckBox BlueCheckBox;

	public DlgCheckBox PurpleCheckBox;

	public DlgCheckBox OrangeCheckBox;

	public DlgButton EmpowerBtn;

	public int MountEquipitemMaxLimit = 150;

	private UEHostMount mMount;

	private UEMountMan mountMan;

	private UEMountSealMan sealMan;

	public override void OnInit()
	{
		base.OnInit();
		mMount = UEGlobal.GetHostMount();
		mountMan = UEGlobal.GetMountMan();
		sealMan = UEGlobal.GetMountSealMan();
		if (mMount != null && sealMan != null && mountMan != null)
		{
			if (EmpowerBtn != null)
			{
				EmpowerBtn.SetOnClickCallback(EmpowerOnclick);
			}
			sealMan.isBlueCheck = false;
			sealMan.isPurpleCheck = false;
			sealMan.isOrangeCheck = false;
			if (BlueCheckBox != null)
			{
				BlueCheckBox.SetOnClickCallback(BlueCheckBoxOnclick);
				BlueCheckBox.SetChecked(false);
			}
			if (PurpleCheckBox != null)
			{
				PurpleCheckBox.SetOnClickCallback(PurpleCheckBoxOnclick);
				PurpleCheckBox.SetChecked(false);
			}
			if (OrangeCheckBox != null)
			{
				OrangeCheckBox.SetOnClickCallback(OrangeCheckBoxOnclick);
				OrangeCheckBox.SetChecked(false);
			}
			if (powerLabel != null)
			{
				powerLabel.text = "0";
			}
			sealMan.SetMountEquipInPackList();
			RefeshPack();
		}
	}

	public void EmpowerOnclick()
	{
		if (sealMan == null)
		{
			return;
		}
		bool isAllCannotEquip = false;
		ushort[] cmdSlot = sealMan.GetCmdSlot(out isAllCannotEquip);
		if (cmdSlot.Length > 0)
		{
			if (!isAllCannotEquip)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, UEGlobal.GetString("MOUNT_SEAL_CAN_NOT_EMPOWER"), string.Empty, OnEmPowerCallBack);
			}
			else
			{
				SamEmpowerBatcher.Send(cmdSlot);
			}
		}
	}

	public void OnEmPowerCallBack(DlgMsgBox.MB_BUTTON btn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (btn == DlgMsgBox.MB_BUTTON.OK)
		{
			bool isAllCannotEquip = false;
			ushort[] cmdSlot = sealMan.GetCmdSlot(out isAllCannotEquip);
			if (cmdSlot.Length > 0)
			{
				SamEmpowerBatcher.Send(cmdSlot);
			}
		}
	}

	public void BlueCheckBoxOnclick()
	{
		if (mMount != null && sealMan != null && mountMan != null && !(BlueCheckBox == null))
		{
			sealMan.isBlueCheck = !sealMan.isBlueCheck;
			BlueCheckBox.SetChecked(!sealMan.isBlueCheck);
			RefeshPack();
		}
	}

	public void PurpleCheckBoxOnclick()
	{
		if (mMount != null && sealMan != null && mountMan != null && !(PurpleCheckBox == null))
		{
			sealMan.isPurpleCheck = !sealMan.isPurpleCheck;
			PurpleCheckBox.SetChecked(!sealMan.isPurpleCheck);
			RefeshPack();
		}
	}

	public void OrangeCheckBoxOnclick()
	{
		if (mMount != null && sealMan != null && mountMan != null && !(OrangeCheckBox == null))
		{
			sealMan.isOrangeCheck = !sealMan.isOrangeCheck;
			OrangeCheckBox.SetChecked(!sealMan.isOrangeCheck);
			RefeshPack();
		}
	}

	public void RefeshPack()
	{
		if (mMount != null && sealMan != null && mountMan != null)
		{
			sealMan.CheckByColor(UEMountSealMan.SelectColor.Blue, sealMan.isBlueCheck, MountEquipitemMaxLimit);
			sealMan.CheckByColor(UEMountSealMan.SelectColor.Purple, sealMan.isPurpleCheck, MountEquipitemMaxLimit);
			sealMan.CheckByColor(UEMountSealMan.SelectColor.Orange, sealMan.isOrangeCheck, MountEquipitemMaxLimit);
			sealMan.CheckPiece(MountEquipitemMaxLimit);
			if (powerLabel != null)
			{
				powerLabel.text = sealMan.GetEmpowerNum().ToString();
			}
			if (dlgScrollView != null)
			{
				int cellCount = ((sealMan.mMountEquipInPackList.Count >= MountEquipitemMaxLimit) ? MountEquipitemMaxLimit : sealMan.mMountEquipInPackList.Count);
				dlgScrollView.Init(cellCount, OnCreateScrollCell, OnSelectCell);
				dlgScrollView.UpdateView();
			}
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		Transform cellComponent = item.GetCellComponent<Transform>(0);
		if (mMount == null || sealMan == null || mountMan == null || cellComponent == null)
		{
			return;
		}
		cellComponent.gameObject.SetActive(sealMan.mMountEquipInPackList[index].isCheck);
		DlgMountEquipItem cellComponent2 = item.GetCellComponent<DlgMountEquipItem>(1);
		if (cellComponent2 != null && sealMan != null && index < sealMan.mMountEquipInPackList.Count)
		{
			UEIvtrMountEquip mountEquip = sealMan.mMountEquipInPackList[index].MountEquip;
			cellComponent2.SetItem(mountEquip);
			cellComponent2.HideInlayUI();
			if (cellComponent2._countLabel != null)
			{
				cellComponent2._countLabel.gameObject.SetActive(mountEquip.level < 6);
			}
		}
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		Transform cellComponent = cell.GetCellComponent<Transform>(0);
		if (mMount != null && sealMan != null && mountMan != null && !(cellComponent == null))
		{
			sealMan.mMountEquipInPackList[index].isCheck = !sealMan.mMountEquipInPackList[index].isCheck;
			cellComponent.gameObject.SetActive(sealMan.mMountEquipInPackList[index].isCheck);
			if (powerLabel != null)
			{
				powerLabel.text = sealMan.GetEmpowerNum().ToString();
			}
		}
	}
}
