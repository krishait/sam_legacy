using UnityEngine;

public class DlgScrollCell : DlgGridCell
{
	public UIWidget[] ContentIgnoreWidgets;

	public GameObject[] ContentIgnoreParent;

	public void InitIgnoreContents()
	{
		if (ContentIgnoreWidgets != null && ContentIgnoreWidgets.Length > 0)
		{
			for (int i = 0; i < ContentIgnoreWidgets.Length; i++)
			{
				if (ContentIgnoreWidgets[i] != null && ContentIgnoreWidgets[i].gameObject != null)
				{
					NGUIMath.AddContentIgnoreMark(ContentIgnoreWidgets[i].gameObject, false);
				}
			}
		}
		if (ContentIgnoreParent != null && ContentIgnoreParent.Length > 0)
		{
			for (int j = 0; j < ContentIgnoreParent.Length; j++)
			{
				if (ContentIgnoreParent[j] != null && ContentIgnoreParent[j].gameObject != null)
				{
					NGUIMath.AddContentIgnoreMark(ContentIgnoreParent[j].gameObject, true);
				}
			}
		}
		for (int k = 0; k < _selectChanges.Length; k++)
		{
			if (_selectChanges[k] != null && _selectChanges[k]._selectType == SelectChange.SelectType.ActiveObj && _selectChanges[k]._target != null)
			{
				NGUIMath.AddContentIgnoreMark(_selectChanges[k]._target.gameObject, false);
			}
		}
	}
}
