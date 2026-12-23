using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UIEffectManager
{
	public class EffectRes
	{
		public UnityEngine.Object Res;

		private List<UIEffect> mEffects;

		public EffectRes()
		{
			mEffects = new List<UIEffect>();
		}

		public void AddEffect(UIEffect effect)
		{
			if (mEffects != null)
			{
				mEffects.Add(effect);
			}
		}

		public void Clear()
		{
			if (mEffects != null)
			{
				mEffects.Clear();
			}
		}

		public void CreateAll(UnityEngine.Object res)
		{
			if (mEffects != null)
			{
				Res = res;
				for (int i = 0; i < mEffects.Count; i++)
				{
					mEffects[i].Create(res);
				}
				Clear();
			}
		}

		public int GetEffectCount()
		{
			if (mEffects != null)
			{
				return mEffects.Count;
			}
			return 0;
		}
	}

	protected Dictionary<string, EffectRes> mEffectResDic;

	public UIEffectManager()
	{
		mEffectResDic = new Dictionary<string, EffectRes>();
	}

	public void AddEffect(string name, Transform bind, DelegateAddEffect callback, object param, int depth)
	{
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		if (!name.StartsWith("Effect&UI&Prefabs&"))
		{
			name = "Effect&UI&Prefabs&" + name;
		}
		UIEffect uIEffect = new UIEffect(name, bind, callback, param, depth);
		EffectRes value;
		mEffectResDic.TryGetValue(name, out value);
		if (value != null)
		{
			if (value.Res != null)
			{
				uIEffect.Create(value.Res);
				return;
			}
		}
		else
		{
			value = new EffectRes();
			mEffectResDic.Add(name, value);
		}
		value.AddEffect(uIEffect);
		GetResource(name, OnEffectLoaded);
	}

	private void OnEffectLoaded(string name, object res)
	{
		EffectRes value;
		if (mEffectResDic.TryGetValue(name, out value))
		{
			value.CreateAll(res as UnityEngine.Object);
		}
	}

	private void GetResource(string name, Action<string, object> callback)
	{
		if (UEEngineRoot.Root != null && UEEngineRoot.ResMgrImp != null)
		{
			UEEngineRoot.ResMgrImp.GetAsset(name, callback, LOADPRIORITY.LOW);
			return;
		}
		object asset = CommonUtility.GetAsset(name, false);
		if (callback != null)
		{
			callback(name, asset);
		}
	}

	public void OnEffectDestory(string resName)
	{
		EffectRes value;
		if (mEffectResDic.TryGetValue(resName, out value))
		{
			if (value != null && value.GetEffectCount() <= 0 && UEEngineRoot.Root != null && UEEngineRoot.ResMgrImp != null)
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(resName);
			}
			mEffectResDic.Remove(resName);
		}
	}

	public void Release()
	{
		if (mEffectResDic != null)
		{
			Dictionary<string, EffectRes>.Enumerator enumerator = mEffectResDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Clear();
			}
			mEffectResDic.Clear();
		}
	}
}
