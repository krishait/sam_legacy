using UnityEngine;

public class UIDragReleaseArea : MonoBehaviour
{
	public UIDragRelease _dragRelase;

	private void Start()
	{
		if (_dragRelase == null)
		{
			_dragRelase = NGUITools.FindInParents<UIDragRelease>(base.gameObject);
		}
	}

	private void OnDrag(Vector2 delta)
	{
		if (_dragRelase != null)
		{
			_dragRelase.OnDragArea(delta);
		}
	}

	private void OnPress(bool isPress)
	{
		if (_dragRelase != null)
		{
			_dragRelase.OnPressArea(isPress);
		}
	}
}
