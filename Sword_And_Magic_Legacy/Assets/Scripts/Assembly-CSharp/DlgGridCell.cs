using UnityEngine;

public class DlgGridCell : DlgCellBase
{
	public float _animDiffTime;

	public GameObject[] EffectNodes;

	protected UITweener[] mTweens;

	protected Vector2[] mCorners = new Vector2[4];

	protected DlgButton[] mDlgBtns;

	private DlgScrollView mParentScrollView;

	public bool _showCellRange;

	public override void OnInit()
	{
		base.OnInit();
		SetOnClickCallback(ClickCell);
		SetOnLongPressCallback(LongPressCell);
		mParentScrollView = UEMonoTools.FindInParents<DlgScrollView>(base.gameObject, true);
		mDlgBtns = UEMonoTools.GetComponentsInChildren<DlgButton>(base.gameObject, true);
	}

	public void ProcessAllDefaultTween()
	{
		if (base.ParentView != null)
		{
			ProcessAllTween(-1);
		}
	}

	public void ProcessAllTween(int tweenGroupID)
	{
		DlgDynGridViewBase dlgDynGridViewBase = base.ParentView as DlgDynGridViewBase;
		if (!(dlgDynGridViewBase != null))
		{
			return;
		}
		UITweener[] sourceCellTweens = dlgDynGridViewBase.GetSourceCellTweens();
		mTweens = UEMonoTools.GetComponentsInChildren<UITweener>(base.gameObject, true);
		if (mTweens == null || sourceCellTweens == null || mTweens.Length != sourceCellTweens.Length)
		{
			return;
		}
		for (int i = 0; i < mTweens.Length; i++)
		{
			if (mTweens[i] != null && sourceCellTweens[i] != null)
			{
				PreproccessTween(mTweens[i], sourceCellTweens[i], tweenGroupID);
			}
		}
	}

	private void PreproccessTween(UITweener destTween, UITweener sourceTween, int tweenGroupID)
	{
		if (destTween == null || sourceTween == null || destTween.tweenGroup != tweenGroupID)
		{
			return;
		}
		destTween.delay = sourceTween.delay + (float)base.Index * _animDiffTime;
		destTween.SetOnFinished(OnDefaultTweenFinish);
		if (!(destTween is TweenPosition) || !(destTween.gameObject == base.gameObject))
		{
			return;
		}
		TweenPosition tweenPosition = destTween as TweenPosition;
		TweenPosition tweenPosition2 = sourceTween as TweenPosition;
		if (tweenPosition != null)
		{
			if (tweenPosition.worldSpace)
			{
				tweenPosition.from = tweenPosition2.from + base.transform.position;
				tweenPosition.to = tweenPosition2.to + base.transform.position;
			}
			else
			{
				tweenPosition.from = tweenPosition2.from + base.transform.localPosition;
				tweenPosition.to = tweenPosition2.to + base.transform.localPosition;
			}
		}
	}

	protected virtual void OnDefaultTweenFinish()
	{
	}

	protected void ClickCell()
	{
		if (base.ParentView != null && base.ParentView.IsTesting)
		{
			base.ParentView.SelectCell(base.Index);
		}
		else
		{
			OnClickCell();
		}
	}

	public virtual void OnClickCell()
	{
		if (base.ParentView != null)
		{
			base.ParentView.SelectCell(base.Index);
		}
	}

	protected void LongPressCell()
	{
		if (base.ParentView != null)
		{
			base.ParentView.LongPressCell(base.Index);
		}
	}

	public Vector2[] GetCorners(bool isLocal)
	{
		Vector2 zero = Vector2.zero;
		Vector2 cellSize = GetCellSize();
		float num = cellSize.x * 0.5f;
		float num2 = cellSize.y * 0.5f;
		mCorners[0] = new Vector3(zero.x - num, zero.y - num2);
		mCorners[1] = new Vector3(zero.x - num, zero.y + num2);
		mCorners[2] = new Vector3(zero.x + num, zero.y + num2);
		mCorners[3] = new Vector3(zero.x + num, zero.y - num2);
		if (!isLocal)
		{
			for (int i = 0; i < mCorners.Length; i++)
			{
				mCorners[i] = base.transform.TransformPoint(mCorners[i]);
			}
		}
		return mCorners;
	}

	protected Vector2 GetCenterPos()
	{
		return base.transform.localPosition;
	}

	protected Vector2 GetCellSize()
	{
		DlgGridView dlgGridView = base.ParentView as DlgGridView;
		if (dlgGridView != null)
		{
			return dlgGridView._cellSize;
		}
		return Vector2.zero;
	}

	protected override void Tick()
	{
		base.Tick();
		if (ExistEffect())
		{
			ShowAllEffect(IsInView());
		}
	}

	public bool IsInView()
	{
		DlgScrollView dlgScrollView = base.ParentView as DlgScrollView;
		if (dlgScrollView != null)
		{
			return dlgScrollView.IsCellInView(this);
		}
		if (mParentScrollView != null)
		{
			return mParentScrollView.IsCellInView(this);
		}
		return true;
	}

	protected void ShowAllEffect(bool isShow)
	{
		if (EffectNodes != null)
		{
			for (int i = 0; i < EffectNodes.Length; i++)
			{
				if (EffectNodes[i] != null)
				{
					EffectNodes[i].SetActive(isShow);
				}
			}
		}
		if (mDlgBtns == null)
		{
			return;
		}
		for (int j = 0; j < mDlgBtns.Length; j++)
		{
			if (mDlgBtns[j].HasEffect())
			{
				mDlgBtns[j].ShowEffectNode(isShow);
			}
		}
	}

	protected bool ExistEffect()
	{
		if (EffectNodes != null)
		{
			for (int i = 0; i < EffectNodes.Length; i++)
			{
				if (EffectNodes[i] != null)
				{
					return true;
				}
			}
		}
		if (mDlgBtns != null)
		{
			for (int j = 0; j < mDlgBtns.Length; j++)
			{
				if (mDlgBtns[j].HasEffect())
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mTweens = null;
		mParentScrollView = null;
	}
}
