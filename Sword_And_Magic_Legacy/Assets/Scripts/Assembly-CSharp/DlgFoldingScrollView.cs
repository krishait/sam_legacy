using System.Collections;
using UEEngine;
using UnityEngine;

[ExecuteInEditMode]
public class DlgFoldingScrollView : DlgScrollView
{
	public float _foldingTime = 1f;

	public bool _scrollToCellOnExtend = true;

	public Vector2 _foldingCellEndPos;

	public float _endPosR = 2f;

	protected float mLocalExtendSize;

	protected int mCellMaxPerRowExtend;

	public override void OnInit()
	{
		base.OnInit();
		base.NotSelectIfIndexSame = false;
	}

	protected override void ChangeView()
	{
		base.ChangeView();
		ChangeFoldingTime();
	}

	protected virtual void ChangeFoldingTime()
	{
		if (mSourceCell != null)
		{
			DlgFoldingScrollCell dlgFoldingScrollCell = mSourceCell as DlgFoldingScrollCell;
			if (dlgFoldingScrollCell != null)
			{
				dlgFoldingScrollCell.SetFoldingTime(_foldingTime);
			}
		}
	}

	private void CalcuExtendSize()
	{
		if (_sourceCellObj != null)
		{
			if (_direction == ViewDirection.Horizontal)
			{
				mLocalExtendSize = _foldingCellEndPos.x - (_firstCellPos.x + _cellSize.x * 0.5f);
			}
			else
			{
				mLocalExtendSize = _firstCellPos.y - _cellSize.y * 0.5f - _foldingCellEndPos.y;
			}
		}
	}

	protected override void InitSorceCell()
	{
		CalcuExtendSize();
		base.InitSorceCell();
		DlgFoldingScrollCell component = UEMonoTools.GetComponent<DlgFoldingScrollCell>(_sourceCellObj, true);
		if (!(component != null))
		{
			return;
		}
		if (component._tweenTrans == null)
		{
			component._tweenTrans = UEMonoTools.GetComponentInChildrenByName<Transform>(component.gameObject, "Tween", true);
		}
		if (component._tweenTrans != null)
		{
			if (_direction == ViewDirection.Horizontal)
			{
				component._tweenTrans.localScale = new Vector3(0f, 1f, 1f);
			}
			else
			{
				component._tweenTrans.localScale = new Vector3(1f, 0f, 1f);
			}
		}
		component.Init();
	}

	protected override void GetCellPos(out Vector2 cellPosFirst, out Vector2 cellPosLast)
	{
		base.GetCellPos(out cellPosFirst, out cellPosLast);
		if (IsLastCellUnfolding())
		{
			if (_direction == ViewDirection.Horizontal)
			{
				cellPosLast -= new Vector2(mLocalExtendSize * GetLocalToWorldRatio(), 0f);
			}
			else
			{
				cellPosLast += new Vector2(0f, mLocalExtendSize * GetLocalToWorldRatio());
			}
		}
	}

	protected bool IsLastCellUnfolding()
	{
		if (mCellList != null && mCellList.Count > 0)
		{
			DlgFoldingScrollCell dlgFoldingScrollCell = mCellList[mCellList.Count - 1] as DlgFoldingScrollCell;
			if (dlgFoldingScrollCell != null)
			{
				return !dlgFoldingScrollCell.IsFolding;
			}
		}
		return false;
	}

	public bool ExistUnfoldingCell()
	{
		if (mCellList != null)
		{
			for (int i = 0; i < mCellList.Count; i++)
			{
				if (mCellList[i] != null)
				{
					DlgFoldingScrollCell dlgFoldingScrollCell = mCellList[i] as DlgFoldingScrollCell;
					if (dlgFoldingScrollCell != null && !dlgFoldingScrollCell.IsFolding)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public override void SelectAndScrollToCell(int index, bool withAnim = false, bool invokeCallback = true)
	{
		if (mCellList == null || index < 0 || index >= mCellList.Count)
		{
			UELogMan.LogError("_cellList == null || nIndex < 0 || nIndex >= _cellList.Count , index = " + index);
			return;
		}
		SelectCell(index, invokeCallback);
		DelayScrollToCell(index, withAnim);
	}

	public void DelayScrollToCell(int index, bool withAnim = false)
	{
		if (IsShowInHierarchy())
		{
			StartCoroutine(DelayScrollToIndex(index, withAnim, _foldingTime));
		}
	}

	public void NotifyStartExtend(bool isExtend)
	{
		if (IsShowInHierarchy())
		{
			ForbidDrag(true);
			StartCoroutine(DelayFinishExtend(isExtend));
		}
	}

	protected IEnumerator DelayFinishExtend(bool isExtend)
	{
		yield return new WaitForSeconds(_foldingTime);
		OnExtendFinished(isExtend);
		ForbidDrag(false);
	}

	protected IEnumerator DelayScrollToIndex(int index, bool withAnim = false, float delayTime = 0f)
	{
		yield return new WaitForSeconds(delayTime);
		yield return null;
		ScrollToCell(index, withAnim);
	}

	protected override void ChangeCellMaxPerRow()
	{
		base.ChangeCellMaxPerRow();
		if (_direction == ViewDirection.Horizontal)
		{
			if (_viewSize.x - mLocalExtendSize > 0f)
			{
				mCellMaxPerRowExtend = (int)((_viewSize.x - mLocalExtendSize) / _cellSize.x);
			}
		}
		else if (_direction == ViewDirection.Vertical && _viewSize.y - mLocalExtendSize > 0f)
		{
			mCellMaxPerRowExtend = (int)((_viewSize.y - mLocalExtendSize) / _cellSize.y);
		}
	}

	protected override int GetMaxPerRow()
	{
		if (!ExistUnfoldingCell())
		{
			return base.GetMaxPerRow();
		}
		return mCellMaxPerRowExtend;
	}

	protected virtual void OnExtendFinished(bool isExtend)
	{
		for (int i = 0; i < mCellList.Count; i++)
		{
			DlgFoldingScrollCell dlgFoldingScrollCell = mCellList[i] as DlgFoldingScrollCell;
			if (dlgFoldingScrollCell != null)
			{
				dlgFoldingScrollCell.ProcessAllDefaultTween();
			}
		}
	}
}
