using System.Collections.Generic;
using UnityEngine;

public class DlgAutoContainer : DlgObject
{
	public GameObject[] Childs;

	public float Width;

	private List<GameObject> mShowChilds = new List<GameObject>();

	private List<Bounds> mBounds = new List<Bounds>();

	public void ResetPostion()
	{
		if (Childs == null)
		{
			return;
		}
		mShowChilds.Clear();
		mBounds.Clear();
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < Childs.Length; i++)
		{
			if (Childs[i] != null && Childs[i].activeInHierarchy)
			{
				mShowChilds.Add(Childs[i]);
				Bounds item = NGUIMath.CalculateRelativeWidgetBounds(Childs[i].transform, Childs[i].transform);
				mBounds.Add(item);
				num2 += item.size.x;
			}
		}
		if (mShowChilds.Count > 1)
		{
			num = (Width - num2) / (float)(mShowChilds.Count - 1);
		}
		float num3 = 0f;
		for (int j = 0; j < mShowChilds.Count; j++)
		{
			Vector3 localPosition = mShowChilds[j].transform.localPosition;
			localPosition.x = num3 + mBounds[j].extents.x - mBounds[j].center.x - Width / 2f;
			mShowChilds[j].transform.localPosition = localPosition;
			num3 += num + mBounds[j].size.x;
		}
	}
}
