using UnityEngine;

public class UEHeadDlgBase
{
	public UEHeadDlgMan HeadDlgMan;

	protected GameObject mDlgObj;

	private Vector3 mSamOrigScale = Vector3.one;

	private bool mSamHidden;

	// Hides the element by scale (keeps the game's own active/inactive logic untouched).
	public void SamSetHidden(bool hidden)
	{
		if (mDlgObj == null || hidden == mSamHidden)
		{
			return;
		}
		if (hidden)
		{
			mSamOrigScale = mDlgObj.transform.localScale;
			mDlgObj.transform.localScale = Vector3.zero;
		}
		else
		{
			mDlgObj.transform.localScale = mSamOrigScale;
		}
		mSamHidden = hidden;
	}

	public UEHeadDlgBase(UEHeadDlgMan headDlgMan)
	{
		HeadDlgMan = headDlgMan;
	}

	public virtual bool IsShow()
	{
		if (mDlgObj != null)
		{
			return mDlgObj.activeSelf;
		}
		return false;
	}

	public virtual void SetLocalPos(Vector3 localPos)
	{
		if (mDlgObj != null)
		{
			mDlgObj.transform.localPosition = localPos;
		}
	}

	public virtual void SetColor(Color color)
	{
	}

	public virtual void SetAlpha(float alpha)
	{
	}

	public virtual void Show(bool isShow)
	{
		if (mDlgObj != null && mDlgObj.activeSelf != isShow)
		{
			mDlgObj.SetActive(isShow);
		}
	}

	public virtual float GetHeight()
	{
		return 0f;
	}

	public virtual void Tick()
	{
	}

	public virtual void clear()
	{
	}
}
