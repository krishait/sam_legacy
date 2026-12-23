using System.Collections.Generic;
using UnityEngine;

public class DlgGridFitContent : DlgGridBase
{
	public enum Direction
	{
		DownOrRight = 0,
		UpOrLeft = 1
	}

	public bool keepWithinPanel;

	public Vector2 padding = Vector2.zero;

	public bool useCache;

	public bool considerChildren = true;

	public OnReposition onReposition;

	protected UIPanel mPanel;

	protected bool mInitDone;

	protected bool mReposition;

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

	public List<Transform> children
	{
		get
		{
			if (mChildren.Count == 0)
			{
				Transform transform = base.transform;
				mChildren.Clear();
				for (int i = 0; i < transform.childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if ((bool)child && (bool)child.gameObject && (!hideInactive || NGUITools.GetActive(child.gameObject)))
					{
						mChildren.Add(child);
					}
				}
			}
			return mChildren;
		}
	}

	private int SortByIndex(DlgCellBase cell1, DlgCellBase cell2)
	{
		if (cell1.Index > cell2.Index)
		{
			return 1;
		}
		if (cell1.Index == cell2.Index)
		{
			return 0;
		}
		return -1;
	}

	protected virtual void Sort(List<Transform> list)
	{
		list.Sort(UIGrid.SortByName);
	}

	protected void RepositionVariableSize(List<Transform> children)
	{
		if (arrangement == Arrangement.Vertical)
		{
			int num = ((maxPerLine <= 0) ? 1 : (children.Count / maxPerLine + 1));
			int num2 = ((maxPerLine <= 0) ? children.Count : maxPerLine);
			Bounds[,] array = new Bounds[num, num2];
			Bounds[] array2 = new Bounds[num2];
			Bounds[] array3 = new Bounds[num];
			int num3 = 0;
			int num4 = 0;
			int i = 0;
			for (int count = children.Count; i < count; i++)
			{
				Transform transform = children[i];
				Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(transform, transform, !hideInactive, considerChildren, useCache);
				Vector3 localScale = transform.localScale;
				bounds.min = Vector3.Scale(bounds.min, localScale);
				bounds.max = Vector3.Scale(bounds.max, localScale);
				array[num4, num3] = bounds;
				array2[num3].Encapsulate(bounds);
				array3[num4].Encapsulate(bounds);
				if (++num3 >= maxPerLine && maxPerLine > 0)
				{
					num3 = 0;
					num4++;
				}
			}
			num3 = 0;
			num4 = 0;
			float num5 = 0f;
			float num6 = 0f;
			if (array2.Length != 0)
			{
				num5 -= array2[0].extents.x + array2[0].center.x;
				num6 -= array2[0].extents.y + array2[0].center.y;
			}
			int j = 0;
			for (int count2 = children.Count; j < count2; j++)
			{
				Transform transform2 = children[j];
				Bounds bounds2 = array[num4, num3];
				Bounds bounds3 = array2[num3];
				Bounds bounds4 = array3[num4];
				Vector3 localPosition = transform2.localPosition;
				localPosition.x = num5 + bounds2.extents.x - bounds2.center.x;
				localPosition.x += bounds2.min.x - bounds3.min.x + padding.x;
				localPosition.y = 0f - num6 - bounds2.extents.y - bounds2.center.y;
				localPosition.y += (bounds2.max.y - bounds2.min.y - bounds4.max.y + bounds4.min.y) * 0.5f - padding.y;
				num5 += bounds3.max.x - bounds3.min.x + padding.x * 2f;
				transform2.localPosition = localPosition;
				if (++num3 >= maxPerLine && maxPerLine > 0)
				{
					num3 = 0;
					num4++;
					num5 = 0f;
					num6 += bounds4.size.y + padding.y * 2f;
					if (array2.Length != 0)
					{
						num5 -= array2[0].extents.x + array2[0].center.x;
					}
				}
			}
			return;
		}
		int num7 = ((maxPerLine <= 0) ? 1 : (children.Count / maxPerLine + 1));
		int num8 = ((maxPerLine <= 0) ? children.Count : maxPerLine);
		Bounds[,] array4 = new Bounds[num8, num7];
		Bounds[] array5 = new Bounds[num7];
		Bounds[] array6 = new Bounds[num8];
		int num9 = 0;
		int num10 = 0;
		int k = 0;
		for (int count3 = children.Count; k < count3; k++)
		{
			Transform transform3 = children[k];
			Bounds bounds5 = NGUIMath.CalculateRelativeWidgetBounds(transform3, transform3, !hideInactive, considerChildren, useCache);
			Vector3 localScale2 = transform3.localScale;
			bounds5.min = Vector3.Scale(bounds5.min, localScale2);
			bounds5.max = Vector3.Scale(bounds5.max, localScale2);
			array4[num10, num9] = bounds5;
			array5[num9].Encapsulate(bounds5);
			array6[num10].Encapsulate(bounds5);
			if (++num10 >= maxPerLine && maxPerLine > 0)
			{
				num10 = 0;
				num9++;
			}
		}
		num9 = 0;
		num10 = 0;
		float num11 = 0f;
		float num12 = 0f;
		if (array5.Length != 0)
		{
			num12 += array5[0].extents.y + array5[0].center.y;
			num11 -= array5[0].extents.x - array5[0].center.x;
		}
		int l = 0;
		for (int count4 = children.Count; l < count4; l++)
		{
			Transform transform4 = children[l];
			Bounds bounds6 = array4[num10, num9];
			Bounds bounds7 = array5[num9];
			Bounds bounds8 = array6[num10];
			Vector3 localPosition2 = transform4.localPosition;
			localPosition2.y = num12 - bounds6.extents.y + bounds6.center.y;
			localPosition2.y -= bounds6.min.y - bounds8.min.y + padding.y;
			localPosition2.x = num11 + bounds6.extents.x - bounds6.center.x;
			localPosition2.x -= (bounds6.max.x - bounds6.min.x - bounds7.max.x + bounds7.min.x) * 0.5f - padding.x;
			num12 -= bounds8.max.y - bounds8.min.y + padding.y * 2f;
			transform4.localPosition = localPosition2;
			if (++num10 >= maxPerLine && maxPerLine > 0)
			{
				num10 = 0;
				num9++;
				num12 = 0f;
				num11 += bounds7.size.x + padding.x * 2f;
				if (array5.Length != 0)
				{
					num12 += array5[0].extents.y + array5[0].center.y;
				}
			}
		}
	}

	[ContextMenu("Execute")]
	public override void Reposition()
	{
		if (Application.isPlaying && !mInitDone && NGUITools.GetActive(this))
		{
			mReposition = true;
			return;
		}
		if (!mInitDone)
		{
			Init();
		}
		mReposition = false;
		Transform target = base.transform;
		mChildren.Clear();
		List<Transform> list = children;
		if (list.Count > 0)
		{
			RepositionVariableSize(list);
		}
		if (keepWithinPanel && mPanel != null)
		{
			mPanel.ConstrainTargetToBounds(target, true);
			UIScrollView component = mPanel.GetComponent<UIScrollView>();
			if (component != null)
			{
				component.UpdateScrollbars(true);
			}
		}
		if (onReposition != null)
		{
			onReposition();
		}
	}

	protected virtual void Start()
	{
		Init();
		Reposition();
		base.enabled = false;
	}

	protected virtual void Init()
	{
		mInitDone = true;
		mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
	}

	protected virtual void LateUpdate()
	{
		if (mReposition)
		{
			Reposition();
		}
		base.enabled = false;
	}

	private void OnDestroy()
	{
		mChildren = null;
	}
}
