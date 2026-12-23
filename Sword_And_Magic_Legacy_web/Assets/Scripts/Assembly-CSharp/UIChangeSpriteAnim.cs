using UEEngine;

public class UIChangeSpriteAnim : FrameAnimationBase
{
	public UISprite _animSprite;

	public string[] _animSpriteNames;

	private void Start()
	{
		if (_animSprite == null)
		{
			_animSprite = base.gameObject.GetComponent<UISprite>();
		}
		Reset();
	}

	public void Reset()
	{
		Init(_animSpriteNames.Length);
	}

	public override void UpdateFrame(int ainmIndex)
	{
		if (ainmIndex >= 0 && ainmIndex < _animSpriteNames.Length)
		{
			_animSprite.spriteName = _animSpriteNames[ainmIndex];
			return;
		}
		UELogMan.LogError("ainmIndex == " + ainmIndex + "," + CommonUtility.ConvertListToString(_animSpriteNames));
	}
}
