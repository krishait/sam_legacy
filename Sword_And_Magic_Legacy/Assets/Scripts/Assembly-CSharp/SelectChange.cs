using System;
using UEEngine;
using UnityEngine;

[Serializable]
public class SelectChange
{
	public enum SelectType
	{
		None = 0,
		ChangeColor = 1,
		ChangeSprite = 2,
		ActiveObj = 3,
		InactiveObj = 4,
		ChangeWidgetSize = 5,
		ChangePosition = 6,
		ChangeRotation = 7,
		ChangeScale = 8,
		ChangeFontSize = 9,
		PlayTween = 10,
		PlayTweenReverse = 11
	}

	public SelectType _selectType = SelectType.ChangeColor;

	public Transform _target;

	public Color _selectedColor;

	public string _selectedSpriteName;

	public Vector2 _selectedWidgetSize;

	public Vector3 _selectedPosition;

	public Vector3 _selectedRotation;

	public Vector3 _selectedScale;

	public int _selectedFontSize;

	public int _selectedTweenGroupID;

	protected UIWidget mTargetWidget;

	protected UILabel mTargetLabel;

	protected UISprite mTargetSprite;

	protected Color mOriColor;

	protected string mOriSpriteName;

	protected Vector2 mOriWidgetSize;

	protected Vector3 mOriPos;

	protected Vector3 mOriRotation;

	protected Vector3 mOriScale;

	protected int mOriFontSize;

	protected bool mOriInited;

	public SelectChange()
	{
		mOriInited = false;
	}

	private void Init()
	{
		if (!(_target == null) && _target != null)
		{
			mOriPos = _target.transform.localPosition;
			mOriRotation = _target.transform.localEulerAngles;
			mOriScale = _target.transform.localScale;
			mTargetSprite = _target.GetComponent<UISprite>();
			if (mTargetSprite != null)
			{
				mOriSpriteName = mTargetSprite.spriteName;
			}
			mTargetWidget = _target.GetComponent<UIWidget>();
			if (mTargetWidget != null)
			{
				mOriColor = mTargetWidget.color;
				mOriWidgetSize = new Vector2(mTargetWidget.width, mTargetWidget.height);
			}
			mTargetLabel = _target.GetComponent<UILabel>();
			if (mTargetLabel != null)
			{
				mOriFontSize = mTargetLabel.fontSize;
			}
		}
	}

	public void Select(bool isSelected)
	{
		if (!mOriInited)
		{
			Init();
			mOriInited = true;
		}
		if (_selectType == SelectType.None || _target == null)
		{
			return;
		}
		if (_selectType == SelectType.ChangeColor)
		{
			if (mTargetWidget != null)
			{
				mTargetWidget.color = ((!isSelected) ? mOriColor : _selectedColor);
			}
		}
		else if (_selectType == SelectType.ChangeSprite)
		{
			if (mTargetSprite != null)
			{
				mTargetSprite.spriteName = ((!isSelected) ? mOriSpriteName : _selectedSpriteName);
			}
		}
		else if (_selectType == SelectType.ActiveObj)
		{
			if (_target != null)
			{
				_target.gameObject.SetActive(isSelected);
			}
		}
		else if (_selectType == SelectType.InactiveObj)
		{
			if (_target != null)
			{
				_target.gameObject.SetActive(!isSelected);
			}
		}
		else if (_selectType == SelectType.ChangeWidgetSize)
		{
			if (mTargetWidget != null)
			{
				if (isSelected)
				{
					mTargetWidget.width = (int)_selectedWidgetSize.x;
					mTargetWidget.height = (int)_selectedWidgetSize.y;
				}
				else
				{
					mTargetWidget.width = (int)mOriWidgetSize.x;
					mTargetWidget.height = (int)mOriWidgetSize.y;
				}
			}
		}
		else if (_selectType == SelectType.ChangePosition)
		{
			if (_target != null)
			{
				_target.transform.localPosition = ((!isSelected) ? mOriPos : _selectedPosition);
			}
		}
		else if (_selectType == SelectType.ChangeRotation)
		{
			if (_target != null)
			{
				_target.transform.localEulerAngles = ((!isSelected) ? mOriRotation : _selectedRotation);
			}
		}
		else if (_selectType == SelectType.ChangeScale)
		{
			if (_target != null)
			{
				_target.transform.localScale = ((!isSelected) ? mOriScale : _selectedScale);
			}
		}
		else if (_selectType == SelectType.ChangeFontSize)
		{
			if (mTargetLabel != null)
			{
				mTargetLabel.fontSize = ((!isSelected) ? mOriFontSize : _selectedFontSize);
			}
		}
		else if (_selectType == SelectType.PlayTween)
		{
			if (_target != null)
			{
				if (isSelected)
				{
					UEUITools.PlayTween(_target.gameObject, _selectedTweenGroupID);
				}
				else
				{
					UEUITools.ResetTween(_target.gameObject, _selectedTweenGroupID, true);
				}
			}
		}
		else if (_selectType == SelectType.PlayTweenReverse)
		{
			if (_target != null)
			{
				if (isSelected)
				{
					UEUITools.PlayTween(_target.gameObject, _selectedTweenGroupID, false);
				}
				else
				{
					UEUITools.ResetTween(_target.gameObject, _selectedTweenGroupID, false);
				}
			}
		}
		else
		{
			UELogMan.LogError("Unimpeemented type : " + _selectType);
		}
	}
}
