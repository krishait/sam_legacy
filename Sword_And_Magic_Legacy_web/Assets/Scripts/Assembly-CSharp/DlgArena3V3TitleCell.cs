using UnityEngine;

public class DlgArena3V3TitleCell : MonoBehaviour
{
	public UISprite TitleIcon;

	public GameObject[] stars;

	public UILabel TitleName;

	public UILabel LvLabel;

	public void SetInfo(UIDataArena3v3Title info)
	{
		if (TitleName != null)
		{
			TitleName.text = info.name;
		}
		if (TitleIcon != null)
		{
			UEUITools.SetSpriteName(TitleIcon, info.iconSp);
		}
		if (LvLabel != null)
		{
			LvLabel.text = info.rank;
		}
		if (stars == null)
		{
			return;
		}
		for (int i = 0; i < stars.Length; i++)
		{
			if (stars[i] != null)
			{
				if (i < info.starLv)
				{
					stars[i].SetActive(true);
				}
				else
				{
					stars[i].SetActive(false);
				}
			}
		}
	}
}
