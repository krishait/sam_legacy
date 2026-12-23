using UnityEngine;

public class DlgHomeMainTenanceDeposit : DlgPanel
{
	public UILabel homeCash_Label;

	public DlgButton homeCash_Button;

	public UISprite homeCash_Sprite;

	private UECounter fresh_counter;

	private const int FRESH_PERIOD = 1000;

	public DlgButton buy_Btn;

	public DlgButton add_Btn;

	public DlgButton reduce_Btn;

	public UIInput price_Input;

	private EventDelegate onChange_del;

	private EventDelegate onSubmit_del;

	public UISlider price_Slider;

	public UILabel minPrice_Label;

	public UILabel maxPrice_Label;

	public DlgButton minPrice_Btn;

	public DlgButton maxPrice_Btn;

	private int minPrice;

	private int maxPrice;

	private const int HOME_PRICE_UPPER_LIMIT = 100000000;

	public override void OnInit()
	{
		base.OnInit();
		fresh_counter = new UECounter();
		fresh_counter.period = 1000u;
		fresh_counter.Reset();
		fresh_counter.pause = false;
		if (minPrice_Btn != null)
		{
			minPrice_Btn.SetOnClickCallback(MinPriceButtonClickCallBack);
		}
		if (maxPrice_Btn != null)
		{
			maxPrice_Btn.SetOnClickCallback(MaxPriceButtonClickCallBack);
		}
		if (homeCash_Button != null)
		{
			homeCash_Button.SetOnClickCallback(OnHomeCashButtionClick);
		}
		DATA_TYPE dt;
		DATA_ESSENCE dATA_ESSENCE = (DATA_ESSENCE)UEGlobal.GetDataMan().GetData(2523u, ID_SPACE.ID_SPACE_ESSENCE, out dt);
		if (dATA_ESSENCE != null && homeCash_Sprite != null)
		{
			UEUITools.SetSpriteName(homeCash_Sprite, UIUtility.GetIconName(dATA_ESSENCE.item_prop.icon_path));
		}
		if (buy_Btn != null)
		{
			buy_Btn.SetOnClickCallback(OnBuyBtnClick);
		}
		if (add_Btn != null)
		{
			add_Btn.SetOnClickCallback(OnAddBtnClick);
		}
		if (reduce_Btn != null)
		{
			reduce_Btn.SetOnClickCallback(OnReduceBtnClick);
		}
		if (price_Input != null)
		{
			price_Input.inputType = UIInput.InputType.Standard;
			price_Input.validation = UIInput.Validation.Integer;
			price_Input.onReturnKey = UIInput.OnReturnKey.Default;
			onChange_del = new EventDelegate(OnPriceInputChange);
			onSubmit_del = new EventDelegate(OnPriceInputSubmit);
			price_Input.onSubmit.Add(onSubmit_del);
			price_Input.onChange.Add(onChange_del);
		}
		if (price_Slider != null)
		{
			price_Slider.value = 0f;
			EventDelegate.Add(price_Slider.onChange, OnPriceSliderChange);
		}
		UpdateHomeCashInfo();
	}

	public void SetInfo(int min, int max)
	{
		if (min < 0 || min > max)
		{
			Close();
			return;
		}
		minPrice = min;
		maxPrice = max;
		if (minPrice_Label != null)
		{
			minPrice_Label.text = min.ToString();
		}
		if (maxPrice_Label != null)
		{
			maxPrice_Label.text = max.ToString();
		}
		if (price_Input != null)
		{
			price_Input.value = min.ToString();
		}
		UpdateSlider(min);
	}

	private void OnBuyBtnClick()
	{
		if (price_Input == null)
		{
			return;
		}
		int result;
		if (int.TryParse(price_Input.value, out result))
		{
			if (result >= minPrice && result <= maxPrice && result > 0)
			{
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("HOME_MAINTAIN_SAVEMONEY"), result), UEGlobal.GetString("HOME_MAINTAIN_SAVE_TITLE"), OnConfirmClick, result);
			}
			else if (result < minPrice)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MIN_PRICE_LIMIT"), minPrice));
				price_Input.value = minPrice.ToString();
				UpdateSlider(minPrice);
			}
			else if (result > maxPrice)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MAX_PRICE_LIMIT"), maxPrice));
				price_Input.value = maxPrice.ToString();
				UpdateSlider(maxPrice);
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_PRICE_NOT_VALID"));
			price_Input.value = minPrice.ToString();
			UpdateSlider(minPrice);
		}
	}

	private void OnConfirmClick(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn == DlgMsgBox.MB_BUTTON.OK)
		{
			int amount = (int)info1;
			UEC2SCmd.HomeMainTainSaveMoney(amount);
			Close();
		}
	}

	private void OnAddBtnClick()
	{
		if (!(price_Input != null))
		{
			return;
		}
		int result;
		if (int.TryParse(price_Input.value, out result))
		{
			if (result > maxPrice)
			{
				price_Input.value = minPrice.ToString();
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MAX_PRICE_LIMIT"), maxPrice));
				UpdateSlider(minPrice);
			}
			else if (result + 1 > maxPrice)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MAX_PRICE_LIMIT"), maxPrice));
			}
			else
			{
				result++;
				price_Input.value = result.ToString();
				UpdateSlider(result);
			}
		}
		else
		{
			price_Input.value = maxPrice.ToString();
			UpdateSlider(maxPrice);
		}
	}

	private void OnReduceBtnClick()
	{
		if (!(price_Input != null))
		{
			return;
		}
		int result;
		if (int.TryParse(price_Input.value, out result))
		{
			if (result < minPrice)
			{
				price_Input.value = minPrice.ToString();
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MIN_PRICE_LIMIT"), minPrice));
				UpdateSlider(minPrice);
			}
			else if (result - 1 < minPrice)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MIN_PRICE_LIMIT"), minPrice));
			}
			else
			{
				result--;
				price_Input.value = result.ToString();
				UpdateSlider(result);
			}
		}
		else
		{
			price_Input.value = minPrice.ToString();
			UpdateSlider(minPrice);
		}
	}

	private void OnPriceInputChange()
	{
		int result;
		if (price_Input != null && int.TryParse(price_Input.value, out result))
		{
			if (result < 0)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MIN_PRICE_LIMIT"), 0));
				result = minPrice;
				price_Input.value = result.ToString();
				UpdateSlider(minPrice);
			}
			else if (result >= 100000000)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HOME_PRICE_UPPERLIMIT"));
				result = 100000000;
				price_Input.value = result.ToString();
				UpdateSlider(result);
			}
			else
			{
				UpdateSlider(result);
			}
		}
	}

	private void OnPriceInputSubmit()
	{
		if (!(price_Input != null))
		{
			return;
		}
		int result;
		if (int.TryParse(price_Input.value, out result))
		{
			if (result < minPrice)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MIN_PRICE_LIMIT"), minPrice));
				result = minPrice;
				price_Input.value = result.ToString();
				UpdateSlider(minPrice);
			}
			else if (result > maxPrice)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("HOME_MAX_PRICE_LIMIT"), maxPrice));
				result = maxPrice;
				price_Input.value = result.ToString();
				UpdateSlider(maxPrice);
			}
		}
		else
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_PRICE_NOT_VALID"));
			price_Input.value = minPrice.ToString();
			UpdateSlider(minPrice);
		}
	}

	private void OnPriceSliderChange()
	{
		if (price_Input != null && price_Slider != null)
		{
			float num = price_Slider.value * (float)(maxPrice - minPrice) + (float)minPrice;
			price_Input.value = ((int)num/*cast due to constrained. prefix*/).ToString();
		}
	}

	private void OnHomeCashButtionClick()
	{
		UEGlobal.GetLinkOperateMan().LinkOperate(UELinkOperateMan.LinkID.HomeWelfare);
	}

	private void UpdateHomeCashInfo()
	{
		int itemNum = UEGlobal.GetHostPackSet().GetItemNum(2523u);
		if (homeCash_Label != null)
		{
			homeCash_Label.text = itemNum.ToString();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (fresh_counter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			if (fresh_counter.IncCounter((uint)cnt))
			{
				UpdateHomeCashInfo();
				fresh_counter.Reset();
			}
		}
	}

	private void UpdateSlider(int value)
	{
		if (!(price_Slider == null))
		{
			if (minPrice == maxPrice)
			{
				price_Slider.value = 1f;
			}
			if (value >= maxPrice)
			{
				price_Slider.value = 1f;
			}
			else if (value <= minPrice)
			{
				price_Slider.value = 0f;
			}
			else
			{
				price_Slider.value = (float)(value - minPrice) / (float)(maxPrice - minPrice);
			}
		}
	}

	private void MinPriceButtonClickCallBack()
	{
		SetToPrice(minPrice);
	}

	private void MaxPriceButtonClickCallBack()
	{
		SetToPrice(maxPrice);
	}

	private void SetToPrice(int price)
	{
		int num = price;
		if (num <= minPrice)
		{
			num = minPrice;
		}
		else if (maxPrice <= num)
		{
			num = maxPrice;
		}
		UpdateSlider(num);
		if (price_Input != null || price_Slider != null)
		{
			UIInput uIInput = price_Input;
			int num2 = num;
			uIInput.value = num2.ToString();
		}
	}
}
