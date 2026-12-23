using System;
using UnityEngine;

public class DlgButtonScale : MonoBehaviour
{
	[Serializable]
	public class Process
	{
		public float toScale;

		public float time;
	}

	public Transform tweenTarget;

	public Process[] processes;

	private Vector3 mScale;

	private bool mStarted;

	private TweenScale tweenScale;

	private int _curIndex;

	private bool _isStop;

	private Vector3 _oriScale;

	private void Start()
	{
		if (!mStarted)
		{
			mStarted = true;
			if (tweenTarget == null)
			{
				tweenTarget = base.transform;
			}
			mScale = tweenTarget.localScale;
		}
		_oriScale = tweenTarget.localScale;
	}

	private void OnDisable()
	{
		if (mStarted && tweenTarget != null)
		{
			TweenScale component = tweenTarget.GetComponent<TweenScale>();
			if (component != null)
			{
				component.value = mScale;
				component.enabled = false;
			}
		}
	}

	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			if (!mStarted)
			{
				Start();
			}
			if (isPressed)
			{
				StatAnim();
			}
			else
			{
				EndAnim();
			}
		}
	}

	public void StatAnim()
	{
		_isStop = false;
		if (processes != null && processes.Length > 0)
		{
			_curIndex = 0;
			PlayProcess(_curIndex);
		}
	}

	public void EndAnim()
	{
		_isStop = true;
		tweenTarget.localScale = _oriScale;
		if (tweenScale != null)
		{
			tweenScale.enabled = false;
		}
		_curIndex = -1;
	}

	private void PlayProcess(int index)
	{
		if (!_isStop && index < processes.Length)
		{
			PlayProcess(processes[index]);
		}
	}

	private void PlayProcess(Process process)
	{
		SetScaleAnim(tweenTarget.gameObject, process.toScale, process.time);
	}

	public void SetScaleAnim(GameObject go, float toScale, float playTime)
	{
		tweenScale = UEMonoTools.GetOrAddComponent<TweenScale>(go);
		tweenScale.tweenGroup = -1;
		tweenScale.enabled = true;
		tweenScale.method = UITweener.Method.EaseOut;
		tweenScale.from = go.transform.localScale;
		tweenScale.to = _oriScale * toScale;
		tweenScale.delay = 0f;
		tweenScale.duration = playTime;
		tweenScale.eventReceiver = base.gameObject;
		tweenScale.SetOnFinished(PlayNext);
		tweenScale.ResetToBeginning();
		tweenScale.PlayForward();
	}

	public void PlayNext()
	{
		_curIndex++;
		PlayProcess(_curIndex);
	}
}
