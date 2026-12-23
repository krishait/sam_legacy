using UnityEngine;

public class UIResPool
{
	protected GameObject mParent;

	protected GameObject mOriObj;

	protected UIRes[] mArrRes;

	protected int mNum = 1;

	public UIResPool(GameObject parent, GameObject oriObj, int num)
	{
		mParent = parent;
		mNum = num;
		mOriObj = oriObj;
		mArrRes = InitRes(num, oriObj);
	}

	protected UIRes[] InitRes(int num, GameObject oriObj)
	{
		UIRes[] array = new UIRes[num];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = CreateNewRes(oriObj);
		}
		return array;
	}

	protected UIRes CreateNewRes(GameObject oriObj)
	{
		GameObject gameObject = UEMonoTools.Instantiate(oriObj) as GameObject;
		if (gameObject != null)
		{
			UIRes uIRes = gameObject.AddComponent<UIRes>();
			uIRes.Init(this);
			gameObject.transform.parent = mParent.transform;
			return uIRes;
		}
		return null;
	}

	public GameObject GetRes()
	{
		UIRes uIRes = GetUIRes();
		if (uIRes != null)
		{
			return uIRes.gameObject;
		}
		return null;
	}

	public void ReleaseRes(GameObject obj)
	{
		UIRes component = obj.GetComponent<UIRes>();
		if (component != null)
		{
			component.IsInUse = false;
			if (mParent != null)
			{
				obj.transform.parent = mParent.transform;
			}
		}
	}

	public void ReleasePool()
	{
		if (mArrRes == null)
		{
			return;
		}
		for (int i = 0; i < mArrRes.Length; i++)
		{
			if (mArrRes[i] != null)
			{
				UEMonoTools.Destroy(mArrRes[i].gameObject);
			}
		}
	}

	protected UIRes GetUIRes()
	{
		UIRes uIRes = null;
		for (int i = 0; i < mArrRes.Length; i++)
		{
			if (mArrRes[i] != null && !mArrRes[i].IsInUse)
			{
				uIRes = mArrRes[i];
				break;
			}
		}
		if (uIRes == null)
		{
			UIRes[] array = new UIRes[mArrRes.Length + 1];
			for (int j = 0; j < mArrRes.Length; j++)
			{
				array[j] = mArrRes[j];
			}
			uIRes = CreateNewRes(mOriObj);
			array[array.Length - 1] = uIRes;
			mArrRes = array;
		}
		if (uIRes != null)
		{
			uIRes.IsInUse = true;
		}
		return uIRes;
	}

	public int GetResNum()
	{
		return mNum;
	}
}
