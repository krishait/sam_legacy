using System.Collections.Generic;
using UnityEngine;

public class DlgHomeBoardReward : DlgPanel
{
	public DlgGridView dlgGridView;

	public GameObject bestGift;

	public GameObject midGift;

	public GameObject lowGift;

	public UILabel nameLabel;

	public int tweenId = 10;

	private List<UEGSS2CHomeVistorGatherResult.gift_info> mInfos = new List<UEGSS2CHomeVistorGatherResult.gift_info>();

	public void Init(UEGSS2CHomeVistorGatherResult cmd)
	{
		if (cmd == null || cmd.infos == null)
		{
			return;
		}
		mInfos.Clear();
		for (int i = 0; i < cmd.infos.Length; i++)
		{
			if (cmd.infos[i].tid != 0 && cmd.infos[i].cnt > 0)
			{
				mInfos.Add(cmd.infos[i]);
			}
		}
		DlgHomeBoardGuest dialog = UEGlobal.GetUIMan().GetDialog<DlgHomeBoardGuest>();
		if (dialog != null)
		{
			dialog.Init(DlgHomeBoardGuest.OpenType.AfterMining);
		}
		if (dlgGridView != null)
		{
			dlgGridView.Init(mInfos.Count, CellCreate, OnSelectCell);
			dlgGridView.UpdateView();
		}
		int giftbag_type = cmd.giftbag_type;
		string text = string.Empty;
		if (bestGift != null && midGift != null && lowGift != null)
		{
			switch (giftbag_type)
			{
			case 0:
				bestGift.SetActive(false);
				midGift.SetActive(false);
				lowGift.SetActive(true);
				text = UEGlobal.GetString("HOME_BOARD_AWARD_GIFTBAG_0");
				break;
			case 1:
				bestGift.SetActive(false);
				midGift.SetActive(true);
				lowGift.SetActive(false);
				text = UEGlobal.GetString("HOME_BOARD_AWARD_GIFTBAG_1");
				break;
			case 2:
				bestGift.SetActive(true);
				midGift.SetActive(false);
				lowGift.SetActive(false);
				text = UEGlobal.GetString("HOME_BOARD_AWARD_GIFTBAG_2");
				break;
			}
		}
		if (nameLabel != null)
		{
			nameLabel.text = text;
		}
		UEUITools.ResetTween(this, tweenId, true);
		UEUITools.PlayTween(this, tweenId);
	}

	private void CellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem cellComponent = cell.GetCellComponent<DlgInventoryItem>(0);
		if (cellComponent != null && index < mInfos.Count)
		{
			cellComponent.SetItem(mInfos[index].tid);
			if (cellComponent._countLabel != null)
			{
				cellComponent._countLabel.text = mInfos[index].cnt.ToString();
			}
		}
	}

	public void OnSelectCell(DlgGridCell cell, int index)
	{
		if (index < mInfos.Count)
		{
			UIUtility.ShowIvtrItemHover(mInfos[index].tid);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mInfos = null;
	}
}
