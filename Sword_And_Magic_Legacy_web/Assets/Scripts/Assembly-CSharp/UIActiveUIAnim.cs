using UnityEngine;

public class UIActiveUIAnim : FrameAnimationBase
{
	public GameObject[] _animGameObjects;

	private void Start()
	{
		Init(_animGameObjects.Length);
	}

	public override void UpdateFrame(int ainmIndex)
	{
		for (int i = 0; i < _animGameObjects.Length; i++)
		{
			if (_animGameObjects[i] != null)
			{
				_animGameObjects[i].SetActive(false);
			}
		}
		_animGameObjects[ainmIndex].SetActive(true);
	}
}
