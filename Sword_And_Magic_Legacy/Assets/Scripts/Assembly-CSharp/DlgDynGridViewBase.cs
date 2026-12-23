using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

[ExecuteInEditMode]
public class DlgDynGridViewBase : DlgGridViewBase
{
	public enum ViewDirection
	{
		Horizontal = 0,
		Vertical = 1
	}

	public DlgGridBase _uiGridBase;

	public GameObject _viewParent;

	public GameObject _sourceCellObj;

	public ViewDirection _direction;

	public int _rowCount = 1;

	public Vector2 _firstCellPos;

	public bool UseResPool;

	public int ResPoolInitCount = 10;

	protected UIResPool mResPool;

	protected GameObject mResPoolParent;

	protected DlgGridCell mSourceCell;

	protected DelegateCellEvent mCreateCellCallback;

	protected UITweener[] mSourceCellTweens;

	protected bool mIsCalledUpdateWhenInactive;

	protected Action mOnUpdateViewCallback;

	protected bool mIsUpdateOnly;

	public bool _showCellRange = true;

	public float _cellCenterSize = 2f;

	public int _testCellCount = 10;

	public bool _add;

	public bool _remove;

	public int _removeIndex;

	public virtual void Init(int cellCount, DelegateCellEvent createCellCallback, DelegateCellEvent selectCellCallback = null)
	{
		base.CurSelectlIndex = -1;
		mIsCalledUpdateWhenInactive = false;
		mIsUpdateOnly = false;
		if (CheckResourceReference())
		{
			InitCellList();
			SetCellCount(cellCount);
			mCreateCellCallback = createCellCallback;
			mSelectCellCallback = selectCellCallback;
			InitSorceCell();
			InitResPool();
			ChangeView();
			Init();
		}
	}

	public void SetOnUpdateViewCallback(Action onUpdateViewCallback)
	{
		mOnUpdateViewCallback = onUpdateViewCallback;
	}

	protected virtual void InitCellList()
	{
		if (mCellList == null)
		{
			mCellList = new List<DlgGridCell>();
		}
	}

	protected void InitResPool()
	{
		if (UseResPool && mSourceCell != null && base.transform.parent != null && mResPool == null)
		{
			if (mResPoolParent == null)
			{
				mResPoolParent = UEMonoTools.NewGameObject("ResPool");
				mResPoolParent.SetActive(false);
				UEMonoTools.SetChildIdentity(base.gameObject, mResPoolParent);
			}
			mResPool = new UIResPool(mResPoolParent, mSourceCell.gameObject, ResPoolInitCount);
		}
	}

	protected virtual void InitSorceCell()
	{
		mSourceCellTweens = UEMonoTools.GetComponentsInChildren<UITweener>(_sourceCellObj, true);
		_sourceCellObj.transform.parent = _viewParent.transform;
		_sourceCellObj.gameObject.SetActive(false);
	}

	public virtual void Clear()
	{
		if (mCellList != null)
		{
			for (int i = 0; i < mCellList.Count; i++)
			{
				DestroyCell(mCellList[i]);
			}
			mCellList.Clear();
		}
	}

	public override void UpdateView(int defaultSelectedIndex = -1)
	{
		mIsUpdateOnly = false;
		_UpdataView(defaultSelectedIndex);
	}

	public void UpdateViewOnly(int defaultSelectedIndex = -1)
	{
		mIsUpdateOnly = true;
		_UpdataView(defaultSelectedIndex);
	}

	protected void _UpdataView(int defaultSelectedIndex)
	{
		mDefaultSelectedIndex = defaultSelectedIndex;
		if (IsShowInHierarchy())
		{
			_UpdateView();
		}
		else
		{
			mIsCalledUpdateWhenInactive = true;
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (mIsCalledUpdateWhenInactive)
		{
			_UpdateView();
		}
	}

	protected virtual int GetCreateCellCount()
	{
		return mCellCount;
	}

	protected void _UpdateView()
	{
		if (mCellList == null)
		{
			UELogMan.LogError("_UpdateView error : mCellList == null");
			return;
		}
		mIsCalledUpdateWhenInactive = false;
		if (GetCreateCellCount() <= mCellList.Count)
		{
			for (int num = mCellList.Count - 1; num >= GetCreateCellCount(); num--)
			{
				DestroyCell(mCellList[num]);
				mCellList.RemoveAt(num);
			}
		}
		else
		{
			for (int i = mCellList.Count; i < GetCreateCellCount(); i++)
			{
				DlgGridCell item = CreateChild(i);
				mCellList.Add(item);
			}
		}
		if (GetCreateCellCount() != mCellList.Count)
		{
			UELogMan.LogError("_cellCount != _cellList.Count");
			return;
		}
		for (int j = 0; j < mCellList.Count; j++)
		{
			if (mCellList[j] != null)
			{
				if (!mIsUpdateOnly)
				{
					mCellList[j].SetLocalPos(Vector3.zero);
				}
				InitCell(j, j, false);
			}
		}
		if (!mIsUpdateOnly)
		{
			Reposition();
		}
		for (int k = 0; k < mCellList.Count; k++)
		{
			DlgGridCell dlgGridCell = mCellList[k];
			if (dlgGridCell != null)
			{
				dlgGridCell.Init();
				if (!mIsUpdateOnly)
				{
					dlgGridCell.ProcessAllDefaultTween();
				}
			}
		}
		if (!mIsUpdateOnly)
		{
			SetToPos(0f);
		}
		if (mDefaultSelectedIndex >= 0)
		{
			SelectCell(mDefaultSelectedIndex);
		}
		if (mOnUpdateViewCallback != null)
		{
			mOnUpdateViewCallback();
		}
		OnUpdateView();
	}

	protected virtual void InitCell(int index, int realIndex, bool checkCurSelect)
	{
		if (mCellList != null && index >= 0 && index < mCellList.Count && _sourceCellObj != null)
		{
			mCellList[index].Show(true);
			mCellList[index].name = GetCellObjName(index, realIndex);
			mCellList[index].Index = realIndex;
			mCellList[index].ParentView = this;
			if (mCreateCellCallback != null)
			{
				mCreateCellCallback(mCellList[index], realIndex);
			}
			mCellList[index].Init();
			if (checkCurSelect)
			{
				mCellList[index].Selected = base.CurSelectlIndex == realIndex;
			}
		}
	}

	protected virtual string GetCellObjName(int index, int realIndex)
	{
		if (_sourceCellObj != null)
		{
			return realIndex + "_" + _sourceCellObj.gameObject.name;
		}
		return null;
	}

	public override void SelectCell(int index, bool invokeCallback = true)
	{
		if (mIsCalledUpdateWhenInactive)
		{
			mDefaultSelectedIndex = index;
		}
		else
		{
			base.SelectCell(index, invokeCallback);
		}
	}

	protected override void OnUpdateView()
	{
		if (!mIsUpdateOnly)
		{
			base.OnUpdateView();
		}
	}

	protected void DestroyCell(DlgGridCell cell)
	{
		if (!(cell != null))
		{
			return;
		}
		if (UseResPool)
		{
			if (mResPool != null)
			{
				mResPool.ReleaseRes(cell.gameObject);
			}
		}
		else
		{
			cell.transform.parent = base.transform.parent;
			cell.Hide();
			UEMonoTools.Destroy(cell.gameObject);
		}
	}

	protected DlgGridCell CreateChild(int index)
	{
		if (_uiGridBase != null && _sourceCellObj != null)
		{
			GameObject gameObject = null;
			if (UseResPool)
			{
				if (mResPool != null)
				{
					gameObject = mResPool.GetRes();
					UEMonoTools.SetChildIdentity(_uiGridBase.gameObject, gameObject);
				}
			}
			else
			{
				gameObject = UEMonoTools.CreateChild(_uiGridBase.gameObject, _sourceCellObj.gameObject);
			}
			if (gameObject != null)
			{
				return gameObject.GetComponent<DlgGridCell>();
			}
		}
		return null;
	}

	protected virtual DlgGridCell AddCell(int index)
	{
		if (mCellList == null)
		{
			return null;
		}
		DlgGridCell dlgGridCell = CreateChild(index);
		mCellList.Add(dlgGridCell);
		InitCell(index, index, false);
		return dlgGridCell;
	}

	public virtual DlgGridCell AddCell()
	{
		if (mCellList == null)
		{
			return null;
		}
		DlgGridCell result = AddCell(mCellCount);
		mCellCount = mCellList.Count;
		Reposition();
		if (mCellCount == 1)
		{
			SetToPos(0f);
		}
		return result;
	}

	public virtual void RemoveCell(int index)
	{
		if (mCellList != null && index >= 0 && index < mCellList.Count)
		{
			DlgGridCell dlgGridCell = mCellList[index];
			if (dlgGridCell != null)
			{
				DestroyCell(dlgGridCell);
			}
			mCellList.RemoveAt(index);
			mCellCount = mCellList.Count;
			Reposition();
			if (mCellList.Count > 0 && base.CurSelectlIndex >= 0)
			{
				SelectCell(0);
			}
		}
	}

	public virtual void RemoveCell(DlgGridCell cell)
	{
		if (mCellList == null)
		{
			return;
		}
		for (int i = 0; i < mCellList.Count; i++)
		{
			if (mCellList[i] == cell)
			{
				DestroyCell(cell);
				mCellList.Remove(mCellList[i]);
				mCellCount = mCellList.Count;
				Reposition();
				if (mCellList.Count > 0 && base.CurSelectlIndex >= 0)
				{
					SelectCell(0);
				}
			}
		}
	}

	public virtual void Reposition()
	{
		if (_uiGridBase != null)
		{
			_uiGridBase.Reposition();
		}
	}

	protected virtual void SetToPos(float pos)
	{
	}

	protected override void ChangeView()
	{
		ChangeDirection();
		ChangeCellCount();
		ChangeCellContainer();
		ChangeCell();
	}

	protected virtual void ChangeCellContainer()
	{
		_uiGridBase.transform.localPosition = _firstCellPos;
	}

	protected virtual void ChangeCellCount()
	{
		_uiGridBase.maxPerLine = _rowCount;
	}

	protected virtual void ChangeCell()
	{
		mSourceCell.SetLocalPos(Vector3.zero);
	}

	protected virtual void ChangeDirection()
	{
		if (_direction == ViewDirection.Horizontal)
		{
			_uiGridBase.arrangement = DlgGridBase.Arrangement.Horizontal;
		}
		else if (_direction == ViewDirection.Vertical)
		{
			_uiGridBase.arrangement = DlgGridBase.Arrangement.Vertical;
		}
	}

	protected override bool CheckResourceReference()
	{
		if (mSourceCell == null)
		{
			mSourceCell = _sourceCellObj.GetComponent<DlgGridCell>();
			if (mSourceCell == null)
			{
				UELogMan.LogError("Cannot GetComponent on _sourceCellObj !");
			}
		}
		if (_uiGridBase == null)
		{
			_uiGridBase = UEMonoTools.GetComponentInChildren<DlgGridBase>(base.gameObject, true);
			if (_uiGridBase == null)
			{
				UELogMan.LogError("_uiGrid == null");
			}
			return false;
		}
		return true;
	}

	public UITweener[] GetSourceCellTweens()
	{
		return mSourceCellTweens;
	}

	public virtual Vector3 GetNextPos(bool isLocal)
	{
		if (_uiGridBase != null)
		{
			float z = 0f;
			if (_sourceCellObj != null)
			{
				z = _sourceCellObj.transform.localPosition.z;
			}
			Vector3 nextPos = _uiGridBase.GetNextPos(z);
			if (isLocal)
			{
				return nextPos;
			}
			return _uiGridBase.transform.TransformPoint(nextPos);
		}
		return Vector3.zero;
	}

	public Vector3 GetFirstCellPos(bool isLocal)
	{
		if (_uiGridBase != null)
		{
			if (isLocal)
			{
				return _firstCellPos;
			}
			return _uiGridBase.transform.localToWorldMatrix.MultiplyPoint3x4(_firstCellPos);
		}
		return Vector3.zero;
	}

	public void MoveFirstCellToEnd()
	{
		if (mCellList == null || mCellList.Count <= 1)
		{
			return;
		}
		DlgGridCell dlgGridCell = mCellList[0];
		mCellList.RemoveAt(0);
		mCellList.Add(dlgGridCell);
		if (dlgGridCell != null && _uiGridBase != null)
		{
			UEMonoTools.SetChildIdentity(_uiGridBase.gameObject, dlgGridCell.gameObject);
		}
		for (int i = 0; i < mCellList.Count; i++)
		{
			if (mCellList[i] != null)
			{
				mCellList[i].Index = i;
				mCellList[i].transform.SetSiblingIndex(i);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mSourceCellTweens = null;
		mOnUpdateViewCallback = null;
	}
}
