using UnityEngine;

public class DlgSkillSequenceCell : MonoBehaviour
{
	public enum USE_STATE
	{
		complete = 0,
		isUsing = 1,
		canUse = 2,
		unUse = 3
	}

	public UISprite _finishLine;

	public UISprite _unfinishLine;

	public GameObject _skillGo;

	public GameObject _finishBg;

	public GameObject _unfinishBg;

	public UISprite _porgress;

	public UISprite _unfinishIndexSp;

	public UISprite _finishIndexSp;

	public UIPlayTween _playTween;

	public TweenPosition _hideTweenPostion;

	public GameObject _effectNode;

	public bool isEnd;

	public USE_STATE UseState;

	public float ActiveTime;

	private uint mTempTime;

	private string mEffectPath = "Effect&UI&Prefabs&UI_LianXuJi_Guang";

	private UIEffect mEffect;

	private bool mLoadEffect;

	public void UpdateInfo()
	{
		if (isEnd)
		{
			_finishLine.gameObject.SetActive(false);
			_unfinishLine.gameObject.SetActive(false);
		}
		switch (UseState)
		{
		case USE_STATE.complete:
			_finishBg.SetActive(true);
			_unfinishBg.SetActive(false);
			_porgress.gameObject.SetActive(false);
			_finishIndexSp.gameObject.SetActive(true);
			_unfinishIndexSp.gameObject.SetActive(false);
			if (!isEnd)
			{
				_finishLine.gameObject.SetActive(true);
				_unfinishLine.gameObject.SetActive(false);
			}
			break;
		case USE_STATE.isUsing:
			if (!isEnd)
			{
				_finishLine.gameObject.SetActive(true);
				_unfinishLine.gameObject.SetActive(true);
			}
			_finishIndexSp.gameObject.SetActive(true);
			_unfinishIndexSp.gameObject.SetActive(false);
			_finishBg.SetActive(true);
			_unfinishBg.SetActive(true);
			_porgress.gameObject.SetActive(false);
			break;
		case USE_STATE.canUse:
		{
			if (!isEnd)
			{
				_finishLine.gameObject.SetActive(false);
				_unfinishLine.gameObject.SetActive(true);
			}
			_finishIndexSp.gameObject.SetActive(false);
			_unfinishIndexSp.gameObject.SetActive(true);
			_finishBg.SetActive(false);
			_unfinishBg.SetActive(true);
			_porgress.gameObject.SetActive(false);
			mTempTime = UETimeUtil.GetMilliSecond();
			if (ActiveTime == 0f)
			{
				_porgress.gameObject.SetActive(false);
			}
			else
			{
				_porgress.gameObject.SetActive(true);
			}
			if (mEffect != null || mLoadEffect || !(_effectNode != null))
			{
				break;
			}
			int childCount = _effectNode.transform.childCount;
			for (int num = childCount - 1; num >= 0; num--)
			{
				Transform child = _effectNode.transform.GetChild(num);
				if (child != null)
				{
					child.parent = null;
					UEMonoTools.Destroy(child.gameObject);
				}
			}
			mLoadEffect = true;
			UEGlobal.AddUIEffect(mEffectPath, _effectNode.transform, AddUIEffectHandler);
			break;
		}
		case USE_STATE.unUse:
			if (!isEnd)
			{
				_finishLine.gameObject.SetActive(false);
				_unfinishLine.gameObject.SetActive(true);
			}
			_finishIndexSp.gameObject.SetActive(false);
			_unfinishIndexSp.gameObject.SetActive(true);
			_finishBg.SetActive(false);
			_unfinishBg.SetActive(true);
			_porgress.gameObject.SetActive(false);
			break;
		}
		if (UseState != USE_STATE.canUse)
		{
			mLoadEffect = false;
			if (mEffect != null)
			{
				mEffect.Destory();
				mEffect = null;
			}
		}
		UIWidget component = GetComponent<UIWidget>();
		if (component != null)
		{
			component.alpha = 1f;
		}
	}

	private void AddUIEffectHandler(UIEffect effect)
	{
		mEffect = effect;
	}

	public void PlayTween()
	{
		if (UseState == USE_STATE.isUsing)
		{
			_playTween.resetOnPlay = true;
			_playTween.Play(true);
		}
	}

	protected void Update()
	{
		if (UseState != USE_STATE.canUse || ActiveTime == 0f)
		{
			return;
		}
		float num = (float)(UETimeUtil.GetMilliSecond() - mTempTime) / 1000f;
		if (num > ActiveTime)
		{
			DlgSkillSequence dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillSequence>();
			if (dialog != null)
			{
				dialog.playToHide();
				ActiveTime = 0f;
			}
		}
		else
		{
			_porgress.fillAmount = 1f - num / ActiveTime;
		}
	}

	public void HideLine()
	{
		_finishLine.gameObject.SetActive(false);
		_unfinishLine.gameObject.SetActive(false);
	}

	public void clear()
	{
		mLoadEffect = false;
		if (mEffect != null)
		{
			mEffect.Destory();
			mEffect = null;
		}
		_playTween.StopAll();
	}
}
