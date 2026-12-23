using UEEngine;
using UnityEngine;

[ExecuteInEditMode]
public class DlgScrollView : DlgGridView
{
	public enum ScrollBarShowType
	{
		NotDisplay = 0,
		Display = 1,
		WhenDragging = 2
	}

	public delegate void OnAutoAlignFinishDelegate(int index);

	protected const float MAX_SCROLL_SPEED = 200000f;

	protected const float VIEW_RECT_DIFF = 1E-06f;

	protected readonly Vector2 _viewCenter = Vector2.zero;

	public Vector2 _viewSize;

	public bool _autoDragArea = true;

	public Vector2 _viewBorderSoftness;

	public bool _ignoreSoftnessRegion = true;

	public ScrollBarShowType _scrollBarType = ScrollBarShowType.WhenDragging;

	public bool _forbidDragIfFit = true;

	public bool _autoAlign = true;

	public float _scrollSpeed = 8f;

	public Transform _background;

	public UIScrollBar _hScrollBar;

	public UIScrollBar _vScrollBar;

	public UIScrollView _scrollView;

	protected UICenterOnPosition mCenterOnPosition;

	protected UIPanel mScrollViewPanel;

	protected int mCellMaxPerRow;

	protected int mCellPerRow;

	protected Vector2[] mViewCorners = new Vector2[4];

	private OnAutoAlignFinishDelegate mOnAutoAlignFinishCallback;

	public bool _showClipRange = true;

	public float _clipCenterSize = 2f;

	public bool _scrollTo;

	public int _scrollToIndex;

	public bool _withAnim = true;

	public bool _isSelectCell = true;

	public override void OnInit()
	{
		base.OnInit();
		if (_scrollView != null)
		{
			_scrollView.onDragFinished = OnDragFinished;
		}
		if (_hScrollBar != null)
		{
			_hScrollBar.SetInvokeCallbackOnStart(false);
		}
		if (_vScrollBar != null)
		{
			_vScrollBar.SetInvokeCallbackOnStart(false);
		}
	}

	public void OnDragFinished()
	{
		if (_autoAlign)
		{
			RecenterCell();
		}
	}

	public void ScrollToTop(bool withAnim = false)
	{
		if (withAnim)
		{
			SelectAndScrollToCell(0, withAnim);
		}
		else
		{
			SetToPos(0f);
		}
	}

	public void ScrollToBottom(bool withAnim = false)
	{
		if (withAnim)
		{
			SelectAndScrollToCell(mCellList.Count - 1, true);
		}
		else
		{
			SetToPos(1f);
		}
	}

	public virtual void RecenterCell()
	{
		Vector2 cellPosFirst;
		Vector2 cellPosLast;
		GetCellPos(out cellPosFirst, out cellPosLast);
		if (mCenterOnPosition != null)
		{
			int closestToPos = mCenterOnPosition.GetClosestToPos(cellPosFirst);
			int index = ObjIndexToRealIndex(closestToPos);
			ScrollToCell(index, true);
		}
	}

	public void ScrollByDelta(float delta)
	{
		if ((bool)_scrollView && NGUITools.GetActive(this))
		{
			_scrollView.Scroll(delta);
		}
	}

	public virtual void SelectAndScrollToCell(int index, bool withAnim = false, bool invokeCallback = true)
	{
		if (mCellList == null || index < 0 || index >= mCellCount)
		{
			UELogMan.LogError("_cellList == null || nIndex < 0 || nIndex >= mCellCount , index = " + index);
			return;
		}
		ScrollToCell(index, withAnim);
		SelectCell(index, invokeCallback);
	}

	public virtual void ScrollToCell(int index, bool withAnim = false)
	{
		if (GetMaxPerRow() >= mCellCount)
		{
			return;
		}
		Vector2 cellPosFirst;
		Vector2 cellPosLast;
		GetCellPos(out cellPosFirst, out cellPosLast);
		mCenterOnPosition.springStrength = ((!withAnim) ? 200000f : _scrollSpeed);
		float num = index / _rowCount;
		if (num < (float)(mCellPerRow - GetMaxPerRow()))
		{
			int num2 = HandleIndex(index, true);
			if (num2 >= 0 && num2 < mCellList.Count && mCellList[num2] != null)
			{
				FinishAutoAlign(index);
				mCenterOnPosition.CenterOn(mCellList[num2].transform, cellPosFirst);
			}
			return;
		}
		int num3 = mCellCount - 1;
		int num4 = HandleIndex(num3, false);
		if (num4 >= 0 && num4 < mCellList.Count && mCellList[num4] != null)
		{
			FinishAutoAlign(num3);
			mCenterOnPosition.CenterOn(mCellList[num4].transform, cellPosLast);
		}
	}

	protected virtual int HandleIndex(int index, bool isFirst)
	{
		return index;
	}

	public bool IsPointInView(Vector2 point, bool isLocal)
	{
		Vector2[] viewCorners = GetViewCorners(isLocal);
		if (point.x >= viewCorners[0].x - 1E-06f && point.x <= viewCorners[2].x + 1E-06f && point.y >= viewCorners[0].y - 1E-06f && point.y <= viewCorners[2].y + 1E-06f)
		{
			return true;
		}
		return false;
	}

	public bool IsCellInView(DlgGridCell cell)
	{
		Vector2[] corners = cell.GetCorners(false);
		for (int i = 0; i < corners.Length; i++)
		{
			if (!IsPointInView(corners[i], false))
			{
				return false;
			}
		}
		return true;
	}

	protected Vector2[] GetViewCorners(bool isLocal)
	{
		Vector2 viewCenter = GetViewCenter();
		Vector2 viewSize = _viewSize;
		float num = viewSize.x * 0.5f;
		float num2 = viewSize.y * 0.5f;
		mViewCorners[0] = new Vector3(viewCenter.x - num, viewCenter.y - num2);
		mViewCorners[1] = new Vector3(viewCenter.x - num, viewCenter.y + num2);
		mViewCorners[2] = new Vector3(viewCenter.x + num, viewCenter.y + num2);
		mViewCorners[3] = new Vector3(viewCenter.x + num, viewCenter.y - num2);
		if (!isLocal && _viewParent != null)
		{
			for (int i = 0; i < mViewCorners.Length; i++)
			{
				mViewCorners[i] = _viewParent.transform.TransformPoint(mViewCorners[i]);
			}
		}
		return mViewCorners;
	}

	protected virtual int GetMaxPerRow()
	{
		return mCellMaxPerRow;
	}

	protected virtual void GetCellPos(out Vector2 cellPosFirst, out Vector2 cellPosLast)
	{
		Vector3 cellPosLeft;
		Vector3 cellPosRight;
		Vector3 cellPosTop;
		Vector3 cellPosBottom;
		ChangeCellEdgePos(out cellPosLeft, out cellPosRight, out cellPosTop, out cellPosBottom);
		if (_direction == ViewDirection.Horizontal)
		{
			cellPosFirst = cellPosLeft;
			cellPosLast = cellPosRight;
		}
		else
		{
			cellPosFirst = cellPosTop;
			cellPosLast = cellPosBottom;
		}
	}

	protected override void InitSorceCell()
	{
		BoxCollider[] componentsInChildren = UEMonoTools.GetComponentsInChildren<BoxCollider>(_sourceCellObj, true);
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] != null)
				{
					InitUIDragScrollView(componentsInChildren[i]);
				}
			}
		}
		if (mSourceCell != null)
		{
			DlgScrollCell dlgScrollCell = mSourceCell as DlgScrollCell;
			if (dlgScrollCell != null)
			{
				dlgScrollCell.InitIgnoreContents();
			}
		}
		base.InitSorceCell();
	}

	private void InitUIDragScrollView(BoxCollider collider)
	{
		if (!(collider != null))
		{
			return;
		}
		UIDragScrollView uIDragScrollView = null;
		UIDragScrollView[] components = collider.gameObject.GetComponents<UIDragScrollView>();
		bool flag = false;
		if (components != null && components.Length > 0)
		{
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i].scrollView == null || components[i].scrollView == _scrollView)
				{
					uIDragScrollView = components[i];
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			uIDragScrollView = collider.gameObject.AddComponent<UIDragScrollView>();
		}
		if (uIDragScrollView != null)
		{
			uIDragScrollView.scrollView = _scrollView;
		}
	}

	protected override void SetToPos(float pos)
	{
		pos = Mathf.Clamp(pos, 0f, 1f);
		_hScrollBar.value = pos;
		_vScrollBar.value = pos;
		_scrollView.UpdatePosition();
		if (_scrollBarType == ScrollBarShowType.NotDisplay)
		{
			_scrollView.OnScrollBar();
		}
	}

	private Vector4 GetClipRange()
	{
		Vector2 viewCenter = _viewCenter;
		float x = viewCenter.x;
		Vector2 viewCenter2 = _viewCenter;
		return new Vector4(x, viewCenter2.y, _viewSize.x, _viewSize.y);
	}

	protected override void ChangeView()
	{
		base.ChangeView();
		ChangeBackground();
		ChangeScrollbarShowType();
		ChangeClipRange();
		ChangeUIScrollView();
		ChangeCellCountPerRow();
	}

	protected void ChangeClipRange()
	{
		if (mScrollViewPanel != null)
		{
			mScrollViewPanel.baseClipRegion = GetClipRange();
			mScrollViewPanel.clipOffset = Vector2.zero;
			mScrollViewPanel.clipSoftness = _viewBorderSoftness;
			mScrollViewPanel.widgetsAreStatic = false;
		}
	}

	protected void ChangeBackground()
	{
		UEMonoTools.GetOrAddComponent<UIDragScrollView>(_background.gameObject);
		if (_uiGridBase is DlgGridRecycle)
		{
			UIDragScrollView.SetStopDraggingIgnoreComponent(typeof(DlgGridRecycle));
		}
		if (_autoDragArea)
		{
			UIWidget component = _background.GetComponent<UIWidget>();
			if (component != null)
			{
				component.width = (int)_viewSize.x;
				component.height = (int)_viewSize.y;
				component.pivot = UIWidget.Pivot.Center;
				component.autoResizeBoxCollider = true;
				component.ResizeCollider();
			}
			BoxCollider component2 = _background.GetComponent<BoxCollider>();
			if (component2 != null)
			{
				component2.size = _viewSize;
			}
			_background.localPosition = _viewCenter;
		}
	}

	protected override void ChangeDirection()
	{
		base.ChangeDirection();
		if (_direction == ViewDirection.Horizontal)
		{
			_scrollView.movement = UIScrollView.Movement.Horizontal;
			_scrollView.contentPivot = UIWidget.Pivot.Left;
			ActiveScrollBar(_hScrollBar, true);
			ActiveScrollBar(_vScrollBar, false);
		}
		else if (_direction == ViewDirection.Vertical)
		{
			_scrollView.movement = UIScrollView.Movement.Vertical;
			_scrollView.contentPivot = UIWidget.Pivot.Top;
			ActiveScrollBar(_hScrollBar, false);
			ActiveScrollBar(_vScrollBar, true);
		}
		ChangeCellMaxPerRow();
	}

	protected virtual void ChangeCellMaxPerRow()
	{
		if (_direction == ViewDirection.Horizontal)
		{
			mCellMaxPerRow = (int)(_viewSize.x / _cellSize.x);
		}
		else if (_direction == ViewDirection.Vertical)
		{
			mCellMaxPerRow = (int)(_viewSize.y / _cellSize.y);
		}
	}

	private void ActiveScrollBar(UIScrollBar scrollBar, bool isActive)
	{
		if (_scrollBarType != ScrollBarShowType.WhenDragging)
		{
			scrollBar.alpha = (isActive ? 1 : 0);
		}
		scrollBar.gameObject.SetActive(isActive);
	}

	protected virtual void ChangeScrollbarShowType()
	{
		if (_scrollBarType == ScrollBarShowType.Display)
		{
			_scrollView.showScrollBars = UIScrollView.ShowCondition.Always;
		}
		else if (_scrollBarType == ScrollBarShowType.NotDisplay)
		{
			_scrollView.showScrollBars = UIScrollView.ShowCondition.OnlyIfNeeded;
			ActiveScrollBar(_hScrollBar, false);
			ActiveScrollBar(_vScrollBar, false);
		}
		else if (_scrollBarType == ScrollBarShowType.WhenDragging)
		{
			_scrollView.showScrollBars = UIScrollView.ShowCondition.WhenDragging;
		}
	}

	private void ChangeUIScrollView()
	{
		if (_scrollView != null)
		{
			_scrollView.disableDragIfFits = _forbidDragIfFit;
			_scrollView.transform.localPosition = Vector3.zero;
		}
	}

	protected override bool CheckResourceReference()
	{
		if (mScrollViewPanel == null)
		{
			mScrollViewPanel = _scrollView.GetComponent<UIPanel>();
			if (mScrollViewPanel == null)
			{
				UELogMan.LogError("cannot find UIPanel in " + _scrollView);
				return false;
			}
		}
		if (!base.CheckResourceReference())
		{
			return false;
		}
		if (mCenterOnPosition == null)
		{
			mCenterOnPosition = _uiGridBase.GetComponent<UICenterOnPosition>();
			if (mCenterOnPosition == null)
			{
				UELogMan.LogError("cannot find UICenterOnPosition in " + _uiGridBase);
				return false;
			}
			mCenterOnPosition.onFinished = OnCenterFinished;
		}
		if (_background == null)
		{
			UELogMan.LogError("_background == null");
			return false;
		}
		if (_hScrollBar == null)
		{
			UELogMan.LogError("_hScrollBar == null");
			return false;
		}
		if (_vScrollBar == null)
		{
			UELogMan.LogError("_vScrollBar == null");
			return false;
		}
		if (_scrollView == null)
		{
			UELogMan.LogError("_scrollView == null");
			return false;
		}
		if (_scrollView.panel == null)
		{
			UELogMan.LogError("_scrollView.panel == null");
			return false;
		}
		return true;
	}

	protected float GetLocalToWorldRatio()
	{
		if (_scrollView == null || _scrollView.panel == null)
		{
			return 0f;
		}
		Vector3[] worldCorners = _scrollView.panel.worldCorners;
		Vector3 vector = worldCorners[1];
		Vector3 vector2 = worldCorners[2];
		return (vector2 - vector).x / _viewSize.x;
	}

	protected void ChangeCellEdgePos(out Vector3 cellPosLeft, out Vector3 cellPosRight, out Vector3 cellPosTop, out Vector3 cellPosBottom)
	{
		if (_scrollView == null || _scrollView.panel == null)
		{
			cellPosLeft = Vector3.zero;
			cellPosRight = Vector3.zero;
			cellPosTop = Vector3.zero;
			cellPosBottom = Vector3.zero;
			return;
		}
		Vector3[] worldCorners = _scrollView.panel.worldCorners;
		Vector3 vector = worldCorners[0];
		Vector3 vector2 = worldCorners[1];
		Vector3 vector3 = worldCorners[2];
		Vector3 vector4 = worldCorners[3];
		Vector3 vector5 = (vector + vector3) * 0.5f;
		Vector3 vector6 = (vector + vector2) * 0.5f;
		Vector3 vector7 = (vector3 + vector4) * 0.5f;
		Vector3 vector8 = (vector2 + vector3) * 0.5f;
		Vector3 vector9 = (vector + vector4) * 0.5f;
		float num = (vector3 - vector2).x / _viewSize.x;
		Vector2 vector10 = _cellSize * 0.5f;
		Vector2 vector11 = vector10 * num;
		cellPosLeft = (Vector2)vector6 + new Vector2(vector11.x, 0f);
		cellPosRight = (Vector2)vector7 - new Vector2(vector11.x, 0f);
		cellPosTop = (Vector2)vector8 - new Vector2(0f, vector11.y);
		cellPosBottom = (Vector2)vector9 + new Vector2(0f, vector11.y);
	}

	protected virtual void ChangeCellCountPerRow()
	{
		if (_rowCount != 0)
		{
			mCellPerRow = mCellCount / _rowCount + ((mCellCount % _rowCount != 0) ? 1 : 0);
		}
		else
		{
			mCellPerRow = 0;
		}
	}

	protected virtual int GetCellPerRow()
	{
		if (_direction == ViewDirection.Horizontal)
		{
			return Mathf.CeilToInt(_viewSize.x / _cellSize.x);
		}
		if (_direction == ViewDirection.Vertical)
		{
			return Mathf.CeilToInt(_viewSize.y / _cellSize.y);
		}
		return 0;
	}

	public bool IsFitContent()
	{
		if (_direction == ViewDirection.Horizontal)
		{
			return !_scrollView.shouldMoveHorizontally;
		}
		return !_scrollView.shouldMoveVertically;
	}

	public float GetProgress()
	{
		if (_direction == ViewDirection.Horizontal)
		{
			return _hScrollBar.value;
		}
		return _vScrollBar.value;
	}

	public void SetProgress(float progress)
	{
		SetToPos(progress);
	}

	protected virtual void OnCenterFinished()
	{
	}

	protected void ForbidDrag(bool isForbid)
	{
		UIDragScrollView[] componentsInChildren = GetComponentsInChildren<UIDragScrollView>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null)
			{
				componentsInChildren[i].enabled = !isForbid;
			}
		}
	}

	protected Vector2 GetViewCenter()
	{
		if (mScrollViewPanel != null)
		{
			return mScrollViewPanel.clipOffset;
		}
		return Vector2.zero;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mCenterOnPosition = null;
		mScrollViewPanel = null;
	}

	protected virtual int ObjIndexToRealIndex(int objIndex)
	{
		return objIndex;
	}

	protected virtual int RealIndexToObjIndex(int realIndex)
	{
		return realIndex;
	}

	public void SetAutoAlignFinishCallback(OnAutoAlignFinishDelegate onAutoAlignFinishCallback)
	{
		mOnAutoAlignFinishCallback = onAutoAlignFinishCallback;
	}

	private void FinishAutoAlign(int autoAlignRealIndex)
	{
		if (mOnAutoAlignFinishCallback != null)
		{
			mOnAutoAlignFinishCallback(autoAlignRealIndex);
		}
	}
}
