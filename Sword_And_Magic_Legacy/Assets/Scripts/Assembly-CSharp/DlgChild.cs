using UEEngine;
using UEPlatform;

public class DlgChild : DlgBase
{
	public delegate void ChildCall(DlgChild child);

	protected bool mIsClosed;

	protected bool mIsCalledOnPostInit;

	protected bool mIsCalledOnPreInit;

	protected DlgCamLayer mLayer;

	public static ChildCall CallOnShow;

	public void Init(DlgPanel parentPanel)
	{
		if (!mIsInited)
		{
			mIsInited = true;
			mParentPanel = parentPanel;
			mIsShow = false;
			mIsClosed = false;
		}
	}

	public bool IsPanel()
	{
		return this == mParentPanel;
	}

	public virtual void OnCreate()
	{
	}

	public virtual void OnClose()
	{
	}

	public virtual void OnShow()
	{
	}

	public virtual void OnHide()
	{
	}

	public virtual void OnInit()
	{
	}

	public virtual void OnPostInit()
	{
	}

	public override void Hide()
	{
		ActiveObj(false);
		if (mIsShow)
		{
			mIsShow = false;
			OnHide();
			UIManager.Instance.RecoverReject(this);
		}
	}

	public override bool Show()
	{
		return ActiveShow(true);
	}

	public bool Recover()
	{
		return ActiveShow(false);
	}

	public virtual bool ActiveShow(bool isActive)
	{
		if (!mIsShow)
		{
			if (mParentPanel == null)
			{
				FindParentPanel();
			}
			if (!UIManager.Instance.CanShow(this, !isActive))
			{
				base.Hide();
				TryOnPreInit();
				TryOnPostInit();
				OnHide();
				return false;
			}
			if (Platform.ShowLoadDebugLog)
			{
				UELogMan.LogMsg("ActiveShow dlg: " + base.FullName + " isActive:" + isActive);
			}
			base.Show();
			UIManager.Instance.Reject(this);
			TryOnPreInit();
			OnShow();
			TryOnPostInit();
			if (CallOnShow != null)
			{
				CallOnShow(this);
			}
		}
		return true;
	}

	public virtual void Close()
	{
		mIsClosed = true;
		OnClose();
	}

	public virtual bool IsClosed()
	{
		return mIsClosed;
	}

	public virtual void TryOnPostInit()
	{
		if (!mIsCalledOnPostInit)
		{
			mIsCalledOnPostInit = true;
			OnPostInit();
		}
	}

	public virtual void TryOnPreInit()
	{
		if (!mIsCalledOnPreInit)
		{
			mIsCalledOnPreInit = true;
			OnInit();
		}
	}

	public virtual void SetLayer(DlgCamLayer cameraDepth)
	{
		if (!IsSameLayer(cameraDepth))
		{
			mLayer = cameraDepth;
			DlgRoot.SetViewByCamera(base.gameObject, mLayer);
		}
	}

	protected bool IsSameLayer(DlgCamLayer cameraDepth)
	{
		if (mLayer != cameraDepth)
		{
			return false;
		}
		return DlgRoot.IsLayerInCamLayer(GetObjLayer(), cameraDepth);
	}

	public DlgCamLayer GetLayer()
	{
		return mLayer;
	}

	public virtual void ResetLayer()
	{
	}

	public void SetTopLayer(bool isTop = true)
	{
		if (UIManager.Instance.Exist3DDialog(base.ParentPanel))
		{
			if (isTop)
			{
				SetLayer(DlgCamLayer.UI_3D_Top);
			}
			else
			{
				SetLayer(DlgCamLayer.UI_3D);
			}
		}
		else if (isTop)
		{
			SetLayer(DlgCamLayer.UI_2D_Top);
		}
		else
		{
			SetLayer(DlgCamLayer.UI_2D);
		}
	}

	public bool IsTopLayer()
	{
		return mLayer == DlgCamLayer.UI_2D_Top || mLayer == DlgCamLayer.UI_3D_Top;
	}

	public virtual void OperateCall(string str)
	{
	}

	public virtual void Reset()
	{
		mIsClosed = false;
		mIsInited = false;
		mIsShow = false;
		mIsCalledOnPostInit = false;
		mIsCalledOnPreInit = false;
		mParentPanel = null;
	}
}
