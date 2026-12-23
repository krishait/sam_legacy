using UnityEngine;

public class Dlg3DViewPort : DlgChild
{
	public Transform _viewPortTopLeft;

	public Transform _viewPortBottomRight;

	public Transform _modelRoot;

	public override void OnInit()
	{
		base.OnInit();
		InitViewPort();
		_modelRoot = base.transform.Find("ModelRoot");
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		InitViewPort();
	}

	public void InitViewPort()
	{
		if (_viewPortTopLeft == null)
		{
			_viewPortTopLeft = base.transform.Find("ViewPort/TopLeft");
		}
		if (_viewPortBottomRight == null)
		{
			_viewPortBottomRight = base.transform.Find("ViewPort/BottomRight");
		}
		DlgRoot.Instance.Set3DCameraViewPort(_viewPortTopLeft, _viewPortBottomRight);
	}

	public override void ResetLayer()
	{
		SetLayer(DlgCamLayer.UI_3D_Viewport);
	}
}
