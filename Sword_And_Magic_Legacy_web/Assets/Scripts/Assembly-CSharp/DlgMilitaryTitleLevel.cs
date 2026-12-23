using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DlgMilitaryTitleLevel : DlgPanel
{
	public DlgScrollView TitleView;

	public List<UETitleInfo> mTitleInfo;

	public UILabel StageDesc;

	public UILabel Level;

	public UIProgressBar Progress;

	public UILabel ProgressLabel;

	public DlgGridView MedalView;

	public DlgScrollView MedalPropView;

	public UILabel MedalPropDesc;

	public GameObject MedalNoPropView;

	public DlgScrollView MedalBagView;

	public DlgContainer ProgressNode;

	public DlgButton UpgradeBtn;

	public DlgContainer UpgradeNode;

	public DlgContainer NormalLevelNode;

	public UILabel UpgradeNodeLevel;

	public UILabel UpgradeNodeStageDesc;

	public UILabel UpgradeLabel;

	public GameObject MaxLevel;

	public UILabel AtkLabel;

	public UILabel DefLabel;

	public UILabel HpLabel;

	public UISprite MilitaryIcon;

	public UISprite tweenSp;

	public TweenPosition TweenPos;

	public int NormalTweenGroup = 10;

	public DlgButton GetExploitBtn;

	public uint ExploitItemId = 4503u;

	private UEMilitaryTitleMan mMilitaryTitleMan;

	private UEMilitaryTitleMan.MilitaryTitleCell[] cellData;

	private int mSelectMilitarySlot = -1;

	private int mSelectMedalSlot = -1;

	private bool mIsInalyState;

	private UEHostPlayer player;

	private List<MedalSelectInfo> medalinfos;

	private List<string> mMedalPropList;

	private int mMedalViewCount = 9;

	private int mMedalViewPerLine = 3;

	private MedalSelectInfo mSelectMedalInBag;

	private UECounter mCounterForRedPoint;

	public override void OnInit()
	{
		base.OnInit();
		medalinfos = new List<MedalSelectInfo>();
		mMilitaryTitleMan = UEGlobal.GetMilitaryTitleMan();
		player = UEGlobal.GetHostPlayer();
		if (UpgradeBtn != null)
		{
			UpgradeBtn.SetOnClickCallback(OnClickUpgrade);
		}
		if (GetExploitBtn != null)
		{
			GetExploitBtn.SetOnClickCallback(OnClickGetExploit);
		}
		RefreshAllView(player.MilitaryTitleBigLevel);
		mCounterForRedPoint = new UECounter();
		mCounterForRedPoint.period = 500u;
		mCounterForRedPoint.pause = false;
		CheckRedPoint();
	}

	public void RefreshAllView(int bigLevel = -1)
	{
		if (mMilitaryTitleMan != null && player != null)
		{
			cellData = mMilitaryTitleMan.GetCellsData();
			int index = ((bigLevel < 0) ? mSelectMilitarySlot : bigLevel);
			if (TitleView != null && cellData != null)
			{
				TitleView.Init(cellData.Length, OnCreateScrollCell, OnSelectScrollCell);
				TitleView.UpdateView();
				TitleView.SelectAndScrollToCell(index);
			}
			MedalPropView.Show(true);
			MedalBagView.Show(false);
		}
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		DlgMilitaryTitleLevelCell dlgMilitaryTitleLevelCell = cell as DlgMilitaryTitleLevelCell;
		if (dlgMilitaryTitleLevelCell != null && player != null)
		{
			dlgMilitaryTitleLevelCell.Init(cellData[index]);
			dlgMilitaryTitleLevelCell.SetCellGray(cellData[index].bigLevel > player.MilitaryTitleBigLevel);
		}
	}

	private void OnSelectScrollCell(DlgGridCell cell, int index)
	{
		if (cellData[index] == null || mMilitaryTitleMan == null || player == null)
		{
			return;
		}
		if (GetExploitBtn != null)
		{
			GetExploitBtn.Show(!cellData[index].IsMaxLevel());
		}
		if (player.MilitaryTitleBigLevel > cellData[index].bigLevel)
		{
			if (MaxLevel != null)
			{
				MaxLevel.SetActive(true);
			}
			if (ProgressNode != null)
			{
				ProgressNode.Show(false);
			}
			if (UpgradeNode != null)
			{
				UpgradeNode.Show(false);
			}
			if (NormalLevelNode != null)
			{
				NormalLevelNode.Show(true);
			}
		}
		else
		{
			if (player.MilitaryTitleBigLevel != cellData[index].bigLevel)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MILITARY_NOT_UNLOCK_LEVEL"));
				SelectTitleViewBg();
				return;
			}
			if (index == cellData.Length - 1 && cellData[index].IsMaxLevel())
			{
				if (MaxLevel != null)
				{
					MaxLevel.SetActive(true);
				}
				if (ProgressNode != null)
				{
					ProgressNode.Show(false);
				}
				if (UpgradeNode != null)
				{
					UpgradeNode.Show(false);
				}
				if (NormalLevelNode != null)
				{
					NormalLevelNode.Show(true);
				}
			}
			else if (mMilitaryTitleMan.CanUpgrade())
			{
				if (ProgressNode != null)
				{
					ProgressNode.Show(true);
				}
				if (UpgradeNode != null)
				{
					UpgradeNode.Show(true);
				}
				if (NormalLevelNode != null)
				{
					NormalLevelNode.Show(false);
				}
				if (MaxLevel != null)
				{
					MaxLevel.SetActive(false);
				}
				if (UpgradeLabel != null)
				{
					UpgradeLabel.text = mMilitaryTitleMan.GetUpgradeText();
				}
			}
			else
			{
				if (ProgressNode != null)
				{
					ProgressNode.Show(true);
				}
				if (UpgradeNode != null)
				{
					UpgradeNode.Show(false);
				}
				if (NormalLevelNode != null)
				{
					NormalLevelNode.Show(true);
				}
				if (MaxLevel != null)
				{
					MaxLevel.SetActive(false);
				}
			}
			int num = ((UEGlobal.GetHostExploit() <= cellData[index].needMilitaryExploit) ? UEGlobal.GetHostExploit() : cellData[index].needMilitaryExploit);
			int lastLevelNeedExploit = mMilitaryTitleMan.GetLastLevelNeedExploit(cellData[index].bigLevel);
			if (ProgressLabel != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(UEGlobal.GetHostExploit() - lastLevelNeedExploit);
				stringBuilder.Append("/");
				stringBuilder.Append(cellData[index].needMilitaryExploit - lastLevelNeedExploit);
				ProgressLabel.text = stringBuilder.ToString();
			}
			float num2 = (float)(num - lastLevelNeedExploit) / (float)(cellData[index].needMilitaryExploit - lastLevelNeedExploit);
			if (Progress != null)
			{
				Progress.value = ((!(num2 > 1f)) ? num2 : 1f);
			}
		}
		mSelectMilitarySlot = index;
		if (StageDesc != null)
		{
			StageDesc.text = cellData[index].stageDesc;
		}
		if (UpgradeNodeStageDesc != null)
		{
			UpgradeNodeStageDesc.text = cellData[index].stageDesc;
		}
		if (Level != null)
		{
			Level.text = mMilitaryTitleMan.GetLevelText(cellData[index].bigLevel, cellData[index].level);
		}
		if (UpgradeNodeLevel != null)
		{
			UpgradeNodeLevel.text = mMilitaryTitleMan.GetLevelText(cellData[index].bigLevel, cellData[index].level);
		}
		if (MilitaryIcon != null)
		{
			UEUITools.SetSpriteName(MilitaryIcon, cellData[mSelectMilitarySlot].icon);
		}
		UEMilitaryTitleMan.MilitaryCellBaseProp nowLevelBaseProp = mMilitaryTitleMan.GetNowLevelBaseProp();
		if (nowLevelBaseProp != null)
		{
			if (AtkLabel != null)
			{
				AtkLabel.text = nowLevelBaseProp.GetATKString();
			}
			if (DefLabel != null)
			{
				DefLabel.text = nowLevelBaseProp.GetDefString();
			}
			if (HpLabel != null)
			{
				HpLabel.text = nowLevelBaseProp.GetHPString();
			}
		}
		RefreshMedalView();
	}

	private void RefreshMedalView()
	{
		GetCellData(mSelectMilitarySlot);
		if (MedalView != null)
		{
			MedalView.Init(mMedalViewCount, OnCreateMedalCell, OnSelectMedalCell);
			MedalView.UpdateView();
			MedalView.SetOnLongPressCallback(OnLongPressMedalCell);
		}
		mSelectMedalSlot = -1;
		RefreshMedalPropView();
		MedalPropView.Show(true);
		MedalBagView.Show(false);
		SelectTitleViewBg();
		SelectMedalViewBg();
	}

	private void GetCellData(int bigLevel)
	{
		if (bigLevel < cellData.Length)
		{
			cellData[bigLevel] = mMilitaryTitleMan.GetCellData(bigLevel);
		}
	}

	private void RefreshMedalPropView()
	{
		if (mMilitaryTitleMan == null || cellData == null || cellData[mSelectMilitarySlot] == null || cellData[mSelectMilitarySlot].medals == null || cellData[mSelectMilitarySlot].medals.Length < mSelectMedalSlot)
		{
			return;
		}
		mMedalPropList = ((mSelectMedalSlot != -1) ? mMilitaryTitleMan.GetMedalInfoPropsDesc(cellData[mSelectMilitarySlot].medals[mSelectMedalSlot].medal) : cellData[mSelectMilitarySlot].medalProp);
		string empty = string.Empty;
		empty = ((mSelectMedalSlot != -1 && cellData[mSelectMilitarySlot].medals[mSelectMedalSlot].medal != null) ? cellData[mSelectMilitarySlot].medals[mSelectMedalSlot].medal.Name : UEGlobal.GetString("MEDAL_PROP"));
		if (MedalPropDesc != null)
		{
			MedalPropDesc.text = empty;
		}
		if (MedalPropView != null && mMedalPropList != null)
		{
			MedalPropView.Init(mMedalPropList.Count, OnCreateMedalPropCell);
			MedalPropView.UpdateView();
		}
		if (MedalNoPropView != null)
		{
			if (mMedalPropList.Count == 0)
			{
				MedalNoPropView.SetActive(true);
			}
			else
			{
				MedalNoPropView.SetActive(false);
			}
		}
	}

	private void SelectTitleViewBg()
	{
		for (int i = 0; i < TitleView.GetCellCount(); i++)
		{
			DlgMilitaryTitleLevelCell dlgMilitaryTitleLevelCell = TitleView.GetCell(i) as DlgMilitaryTitleLevelCell;
			if (dlgMilitaryTitleLevelCell != null)
			{
				dlgMilitaryTitleLevelCell.OnShowSelectBg(mSelectMilitarySlot == i);
			}
		}
	}

	private void OnCreateMedalCell(DlgGridCell cell, int index)
	{
		DlgMilitaryMedalSlotCell dlgMilitaryMedalSlotCell = cell as DlgMilitaryMedalSlotCell;
		if (dlgMilitaryMedalSlotCell != null)
		{
			dlgMilitaryMedalSlotCell.Init(cellData[mSelectMilitarySlot].medals[index].slotState, mSelectMilitarySlot, index, cellData[mSelectMilitarySlot].medalNeedLevel[index]);
			dlgMilitaryMedalSlotCell.SetUnlayHandler(UnlayHandler);
		}
		DlgMedalItem cellComponent = cell.GetCellComponent<DlgMedalItem>(0);
		if (cellComponent != null && cellData[mSelectMilitarySlot].medals != null)
		{
			cellComponent.Init(cellData[mSelectMilitarySlot].medals[index].medal);
		}
	}

	private void OnSelectMedalCell(DlgGridCell cell, int index)
	{
		DlgMilitaryMedalSlotCell dlgMilitaryMedalSlotCell = cell as DlgMilitaryMedalSlotCell;
		if (dlgMilitaryMedalSlotCell == null || player == null)
		{
			return;
		}
		if (dlgMilitaryMedalSlotCell.SlotState == MedalSlotState.UNLOCK)
		{
			if (mSelectMedalSlot == index)
			{
				mSelectMedalSlot = -1;
				MedalPropView.Show(true);
				MedalBagView.Show(false);
			}
			else
			{
				mSelectMedalSlot = index;
				MedalPropView.Show(false);
				MedalBagView.Show(true);
				RefreshMedalBagView();
			}
		}
		else if (dlgMilitaryMedalSlotCell.SlotState == MedalSlotState.LOCK)
		{
			mSelectMedalSlot = -1;
			MedalPropView.Show(true);
			MedalBagView.Show(false);
			if (CheckCanUnlockMedal(index))
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("MILITARY_UNLOCK_CONFIRM"), cellData[mSelectMilitarySlot].medalNeedMoney[index]), UEGlobal.GetString("MILITARY_UNLOCK_TITLE"), UnlockMedalConfirm, mSelectMilitarySlot, index);
			}
		}
		else if (dlgMilitaryMedalSlotCell.SlotState == MedalSlotState.USING)
		{
			if (mSelectMedalSlot == index)
			{
				mSelectMedalSlot = -1;
			}
			else
			{
				mSelectMedalSlot = index;
			}
			MedalPropView.Show(true);
			MedalBagView.Show(false);
		}
		RefreshMedalPropView();
		SelectMedalViewBg();
	}

	private void OnLongPressMedalCell(DlgGridCell cell, int index)
	{
		if (index < cellData[mSelectMilitarySlot].medals.Length && cellData[mSelectMilitarySlot].medals[index].medal != null)
		{
			UIUtility.ShowIvtrItemHover(cellData[mSelectMilitarySlot].medals[index].medal);
		}
	}

	private void SelectMedalViewBg()
	{
		if (MedalView == null)
		{
			return;
		}
		for (int i = 0; i < MedalView.GetCellCount(); i++)
		{
			DlgMedalItem cellComponent = MedalView.GetCell(i).GetCellComponent<DlgMedalItem>(0);
			if (cellComponent != null)
			{
				cellComponent.ShowSelectBg(i == mSelectMedalSlot);
			}
		}
	}

	private void RefreshMedalBagView()
	{
		if (medalinfos == null)
		{
			return;
		}
		medalinfos.Clear();
		if (mMilitaryTitleMan != null)
		{
			medalinfos = mMilitaryTitleMan.GetHostMedals();
			mSelectMedalInBag = null;
			if (MedalBagView != null && medalinfos != null)
			{
				MedalBagView.Init(medalinfos.Count, OnCreateMedalBagCell, OnSelectMedalBagCell);
				MedalBagView.UpdateView();
				MedalBagView.SetOnLongPressCallback(OnLongPressBagCell);
			}
		}
	}

	private void OnCreateMedalBagCell(DlgGridCell cell, int index)
	{
		DlgMilitaryMedalBagCell dlgMilitaryMedalBagCell = cell as DlgMilitaryMedalBagCell;
		if (dlgMilitaryMedalBagCell != null)
		{
			dlgMilitaryMedalBagCell.SetCanInlay(GetCanInlay(index));
		}
		DlgMedalItem cellComponent = cell.GetCellComponent<DlgMedalItem>(0);
		if (cellComponent != null)
		{
			cellComponent.Init(medalinfos[index].medal);
		}
	}

	public void OnLongPressBagCell(DlgGridCell cell, int index)
	{
		if (index < medalinfos.Count && medalinfos[index].medal != null)
		{
			UIUtility.ShowIvtrItemHover(medalinfos[index].medal);
		}
	}

	private void OnSelectMedalBagCell(DlgGridCell cell, int index)
	{
		DlgMilitaryMedalBagCell dlgMilitaryMedalBagCell = cell as DlgMilitaryMedalBagCell;
		if (dlgMilitaryMedalBagCell != null)
		{
			if (dlgMilitaryMedalBagCell.GetCanInlay())
			{
				UEC2SCmd.MilitaryTitleInlayMedal(medalinfos[index].Index, mSelectMilitarySlot, mSelectMedalSlot);
				mSelectMedalInBag = medalinfos[index];
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MILITARY_CANT_INLAY"));
			}
		}
	}

	private bool GetCanInlay(int index)
	{
		if (cellData == null || cellData[mSelectMilitarySlot] == null || cellData[mSelectMilitarySlot].medals == null)
		{
			return false;
		}
		int num = mSelectMedalSlot / mMedalViewPerLine;
		for (int i = 0; i < cellData[mSelectMilitarySlot].medals.Length; i++)
		{
			if (num == i / mMedalViewPerLine && cellData[mSelectMilitarySlot].medals[i].medal != null && medalinfos[index].medal.medalType == cellData[mSelectMilitarySlot].medals[i].medal.medalType)
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckCanUnlockMedal(int index)
	{
		if (cellData == null || cellData[mSelectMilitarySlot] == null)
		{
			return false;
		}
		int slot = 0;
		if (cellData[mSelectMilitarySlot].medalNeedLevel[index] > cellData[mSelectMilitarySlot].level)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MILITARY_CAN_NOT_UNLOCK_LEVEL"), mMilitaryTitleMan.GetStageLevelDesc(mSelectMilitarySlot, cellData[mSelectMilitarySlot].medalNeedLevel[index])));
			return false;
		}
		if (!CheckHaveUnlockInfo(index, out slot))
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("MILITARY_NEED_UNLOCK_BEFORE"), slot));
			return false;
		}
		if (cellData[mSelectMilitarySlot].medalNeedLevel[index] <= cellData[mSelectMilitarySlot].level)
		{
			return true;
		}
		return false;
	}

	private bool CheckHaveUnlockInfo(int index, out int slot)
	{
		slot = 0;
		if (cellData == null || cellData[mSelectMilitarySlot] == null)
		{
			return false;
		}
		for (int i = 0; i < cellData[mSelectMilitarySlot].medals.Length; i++)
		{
			if (i < index && cellData[mSelectMilitarySlot].medals[i] != null && cellData[mSelectMilitarySlot].medals[i].slotState == MedalSlotState.LOCK)
			{
				slot = i + 1;
				return false;
			}
		}
		return true;
	}

	private void UnlockMedalConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int bigLevel = (int)info1;
			int medalSlot = (int)info2;
			UEC2SCmd.MilitaryTitleUnlockMedalSlot(bigLevel, medalSlot);
		}
	}

	private void UnlayHandler(int slot)
	{
		UEC2SCmd.MilitaryTitleUnlayMedal(mSelectMilitarySlot, slot);
	}

	private void OnCreateMedalPropCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null && mMedalPropList != null)
		{
			cellComponent.text = mMedalPropList[index];
		}
	}

	private void OnClickUpgrade()
	{
		if (mMilitaryTitleMan != null)
		{
			MilitaryUpgradeType upgradeType = mMilitaryTitleMan.GetUpgradeType();
			if (upgradeType == MilitaryUpgradeType.INVALID)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MILITARY_UPGRADE_WRONG"));
				return;
			}
			DlgMilitaryUpgrade dlgMilitaryUpgrade = UEGlobal.GetUIMan().OpenDialog<DlgMilitaryUpgrade>();
			dlgMilitaryUpgrade.ShowType(upgradeType);
		}
	}

	private void OnClickGetExploit()
	{
		if (ExploitItemId != 0)
		{
			UIUtility.ShowIvtrItemHover(ExploitItemId);
		}
	}

	public void InlayMedalRe(int bigLevel, int medalSlot, int index)
	{
		if (mSelectMilitarySlot == bigLevel && mSelectMedalSlot == medalSlot && mSelectMedalInBag != null && mSelectMedalInBag.Index == index)
		{
			Vector3 fromPos;
			Vector3 toPos;
			bool flag = CheckInlayTween(medalSlot, index, out fromPos, out toPos);
			if (tweenSp != null && tweenSp.transform.parent != null && TweenPos != null && flag)
			{
				UEUITools.SetSpriteName(tweenSp, mSelectMedalInBag.medal.GetIconName());
				tweenSp.gameObject.SetActive(true);
				Vector3 vector = tweenSp.transform.parent.InverseTransformPoint(fromPos);
				Vector3 to = tweenSp.transform.parent.InverseTransformPoint(toPos);
				tweenSp.transform.localPosition = vector;
				TweenPos.from = vector;
				TweenPos.to = to;
				UEUITools.PlayTween(this, NormalTweenGroup, true, "InlayResultUISimplified");
			}
		}
	}

	public void UnlayMedalRe(int bigLevel, int medalSlot)
	{
		if (mSelectMilitarySlot == bigLevel)
		{
			RefreshMedalView();
		}
	}

	private bool CheckInlayTween(int medalSlot, int index, out Vector3 fromPos, out Vector3 toPos)
	{
		fromPos = Vector3.zero;
		toPos = Vector3.zero;
		if (MedalBagView == null || !MedalBagView.gameObject.activeSelf)
		{
			return false;
		}
		for (int i = 0; i < medalinfos.Count; i++)
		{
			if (medalinfos[i].Index != index)
			{
				continue;
			}
			if (medalinfos[i].medal != null)
			{
				DlgGridCell cell = MedalBagView.GetCell(i);
				if (cell != null)
				{
					fromPos = cell.transform.position;
				}
			}
			break;
		}
		DlgGridCell cell2 = MedalView.GetCell(medalSlot);
		if (cell2 != null)
		{
			toPos = cell2.transform.position;
		}
		return true;
	}

	private void InlayResultUISimplified()
	{
		if (tweenSp != null)
		{
			tweenSp.gameObject.SetActive(false);
		}
		RefreshMedalView();
	}

	public void RefreshMedalSlot(int bigLevel, int medalSlot)
	{
		if (mSelectMilitarySlot == bigLevel && !(MedalView == null) && medalSlot < cellData[mSelectMilitarySlot].medals.Length)
		{
			GetCellData(mSelectMilitarySlot);
			DlgMilitaryMedalSlotCell dlgMilitaryMedalSlotCell = MedalView.GetCell(medalSlot) as DlgMilitaryMedalSlotCell;
			if (dlgMilitaryMedalSlotCell != null)
			{
				dlgMilitaryMedalSlotCell.Init(cellData[mSelectMilitarySlot].medals[medalSlot].slotState, mSelectMilitarySlot, medalSlot, cellData[mSelectMilitarySlot].medalNeedLevel[medalSlot]);
				dlgMilitaryMedalSlotCell.SetUnlayHandler(UnlayHandler);
			}
			DlgMedalItem cellComponent = MedalView.GetCell(medalSlot).GetCellComponent<DlgMedalItem>(0);
			if (cellComponent != null && cellData[mSelectMilitarySlot].medals != null)
			{
				cellComponent.Init(cellData[mSelectMilitarySlot].medals[medalSlot].medal);
			}
			RefreshMedalPropView();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounterForRedPoint != null && mCounterForRedPoint.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			CheckRedPoint();
			mCounterForRedPoint.Reset();
		}
	}

	private void CheckRedPoint()
	{
		if (mMilitaryTitleMan != null && player != null && !(UpgradeBtn == null))
		{
			bool isShow = false;
			if (mSelectMilitarySlot == player.MilitaryTitleBigLevel && mMilitaryTitleMan.CheckCanUpgrade())
			{
				isShow = true;
			}
			UpgradeBtn.ShowRedPoint(isShow);
		}
	}
}
