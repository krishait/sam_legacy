using UnityEngine;

public class DlgBattleModeCell : DlgGridCell
{
	public GameObject battle_ticket_icon;

	public GameObject battle_vital_icon;

	public UILabel consume_label;

	public UILabel reward_coef_label;

	public UILabel unlock_level_label;

	public DlgCheckBox checkbox;

	public DlgBattleModeSelect modeselect_parent;

	private int cellindex;

	public void InitCell(DlgBattleModeSelect parentselect, int index)
	{
		modeselect_parent = parentselect;
		cellindex = index;
		if (checkbox != null)
		{
			checkbox.isClickSetCheck = false;
			checkbox.SetOnClickCallback(CellOnClickCallBack);
		}
	}

	public void InitCellUI(bool isticket, int num, float coef, int level)
	{
		if (isticket)
		{
			if (battle_ticket_icon != null)
			{
				battle_ticket_icon.SetActive(true);
			}
			if (battle_vital_icon != null)
			{
				battle_vital_icon.SetActive(false);
			}
			if (consume_label != null)
			{
				consume_label.text = string.Format(UEGlobal.GetString("BATTLE_COST_ITEM2"), num);
			}
		}
		else
		{
			if (battle_ticket_icon != null)
			{
				battle_ticket_icon.SetActive(false);
			}
			if (battle_vital_icon != null)
			{
				battle_vital_icon.SetActive(true);
			}
			if (consume_label != null)
			{
				consume_label.text = string.Format(UEGlobal.GetString("BATTLE_COST_VITAL2"), num);
			}
		}
		if (reward_coef_label != null)
		{
			reward_coef_label.text = string.Format(UEGlobal.GetString("BATTLE_COEF"), coef.ToString("0.0"));
		}
		if (unlock_level_label != null)
		{
			unlock_level_label.text = string.Format(UEGlobal.GetString("BATTLE_LEVEL"), level);
		}
	}

	private void CellOnClickCallBack()
	{
		if (modeselect_parent != null)
		{
			modeselect_parent.OnCellClick(this, cellindex);
		}
	}

	public void SimulateCellClick()
	{
		CellOnClickCallBack();
	}

	public void SetSelectEffect(bool isselect)
	{
		if (checkbox != null)
		{
			checkbox.SetChecked(isselect);
		}
	}
}
