using UnityEngine;

public class DlgCommonCultivateAttrCell : DlgGridCell
{
	public UILabel AttrBaseLabel;

	public UILabel AttrNameLabel;

	public UILabel AttrNumLabel;

	public UISlider AttrSlider;

	public GameObject EffectNode;

	public string EffectPath1 = "Effect&UI&Prefabs&UI_JinDuTiao_Kuang";

	public string EffectPath2 = "Effect&UI&Prefabs&UI_JinDuTiao_Kuang_Tou";

	public bool IsOpen;

	private UECultivateInfo.CultivateAttr mAttrItem;

	public void InitAttr(UECultivateInfo.CultivateAttr attr)
	{
		IsOpen = attr.IsOpen;
		mAttrItem = attr;
		if (attr == null)
		{
			return;
		}
		if (AttrNameLabel != null)
		{
			AttrNameLabel.text = attr.GetPropTypeDesc();
			UEUITools.SetGameObjectGray(AttrNameLabel.gameObject, false);
		}
		if (attr.BaseAddonProp != null)
		{
			if (AttrBaseLabel != null)
			{
				if (IsOpen)
				{
					AttrBaseLabel.text = attr.BaseAddonProp.GetValueToString();
				}
				else
				{
					AttrBaseLabel.text = string.Empty;
				}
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
		RefreshStarView();
	}

	public void RefreshStarView()
	{
		if (mAttrItem == null)
		{
			return;
		}
		if (AttrNumLabel != null)
		{
			if (IsOpen)
			{
				if (AttrNumLabel.IsGray())
				{
					AttrNumLabel.SetGray(false);
				}
				if (mAttrItem.NowAddonProp != null)
				{
					AttrNumLabel.text = "+" + mAttrItem.NowAddonProp.GetValueToString();
				}
				else
				{
					AttrNumLabel.text = string.Empty;
				}
			}
			else
			{
				AttrNumLabel.text = string.Format(UEGlobal.GetString("COMMON_CULTIVATE_OPEN_STAGE"), mAttrItem.OpenStage);
				if (!AttrNumLabel.IsGray())
				{
					AttrNumLabel.SetGray(true);
				}
			}
		}
		if (AttrSlider != null)
		{
			float value = (float)mAttrItem.StarNum / (float)mAttrItem.CultivateMaxTimes;
			AttrSlider.value = value;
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
			return mAttrItem.GetPropType();
		}
		return 0;
	}
}
