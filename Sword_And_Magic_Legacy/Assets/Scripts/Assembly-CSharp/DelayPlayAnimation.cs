using System.Collections.Generic;
using UnityEngine;

public class DelayPlayAnimation : MonoBehaviour
{
	public float _delayTime;

	public bool _includeChildren;

	private List<Animation> _animation;

	private List<Animator> _animator;

	private float _startTime;

	private bool _isPlayed;

	private void OnEnable()
	{
		_isPlayed = false;
		DelayAnimation();
	}

	private void DelayAnimation()
	{
		if (_includeChildren)
		{
			_animation = new List<Animation>(base.gameObject.GetComponentsInChildren<Animation>());
			_animator = new List<Animator>(base.gameObject.GetComponentsInChildren<Animator>());
		}
		else
		{
			_animation = new List<Animation>();
			_animation.Add(GetComponent<Animation>());
			_animator = new List<Animator>();
			_animator.Add(base.gameObject.GetComponent<Animator>());
		}
		if (_animation != null && _animation.Count > 0)
		{
			for (int i = 0; i < _animation.Count; i++)
			{
				Animation animation = _animation[i];
				if (animation != null)
				{
					animation.enabled = false;
				}
			}
		}
		if (_animator != null && _animator.Count > 0)
		{
			for (int j = 0; j < _animator.Count; j++)
			{
				Animator animator = _animator[j];
				if (animator != null)
				{
					animator.enabled = false;
				}
			}
		}
		_startTime = Time.time;
	}

	private void Update()
	{
		if (_isPlayed || !(Time.time - _startTime >= _delayTime))
		{
			return;
		}
		if (_animation != null && _animation.Count > 0)
		{
			for (int i = 0; i < _animation.Count; i++)
			{
				Animation animation = _animation[i];
				if (animation != null)
				{
					animation.enabled = true;
				}
			}
		}
		if (_animator != null && _animator.Count > 0)
		{
			for (int j = 0; j < _animator.Count; j++)
			{
				Animator animator = _animator[j];
				if (animator != null)
				{
					animator.enabled = true;
				}
			}
		}
		_isPlayed = true;
	}
}
