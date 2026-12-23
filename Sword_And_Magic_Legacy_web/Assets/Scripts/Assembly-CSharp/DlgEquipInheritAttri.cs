using UEDialog;
using UnityEngine;

public class DlgEquipInheritAttri : DlgGridCell
{
	public DlgCheckBox CheckBox;

	public UILabel AttriDescLabel;

	public DlgContainer SelectNode;

	public UISlider Progress;

	public UISprite Foreground;

	public UILabel AddAttribute;

	public UISlider Slider;

	public Transform EffectNode;

	public TweenUISlider Tween;

	private bool isFull;

	private bool mCanCheck;

	private uint mAttributeType;

	public void SetCanCheck(bool value)
	{
		mCanCheck = value;
		if (CheckBox != null)
		{
			CheckBox.Show(value);
			CheckBox.SetChecked(false);
		}
		if (SelectNode != null)
		{
			SelectNode.Show(false);
		}
	}

	public bool GetCanCheck()
	{
		return mCanCheck;
	}

	public bool GetIsFull()
	{
		return isFull;
	}

	public override void OnSelected(bool isSelected)
	{
		base.OnSelected(isSelected);
	}

	public void ShowSelectInfo(bool isSelected)
	{
		if (SelectNode != null)
		{
			SelectNode.Show(isSelected);
		}
		if (mCanCheck && CheckBox != null)
		{
			CheckBox.SetChecked(isSelected);
		}
	}

	public void ShowAddAttribute(bool show, string addAttri = "", bool full = false)
	{
		if (AddAttribute != null)
		{
			AddAttribute.active = show;
			AddAttribute.text = addAttri;
		}
		isFull = full;
	}

	public void SetAttribute(string desc, uint type)
	{
		if (AttriDescLabel != null)
		{
			AttriDescLabel.text = desc;
		}
		mAttributeType = type;
	}

	public void PlaySliderTween(float from, float to)
	{
		if (Tween != null)
		{
			Tween.from = from;
			Tween.to = to;
			Tween.ResetToBeginning();
			Tween.Play(true);
		}
	}

	public void StopTween(bool stop)
	{
		if (Tween != null && stop)
		{
			Tween.enabled = false;
		}
	}

	public void SetAttributeSpriteProgress(float value)
	{
		if (Progress != null)
		{
			Progress.value = value;
		}
	}

	public uint GetAttributeType()
	{
		return mAttributeType;
	}
}
