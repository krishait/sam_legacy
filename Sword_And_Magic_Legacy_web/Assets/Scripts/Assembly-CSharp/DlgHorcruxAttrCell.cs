using UnityEngine;

public class DlgHorcruxAttrCell : DlgGridCell
{
	public UILabel AttrBaseLabel;

	public UILabel AttrNameLabel;

	public UILabel AttrNumLabel;

	public UISlider AttrSlider;

	public GameObject EffectNode;

	public string EffectPath1 = "Effect&UI&Prefabs&UI_JinDuTiao_Kuang";

	public string EffectPath2 = "Effect&UI&Prefabs&UI_JinDuTiao_Kuang_Tou";

	public bool IsOpen;

	private HORCRUX_STAGE_CONFIG.HORCRUX_ATTR_ITEM mAttrItem;

	public void InitAttr(HORCRUX_STAGE_CONFIG.HORCRUX_ATTR_ITEM attr)
	{
		IsOpen = true;
		mAttrItem = attr;
		if (attr == null)
		{
			return;
		}
		if (AttrNameLabel != null)
		{
			AttrNameLabel.text = UEGlobal.GetString("MOUNT_ATTR" + (mAttrItem.attrType + 1));
			UEUITools.SetGameObjectGray(AttrNameLabel.gameObject, false);
		}
		if (attr.attr_base > 0)
		{
			if (AttrBaseLabel != null)
			{
				AttrBaseLabel.text = attr.attr_base.ToString();
			}
		}
		else if (AttrBaseLabel != null)
		{
			AttrBaseLabel.text = string.Empty;
		}
		if (AttrNumLabel != null)
		{
			UEUITools.SetGameObjectGray(AttrNumLabel.gameObject, false);
		}
	}

	public void InitLockAttr(UEHostHorcrux.ATTR_OPEN_INFO attrOpenInfo)
	{
		IsOpen = false;
		if (AttrNameLabel != null)
		{
			AttrNameLabel.text = UEGlobal.GetString("MOUNT_ATTR" + (attrOpenInfo.AttrType + 1));
			UEUITools.SetGameObjectGray(AttrNameLabel.gameObject, true);
		}
		if (AttrNumLabel != null)
		{
			AttrNumLabel.text = string.Format(UEGlobal.GetString("HORCRUX_ATTR_OPEN"), attrOpenInfo.OpenStage);
			UEUITools.SetGameObjectGray(AttrNumLabel.gameObject, true);
		}
		if (AttrBaseLabel != null)
		{
			AttrBaseLabel.text = string.Empty;
		}
		if (AttrSlider != null)
		{
			AttrSlider.value = 0f;
		}
	}

	public void SetAttrStar(int star)
	{
		if (mAttrItem != null)
		{
			int num = mAttrItem.attr_each_up * star;
			if (AttrNumLabel != null)
			{
				AttrNumLabel.text = "+" + num;
			}
			if (AttrSlider != null)
			{
				float value = (float)num / (float)mAttrItem.attr_max;
				AttrSlider.value = value;
			}
		}
	}

	public void PlayEffect()
	{
		if (AttrSlider != null && EffectNode != null && AttrSlider.foregroundWidget != null)
		{
			Vector3 localPosition = AttrSlider.foregroundWidget.transform.localPosition;
			EffectNode.transform.localPosition = new Vector3(localPosition.x + (float)AttrSlider.foregroundWidget.width * AttrSlider.value, localPosition.y, localPosition.z);
			UEGlobal.GetUIMan().AddEffect(EffectPath1, EffectNode.transform);
			UEGlobal.GetUIMan().AddEffect(EffectPath2, EffectNode.transform);
		}
	}

	public int GetTypeIndex()
	{
		if (mAttrItem != null)
		{
			return mAttrItem.attrType;
		}
		return 0;
	}
}
