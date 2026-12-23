using UnityEngine;

public class DlgCommonHover : DlgPanel
{
	public UIWidget BgWidget;

	public bool PreferTop;

	public bool PreferLeft = true;

	public bool AlineWithBaseY = true;

	public bool AlineWithBaseX;

	protected Vector2 mBaseScreenPos;

	protected Vector2 mBaseScreenSize;

	protected Vector2 mHintScreenPos;

	protected Vector2 mHintWorldPos;

	public void SetBaseWorldPos(Vector2 baseWorldPos)
	{
		Vector3 vector = DlgRoot.Instance.Camera2D.WorldToScreenPoint(baseWorldPos);
		mBaseScreenPos = vector;
	}

	public void SetBaseScreenSize(Vector2 baseScreenSize)
	{
		mBaseScreenSize = baseScreenSize;
	}

	public void SetHintScreenCornerPos(Vector2 cornerSceenPos)
	{
		SetHintScreenPos(cornerSceenPos + GetHintSceenSize() * 0.5f);
	}

	public void SetHintScreenPos(Vector2 hintSceenPos)
	{
		mHintScreenPos = hintSceenPos;
		mHintWorldPos = DlgRoot.Instance.Camera2D.ScreenToWorldPoint(mHintScreenPos);
		base.transform.position = mHintWorldPos;
	}

	public Vector2 GetBaseSceenPos()
	{
		return mBaseScreenPos;
	}

	public Vector2 GetBaseSceenSize()
	{
		return mBaseScreenSize;
	}

	public virtual Vector2 GetHintSceenSize()
	{
		return BgWidget.localSize;
	}

	public virtual Vector2 GetHintWorldPos()
	{
		return mHintWorldPos;
	}

	public virtual Vector2 GetHintScreenPos()
	{
		return mHintScreenPos;
	}

	public bool IsOnBaseLeft()
	{
		return mHintScreenPos.x < mBaseScreenPos.x;
	}

	public virtual void AlignWith(UIWidget baseWidget)
	{
		if (baseWidget != null)
		{
			AlignWith(baseWidget.worldCenter, baseWidget.localSize);
		}
	}

	public virtual void AlignWith(DlgButton btn)
	{
		if (btn != null)
		{
			UIWidget component = btn.GetComponent<UIWidget>();
			AlignWith(component);
		}
	}

	public virtual void AlignWith(Vector2 baseWorldPos, Vector2 baseScreenSize)
	{
		SetBaseWorldPos(baseWorldPos);
		SetBaseScreenSize(baseScreenSize);
		Vector2 hintScreenCornerPos = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		Vector2 baseSceenPos = GetBaseSceenPos();
		baseScreenSize = GetBaseSceenSize();
		float x = GetHintSceenSize().x;
		float y = GetHintSceenSize().y;
		float num = baseScreenSize.x * 0.5f;
		float num2 = baseScreenSize.y * 0.5f;
		if (PreferLeft)
		{
			if (baseSceenPos.x + num + x > (float)Screen.width)
			{
				if (AlineWithBaseX)
				{
					hintScreenCornerPos.x = baseSceenPos.x - x + num;
				}
				else
				{
					hintScreenCornerPos.x = baseSceenPos.x - x - num;
				}
				Mathf.Clamp(hintScreenCornerPos.x, 0f, float.MaxValue);
			}
			else
			{
				if (AlineWithBaseX)
				{
					hintScreenCornerPos.x = baseSceenPos.x - num;
				}
				else
				{
					hintScreenCornerPos.x = baseSceenPos.x + num;
				}
				Mathf.Clamp(hintScreenCornerPos.x, float.MinValue, Screen.width);
			}
		}
		else if (baseSceenPos.x + num + x < (float)Screen.width)
		{
			if (AlineWithBaseX)
			{
				hintScreenCornerPos.x = baseSceenPos.x - num;
			}
			else
			{
				hintScreenCornerPos.x = baseSceenPos.x + num;
			}
			Mathf.Clamp(hintScreenCornerPos.x, float.MinValue, Screen.width);
		}
		else
		{
			if (AlineWithBaseX)
			{
				hintScreenCornerPos.x = baseSceenPos.x - x + num;
			}
			else
			{
				hintScreenCornerPos.x = baseSceenPos.x - x - num;
			}
			Mathf.Clamp(hintScreenCornerPos.x, 0f, float.MaxValue);
		}
		if (PreferTop)
		{
			if (baseSceenPos.y - num2 + y > 0f)
			{
				if (AlineWithBaseY)
				{
					hintScreenCornerPos.y = baseSceenPos.y - num2;
				}
				else
				{
					hintScreenCornerPos.y = baseSceenPos.y + num2;
				}
				Mathf.Clamp(hintScreenCornerPos.y, 0f, float.MaxValue);
			}
			else if (baseSceenPos.y + num2 - y > 0f)
			{
				if (AlineWithBaseY)
				{
					hintScreenCornerPos.y = baseSceenPos.y + num2 - y;
				}
				else
				{
					hintScreenCornerPos.y = baseSceenPos.y - num2 - y;
				}
				Mathf.Clamp(hintScreenCornerPos.y, 0f, float.MaxValue);
			}
			else
			{
				hintScreenCornerPos.y = (float)Screen.height - y;
				Mathf.Clamp(hintScreenCornerPos.y, float.MinValue, Screen.height);
			}
		}
		else if (baseSceenPos.y + num2 - y > 0f)
		{
			if (AlineWithBaseY)
			{
				hintScreenCornerPos.y = baseSceenPos.y + num2 - y;
			}
			else
			{
				hintScreenCornerPos.y = baseSceenPos.y - num2 - y;
			}
			Mathf.Clamp(hintScreenCornerPos.y, 0f, float.MaxValue);
		}
		else if (baseSceenPos.y - num2 + y > 0f)
		{
			if (AlineWithBaseY)
			{
				hintScreenCornerPos.y = baseSceenPos.y - num2;
			}
			else
			{
				hintScreenCornerPos.y = baseSceenPos.y + num2;
			}
			Mathf.Clamp(hintScreenCornerPos.y, 0f, float.MaxValue);
		}
		else
		{
			hintScreenCornerPos.y = (float)Screen.height - y;
			Mathf.Clamp(hintScreenCornerPos.y, float.MinValue, Screen.height);
		}
		SetHintScreenCornerPos(hintScreenCornerPos);
	}

	public override void OnShow()
	{
		base.OnShow();
		EasyTouch.On_TouchDown += On_TouchDown;
	}

	private void On_TouchDown(Gesture gesture)
	{
		if (!IsPosOnHint(gesture.startPosition) && !IsPosOnBase(gesture.startPosition))
		{
			Close();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		EasyTouch.On_TouchDown -= On_TouchDown;
	}

	public bool IsPosOnBase(Vector2 screenPos)
	{
		Vector2 hintSceenSize = GetHintSceenSize();
		if (screenPos.x > mBaseScreenPos.x - mBaseScreenSize.x * 0.5f && screenPos.x < mBaseScreenPos.x + mBaseScreenSize.x * 0.5f && screenPos.y > mBaseScreenPos.y - mBaseScreenSize.y * 0.5f && screenPos.y < mBaseScreenPos.y + mBaseScreenSize.y * 0.5f)
		{
			return true;
		}
		return false;
	}

	public bool IsPosOnHint(Vector2 screenPos)
	{
		Vector2 hintSceenSize = GetHintSceenSize();
		if (screenPos.x > mHintScreenPos.x - hintSceenSize.x * 0.5f && screenPos.x < mHintScreenPos.x + hintSceenSize.x * 0.5f && screenPos.y > mHintScreenPos.y - hintSceenSize.y * 0.5f && screenPos.y < mHintScreenPos.y + hintSceenSize.y * 0.5f)
		{
			return true;
		}
		return false;
	}
}
