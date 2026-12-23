using System.Collections.Generic;
using UEEngine;

public class DlgTipProp : DlgPanel, UETipTweenMan.ITipTween
{
	public class PlayerPropInc
	{
		public float num;

		public bool isPercent;

		public bool isSpeed;

		public string name;

		public string icon;

		public string GetMsg()
		{
			return name + "[00FF00]" + GetIncValue() + "[-]";
		}

		public string GetIncValue()
		{
			string text = (isSpeed ? string.Format(UEGlobal.GetString("SPEED_UNIT_HP"), num) : ((!isPercent) ? UEMathUtil.Ceil(num).ToString() : UEGlobal.GetMasterOrResistString((int)num)));
			return "+" + text;
		}
	}

	public DlgGridView PropView;

	public float StayTime = 1f;

	public int HideTweenGroupID = -2;

	private List<PlayerPropInc> mIncList;

	public float NextTipTime = 1f;

	public void Init(List<PlayerPropInc> incList)
	{
		mIncList = incList;
		if (mIncList != null && mIncList.Count > 0)
		{
			if (PropView != null)
			{
				PropView.Init(mIncList.Count, OnCreateGridCell);
				PropView.UpdateView();
			}
			HandleHideTween();
		}
	}

	private void OnCreateGridCell(DlgGridCell cell, int index)
	{
		if (index >= 0 && index < mIncList.Count && mIncList[index] != null)
		{
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = mIncList[index].name;
			}
			UILabel cellComponent2 = cell.GetCellComponent<UILabel>(1);
			if (cellComponent2 != null)
			{
				cellComponent2.text = mIncList[index].GetIncValue();
			}
		}
	}

	private void PlayHideTween()
	{
		if (PropView != null)
		{
			PropView.PlayViewTween(this, HideTweenGroupID, true, "HideTweenFinish");
		}
	}

	private void HandleHideTween()
	{
		if (IsInvoking("PlayHideTween"))
		{
			CancelInvoke("PlayHideTween");
		}
		Invoke("PlayHideTween", StayTime);
	}

	private void HideTweenFinish()
	{
		Hide();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		HandleHideTween();
	}

	public float GetNextTipTime()
	{
		return NextTipTime;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mIncList = null;
	}
}
