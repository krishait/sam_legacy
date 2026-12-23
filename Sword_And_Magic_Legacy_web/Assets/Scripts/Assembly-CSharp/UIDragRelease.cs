using UnityEngine;

public class UIDragRelease : MonoBehaviour
{
	public enum Direction
	{
		Up = 0,
		Down = 1,
		Left = 2,
		Right = 3
	}

	public delegate void DelegateDragRelease(Direction dir);

	public DelegateDragRelease _callback;

	public Vector2 minAddDelta = new Vector2(40f, 40f);

	private bool isDragHappen;

	private Vector2 addDelta = new Vector2(0f, 0f);

	private Direction dir;

	public void OnDragArea(Vector2 delta)
	{
		addDelta.x += delta.x;
		addDelta.y += delta.y;
		if (Mathf.Abs(addDelta.x) > Mathf.Abs(addDelta.y))
		{
			if (addDelta.x > minAddDelta.x)
			{
				isDragHappen = true;
				dir = Direction.Right;
			}
			else if (0f - addDelta.x > minAddDelta.x)
			{
				isDragHappen = true;
				dir = Direction.Left;
			}
		}
		else if (addDelta.y > minAddDelta.y)
		{
			isDragHappen = true;
			dir = Direction.Up;
		}
		else if (0f - addDelta.y > minAddDelta.y)
		{
			isDragHappen = true;
			dir = Direction.Down;
		}
	}

	public void OnPressArea(bool isPress)
	{
		if (isPress)
		{
			isDragHappen = false;
			addDelta.x = 0f;
			addDelta.y = 0f;
		}
		else if (isDragHappen && _callback != null)
		{
			_callback(dir);
		}
	}

	private void OnDestroy()
	{
		_callback = null;
	}
}
