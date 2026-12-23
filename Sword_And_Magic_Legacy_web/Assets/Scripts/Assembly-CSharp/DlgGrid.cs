using System.Collections.Generic;
using UnityEngine;

public class DlgGrid : DlgGridBase
{
	public UIWidget.Pivot pivot;

	public float cellWidth = 200f;

	public float cellHeight = 200f;

	public bool keepWithinPanel;

	public bool centerAlign;

	public OnReposition onReposition;

	protected bool mReposition;

	protected UIPanel mPanel;

	protected bool mInitDone;

	protected List<Transform> mChildren = new List<Transform>();

	public bool repositionNow
	{
		set
		{
			if (value)
			{
				mReposition = true;
				base.enabled = true;
			}
		}
	}

	public List<Transform> GetChildList()
	{
		Transform transform = base.transform;
		mChildren.Clear();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (!hideInactive || ((bool)child && child.gameObject.activeSelf))
			{
				mChildren.Add(child);
			}
		}
		return mChildren;
	}

	public Transform GetChild(int index)
	{
		List<Transform> childList = GetChildList();
		return (index >= childList.Count) ? null : childList[index];
	}

	public int GetIndex(Transform trans)
	{
		return GetChildList().IndexOf(trans);
	}

	public void AddChild(Transform trans)
	{
		AddChild(trans, true);
	}

	public void AddChild(Transform trans, bool sort)
	{
		if (trans != null)
		{
			trans.parent = base.transform;
			GetChildList();
			ResetChildPositions();
		}
	}

	public bool RemoveChild(Transform t)
	{
		List<Transform> childList = GetChildList();
		if (childList.Remove(t))
		{
			ResetChildPositions();
			return true;
		}
		return false;
	}

	protected virtual void Init()
	{
		mInitDone = true;
		mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
	}

	protected virtual void Start()
	{
		if (!mInitDone)
		{
			Init();
		}
		base.enabled = false;
	}

	protected virtual void Update()
	{
		Reposition();
		base.enabled = false;
	}

	private void OnValidate()
	{
		if (!Application.isPlaying && NGUITools.GetActive(this))
		{
			Reposition();
		}
	}

	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	public static int SortHorizontal(Transform a, Transform b)
	{
		if (a.localPosition.y <= b.localPosition.y)
		{
			return -1;
		}
		if (a.localPosition.y > b.localPosition.y)
		{
			return 1;
		}
		return 0;
	}

	public static int SortVertical(Transform a, Transform b)
	{
		if (b.localPosition.y <= a.localPosition.y)
		{
			return -1;
		}
		if (b.localPosition.y > a.localPosition.y)
		{
			return 1;
		}
		return 0;
	}

	protected virtual void Sort(List<Transform> list)
	{
	}

	[ContextMenu("Execute")]
	public override void Reposition()
	{
		if (Application.isPlaying && !mInitDone && NGUITools.GetActive(base.gameObject))
		{
			Init();
		}
		List<Transform> childList = GetChildList();
		ResetChildPositions();
		if (keepWithinPanel)
		{
			ConstrainWithinPanel();
		}
		if (onReposition != null)
		{
			onReposition();
		}
	}

	public void ConstrainWithinPanel()
	{
		if (mPanel != null)
		{
			mPanel.ConstrainTargetToBounds(base.transform, true);
			UIScrollView component = mPanel.GetComponent<UIScrollView>();
			if (component != null)
			{
				component.UpdateScrollbars(true);
			}
		}
	}

	public virtual void ResetChildPositions(int firstChildIndex = 0)
	{
		mReposition = false;
		int num = 0;
		int num2 = 0;
		if (maxPerLine != 0 && firstChildIndex != 0)
		{
			num2 = firstChildIndex / maxPerLine;
		}
		int num3 = 0;
		int num4 = 0;
		Transform transform = base.transform;
		int i = 0;
		for (int count = mChildren.Count; i < count; i++)
		{
			Transform transform2 = mChildren[i];
			float z = transform2.localPosition.z;
			Vector2 cellSize = GetCellSize(transform2);
			Vector3 localPosition = ((arrangement != Arrangement.Vertical) ? new Vector3(cellSize.x * (float)num2, (0f - cellSize.y) * (float)num, z) : new Vector3(cellSize.x * (float)num, (0f - cellSize.y) * (float)num2, z));
			if (centerAlign)
			{
				localPosition += CalculatePositionOffset(cellSize, mChildren.Count);
			}
			transform2.localPosition = localPosition;
			num3 = Mathf.Max(num3, num);
			num4 = Mathf.Max(num4, num2);
			if (++num >= maxPerLine && maxPerLine > 0)
			{
				num = 0;
				num2++;
			}
			UpdateItem(transform2, i, false);
		}
		if (pivot == UIWidget.Pivot.TopLeft)
		{
			return;
		}
		Vector2 pivotOffset = NGUIMath.GetPivotOffset(pivot);
		for (int j = 0; j < transform.childCount; j++)
		{
			Transform child = transform.GetChild(j);
			SpringPosition component = child.GetComponent<SpringPosition>();
			float num5;
			float num6;
			if (arrangement == Arrangement.Vertical)
			{
				num5 = Mathf.Lerp(0f, (float)num3 * GetCellWidth(child), pivotOffset.x);
				num6 = Mathf.Lerp((float)(-num4) * GetCellHeight(child), 0f, pivotOffset.y);
			}
			else
			{
				num5 = Mathf.Lerp(0f, (float)num4 * GetCellWidth(child), pivotOffset.x);
				num6 = Mathf.Lerp((float)(-num3) * GetCellHeight(child), 0f, pivotOffset.y);
			}
			if (component != null)
			{
				component.target.x -= num5;
				component.target.y -= num6;
				continue;
			}
			Vector3 localPosition2 = child.localPosition;
			localPosition2.x -= num5;
			localPosition2.y -= num6;
			child.localPosition = localPosition2;
		}
	}

	private Vector3 CalculatePositionOffset(Vector2 cellSize, int cellCount)
	{
		int num = 0;
		int num2 = 0;
		if (arrangement == Arrangement.Vertical)
		{
			num = maxPerLine;
			num2 = cellCount / maxPerLine + ((cellCount % maxPerLine > 0) ? 1 : 0);
		}
		else if (arrangement == Arrangement.Horizontal)
		{
			num = cellCount / maxPerLine + ((cellCount % maxPerLine > 0) ? 1 : 0);
			num2 = maxPerLine;
		}
		return new Vector3
		{
			x = -0.5f * (float)(num - 1) * cellSize.x,
			y = 0.5f * (float)(num2 - 1) * cellSize.y
		};
	}

	public override Vector3 GetNextPos(float z = 0f)
	{
		Vector3 result = Vector3.zero;
		List<Transform> childList = GetChildList();
		int num = 0;
		int num2 = 0;
		int a = 0;
		int a2 = 0;
		Transform transform = base.transform;
		int i = 0;
		for (int count = childList.Count; i < count; i++)
		{
			Vector3 vector = ((arrangement != Arrangement.Vertical) ? new Vector3(GetCellWidth(childList[i]) * (float)num2, (0f - GetCellHeight(childList[i])) * (float)num, z) : new Vector3(GetCellWidth(childList[i]) * (float)num, (0f - GetCellHeight(childList[i])) * (float)num2, z));
			result = vector;
			a = Mathf.Max(a, num);
			a2 = Mathf.Max(a2, num2);
			if (++num >= maxPerLine && maxPerLine > 0)
			{
				num = 0;
				num2++;
			}
		}
		return result;
	}

	private void OnDestroy()
	{
		mChildren = null;
	}

	protected virtual void UpdateItem(Transform item, int index, bool isScroll)
	{
	}

	protected virtual Vector2 GetCellSize(Transform t)
	{
		return new Vector2(cellWidth, cellHeight);
	}

	protected virtual float GetCellHeight(Transform t)
	{
		return cellHeight;
	}

	protected virtual float GetCellWidth(Transform t)
	{
		return cellWidth;
	}
}
