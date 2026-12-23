using UnityEngine;

public class DlgTipCell : DlgChild
{
	public UILabel TextLabel;

	public UISprite BackGround;

	public int Space = 50;

	public UISprite Icon;

	private float mStayTime;

	private float mAlphaChangeTime;

	private int mTweenGroupID;

	private UIChangeAlpha mUIChangeAlpha;

	public void Init(string msg, Color msgColor, int bgWidth, Color bgColor, int tweenGroupID, string[] showObjNames, string[] hideObjNames, float stayTime, float alhpaChangeTime, string iconName = null)
	{
		TextLabel.text = msg;
		TextLabel.color = msgColor;
		mTweenGroupID = tweenGroupID;
		mStayTime = stayTime;
		mAlphaChangeTime = alhpaChangeTime;
		InitBackground(bgWidth, bgColor);
		InitObj(showObjNames, hideObjNames);
		InitIcon(iconName);
		UEUITools.PlayTween(base.gameObject, tweenGroupID);
	}

	public void StartToChange()
	{
		if (mUIChangeAlpha == null)
		{
			mUIChangeAlpha = UEMonoTools.GetOrAddComponent<UIChangeAlpha>(base.gameObject);
		}
		mUIChangeAlpha.Reset();
		if (mUIChangeAlpha.target == null)
		{
			mUIChangeAlpha.target = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, "Common");
		}
		if (mUIChangeAlpha.target == null)
		{
			mUIChangeAlpha.target = base.transform;
		}
		mUIChangeAlpha.totalTime = mAlphaChangeTime;
		mUIChangeAlpha.delay = mStayTime;
		mUIChangeAlpha.changeDirection = UIChangeBase.ChangeDirection.Reverse;
		mUIChangeAlpha.eventReceiver = base.gameObject;
		mUIChangeAlpha.callWhenFinished = "OnChangeStoped";
		mUIChangeAlpha.StartToChange();
	}

	private void InitIcon(string spriteName)
	{
		if (Icon != null)
		{
			if (!string.IsNullOrEmpty(spriteName))
			{
				Icon.gameObject.SetActive(true);
				UEUITools.SetSpriteName(Icon, spriteName);
				UEUITools.SnapSprite(Icon, true);
			}
			else
			{
				Icon.gameObject.SetActive(false);
			}
		}
	}

	private void InitBackground(int bgWidth, Color bgColor)
	{
		if (!(BackGround != null))
		{
			return;
		}
		BackGround.gameObject.SetActive(true);
		int num = Mathf.RoundToInt(TextLabel.printedSize.x) + Space;
		if (bgWidth <= 0 || num > bgWidth)
		{
			BackGround.width = num;
		}
		else
		{
			BackGround.width = bgWidth;
		}
		BackGround.color = bgColor;
		TweenWidth[] componentsInChildren = UEMonoTools.GetComponentsInChildren<TweenWidth>(base.gameObject, true);
		if (componentsInChildren == null || componentsInChildren.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null && componentsInChildren[i].tweenGroup == mTweenGroupID)
			{
				componentsInChildren[i].to = BackGround.width;
			}
		}
	}

	private void InitObj(string[] showObjNames, string[] hideObjNames)
	{
		if (showObjNames != null)
		{
			for (int i = 0; i < showObjNames.Length; i++)
			{
				if (!string.IsNullOrEmpty(showObjNames[i]))
				{
					Transform componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, showObjNames[i], true);
					if (componentInChildrenByName != null)
					{
						componentInChildrenByName.gameObject.SetActive(true);
					}
				}
			}
		}
		if (hideObjNames == null)
		{
			return;
		}
		for (int j = 0; j < hideObjNames.Length; j++)
		{
			if (!string.IsNullOrEmpty(hideObjNames[j]))
			{
				Transform componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, hideObjNames[j], true);
				if (componentInChildrenByName2 != null)
				{
					componentInChildrenByName2.gameObject.SetActive(false);
				}
			}
		}
	}

	protected virtual void OnChangeStoped()
	{
		Show(false);
		DlgTipMan dlgTipMan = base.ParentPanel as DlgTipMan;
		if (dlgTipMan != null && dlgTipMan.GetTipCount() <= 0)
		{
			dlgTipMan.Show(false);
		}
	}

	public string GetMsg()
	{
		if (TextLabel != null)
		{
			return TextLabel.text;
		}
		return null;
	}
}
