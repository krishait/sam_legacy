using UnityEngine;

public class DlgButtonSprite : MonoBehaviour
{
	public UISprite TargetSprite;

	public string SpriteName;

	private string mOrgSpriteName;

	private void Start()
	{
		if (TargetSprite == null)
		{
			TargetSprite = GetComponent<UISprite>();
		}
		if (TargetSprite != null)
		{
			mOrgSpriteName = TargetSprite.spriteName;
		}
	}

	private void OnPress(bool isPressed)
	{
		if (!(TargetSprite == null) && !string.IsNullOrEmpty(SpriteName) && base.enabled)
		{
			TargetSprite.spriteName = ((!isPressed) ? mOrgSpriteName : SpriteName);
		}
	}
}
