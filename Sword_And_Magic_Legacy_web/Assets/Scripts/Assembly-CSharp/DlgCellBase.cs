using UnityEngine;

public class DlgCellBase : DlgButton
{
	public SelectChange[] _selectChanges;

	public Component[] _cellComponents;

	public UILabel IndexLabel;

	protected int mIndex;

	protected bool mSelected;

	public DlgGridViewBase ParentView { get; set; }

	public bool Selected
	{
		get
		{
			return mSelected;
		}
		set
		{
			mSelected = value;
			OnSelected(mSelected);
		}
	}

	public int Index
	{
		get
		{
			return mIndex;
		}
		set
		{
			mIndex = value;
			if (IndexLabel != null)
			{
				IndexLabel.text = mIndex.ToString();
			}
		}
	}

	public virtual void OnSelected(bool isSelected)
	{
		if (IsGray() || !IsShowInHierarchy() || _selectChanges == null)
		{
			return;
		}
		for (int i = 0; i < _selectChanges.Length; i++)
		{
			if (_selectChanges[i] != null)
			{
				_selectChanges[i].Select(isSelected);
			}
		}
	}

	public void Init()
	{
		OnInit();
	}

	public virtual void OnInit()
	{
		Selected = false;
	}

	public T GetCellComponent<T>(int index) where T : Component
	{
		if (_cellComponents != null && _cellComponents.Length > index && _cellComponents[index] != null)
		{
			T val = _cellComponents[index] as T;
			if (val == null)
			{
				val = UEMonoTools.GetComponentInChildren<T>(_cellComponents[index].gameObject, true);
			}
			return val;
		}
		return (T)null;
	}

	public void SetLocalPos(Vector3 localPos)
	{
		base.transform.localPosition = localPos;
	}

	protected override void Start()
	{
		base.Start();
		mIsAlwaysTick = true;
	}
}
