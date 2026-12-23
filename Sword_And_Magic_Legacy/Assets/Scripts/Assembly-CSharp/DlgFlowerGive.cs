using System.Collections.Generic;

public class DlgFlowerGive : DlgPanel
{
	public const int SUCCESS_TWEEN_ID = 4;

	public UILabel Flowers;

	public DlgSimpleGridView SendFlowersView;

	public UILabel PlayerName;

	public float CloseDelayTime = 1f;

	private long mTargetPlayerID;

	private List<FlowerInfo> mFlowerInfos;

	public override void OnInit()
	{
		base.OnInit();
		mFlowerInfos = UEDataUtil.GetFlowerInfos();
		if (UEDataUtil.GetSpecialIDConfig() != null && SendFlowersView != null)
		{
			SendFlowersView.Init(OnInitCell, OnSelectCell);
			SendFlowersView.UpdateView();
		}
	}

	public void SetTarget(long targetPlayerID, string playerName)
	{
		mTargetPlayerID = targetPlayerID;
		if (PlayerName != null)
		{
			PlayerName.text = playerName;
		}
	}

	private void OnInitCell(DlgGridCell cell, int index)
	{
		if (mFlowerInfos != null && index >= 0 && index < mFlowerInfos.Count && mFlowerInfos[index] != null)
		{
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = mFlowerInfos[index].flowerNum.ToString();
			}
			UILabel cellComponent2 = cell.GetCellComponent<UILabel>(1);
			if (cellComponent2 != null)
			{
				cellComponent2.text = FlowerInfo.GetCostAfterDiscount(index, mFlowerInfos[index].GetPrice()).ToString();
			}
		}
	}

	private void OnSelectCell(DlgGridCell cell, int index)
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else
		{
			if (mFlowerInfos == null || index < 0 || index >= mFlowerInfos.Count || mFlowerInfos[index] == null || mTargetPlayerID <= 0)
			{
				return;
			}
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
			if (hostPack == null || specialIDConfig == null)
			{
				return;
			}
			int itemTotalNum = hostPack.GetItemTotalNum((uint)specialIDConfig.flower_item_id);
			int num = mFlowerInfos[index].GetPrice() / specialIDConfig.flower_item_price;
			int costAfterDiscount = FlowerInfo.GetCostAfterDiscount(index, (num - itemTotalNum) * specialIDConfig.flower_item_price);
			if (num <= itemTotalNum)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("SEND_FLOWER_BUY_ITEM"), num), string.Empty, CallbackBuy, index);
				return;
			}
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure == null)
			{
				return;
			}
			if (itemTotalNum > 0)
			{
				long unbindcost = 0L;
				if (hostTreasure.CheckCash(costAfterDiscount, ref unbindcost, false, true))
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("SEND_FLOWER_BUY_ITEM_CASH"), itemTotalNum, costAfterDiscount), string.Empty, CallbackBuy, index);
				}
			}
			else
			{
				long unbindcost2 = 0L;
				if (hostTreasure.CheckCash(costAfterDiscount, ref unbindcost2, false, true))
				{
					UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.YES_NO, string.Format(UEGlobal.GetString("SEND_FLOWER_BUY_CASH"), costAfterDiscount), string.Empty, CallbackBuy, index);
				}
			}
		}
	}

	private void CallbackBuy(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int index = (int)info1;
			UEC2SCmd.SendFlowers(mTargetPlayerID, mFlowerInfos[index].flowerNum);
		}
	}

	public void PlaySuccessTween()
	{
		UEUITools.PlayTween(this, 4);
		if (CloseDelayTime > 0f)
		{
			CancelInvoke();
			Invoke("Close", CloseDelayTime);
		}
		else
		{
			Close();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (Flowers != null && UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK) != null && UEDataUtil.GetSpecialIDConfig() != null)
		{
			Flowers.text = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK).GetItemTotalNum((uint)UEDataUtil.GetSpecialIDConfig().flower_item_id).ToString();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mFlowerInfos = null;
	}
}
