using UnityEngine;

public class UIEffect
{
	public string Name;

	public Transform Bind;

	public object Param;

	protected Object mRes;

	protected GameObject mInstance;

	protected DelegateAddEffect mCallback;

	protected int depth;

	public UIEffect(string name, Transform bind, DelegateAddEffect callback, object param, int depth)
	{
		Name = name;
		Bind = bind;
		mCallback = callback;
		Param = param;
		this.depth = depth;
	}

	public void Create(Object res)
	{
		mRes = res;
		if (!(Bind != null) || !(Bind.gameObject != null) || !(mRes != null))
		{
			return;
		}
		mInstance = UEMonoTools.CreateChild(Bind.gameObject, mRes as GameObject);
		UIEffectSetting uIEffectSetting = mInstance.GetComponent<UIEffectSetting>();
		if (uIEffectSetting == null)
		{
			uIEffectSetting = mInstance.AddComponent<UIEffectSetting>();
			uIEffectSetting.UseDepth = false;
		}
		if (uIEffectSetting != null)
		{
			uIEffectSetting.Init(Name);
			if (depth != -1)
			{
				uIEffectSetting.Depth = depth;
			}
			if (mCallback != null)
			{
				mCallback(this);
			}
		}
		TrailRenderer[] componentsInChildren = mInstance.GetComponentsInChildren<TrailRenderer>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null)
			{
				componentsInChildren[i].Clear();
			}
		}
	}

	public void Destory()
	{
		if (mInstance != null)
		{
			UEMonoTools.Destroy(mInstance);
		}
	}

	public void SetVisible(bool yesOrNo)
	{
		if (mInstance != null && mInstance.activeSelf != yesOrNo)
		{
			mInstance.SetActive(yesOrNo);
		}
	}

	public bool IsLoadSuccess()
	{
		return mInstance != null;
	}
}
