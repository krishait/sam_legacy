using UnityEngine;

public class UIChangeBase : MonoBehaviour
{
	public enum ChangeDirection
	{
		Forward = 0,
		Reverse = 1
	}

	public Transform target;

	public float totalTime = 2f;

	public float delay;

	public ChangeDirection changeDirection = ChangeDirection.Reverse;

	public GameObject eventReceiver;

	public string callWhenFinished;

	private float mStartTime;

	private float mPassTime;

	private bool isChanging;

	private void Awake()
	{
		if (target == null)
		{
			target = base.transform;
		}
	}

	private void Update()
	{
		if (isChanging)
		{
			mPassTime = Time.realtimeSinceStartup - mStartTime;
			float num = Mathf.InverseLerp(0f, totalTime, mPassTime);
			if (changeDirection == ChangeDirection.Reverse)
			{
				num = 1f - num;
			}
			ChangeTarget(num);
			if (mPassTime >= totalTime)
			{
				isChanging = false;
				SendCallback();
			}
		}
	}

	public void StartToChange()
	{
		if (IsInvoking("ToChange"))
		{
			CancelInvoke("ToChange");
		}
		Invoke("ToChange", delay);
	}

	private void ToChange()
	{
		mStartTime = Time.realtimeSinceStartup;
		isChanging = true;
	}

	public virtual void ChangeTarget(float t)
	{
	}

	public void Reset()
	{
		isChanging = false;
		ChangeTarget((changeDirection != ChangeDirection.Forward) ? 1 : 0);
	}

	public void StopToEnd(bool isSendCallback)
	{
		ChangeTarget(1f);
		isChanging = false;
		if (isSendCallback)
		{
			SendCallback();
		}
	}

	public void SendCallback()
	{
		if (eventReceiver != null && !string.IsNullOrEmpty(callWhenFinished))
		{
			eventReceiver.SendMessage(callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
		}
	}
}
