using System;

public class DlgItemCountSetBase : DlgPanel
{
	public int _minValue;

	public int _maxValue;

	public int _step;

	public DlgInventoryItem _ivtrItem;

	public UIInput _inputCount;

	public DlgButton _showItem;

	public UISlider _countSlider;

	public DlgButton _addButton;

	public DlgButton _subButton;

	public DlgButton _buyButton;

	public DlgButton _minBtn;

	public DlgButton _maxBtn;

	public UILabel _min;

	public UILabel _max;

	protected uint mItemTid;

	protected UEIvtrItem mItem;

	private int mItemCount;

	protected int mCurCount;

	protected float mStep;

	protected EventDelegate mSliderDelegate;

	protected int ItemCount
	{
		get
		{
			return mItemCount;
		}
		set
		{
			mItemCount = value;
			UpdateUI();
		}
	}

	public virtual void InitData(int maxValue = -1)
	{
		if (maxValue > 1)
		{
			_maxValue = maxValue;
		}
		BaseInit();
	}

	public virtual void InitData(UEIvtrItem item, int maxValue = -1)
	{
		if (item == null || _ivtrItem == null)
		{
			return;
		}
		mItem = item;
		mItemTid = item.Tid;
		_ivtrItem.SetItem(item);
		mCurCount = item.Count;
		if (maxValue > 1)
		{
			_maxValue = maxValue;
		}
		else
		{
			int itemMaxCount = UEGlobal.GetItemMaxCount((int)mItemTid);
			if (itemMaxCount > 0)
			{
				_maxValue = itemMaxCount;
			}
		}
		_showItem.SetOnClickCallback(ClickItemIcon);
		BaseInit();
	}

	public void BaseInit()
	{
		mStep = 1f / (float)(_maxValue - _minValue);
		ItemCount = GetDefaultItemCount();
		_min.text = _minValue.ToString();
		_max.text = _maxValue.ToString();
		_addButton.SetOnClickCallback(ClickAddBtn);
		_addButton.SetKeepPressTickCallback(ClickAddBtn);
		_subButton.SetOnClickCallback(ClickSubBtn);
		_subButton.SetKeepPressTickCallback(ClickSubBtn);
		_buyButton.SetOnClickCallback(ClickSureBtn);
		_minBtn.SetOnClickCallback(ClickMinBtn);
		_maxBtn.SetOnClickCallback(ClickMaxBtn);
		_inputCount.onChange.Clear();
		_inputCount.onChange.Add(new EventDelegate(InputValueChange));
		mSliderDelegate = new EventDelegate(SliderValueChange);
		UpdateUI();
	}

	protected virtual int GetDefaultItemCount()
	{
		return _minValue;
	}

	private void SliderValueChange()
	{
		ItemCount = (int)Math.Round(_countSlider.value * (float)(_maxValue - _minValue), 0) + _minValue;
	}

	public virtual void InitData(uint id, int maxValue = -1)
	{
		UEIvtrItem item = UEIvtrItem.CreateItem(id, 0u, 1);
		InitData(item, maxValue);
	}

	protected virtual void ClickAddBtn()
	{
		if (ItemCount + _step <= _maxValue)
		{
			ItemCount += _step;
		}
		else
		{
			ItemCount = _maxValue;
		}
	}

	protected virtual void ClickSubBtn()
	{
		if (ItemCount - _step > _minValue)
		{
			ItemCount -= _step;
		}
		else
		{
			ItemCount = _minValue;
		}
	}

	protected virtual void ClickSureBtn()
	{
	}

	protected virtual void ClickMinBtn()
	{
		ItemCount = _minValue;
	}

	protected virtual void ClickMaxBtn()
	{
		ItemCount = _maxValue;
	}

	protected virtual void UpdateUI()
	{
		if (mItem != null && _ivtrItem != null)
		{
			mCurCount = mItem.Count;
			if (_ivtrItem._countLabel != null)
			{
				_ivtrItem._countLabel.gameObject.SetActive(true);
				_ivtrItem._countLabel.text = mCurCount.ToString();
			}
		}
		if (ItemCount <= _minValue)
		{
			_subButton.SetGray(true);
		}
		else
		{
			_subButton.SetGray(false);
		}
		if (ItemCount >= _maxValue)
		{
			_addButton.SetGray(true);
		}
		else
		{
			_addButton.SetGray(false);
		}
		_inputCount.value = ItemCount.ToString();
		UpdateSlider();
	}

	private void UpdateSlider()
	{
		if (UICamera.hoveredObject == null || UICamera.hoveredObject != _countSlider.thumb.gameObject)
		{
			_countSlider.onChange.Clear();
			_countSlider.value = (float)(ItemCount - _minValue) / (float)(_maxValue - _minValue);
			_countSlider.onChange.Add(mSliderDelegate);
		}
	}

	protected virtual void InputValueChange()
	{
		int result = 1;
		if (!int.TryParse(_inputCount.Validate(_inputCount.value), out result))
		{
			ItemCount = _minValue;
		}
		else if (result > _maxValue)
		{
			ItemCount = _maxValue;
		}
		else if (result < _minValue)
		{
			ItemCount = _minValue;
		}
		else
		{
			ItemCount = result;
		}
	}

	protected void ClickItemIcon()
	{
		if (mItem != null)
		{
			UIUtility.ShowIvtrItemHover(mItem);
		}
	}
}
