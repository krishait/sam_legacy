using UnityEngine;

public class DlgHomeAuctionBuy : DlgPanel
{
	public UILabel homeName_label;

	public UISprite homeIcon_Sprite;

	public DlgButton addButtion;

	public DlgButton reduceButtion;

	public UIInput Input;

	private EventDelegate onChange_del;

	private EventDelegate onSubmit_del;

	public DlgButton confirmButton;

	public GameObject showCashAndHomeCashNode;

	public UILabel cashLabel;

	public UILabel homeCashLabel;

	private int minprice;

	private int world_id = -1;

	private int house_id = -2;

	private int homeCashNum;

	private int CashNum;

	private const int ERROR_HOUSE_ID = -100;

	private int HOME_PRICE_UPPER_LIMIT = 100000000;

	public override void OnInit()
	{
		base.OnInit();
		onChange_del = new EventDelegate(OnInputChange);
		onSubmit_del = new EventDelegate(OnInputSubmit);
		homeCashNum = 0;
		CashNum = 0;
		if (addButtion != null)
		{
			addButtion.SetOnClickCallback(OnAddButtionClick);
		}
		if (reduceButtion != null)
		{
			reduceButtion.SetOnClickCallback(OnReduceButtionClick);
		}
		if (confirmButton != null)
		{
			confirmButton.SetOnClickCallback(OnConfirmButtionClick);
		}
		if (Input != null)
		{
			Input.inputType = UIInput.InputType.Standard;
			Input.validation = UIInput.Validation.Integer;
			Input.onReturnKey = UIInput.OnReturnKey.Default;
			Input.onSubmit.Add(onSubmit_del);
			Input.onChange.Add(onChange_del);
		}
		if (showCashAndHomeCashNode != null && showCashAndHomeCashNode.activeSelf)
		{
			showCashAndHomeCashNode.SetActive(false);
		}
	}

	public void SetInfo(HOME_CONFIG config, int input_world_id)
	{
		if (config == null)
		{
			return;
		}
		if (homeName_label != null)
		{
			homeName_label.text = UEGlobal.GetDataMan().GetTextByID((uint)config.house_id_name);
		}
		world_id = input_world_id;
		if (config != null)
		{
			house_id = config.house_id;
			if (homeIcon_Sprite != null)
			{
				UEUITools.SetSpriteName(homeIcon_Sprite, UIUtility.GetIconName((uint)config.house_id_icon));
			}
		}
		else
		{
			house_id = -100;
		}
	}

	public void SetPrice(int price)
	{
		minprice = price;
		HOME_PRICE_UPPER_LIMIT = GetHostTotalCash();
		if (Input != null)
		{
			Input.value = minprice.ToString();
		}
	}

	private void OnConfirmButtionClick()
	{
		int result;
		if (int.TryParse(Input.value, out result))
		{
			if (result >= minprice && result <= HOME_PRICE_UPPER_LIMIT)
			{
				int hostTotalCash = GetHostTotalCash();
				if (result > hostTotalCash)
				{
					result = hostTotalCash;
					if (Input != null)
					{
						Input.value = result.ToString();
					}
					UEGlobal.ShowNotify(UEGlobal.GetString("HOME_PRICE_UPPERLIMIT2"));
					return;
				}
				UEC2SCmd.HomeAuction(world_id, house_id, result);
			}
			else
			{
				if (result < minprice)
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MIN_PRICE_LIMIT"), minprice));
					Input.value = minprice.ToString();
					return;
				}
				if (result > HOME_PRICE_UPPER_LIMIT)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HOME_PRICE_UPPERLIMIT2"));
					Input.value = minprice.ToString();
					return;
				}
			}
			Close();
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_PRICE_NOT_VALID"));
			Input.value = minprice.ToString();
		}
	}

	private void OnAddButtionClick()
	{
		int result;
		if (Input != null && int.TryParse(Input.value, out result))
		{
			int hostTotalCash = GetHostTotalCash();
			if (result < hostTotalCash)
			{
				result++;
				Input.value = result.ToString();
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_PRICE_UPPERLIMIT2"));
			}
		}
	}

	private void OnReduceButtionClick()
	{
		int result;
		if (Input != null && int.TryParse(Input.value, out result))
		{
			if (result - 1 < minprice)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MIN_PRICE_LIMIT"), minprice));
				return;
			}
			result--;
			Input.value = result.ToString();
		}
	}

	public override void Close()
	{
		base.Close();
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			homelandMan.ClearOnBidHouseInfo();
		}
	}

	private void OnInputChange()
	{
		int result;
		if (Input != null && int.TryParse(Input.value, out result))
		{
			if (result < 0)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MIN_PRICE_LIMIT"), 0));
				result = minprice;
				Input.value = result.ToString();
			}
			else if (result > HOME_PRICE_UPPER_LIMIT)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_PRICE_UPPERLIMIT2"));
				result = HOME_PRICE_UPPER_LIMIT;
				Input.value = result.ToString();
			}
		}
	}

	private void OnInputSubmit()
	{
		if (!(Input != null))
		{
			return;
		}
		int result;
		if (int.TryParse(Input.value, out result))
		{
			if (result < minprice)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MIN_PRICE_LIMIT"), minprice));
				result = minprice;
				Input.value = result.ToString();
				return;
			}
			int hostTotalCash = GetHostTotalCash();
			if (result > hostTotalCash)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_PRICE_UPPERLIMIT2"));
				result = hostTotalCash;
				Input.value = result.ToString();
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_PRICE_NOT_VALID"));
			Input.value = minprice.ToString();
		}
	}

	private void AdjustNum(int targetPrice)
	{
		if (targetPrice <= 0)
		{
			if (showCashAndHomeCashNode != null && showCashAndHomeCashNode.activeSelf)
			{
				showCashAndHomeCashNode.SetActive(false);
			}
			return;
		}
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		if (targetPrice > itemNum)
		{
			CashNum = targetPrice - itemNum;
			homeCashNum = itemNum;
			if (showCashAndHomeCashNode != null)
			{
				if (!showCashAndHomeCashNode.activeSelf)
				{
					showCashAndHomeCashNode.SetActive(true);
				}
				if (cashLabel != null)
				{
					cashLabel.text = CashNum.ToString();
				}
				if (homeCashLabel != null)
				{
					homeCashLabel.text = homeCashNum.ToString();
				}
			}
		}
		else if (showCashAndHomeCashNode != null && showCashAndHomeCashNode.activeSelf)
		{
			showCashAndHomeCashNode.SetActive(false);
		}
	}

	private int GetHostTotalCash()
	{
		return UEGlobal.GetHostPackSet().GetItemNum(2523u);
	}
}
