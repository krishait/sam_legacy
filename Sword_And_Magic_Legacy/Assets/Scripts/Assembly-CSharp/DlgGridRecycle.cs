using UnityEngine;

public class DlgGridRecycle : DlgGrid
{
	public delegate void OnInitializeItem(GameObject go, int wrapIndex, int realIndex, bool isScroll);

	public bool cullContent = true;

	public int minIndex;

	public int maxIndex;

	public OnInitializeItem onInitializeItem;

	protected Transform mTrans;

	protected UIScrollView mScroll;

	protected bool mHorizontal;

	[ContextMenu("Execute")]
	public override void Reposition()
	{
		SortBasedOnScrollMovement();
		if (mScroll != null)
		{
			mScroll.GetComponent<UIPanel>().onClipMove = OnMove;
		}
	}

	protected virtual void OnMove(UIPanel panel)
	{
		CacheAllChildren();
		WrapContent();
	}

	[ContextMenu("Sort Based on Scroll Movement")]
	public virtual void SortBasedOnScrollMovement()
	{
		if (CacheScrollView())
		{
			CacheAllChildren();
			ResetChildPositions();
		}
	}

	private void CacheAllChildren()
	{
		mChildren.Clear();
		for (int i = 0; i < mTrans.childCount; i++)
		{
			Transform child = mTrans.GetChild(i);
			if (!hideInactive || child.gameObject.activeInHierarchy)
			{
				mChildren.Add(child);
			}
		}
	}

	protected bool CacheScrollView()
	{
		mTrans = base.transform;
		mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
		mScroll = mPanel.GetComponent<UIScrollView>();
		if (mScroll == null)
		{
			return false;
		}
		if (mScroll.movement == UIScrollView.Movement.Horizontal)
		{
			mHorizontal = true;
		}
		else
		{
			if (mScroll.movement != UIScrollView.Movement.Vertical)
			{
				return false;
			}
			mHorizontal = false;
		}
		return true;
	}

	public virtual void WrapContent()
	{
		int num = 1;
		if (maxPerLine != 0)
		{
			num = mChildren.Count / maxPerLine;
			if (mChildren.Count % maxPerLine > 0)
			{
				num++;
			}
		}
		Vector3[] worldCorners = mPanel.worldCorners;
		for (int i = 0; i < 4; i++)
		{
			Vector3 position = worldCorners[i];
			position = mTrans.InverseTransformPoint(position);
			worldCorners[i] = position;
		}
		Vector3 vector = Vector3.Lerp(worldCorners[0], worldCorners[2], 0.5f);
		bool flag = true;
		if (mHorizontal)
		{
			int j = 0;
			for (int count = mChildren.Count; j < count; j++)
			{
				Transform transform = mChildren[j];
				float num2 = GetCellWidth(transform);
				float num3 = num2 * (float)num * 0.5f;
				float num4 = num3 * 2f;
				float num5 = worldCorners[0].x - num2;
				float num6 = worldCorners[2].x + num2;
				float num7 = transform.localPosition.x - vector.x;
				if (num7 < 0f - num3)
				{
					Vector3 localPosition = transform.localPosition;
					localPosition.x += num4;
					num7 = localPosition.x - vector.x;
					int realIndex = GetRealIndex(localPosition, transform);
					if (minIndex == maxIndex || (minIndex <= realIndex && realIndex <= maxIndex))
					{
						transform.localPosition = localPosition;
						UpdateItem(transform, j, true);
					}
					else
					{
						flag = false;
					}
				}
				else if (num7 > num3)
				{
					Vector3 localPosition2 = transform.localPosition;
					localPosition2.x -= num4;
					num7 = localPosition2.x - vector.x;
					int realIndex2 = GetRealIndex(localPosition2, transform);
					if (minIndex == maxIndex || (minIndex <= realIndex2 && realIndex2 <= maxIndex))
					{
						transform.localPosition = localPosition2;
						UpdateItem(transform, j, true);
					}
					else
					{
						flag = false;
					}
				}
				if (cullContent)
				{
					num7 += mPanel.clipOffset.x - mTrans.localPosition.x;
					if (!UICamera.IsPressed(transform.gameObject))
					{
						NGUITools.SetActive(transform.gameObject, num7 > num5 && num7 < num6, false);
					}
				}
			}
		}
		else
		{
			int k = 0;
			for (int count2 = mChildren.Count; k < count2; k++)
			{
				Transform transform2 = mChildren[k];
				float num8 = GetCellHeight(transform2);
				float num9 = num8 * (float)num * 0.5f;
				float num10 = num9 * 2f;
				float num11 = worldCorners[0].y - num8;
				float num12 = worldCorners[2].y + num8;
				float num13 = transform2.localPosition.y - vector.y;
				if (num13 < 0f - num9)
				{
					Vector3 localPosition3 = transform2.localPosition;
					localPosition3.y += num10;
					num13 = localPosition3.y - vector.y;
					int realIndex3 = GetRealIndex(localPosition3, transform2);
					if (minIndex == maxIndex || (minIndex <= realIndex3 && realIndex3 <= maxIndex))
					{
						transform2.localPosition = localPosition3;
						UpdateItem(transform2, k, true);
					}
					else
					{
						flag = false;
					}
				}
				else if (num13 > num9)
				{
					Vector3 localPosition4 = transform2.localPosition;
					localPosition4.y -= num10;
					num13 = localPosition4.y - vector.y;
					int realIndex4 = GetRealIndex(localPosition4, transform2);
					if (minIndex == maxIndex || (minIndex <= realIndex4 && realIndex4 <= maxIndex))
					{
						transform2.localPosition = localPosition4;
						UpdateItem(transform2, k, true);
					}
					else
					{
						flag = false;
					}
				}
				if (cullContent)
				{
					num13 += mPanel.clipOffset.y - mTrans.localPosition.y;
					if (!UICamera.IsPressed(transform2.gameObject))
					{
						NGUITools.SetActive(transform2.gameObject, num13 > num11 && num13 < num12, false);
					}
				}
			}
		}
		mScroll.restrictWithinPanel = !flag;
		mScroll.InvalidateBounds();
	}

	private void OnValidate()
	{
		if (maxIndex < minIndex)
		{
			maxIndex = minIndex;
		}
		if (minIndex > maxIndex)
		{
			maxIndex = minIndex;
		}
	}

	protected override void UpdateItem(Transform item, int index, bool isScroll)
	{
		if (onInitializeItem != null)
		{
			int realIndex = GetRealIndex(item.localPosition, item);
			onInitializeItem(item.gameObject, index, realIndex, isScroll);
		}
	}

	private int GetRealIndex(Vector3 pos, Transform item)
	{
		int num = 0;
		if (mScroll.movement == UIScrollView.Movement.Vertical)
		{
			num = ((!centerAlign) ? Mathf.RoundToInt(pos.y / GetCellHeight(item)) : Mathf.RoundToInt(pos.y / GetCellHeight(item) - (float)(mChildren.Count - 1) / 2f));
			return -(num * maxPerLine - Mathf.RoundToInt(pos.x / GetCellWidth(item)));
		}
		num = ((!centerAlign) ? Mathf.RoundToInt(pos.x / GetCellWidth(item)) : Mathf.RoundToInt(pos.x / GetCellWidth(item) + (float)(mChildren.Count - 1) / 2f));
		return num * maxPerLine - Mathf.RoundToInt(pos.y / GetCellHeight(item));
	}
}
