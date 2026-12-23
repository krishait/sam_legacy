using UnityEngine;

public class DlgMountEquipSelect : DlgChild
{
	public DlgScrollView dlgScrollView;

	public int m_slot;

	public int m_mountId;

	public UEMountMan mountMan;

	public DlgButton BeBackBtn;

	public GameObject NoTip;

	public UISprite tweenSp;

	public TweenPosition TweenPos;

	public int NormalTweenGroup = 10;

	public void Init(int slot, int mountID)
	{
		m_slot = slot;
		m_mountId = mountID;
		mountMan = UEGlobal.GetMountMan();
		if (mountMan != null)
		{
			mountMan.SetMountEquipInPackList(m_mountId, m_slot);
			if (NoTip != null)
			{
				NoTip.gameObject.SetActive(mountMan.mMountEquipInPackList.Count <= 0);
			}
			if (dlgScrollView != null)
			{
				dlgScrollView.Init(mountMan.mMountEquipInPackList.Count, OnCreateScrollCell, OnSelectCell);
				dlgScrollView.SetOnLongPressCallback(OnSelectCellLongPress);
				dlgScrollView.UpdateView();
			}
			DlgMountViewPort dialog = UEGlobal.GetUIMan().GetDialog<DlgMountViewPort>();
			if (dialog != null)
			{
				dialog.Hide();
			}
			if (BeBackBtn != null)
			{
				BeBackBtn.SetOnClickCallback(BeBackBtnOnclick);
				BeBackBtn.SetEnable(true);
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		UEUITools.ResetTween(this, NormalTweenGroup, true);
		if (tweenSp != null)
		{
			tweenSp.gameObject.SetActive(false);
		}
	}

	private void BeBackBtnOnclick()
	{
		Hide();
		DlgMountViewPort dialog = UEGlobal.GetUIMan().GetDialog<DlgMountViewPort>();
		if (dialog != null)
		{
			dialog.Show();
			UEUITools.ResetTween(dialog, 9, true, true);
		}
		DlgMountSeal dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMountSeal>();
		if (dialog2 != null && dialog2.IsShow())
		{
			dialog2.InitView();
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		DlgMountEquipItem cellComponent = item.GetCellComponent<DlgMountEquipItem>(0);
		if (cellComponent != null && mountMan != null && index < mountMan.mMountEquipInPackList.Count)
		{
			UEIvtrMountEquip mountEquip = mountMan.mMountEquipInPackList[index].MountEquip;
			cellComponent.SetItem(mountEquip);
			if (!mountMan.CanEquipInMount(m_mountId, (int)mountEquip.Tid, m_slot, false))
			{
				cellComponent.ShowBetterInlayUI(DlgMountEquipItem.State.CANNOTINLAY);
			}
			else
			{
				cellComponent.ShowBetterInlayUI(DlgMountEquipItem.State.BETTER);
			}
		}
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		if (mountMan != null && index < mountMan.mMountEquipInPackList.Count && mountMan.mMountEquipInPackList[index].MountEquip != null)
		{
			int tid = (int)mountMan.mMountEquipInPackList[index].MountEquip.Tid;
			if (mountMan.CanEquipInMount(m_mountId, tid, m_slot))
			{
				UEC2SCmd.MountLoadEquip(m_mountId, 0, mountMan.mMountEquipInPackList[index].Index, m_slot);
			}
		}
	}

	public void OnSelectCellLongPress(DlgGridCell cell, int index)
	{
		if (mountMan != null && index < mountMan.mMountEquipInPackList.Count && mountMan.mMountEquipInPackList[index].MountEquip != null)
		{
			int tid = (int)mountMan.mMountEquipInPackList[index].MountEquip.Tid;
			UIUtility.ShowIvtrItemHover((uint)tid);
		}
	}

	public void InlayResultSimplified(int packSolt, int slotIndex)
	{
		Vector3 fromPos;
		Vector3 toPos;
		bool flag = CheckInlayTween(slotIndex, packSolt, out fromPos, out toPos);
		if (mountMan != null && tweenSp != null && tweenSp.transform.parent != null && TweenPos != null && flag)
		{
			for (int i = 0; i < mountMan.mMountEquipInPackList.Count; i++)
			{
				if (mountMan.mMountEquipInPackList[i].Index == packSolt)
				{
					if (mountMan.mMountEquipInPackList[i].MountEquip != null)
					{
						UEUITools.SetSpriteName(tweenSp, mountMan.mMountEquipInPackList[i].MountEquip.GetIconName());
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
			UEUITools.PlayTween(this, NormalTweenGroup, true, "InlayResultUISimplified");
			if (BeBackBtn != null)
			{
				BeBackBtn.SetEnable(false);
			}
		}
		else
		{
			InlayResultUISimplified();
		}
	}

	private void InlayResultUISimplified()
	{
		if (tweenSp != null)
		{
			tweenSp.gameObject.SetActive(false);
		}
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			DlgMount dialog = UEGlobal.GetUIMan().GetDialog<DlgMount>();
			if (dialog != null && dialog.IsShow() && dialog.mNowPage == DlgMount.PageState.UpFull && dialog.mCurSelMountID > 0)
			{
				UEHostMount.MountInfo.UnLockMount unlockMountInfo = hostMount.GetUnlockMountInfo(dialog.mCurSelMountID);
				dialog.UpdatePage(unlockMountInfo);
			}
			DlgMountSeal dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMountSeal>();
			if (dialog2 != null && dialog2.IsShow())
			{
				dialog2.OnRefreshSelectedMountEquip(m_mountId, m_slot);
			}
		}
	}

	private bool CheckInlayTween(int slotIndex, int PackSlotIndex, out Vector3 fromPos, out Vector3 toPos)
	{
		fromPos = Vector3.zero;
		toPos = Vector3.zero;
		if (dlgScrollView == null)
		{
			return false;
		}
		for (int i = 0; i < mountMan.mMountEquipInPackList.Count; i++)
		{
			if (mountMan.mMountEquipInPackList[i].Index != PackSlotIndex)
			{
				continue;
			}
			if (mountMan.mMountEquipInPackList[i].MountEquip != null)
			{
				DlgGridCell cell = dlgScrollView.GetCell(i);
				if (cell != null)
				{
					fromPos = cell.transform.position;
				}
			}
			break;
		}
		DlgMount dialog = UEGlobal.GetUIMan().GetDialog<DlgMount>();
		if (dialog != null && dialog.IsShow() && dialog.MountEquipSlotGridView != null)
		{
			DlgGridCell cell2 = dialog.MountEquipSlotGridView.GetCell(slotIndex);
			if (cell2 != null)
			{
				toPos = cell2.transform.position;
				return true;
			}
		}
		DlgMountSeal dialog2 = UEGlobal.GetUIMan().GetDialog<DlgMountSeal>();
		if (dialog2 != null && dialog2.IsShow() && dialog2.MountEquipSlotGridView != null)
		{
			DlgGridCell cell3 = dialog2.MountEquipSlotGridView.GetCell(slotIndex);
			if (cell3 != null)
			{
				toPos = cell3.transform.position;
				return true;
			}
		}
		return false;
	}
}
