using UnityEngine;

public class DlgEquipSoulPropCell : MonoBehaviour
{
	public UISprite PropIcon;

	public UILabel DescLabel;

	public GameObject NewSign;

	public GameObject NextNode;

	public UILabel NextLabel;

	public void SetPropInfo(AddonProp curProp, AddonProp nextProp = null, bool isNew = false)
	{
		if (curProp == null)
		{
			DescLabel.text = UEGlobal.GetString("EQUIP_SOUL_PROP__DEFAULT_DESC");
			UEUITools.SetSpriteName(PropIcon, "Equip_Soul_wenhhao");
		}
		else
		{
			DescLabel.text = curProp.GetDesc();
			if (PropIcon != null && curProp.refineAddonConf != null)
			{
				UEUITools.SetSpriteName(PropIcon, UIUtility.GetIconName(curProp.refineAddonConf.icon_path));
			}
		}
		if (NextNode != null)
		{
			NextNode.SetActive(nextProp != null);
		}
		if (NextLabel != null && nextProp != null)
		{
			NextLabel.text = ((nextProp != null) ? nextProp.GetValueToString() : string.Empty);
		}
		if (NewSign != null)
		{
			NewSign.SetActive(isNew);
		}
	}
}
