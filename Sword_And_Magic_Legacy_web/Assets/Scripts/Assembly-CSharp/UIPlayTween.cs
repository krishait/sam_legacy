using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

[AddComponentMenu("NGUI/Interaction/Play Tween")]
[ExecuteInEditMode]
public class UIPlayTween : MonoBehaviour
{
	public static UIPlayTween current;

	public GameObject tweenTarget;

	public int tweenGroup;

	public Trigger trigger;

	public Direction playDirection = Direction.Forward;

	public bool resetOnPlay;

	public bool resetIfDisabled;

	public EnableCondition ifDisabledOnPlay;

	public DisableCondition disableWhenFinished;

	public bool includeChildren;

	public List<EventDelegate> onFinished = new List<EventDelegate>();

	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	[HideInInspector]
	[SerializeField]
	private string callWhenFinished;

	private UITweener[] mTweens;

	private bool mStarted;

	private int mActive;

	private bool mActivated;

	private UITweener[] mChildrenTweens;

	private UITweener[] mSelfTweens;

	private void Awake()
	{
		if (eventReceiver != null && EventDelegate.IsValid(onFinished))
		{
			eventReceiver = null;
			callWhenFinished = null;
		}
	}

	private void Start()
	{
		mStarted = true;
		if (tweenTarget == null)
		{
			tweenTarget = base.gameObject;
		}
	}

	private void OnEnable()
	{
		if (mStarted)
		{
			OnHover(UICamera.IsHighlighted(base.gameObject));
		}
		if (UICamera.currentTouch != null)
		{
			if (trigger == Trigger.OnPress || trigger == Trigger.OnPressTrue)
			{
				mActivated = UICamera.currentTouch.pressed == base.gameObject;
			}
			if (trigger == Trigger.OnHover || trigger == Trigger.OnHoverTrue)
			{
				mActivated = UICamera.currentTouch.current == base.gameObject;
			}
		}
		UIToggle component = GetComponent<UIToggle>();
		if (component != null)
		{
			EventDelegate.Add(component.onChange, OnToggle);
		}
	}

	private void OnDisable()
	{
		UIToggle component = GetComponent<UIToggle>();
		if (component != null)
		{
			EventDelegate.Remove(component.onChange, OnToggle);
		}
	}

	private void OnDragOver()
	{
		if (trigger == Trigger.OnHover)
		{
			OnHover(true);
		}
	}

	private void OnHover(bool isOver)
	{
		if (!base.enabled || (trigger != Trigger.OnHover && (trigger != Trigger.OnHoverTrue || !isOver) && (trigger != Trigger.OnHoverFalse || isOver)) || isOver == mActivated)
		{
			return;
		}
		if (!isOver && UICamera.hoveredObject != null && UICamera.hoveredObject.transform.IsChildOf(base.transform))
		{
			UICamera.onHover = (UICamera.BoolDelegate)Delegate.Combine(UICamera.onHover, new UICamera.BoolDelegate(CustomHoverListener));
			isOver = true;
			if (mActivated)
			{
				return;
			}
		}
		mActivated = isOver && trigger == Trigger.OnHover;
		Play(isOver);
	}

	private void CustomHoverListener(GameObject go, bool isOver)
	{
		if ((bool)this)
		{
			GameObject gameObject = base.gameObject;
			if (!gameObject || !go || (!(go == gameObject) && !go.transform.IsChildOf(base.transform)))
			{
				OnHover(false);
				UICamera.onHover = (UICamera.BoolDelegate)Delegate.Remove(UICamera.onHover, new UICamera.BoolDelegate(CustomHoverListener));
			}
		}
	}

	private void OnDragOut()
	{
		if (base.enabled && mActivated)
		{
			mActivated = false;
			Play(false);
		}
	}

	private void OnPress(bool isPressed)
	{
		if (base.enabled && (trigger == Trigger.OnPress || (trigger == Trigger.OnPressTrue && isPressed) || (trigger == Trigger.OnPressFalse && !isPressed)))
		{
			mActivated = isPressed && trigger == Trigger.OnPress;
			Play(isPressed);
		}
	}

	private void OnClick()
	{
		if (base.enabled && trigger == Trigger.OnClick)
		{
			Play(true);
		}
	}

	private void OnDoubleClick()
	{
		if (base.enabled && trigger == Trigger.OnDoubleClick)
		{
			Play(true);
		}
	}

	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (trigger == Trigger.OnSelect || (trigger == Trigger.OnSelectTrue && isSelected) || (trigger == Trigger.OnSelectFalse && !isSelected)))
		{
			mActivated = isSelected && trigger == Trigger.OnSelect;
			Play(isSelected);
		}
	}

	private void OnToggle()
	{
		if (base.enabled && !(UIToggle.current == null) && (trigger == Trigger.OnActivate || (trigger == Trigger.OnActivateTrue && UIToggle.current.value) || (trigger == Trigger.OnActivateFalse && !UIToggle.current.value)))
		{
			Play(UIToggle.current.value);
		}
	}

	private void Update()
	{
		CheckTweenState();
		if (disableWhenFinished == DisableCondition.DoNotDisable || mTweens == null)
		{
			return;
		}
		bool flag = true;
		bool flag2 = true;
		int i = 0;
		for (int num = mTweens.Length; i < num; i++)
		{
			UITweener uITweener = mTweens[i];
			if (!(uITweener == null) && uITweener.tweenGroup == tweenGroup)
			{
				if (uITweener.enabled)
				{
					flag = false;
					break;
				}
				if (uITweener.direction != (Direction)disableWhenFinished)
				{
					flag2 = false;
				}
			}
		}
		if (flag)
		{
			if (flag2)
			{
				NGUITools.SetActive(tweenTarget, false);
			}
			mTweens = null;
		}
	}

	private void CheckTweenState()
	{
		if (mActive <= 0)
		{
			return;
		}
		bool flag = true;
		if (mTweens != null)
		{
			int i = 0;
			for (int num = mTweens.Length; i < num; i++)
			{
				if (i < 0 || i >= mTweens.Length)
				{
					continue;
				}
				UITweener uITweener = mTweens[i];
				if (!(uITweener == null) && uITweener.tweenGroup == tweenGroup && uITweener.enabled)
				{
					if (uITweener.gameObject.activeInHierarchy)
					{
						flag = false;
						break;
					}
					uITweener.ForceResetToBeginning(false);
					uITweener.enabled = false;
					OnFinished();
				}
			}
		}
		if (flag && mActive > 0)
		{
			Debug.LogError("Check tween state error : unexpected result occurred ! mActive == " + mActive);
			ForceFinishTween();
		}
	}

	public bool Play(bool forward, bool forceResetToBegining = false, bool useCache = false)
	{
		mActive = 0;
		GameObject go = ((!(tweenTarget == null)) ? tweenTarget : base.gameObject);
		if (!NGUITools.GetActive(go))
		{
			if (ifDisabledOnPlay != EnableCondition.EnableThenPlay)
			{
				ForceFinishTween();
				return false;
			}
			NGUITools.SetActive(go, true);
		}
		mTweens = GetTweens(go, useCache);
		if (mTweens == null || mTweens.Length == 0)
		{
			if (disableWhenFinished != DisableCondition.DoNotDisable)
			{
				NGUITools.SetActive(tweenTarget, false);
			}
		}
		else
		{
			bool flag = false;
			if (playDirection == Direction.Reverse)
			{
				forward = !forward;
			}
			int i = 0;
			for (int num = mTweens.Length; i < num; i++)
			{
				if (mTweens == null || i < 0 || i >= mTweens.Length)
				{
					continue;
				}
				UITweener uITweener = mTweens[i];
				if (!(uITweener != null) || uITweener.tweenGroup != tweenGroup)
				{
					continue;
				}
				if (!flag && !NGUITools.GetActive(go))
				{
					flag = true;
					NGUITools.SetActive(go, true);
				}
				mActive++;
				if (playDirection == Direction.Toggle)
				{
					EventDelegate.Add(uITweener.onFinished, OnFinished, true);
					uITweener.Toggle();
					continue;
				}
				if (resetOnPlay || (resetIfDisabled && !uITweener.enabled))
				{
					if (forceResetToBegining)
					{
						uITweener.ForceResetToBeginning(forward, uITweener.resetToBeginOnStart);
					}
					else
					{
						uITweener.Play(forward);
						uITweener.ResetToBeginning();
					}
				}
				EventDelegate.Add(uITweener.onFinished, OnFinished, true);
				uITweener.Play(forward);
			}
			if (mActive <= 0)
			{
				ForceFinishTween();
				return false;
			}
		}
		return true;
	}

	private void ForceFinishTween()
	{
		mActive = 1;
		OnFinished();
	}

	private void OnFinished()
	{
		if (--mActive == 0 && current == null)
		{
			current = this;
			EventDelegate.Execute(onFinished);
			if (eventReceiver != null && !string.IsNullOrEmpty(callWhenFinished))
			{
				eventReceiver.SendMessage(callWhenFinished, SendMessageOptions.DontRequireReceiver);
			}
			eventReceiver = null;
			current = null;
		}
	}

	public void StopAll(bool isUseCache = false)
	{
		GameObject go = ((!(tweenTarget == null)) ? tweenTarget : base.gameObject);
		UITweener[] tweens = GetTweens(go, isUseCache);
		if (tweens != null && tweens.Length > 0)
		{
			for (int i = 0; i < tweens.Length; i++)
			{
				if (tweens[i].tweenGroup == tweenGroup)
				{
					tweens[i].enabled = false;
					tweens[i].ForceResetToBeginning(false);
				}
			}
		}
		mActive = 0;
		mTweens = null;
		eventReceiver = null;
		current = null;
	}

	public void ResetTween(bool isBegin, bool isForceReset = false, bool isUseCache = false)
	{
		GameObject go = ((!(tweenTarget == null)) ? tweenTarget : base.gameObject);
		UITweener[] tweens = GetTweens(go, isUseCache);
		if (tweens == null || tweens.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < tweens.Length; i++)
		{
			if (tweens[i].tweenGroup == tweenGroup)
			{
				if (isForceReset)
				{
					tweens[i].ForceResetToBeginning(isBegin);
				}
				else if (isBegin)
				{
					tweens[i].ResetToBeginning();
				}
				else
				{
					tweens[i].RestToEnd();
				}
			}
		}
	}

	public void SetOnFinishedCallback(EventDelegate.Callback callback)
	{
		if (onFinished != null)
		{
			if (onFinished.Count > 0 && mActive > 0)
			{
				ForceFinishTween();
			}
			onFinished.Clear();
			if (callback != null)
			{
				onFinished.Add(new EventDelegate(callback));
			}
		}
	}

	private UITweener[] GetTweens(GameObject go, bool useCache = false)
	{
		if (!useCache)
		{
			return (!includeChildren) ? go.GetComponents<UITweener>() : go.GetComponentsInChildren<UITweener>(true);
		}
		if (includeChildren)
		{
			if (mChildrenTweens == null)
			{
				mChildrenTweens = go.GetComponentsInChildren<UITweener>(true);
			}
			return mChildrenTweens;
		}
		if (mSelfTweens == null)
		{
			mSelfTweens = go.GetComponents<UITweener>();
		}
		return mSelfTweens;
	}
}
