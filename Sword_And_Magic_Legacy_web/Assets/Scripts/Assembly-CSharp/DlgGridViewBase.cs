using System.Collections.Generic;
using UEEngine;
using UnityEngine;

[ExecuteInEditMode]
public class DlgGridViewBase : DlgWidget
{
	public delegate void DelegateCellEvent(DlgGridCell cell, int index);

	protected DelegateCellEvent mSelectCellCallback;

	protected DelegateCellEvent mLongPressCellCallback;

	protected int mCellCount;

	protected List<DlgGridCell> mCellList = new List<DlgGridCell>();

	protected int mDefaultSelectedIndex = -1;

	private bool mNotSelectIfIndexSame;

	public bool _test;

	public bool PlayTweenOnEnable = true;

	private bool mPlayTweenOnUpdateView = true;

	private bool mIsUnityVersion4_5;

	public int CurSelectlIndex { get; protected set; }

	public bool NotSelectIfIndexSame
	{
		get
		{
			return mNotSelectIfIndexSame;
		}
		set
		{
			mNotSelectIfIndexSame = value;
		}
	}

	public bool IsTesting { get; private set; }

	public bool PlayTweenOnUpdateView
	{
		get
		{
			return mPlayTweenOnUpdateView;
		}
		set
		{
			mPlayTweenOnUpdateView = value;
		}
	}

	public void Init(List<DlgGridCell> cellList, DelegateCellEvent selectCellCallback = null)
	{
		CurSelectlIndex = -1;
		if (CheckResourceReference())
		{
			mCellList = cellList;
			SetCellCount(mCellList.Count);
			mSelectCellCallback = selectCellCallback;
			Init();
		}
	}

	public void SetOnLongPressCallback(DelegateCellEvent longPressCellCallback)
	{
		mLongPressCellCallback = longPressCellCallback;
	}

	public void SetCellCount(int cellCount)
	{
		mCellCount = cellCount;
	}

	public List<DlgGridCell> GetCellList()
	{
		return mCellList;
	}

	public int GetCellCount()
	{
		if (mCellList != null)
		{
			return mCellList.Count;
		}
		return 0;
	}

	public DlgGridCell GetCell(int index)
	{
		if (index < 0 || index >= mCellList.Count)
		{
			return null;
		}
		return mCellList[index];
	}

	public DlgGridCell GetSelectedCell()
	{
		if (mCellList != null && CurSelectlIndex >= 0 && CurSelectlIndex < mCellList.Count)
		{
			return mCellList[CurSelectlIndex];
		}
		return null;
	}

	public virtual void SelectCell(int index, bool invokeCallback = true)
	{
		if (mCellList == null || mCellList.Count == 0)
		{
			return;
		}
		if (index < 0 || mCellCount <= index)
		{
			UELogMan.LogError("SelectCell Error : index < 0 || mCellList.Count <= index , mCellList.Count == " + mCellList.Count);
			CurSelectlIndex = -1;
		}
		else
		{
			if (CurSelectlIndex == index && mNotSelectIfIndexSame)
			{
				return;
			}
			int num = -1;
			for (int i = 0; i < mCellList.Count; i++)
			{
				if (mCellList[i] != null)
				{
					if (mCellList[i].Index == index)
					{
						CurSelectlIndex = index;
						num = i;
					}
					else
					{
						mCellList[i].Selected = false;
					}
				}
			}
			if (num >= 0 && num < mCellList.Count)
			{
				mCellList[num].Selected = true;
			}
			if (invokeCallback && mSelectCellCallback != null && num >= 0 && num < mCellList.Count)
			{
				mSelectCellCallback(mCellList[num], index);
			}
		}
	}

	public virtual void LongPressCell(int index, bool invokeCallback = true)
	{
		if (invokeCallback && mLongPressCellCallback != null && index >= 0 && index < mCellList.Count)
		{
			mLongPressCellCallback(mCellList[index], index);
		}
	}

	public void UnSelectCell(int index = -1)
	{
		int num = CurSelectlIndex;
		if (index != -1)
		{
			num = index;
		}
		if (num >= 0 && num < mCellList.Count)
		{
			mCellList[num].Selected = false;
			if (num == CurSelectlIndex)
			{
				CurSelectlIndex = -1;
			}
		}
	}

	public void ForceSelectCell(int index, bool invokeCallback = true)
	{
		bool notSelectIfIndexSame = NotSelectIfIndexSame;
		NotSelectIfIndexSame = false;
		SelectCell(index);
		NotSelectIfIndexSame = notSelectIfIndexSame;
	}

	public void ReselectCurCell(bool invokeCallback = true)
	{
		ForceSelectCell(CurSelectlIndex, invokeCallback);
	}

	public virtual void UpdateView(int defaultSelectedIndex = -1)
	{
		if (defaultSelectedIndex >= 0)
		{
			mDefaultSelectedIndex = defaultSelectedIndex;
			SelectCell(mDefaultSelectedIndex);
		}
		else if (CurSelectlIndex >= 0)
		{
			SelectCell(CurSelectlIndex);
		}
		OnUpdateView();
	}

	protected virtual void OnUpdateView()
	{
		if (mPlayTweenOnUpdateView)
		{
			PlayDefaultTween();
		}
	}

	protected virtual bool CheckResourceReference()
	{
		return true;
	}

	protected virtual void ChangeView()
	{
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (Application.isPlaying && mIsInited && PlayTweenOnEnable)
		{
			PlayDefaultTween();
		}
	}

	protected void PlayDefaultTween()
	{
		if (UEUITools.PlayTween(this, -1, true, "OnDefaultTweenStop"))
		{
			OnDefaultTweenPlay();
		}
	}

	protected virtual void OnDefaultTweenPlay()
	{
	}

	protected virtual void OnDefaultTweenStop()
	{
	}

	public bool PlayViewTween(MonoBehaviour parent, int tweenGroupID, bool playForward = true, string callback = null)
	{
		if (mCellList != null)
		{
			for (int i = 0; i < mCellList.Count; i++)
			{
				if (mCellList[i] != null)
				{
					mCellList[i].ProcessAllTween(tweenGroupID);
				}
			}
		}
		return UEUITools.PlayTween(parent, tweenGroupID, playForward, callback);
	}

	protected new virtual void OnDestroy()
	{
		mCellList.Clear();
		if (mCellList != null)
		{
			mCellList.Clear();
			mCellList = null;
		}
		mSelectCellCallback = null;
		mLongPressCellCallback = null;
	}
}
