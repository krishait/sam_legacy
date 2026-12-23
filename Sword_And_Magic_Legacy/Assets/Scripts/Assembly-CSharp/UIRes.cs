using UnityEngine;

public class UIRes : MonoBehaviour
{
	protected UIResPool mParentPool;

	protected bool mIsInUse;

	public bool IsInUse
	{
		get
		{
			return mIsInUse;
		}
		set
		{
			mIsInUse = value;
			Show(mIsInUse);
		}
	}

	public void Init(UIResPool parentPool)
	{
		mParentPool = parentPool;
		mIsInUse = false;
		Show(false);
	}

	private void Show(bool isShow)
	{
		if (base.gameObject != null)
		{
			base.gameObject.SetActive(isShow);
		}
	}
}
