using System.Text;

public class DlgMedalHoverMsg : DlgChild
{
	public DlgMedalItem MedalItem;

	public UISprite LockIcon;

	public UILabel ReinforceLv;

	public UILabel BasePropTitle;

	public UILabel BasePropLabel;

	public UILabel AddonPropLabel;

	public void Init(UEIvtrMedal medal)
	{
		if (medal == null)
		{
			return;
		}
		if (MedalItem != null)
		{
			MedalItem.SetItem(medal);
		}
		if (medal.BaseAddonProp != null)
		{
			if (BasePropTitle != null)
			{
				BasePropTitle.text = UEGlobal.GetString("BASE_PROP");
			}
			if (BasePropLabel != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < medal.BaseAddonProp.Count; i++)
				{
					stringBuilder.Append(medal.BaseAddonProp[i].GetDesc());
					stringBuilder.AppendLine();
				}
				BasePropLabel.text = stringBuilder.ToString();
			}
			if (ReinforceLv != null)
			{
				ReinforceLv.text = string.Format(UEGlobal.GetString("MEDAL_REINFORCE_LV"), medal.reinforceLv.ToString());
			}
		}
		if (medal.AddonPropLst == null)
		{
			return;
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		if (medal.AddonPropLst.Count == 0)
		{
			for (int j = 0; j < medal.addon_prop_num; j++)
			{
				stringBuilder2.Append(UEGlobal.GetString("MEDAL_ADDON_EMPTY"));
				stringBuilder2.AppendLine();
			}
		}
		else
		{
			for (int k = 0; k < medal.AddonPropLst.Count; k++)
			{
				stringBuilder2.Append(medal.AddonPropLst[k].GetDesc());
				stringBuilder2.AppendLine();
			}
		}
		if (AddonPropLabel != null)
		{
			AddonPropLabel.text = stringBuilder2.ToString();
		}
	}
}
