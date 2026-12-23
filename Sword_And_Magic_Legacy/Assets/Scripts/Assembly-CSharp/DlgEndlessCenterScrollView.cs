using UEEngine;
using UnityEngine;

public class DlgEndlessCenterScrollView : DlgEndlessScrollView
{
	public Transform CenterTarget;

	public override void RecenterCell()
	{
		if (mCenterOnPosition != null && CenterTarget != null)
		{
			int closestToPos = mCenterOnPosition.GetClosestToPos(CenterTarget.position);
			SelectCell(closestToPos);
		}
	}

	public override void ScrollToCell(int index, bool withAnim = false)
	{
		if (mCenterOnPosition != null && CenterTarget != null)
		{
			mCenterOnPosition.springStrength = ((!withAnim) ? 200000f : _scrollSpeed);
			mCenterOnPosition.CenterOn(mCellList[index].transform, CenterTarget.position);
		}
	}

	public override void SelectCell(int index, bool invokeCallback = true)
	{
		base.SelectCell(index, invokeCallback);
		ScrollToCell(index, true);
	}

	protected override bool CheckResourceReference()
	{
		if (CenterTarget == null)
		{
			UELogMan.LogError("CenterTarget == null");
			return false;
		}
		return base.CheckResourceReference();
	}

	protected override void ChangeView()
	{
		base.ChangeView();
		_autoAlign = true;
	}
}
