using UnityEngine;

public abstract class MoveAlongBase : MonoBehaviour
{
	public float Speed = 1f;

	public bool IsLocal = true;

	public bool MoveOnStart = true;

	protected Transform mTarget;

	protected bool mIsMoving;

	protected virtual void Start()
	{
		if (mTarget == null)
		{
			mTarget = base.transform;
		}
		Reset();
		if (MoveOnStart)
		{
			StartMove();
		}
	}

	protected virtual void Update()
	{
		if (mIsMoving)
		{
			ApplyDelta(Time.deltaTime);
		}
	}

	public virtual void StartMove()
	{
		mIsMoving = true;
	}

	public void StopMove()
	{
		mIsMoving = false;
	}

	public virtual void Reset()
	{
	}

	public Vector3 GetPosition()
	{
		if (IsLocal)
		{
			return mTarget.transform.localPosition;
		}
		return mTarget.transform.position;
	}

	public void SetPosition(Vector3 pos)
	{
		if (IsLocal)
		{
			mTarget.transform.localPosition = pos;
		}
		else
		{
			mTarget.transform.position = pos;
		}
	}

	public Quaternion GetRotation()
	{
		if (IsLocal)
		{
			return mTarget.transform.localRotation;
		}
		return mTarget.transform.rotation;
	}

	public void SetRotation(Quaternion rot)
	{
		if (IsLocal)
		{
			mTarget.transform.localRotation = rot;
		}
		else
		{
			mTarget.transform.rotation = rot;
		}
	}

	public virtual float GetSpeed()
	{
		return Speed;
	}

	protected abstract void ApplyDelta(float delta);

	public void Show(bool isShow)
	{
		if (base.gameObject != null)
		{
			base.gameObject.SetActive(isShow);
		}
	}
}
