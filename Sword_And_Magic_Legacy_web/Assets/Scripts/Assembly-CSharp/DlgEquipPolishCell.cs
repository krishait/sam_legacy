using UnityEngine;

public class DlgEquipPolishCell : DlgTabCell
{
	public UILabel label;

	public GameObject normalRoot;

	public GameObject selectRoot;

	public GameObject unselectRoot;

	public int AniGroupId = 3;

	private DlgSimpleTabView parent;

	public void PlayAni()
	{
		UEUITools.ResetTween(this, AniGroupId, true);
		UEUITools.PlayTween(this, AniGroupId);
	}

	public void Init(DlgEquipPolish.PolishAddonProps addprops, DlgSimpleTabView parent, int HavePolishedIndex)
	{
		if (addprops == null)
		{
			Hide();
			return;
		}
		Show();
		if (label != null)
		{
			label.text = addprops.addprop.GetDesc();
		}
		if (!(parent != null) || !(normalRoot != null) || !(selectRoot != null) || !(unselectRoot != null))
		{
			return;
		}
		if (HavePolishedIndex >= 0)
		{
			if (addprops.OriginalIndex == HavePolishedIndex)
			{
				normalRoot.SetActive(false);
				selectRoot.SetActive(true);
				unselectRoot.SetActive(false);
			}
			else
			{
				normalRoot.SetActive(false);
				selectRoot.SetActive(false);
				unselectRoot.SetActive(true);
			}
		}
		else if (parent.GetSelectedCell() == this)
		{
			normalRoot.SetActive(false);
			selectRoot.SetActive(true);
			unselectRoot.SetActive(false);
		}
		else
		{
			normalRoot.SetActive(true);
			selectRoot.SetActive(false);
			unselectRoot.SetActive(false);
		}
	}
}
