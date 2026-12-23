using UnityEngine;

public class DlgObject : MonoBehaviour
{
	public UIWidget[] NoGrayWidgets;

	public Transform[] NoGrayWidgetsParent;

	protected bool mEnable = true;

	protected bool mIsGray;

	protected bool mIsHighlight;

	protected bool mIsAlwaysTick;

	protected DlgPanel mParentPanel;

	private UIWidget[] mWidgets;

	public DlgPanel ParentPanel
	{
		get
		{
			if (mParentPanel == null)
			{
				FindParentPanel();
			}
			return mParentPanel;
		}
	}

	public virtual string ObjName
	{
		get
		{
			if (base.gameObject != null)
			{
				return base.gameObject.name;
			}
			return null;
		}
	}

	public string FullName
	{
		get
		{
			if (base.gameObject != null)
			{
				return UEUITools.GetHierarchy(base.gameObject);
			}
			return null;
		}
	}

	public bool active
	{
		get
		{
			return base.gameObject.activeSelf;
		}
		set
		{
			base.gameObject.SetActive(value);
		}
	}

	protected virtual void Awake()
	{
	}

	protected virtual void Start()
	{
		if (mParentPanel == null)
		{
			FindParentPanel();
		}
	}

	public void Show(bool isShow)
	{
		if (isShow)
		{
			Show();
		}
		else
		{
			Hide();
		}
	}

	public virtual bool Show()
	{
		ActiveObj(true);
		return true;
	}

	public virtual void Hide()
	{
		ActiveObj(false);
	}

	protected virtual void ActiveObj(bool isActive)
	{
		SetGameObjectActive(isActive);
	}

	protected void SetGameObjectActive(bool isActive)
	{
		if (base.gameObject != null && base.gameObject.activeSelf != isActive)
		{
			base.gameObject.SetActive(isActive);
		}
	}

	public virtual bool IsShow()
	{
		if (base.gameObject != null)
		{
			return base.gameObject.activeSelf;
		}
		return false;
	}

	protected virtual void Update()
	{
		if (mIsAlwaysTick || mParentPanel == null || mParentPanel.IsShow())
		{
			Tick();
		}
	}

	protected bool IsParentPanelShow()
	{
		return mParentPanel != null && mParentPanel.IsShow();
	}

	protected virtual void Tick()
	{
	}

	protected virtual void OnEnable()
	{
	}

	protected virtual void OnDisable()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	protected virtual void OnApplicationFocus(bool focus)
	{
	}

	public virtual bool IsShowInHierarchy()
	{
		if (base.gameObject == null)
		{
			return false;
		}
		return base.gameObject.activeInHierarchy;
	}

	public void SetGray(bool isGray)
	{
		if (mIsGray == isGray)
		{
			return;
		}
		mIsGray = isGray;
		if (mWidgets == null)
		{
			mWidgets = UEMonoTools.GetComponentsInChildren<UIWidget>(base.gameObject, true);
		}
		if (mWidgets == null)
		{
			return;
		}
		for (int i = 0; i < mWidgets.Length; i++)
		{
			if (mWidgets[i] != null && !NoGrayContains(mWidgets[i]) && mWidgets[i].GetType().IsSubclassOf(typeof(UIWidget)))
			{
				mWidgets[i].SetGray(isGray);
			}
		}
	}

	public void SetHighlight(bool isHighlight)
	{
		if (mIsHighlight == isHighlight)
		{
			return;
		}
		mIsHighlight = isHighlight;
		if (mWidgets == null)
		{
			mWidgets = UEMonoTools.GetComponentsInChildren<UIWidget>(base.gameObject, true);
		}
		if (mWidgets == null || mWidgets.Length == 0)
		{
			return;
		}
		for (int i = 0; i < mWidgets.Length; i++)
		{
			if (mWidgets[i] != null && !NoGrayContains(mWidgets[i]))
			{
				mWidgets[i].SetHighlight(isHighlight);
			}
		}
	}

	public bool IsHighlight()
	{
		return mIsHighlight;
	}

	public bool NoGrayContains(UIWidget widget)
	{
		if (NoGrayWidgets == null)
		{
			return false;
		}
		for (int i = 0; i < NoGrayWidgets.Length; i++)
		{
			if (NoGrayWidgets[i] == widget)
			{
				return true;
			}
		}
		if (NoGrayWidgetsParent == null)
		{
			return false;
		}
		int num = NoGrayWidgetsParent.Length;
		for (int j = 0; j < num; j++)
		{
			if (UEMonoTools.IsChild(NoGrayWidgetsParent[j], widget.transform))
			{
				return true;
			}
		}
		return false;
	}

	public virtual void SetEnable(bool isEnable, bool setGray = true)
	{
		Collider component = base.gameObject.GetComponent<Collider>();
		if (component != null)
		{
			component.enabled = isEnable;
			mEnable = isEnable;
		}
		if (setGray)
		{
			SetGray(!isEnable);
		}
	}

	public virtual bool IsEnable()
	{
		return mEnable;
	}

	public void Destroy()
	{
		if (base.gameObject != null)
		{
			UEMonoTools.Destroy(base.gameObject);
		}
	}

	public bool IsGray()
	{
		return mIsGray;
	}

	public int GetWidgetMaxDepth()
	{
		if (mWidgets == null)
		{
			mWidgets = UEMonoTools.GetComponentsInChildren<UIWidget>(base.gameObject, true);
		}
		if (mWidgets == null)
		{
			return -1;
		}
		int num = 0;
		for (int i = 0; i < mWidgets.Length; i++)
		{
			if (mWidgets[i] != null && mWidgets[i].depth > num)
			{
				num = mWidgets[i].depth;
			}
		}
		return num;
	}

	protected void FindParentPanel()
	{
		if (mParentPanel == null)
		{
			mParentPanel = UEMonoTools.FindInParents<DlgPanel>(base.gameObject, true);
		}
	}

	protected int GetObjLayer()
	{
		if (base.gameObject != null)
		{
			return base.gameObject.layer;
		}
		return -1;
	}
}
