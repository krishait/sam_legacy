using UnityEngine;

public class DlgQTEBtn : DlgChild
{
	public DlgButton _btn;

	public UISprite _timeSprite;

	public Transform _effectNode;

	private int _dimensionSize;

	private DelegateWithOneQTEBtn _callBack;

	public void Init(DlgPanel parentPane, DelegateWithOneQTEBtn callBack)
	{
		Init(parentPane);
		_callBack = callBack;
		_dimensionSize = _timeSprite.width;
		_btn.SetOnClickCallback(OnClickCallBack);
	}

	public void SetScale(float scale)
	{
		int num = (int)((float)_dimensionSize * scale);
		_timeSprite.SetDimensions(num, num);
	}

	private void OnClickCallBack()
	{
		if (_callBack != null)
		{
			_callBack(this);
		}
	}
}
