using System.Collections.Generic;
using UnityEngine;

public class DlgAdventureNameAllAttribute : DlgPanel
{
	public DlgScrollView AttributeView;

	public UILabel FightPowerLabel;

	public GameObject NoAttributeView;

	private List<string> mAttributes;

	public override void OnInit()
	{
		base.OnInit();
		UETitleMan titleMan = UEGlobal.GetTitleMan();
		mAttributes = titleMan.GetAllHaveTitleDesc();
		if (FightPowerLabel != null)
		{
			FightPowerLabel.text = titleMan.GetAllHaveTitleFightPower().ToString();
		}
		if (AttributeView != null)
		{
			AttributeView.Init(mAttributes.Count, OnCreateAttrCell);
			AttributeView.UpdateView();
		}
		if (NoAttributeView != null)
		{
			NoAttributeView.SetActive(mAttributes.Count == 0);
		}
	}

	private void OnCreateAttrCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = mAttributes[index];
		}
	}
}
