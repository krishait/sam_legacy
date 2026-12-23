using System.Collections.Generic;

public class DlgHostMedalPropPreview : DlgPanel
{
	public DlgScrollView ScrollView;

	private List<string> props;

	public override void OnInit()
	{
		base.OnInit();
		if (props != null && ScrollView != null)
		{
			ScrollView.Init(0, null);
			ScrollView.UpdateView();
		}
	}

	public void ShowProp(List<string> strList)
	{
		props = strList;
		if (props != null && ScrollView != null)
		{
			ScrollView.Init(props.Count, OnCreateScrollCell);
			ScrollView.UpdateView();
		}
	}

	private void OnCreateScrollCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = props[index];
		}
	}
}
