using UnityEngine;

public abstract class FrameAnimationBase : MonoBehaviour
{
	public enum State
	{
		Playing = 0,
		Stoped = 1
	}

	public enum Style
	{
		Once = 0,
		Loop = 1,
		PingPong = 2
	}

	public Style _style = Style.Loop;

	public bool playAutomatically = true;

	public float _ainmDeltaTime = 0.5f;

	private int mAnimIndex;

	private float mPassTime;

	private int mAnimFrameCount = -1;

	private State mState;

	private bool mIsPlayingForward;

	protected void OnEnable()
	{
		mAnimIndex = -1;
	}

	protected void Update()
	{
		State state = mState;
		if (state != State.Stoped && state == State.Playing)
		{
			UpdateAnim();
		}
	}

	protected void Init(int animFrameCount)
	{
		mAnimFrameCount = animFrameCount;
		if (playAutomatically)
		{
			mState = State.Playing;
		}
		else
		{
			mState = State.Stoped;
		}
	}

	public abstract void UpdateFrame(int ainmIndex);

	protected void UpdateAnim()
	{
		if (mAnimFrameCount < 0)
		{
			Debug.LogError("Method Init() hasn't called !");
			return;
		}
		mPassTime += Time.deltaTime;
		if (mPassTime > _ainmDeltaTime)
		{
			mPassTime = 0f;
			if (UpdateFrameIndex() && mAnimIndex >= 0 && mAnimIndex < mAnimFrameCount)
			{
				UpdateFrame(mAnimIndex);
			}
		}
	}

	protected bool UpdateFrameIndex()
	{
		switch (_style)
		{
		case Style.Loop:
			mAnimIndex = (mAnimIndex + 1) % mAnimFrameCount;
			break;
		case Style.Once:
			mAnimIndex++;
			if (mAnimIndex >= mAnimFrameCount)
			{
				return false;
			}
			break;
		case Style.PingPong:
			if (mIsPlayingForward)
			{
				mAnimIndex++;
				if (mAnimIndex >= mAnimFrameCount)
				{
					mIsPlayingForward = false;
					mAnimIndex -= 2;
					return false;
				}
			}
			else
			{
				mAnimIndex--;
				if (mAnimIndex < 0)
				{
					mIsPlayingForward = true;
					mAnimIndex += 2;
					return false;
				}
			}
			break;
		}
		return true;
	}

	public void Play()
	{
		mAnimIndex = -1;
		mIsPlayingForward = true;
		mState = State.Playing;
	}

	public void Stop()
	{
		mState = State.Stoped;
	}
}
