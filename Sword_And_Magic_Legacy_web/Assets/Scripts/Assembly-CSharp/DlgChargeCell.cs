using UEWelfare;
using UnityEngine;

public class DlgChargeCell : DlgGridCell
{
	public int chargeIndex;

	public UITexture ChargeTexture;

	public string TexturePath;

	public UEChargeConf.ItemConf _itemData;

	public GameObject LiftCardBuyObj;

	public GameObject LiftCardBuyOverObj;

	public UISprite GoldCardSprite;

	public UISprite DiamondCardSprite;

	public UILabel PriceLabel;

	private Transform _firstChargeBonus;

	private UILabel _leftTimeLabel;

	private UIDataActivityAwardTempl mActivityTempl;

	private UEWelfareMan mWelfareMan;

	private UEWelfareActivity mActivity;

	public void ChargeInit()
	{
		_leftTimeLabel = UEMonoTools.GetComponentInChildrenByName<UILabel>(base.gameObject, "TimeLeft/Days");
		if (_leftTimeLabel == null)
		{
			_leftTimeLabel = UEMonoTools.GetComponentInChildrenByName<UILabel>(base.gameObject, "panelnode/TimeLeft/Days");
		}
		_firstChargeBonus = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, "FirstChargeDouble");
		mWelfareMan = UEGlobal.GetWelfareMan();
		UEChargeConf config = UEGlobal.GetXmlConfigMan().GetConfig<UEChargeConf>(UEXmlConfigMan.ConfigType.Charge);
		if (config != null)
		{
			_itemData = config.GetChargeItemData(chargeIndex);
		}
		if (mWelfareMan != null && _itemData != null)
		{
			mActivity = mWelfareMan.GetActivityByID(_itemData.activityID) as UEWelfareActivity;
		}
		if (ChargeTexture != null && !string.IsNullOrEmpty(TexturePath))
		{
			UEGlobal.GetUIAsset(TexturePath, TextureLoaded);
		}
		Refresh();
	}

	private void TextureLoaded(string path, object obj)
	{
		Texture texture = obj as Texture;
		if (ChargeTexture != null && texture != null)
		{
			ChargeTexture.mainTexture = texture;
		}
	}

	public void Refresh()
	{
		if (_itemData == null || mWelfareMan == null)
		{
			if (_leftTimeLabel != null)
			{
				_leftTimeLabel.text = string.Empty;
				_leftTimeLabel.transform.parent.gameObject.SetActive(false);
			}
			if (_firstChargeBonus != null)
			{
				_firstChargeBonus.gameObject.SetActive(false);
			}
			if (PriceLabel != null)
			{
				PriceLabel.text = string.Empty;
			}
			return;
		}
		if (mActivity != null)
		{
			WelfareCardType cardType = mActivity.GetCardType();
			if (cardType == WelfareCardType.SilverMonthCard || cardType == WelfareCardType.GoldMonthCard || cardType == WelfareCardType.DiamondMonthCard)
			{
				bool flag = false;
				if (mWelfareMan.HasWelfareCard(WelfareCardType.DiamondMonthCard))
				{
					if (cardType == WelfareCardType.DiamondMonthCard)
					{
						flag = true;
					}
				}
				else if (mWelfareMan.HasWelfareCard(WelfareCardType.GoldMonthCard))
				{
					if (cardType == WelfareCardType.DiamondMonthCard)
					{
						flag = true;
					}
				}
				else if (mWelfareMan.HasWelfareCard(WelfareCardType.SilverMonthCard))
				{
					if (cardType == WelfareCardType.GoldMonthCard)
					{
						flag = true;
					}
				}
				else if (cardType == WelfareCardType.SilverMonthCard)
				{
					flag = true;
				}
				if (flag != IsShow())
				{
					Show(flag);
				}
				if (!flag)
				{
					return;
				}
			}
			if (cardType == WelfareCardType.LifeTimeCard)
			{
				bool flag2 = mWelfareMan.HasWelfareCard(WelfareCardType.LifeTimeCard);
				if (mActivity.GetCardType() == WelfareCardType.LifeTimeCard)
				{
					if (LiftCardBuyObj != null)
					{
						LiftCardBuyObj.SetActive(!flag2);
					}
					if (LiftCardBuyOverObj != null)
					{
						LiftCardBuyOverObj.SetActive(flag2);
					}
				}
			}
			if (cardType == WelfareCardType.DiamondMonthCard)
			{
				bool flag3 = mWelfareMan.HasWelfareCard(WelfareCardType.DiamondMonthCard);
				if (mActivity.GetCardType() == WelfareCardType.DiamondMonthCard)
				{
					if (LiftCardBuyObj != null)
					{
						LiftCardBuyObj.SetActive(!flag3);
					}
					if (LiftCardBuyOverObj != null)
					{
						LiftCardBuyOverObj.SetActive(flag3);
					}
				}
			}
		}
		if (_leftTimeLabel != null)
		{
			if (mWelfareMan != null)
			{
				WelfareCardType cardType2 = mActivity.GetCardType();
				WelfareCardType specialMonthCardOwned = mWelfareMan.GetSpecialMonthCardOwned();
				if (specialMonthCardOwned != WelfareCardType.Invalid)
				{
					cardType2 = specialMonthCardOwned;
				}
				UEWelfareActivity activityByMonthCardType = UEGlobal.GetWelfareMan().GetActivityByMonthCardType(cardType2);
				if (activityByMonthCardType != null && activityByMonthCardType.GetState() == UEWelfareBase.ActivityState.Doing)
				{
					int cardLeftDays = activityByMonthCardType.GetCardLeftDays();
					if (cardLeftDays < 0)
					{
						_leftTimeLabel.text = string.Empty;
						_leftTimeLabel.transform.parent.gameObject.SetActive(false);
					}
					else
					{
						_leftTimeLabel.transform.parent.gameObject.SetActive(true);
						string text = string.Format(UEGlobal.GetString("CHARGE_LEFT_TIME"), cardLeftDays.ToString());
						if (!_leftTimeLabel.text.Equals(text))
						{
							_leftTimeLabel.text = text;
						}
						if (specialMonthCardOwned == WelfareCardType.GoldMonthCard)
						{
							if (GoldCardSprite != null)
							{
								GoldCardSprite.enabled = true;
							}
							if (DiamondCardSprite != null)
							{
								DiamondCardSprite.enabled = false;
							}
						}
						if (specialMonthCardOwned == WelfareCardType.DiamondMonthCard)
						{
							if (GoldCardSprite != null)
							{
								GoldCardSprite.enabled = false;
							}
							if (DiamondCardSprite != null)
							{
								DiamondCardSprite.enabled = true;
							}
						}
					}
				}
				else
				{
					_leftTimeLabel.text = string.Empty;
					_leftTimeLabel.transform.parent.gameObject.SetActive(false);
				}
			}
			else
			{
				_leftTimeLabel.text = string.Empty;
				_leftTimeLabel.transform.parent.gameObject.SetActive(false);
			}
		}
		if (_firstChargeBonus != null)
		{
			if (mWelfareMan != null)
			{
				UEWelfareActivity uEWelfareActivity = mWelfareMan.GetActivityByID(_itemData.activityID) as UEWelfareActivity;
				if (uEWelfareActivity != null && uEWelfareActivity.HasGetAllAwards())
				{
					_firstChargeBonus.gameObject.SetActive(false);
				}
				else
				{
					_firstChargeBonus.gameObject.SetActive(true);
				}
			}
			else
			{
				_firstChargeBonus.gameObject.SetActive(false);
			}
		}
		if (PriceLabel != null)
		{
			PriceLabel.text = string.Format(UEGlobal.GetString("CHARGE_PRICE"), _itemData.itemPrice);
		}
	}

	public void Release()
	{
		if (ChargeTexture != null && !string.IsNullOrEmpty(TexturePath))
		{
			ChargeTexture.mainTexture = null;
			UEUITools.ReleaseAsset(TexturePath, TextureLoaded);
		}
	}

	public UEWelfareActivity GetActivity()
	{
		return mActivity;
	}
}
