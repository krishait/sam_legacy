using UnityEngine;

public class DlgTip3DCell : DlgChild
{
	public UILabel TextLabel;

	public UISprite BackGround;

	public int Space = 50;

	private float mStayTime;

	private float mAlphaChangeTime;

	private int mTweenGroupID;

	public void Init(string msg, Color msgColor, int bgWidth, Color bgColor, int tweenGroupID, string[] showObjNames, string[] hideObjNames, float stayTime, float alhpaChangeTime)
	{
		TextLabel.text = msg;
		TextLabel.color = msgColor;
		mTweenGroupID = tweenGroupID;
		mStayTime = stayTime;
		mAlphaChangeTime = alhpaChangeTime;
		InitBackground(bgWidth, bgColor);
		InitObj(showObjNames, hideObjNames);
		UEUITools.PlayTween(base.gameObject, tweenGroupID);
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
					Transform componentInChildrenByName = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, showObjNames[i]);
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
				Transform componentInChildrenByName2 = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, hideObjNames[j]);
				if (componentInChildrenByName2 != null)
				{
					componentInChildrenByName2.gameObject.SetActive(false);
				}
			}
		}
	}

	public void StartToChange()
	{
		UIChangeAlpha orAddComponent = UEMonoTools.GetOrAddComponent<UIChangeAlpha>(base.gameObject);
		orAddComponent.Reset();
		orAddComponent.target = base.gameObject.transform;
		orAddComponent.totalTime = mAlphaChangeTime;
		orAddComponent.delay = mStayTime;
		orAddComponent.changeDirection = UIChangeBase.ChangeDirection.Reverse;
		orAddComponent.eventReceiver = base.gameObject;
		orAddComponent.callWhenFinished = "OnChangeStoped";
		orAddComponent.StartToChange();
	}

	protected virtual void OnChangeStoped()
	{
		Show(false);
		DlgTip3DMan dlgTip3DMan = base.ParentPanel as DlgTip3DMan;
		if (dlgTip3DMan != null)
		{
			dlgTip3DMan.ReleaseTip(this);
			if (dlgTip3DMan.GetTipCount() <= 0)
			{
				dlgTip3DMan.Show(false);
			}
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
