public class DlgBreakAttributeCell : DlgFitContentScrollCell
{
	public UILabel StageLabel;

	public DlgGridView AddonGridView;

	private BreakAttribute mBreakAttribute;

	public override void OnInit()
	{
		base.OnInit();
	}

	public void Init(BreakAttribute attribute)
	{
		mBreakAttribute = attribute;
		if (StageLabel != null)
		{
			StageLabel.text = attribute.GetStageDesc();
		}
		if (AddonGridView != null && attribute != null && attribute.Addons != null)
		{
			AddonGridView.Init(attribute.Addons.Count, OnCreateAddonCell);
			AddonGridView.UpdateView();
		}
		if (mIsGray != !attribute.IsOpen())
		{
			SetGray(!attribute.IsOpen());
		}
	}

	private void OnCreateAddonCell(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		UILabel cellComponent2 = cell.GetCellComponent<UILabel>(1);
		if (cellComponent != null)
		{
			cellComponent.text = mBreakAttribute.Addons[index].GetPropTypeDesc();
		}
		if (cellComponent2 != null)
		{
			cellComponent2.text = mBreakAttribute.Addons[index].GetValueToString();
		}
	}
}
