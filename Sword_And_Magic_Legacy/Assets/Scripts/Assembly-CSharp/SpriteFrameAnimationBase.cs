using UEEngine;
using UnityEngine;

public abstract class SpriteFrameAnimationBase : MonoBehaviour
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

	public bool _isDelay;

	public float _aniDelayTime;

	private int _ainmIndex;

	private float _passTime;

	private int _animFrameCount = -1;

	private State _state;

	private bool _isPlayingForward;

	private float _aniStartTime;

	private void OnEnable()
	{
		_ainmIndex = 0;
		_aniStartTime = Time.time;
		if (_isDelay)
		{
			GetComponent<Renderer>().enabled = false;
		}
	}

	private void Update()
	{
		if (_isDelay)
		{
			if (!(Time.time - _aniStartTime >= _aniDelayTime))
			{
				return;
			}
			GetComponent<Renderer>().enabled = true;
			_isDelay = false;
		}
		State state = _state;
		if (state != State.Stoped && state == State.Playing)
		{
			UpdateAnim();
		}
	}

	protected void Init(int animFrameCount)
	{
		_animFrameCount = animFrameCount;
		if (playAutomatically)
		{
			_state = State.Playing;
		}
		else
		{
			_state = State.Stoped;
		}
		UpdateFrame(0);
	}

	public abstract void UpdateFrame(int ainmIndex);

	private void UpdateAnim()
	{
		if (_animFrameCount < 0)
		{
			UELogMan.LogError("Method Init() hasn't called !");
			return;
		}
		_passTime += Time.deltaTime;
		if (_passTime > _ainmDeltaTime)
		{
			_passTime = 0f;
			if (UpdateFrameIndex() && _ainmIndex >= 0 && _ainmIndex < _animFrameCount)
			{
				UpdateFrame(_ainmIndex);
			}
		}
	}

	private bool UpdateFrameIndex()
	{
		switch (_style)
		{
		case Style.Loop:
			_ainmIndex = (_ainmIndex + 1) % _animFrameCount;
			break;
		case Style.Once:
			_ainmIndex++;
			if (_ainmIndex >= _animFrameCount)
			{
				return false;
			}
			break;
		case Style.PingPong:
			if (_isPlayingForward)
			{
				_ainmIndex++;
				if (_ainmIndex >= _animFrameCount)
				{
					_isPlayingForward = false;
					_ainmIndex -= 2;
					return false;
				}
			}
			else
			{
				_ainmIndex--;
				if (_ainmIndex < 0)
				{
					_isPlayingForward = true;
					_ainmIndex += 2;
					return false;
				}
			}
			break;
		}
		return true;
	}

	public void Play()
	{
		_ainmIndex = -1;
		_isPlayingForward = true;
		_state = State.Playing;
	}

	public void Stop()
	{
		_state = State.Stoped;
	}
}
