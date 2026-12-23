using UnityEngine;

public class DlgEquipItemSlot : DlgGridCell
{
	public UISprite GemIcon;

	public UISprite QualitySp;

	public void SetGem(uint tid)
	{
		if (tid == 0)
		{
			if (GemIcon != null)
			{
				GemIcon.gameObject.SetActive(false);
			}
			if (QualitySp != null)
			{
				QualitySp.color = new Color32(123, 144, 151, byte.MaxValue);
			}
			return;
		}
		UEIvtrItem uEIvtrItem = UEIvtrItem.CreateItem(tid, 0u, 1);
		if (uEIvtrItem != null && GemIcon != null)
		{
			GemIcon.gameObject.SetActive(true);
			UEUITools.SetSpriteName(GemIcon, uEIvtrItem.GetIconName());
		}
		if (uEIvtrItem != null && QualitySp != null)
		{
			QualitySp.color = UEUtility.GetQualityColor32(uEIvtrItem.Quality);
		}
	}

	public new void Show(bool isShow)
	{
		base.gameObject.SetActive(isShow);
	}
}
