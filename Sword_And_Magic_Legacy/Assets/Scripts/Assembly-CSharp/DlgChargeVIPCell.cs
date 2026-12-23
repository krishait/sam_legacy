using UnityEngine;

public class DlgChargeVIPCell : DlgGridCell
{
	public GameObject RootObj0;

	public GameObject RootObj;

	public GameObject HaveGotObj;

	public GameObject HaventGotObj;

	public GameObject GiftObj;

	public GameObject OtherObj;

	public GameObject HaveBoughtObj;

	public GameObject HaventBoughtObj;

	public UISprite BgSprite;

	public UISprite LevelLabel0;

	public UILabel PriDescLabel0;

	public UILabel PriNameLabel0;

	public GameObject IcoRecommand0;

	public UILabel PriDescLabel;

	public UILabel PriNameLabel;

	public GameObject IcoRecommand;

	public UISprite LevelLabelOther;

	public UILabel PriNameLabelNtGot;

	public UISprite LevelLabelNtGot;

	public UILabel PriDescLabelNtGot;

	public void Init(DlgChargeVIP.ChargeVipData data, int index)
	{
		if (RootObj0 == null || RootObj == null)
		{
			return;
		}
		if (data.open)
		{
			RootObj0.SetActive(false);
			RootObj.SetActive(true);
			if (PriDescLabel != null)
			{
				PriDescLabel.text = data.vipPriDesc;
			}
			if (PriNameLabel != null)
			{
				PriNameLabel.text = data.vipPriName;
			}
			if (IcoRecommand != null)
			{
				IcoRecommand.SetActive((data.isRecommand > 0) ? true : false);
			}
			if (HaveGotObj != null && HaventGotObj != null)
			{
				if (data.isReached)
				{
					HaveGotObj.SetActive(true);
					HaventGotObj.SetActive(false);
					if (index == 0)
					{
						GiftObj.SetActive(true);
						OtherObj.SetActive(false);
						if (data.isBought)
						{
							HaveBoughtObj.SetActive(true);
							HaventBoughtObj.SetActive(false);
						}
						else
						{
							HaveBoughtObj.SetActive(false);
							HaventBoughtObj.SetActive(true);
						}
					}
					else
					{
						GiftObj.SetActive(false);
						OtherObj.SetActive(true);
						if (LevelLabelOther != null)
						{
							UEUITools.SetSpriteName(LevelLabelOther, UIUtility.GetIconName((uint)data.vipLevel));
						}
					}
				}
				else
				{
					HaveGotObj.SetActive(false);
					HaventGotObj.SetActive(true);
					if (PriNameLabelNtGot != null)
					{
						PriNameLabelNtGot.text = data.vipPriName;
					}
					if (LevelLabelNtGot != null)
					{
						UEUITools.SetSpriteName(LevelLabelNtGot, UIUtility.GetIconName((uint)data.vipLevel));
					}
					if (PriDescLabelNtGot != null)
					{
						PriDescLabelNtGot.text = data.vipPriDesc;
					}
				}
			}
		}
		else
		{
			RootObj0.SetActive(true);
			RootObj.SetActive(false);
			if (LevelLabel0 != null)
			{
				UEUITools.SetSpriteName(LevelLabel0, UIUtility.GetIconName((uint)data.vipLevel));
			}
			if (PriDescLabel0 != null)
			{
				PriDescLabel0.text = data.vipPriDesc;
			}
			if (PriNameLabel0 != null)
			{
				PriNameLabel0.text = data.vipPriName;
			}
			if (IcoRecommand0 != null)
			{
				IcoRecommand0.SetActive((data.isRecommand > 0) ? true : false);
			}
		}
		if (BgSprite != null)
		{
			UEUITools.SetSpriteName(BgSprite, data.icoRecommand);
			if (!data.isGray)
			{
				BgSprite.SetGray(true);
			}
			else
			{
				BgSprite.SetGray(false);
			}
		}
	}
}
