using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEMaterialHighLight : UEMaterial
	{
		public Vector4 FlashColor = new Vector4(0.5f, 0.5f, 0.5f, 1f);

		protected float mPercent = 1f;

		public UEMaterialHighLight()
		{
			mMaterialType = UEMaterialType.HighLight;
		}

		public override bool Begin(MaterialParam param)
		{
			if (param == null)
			{
				return false;
			}
			mPercent = 1f / param.TotalTime;
			return base.Begin(param);
		}

		protected override void SetMaterial(string shaderName)
		{
			if (mNewMatDic.Count > 0 || null == mParam.MatObj)
			{
				mEnable = false;
				return;
			}
			List<Renderer> activeRender = GetActiveRender();
			if (activeRender == null)
			{
				mEnable = false;
				return;
			}
			for (int i = 0; i < activeRender.Count; i++)
			{
				Renderer renderer = activeRender[i];
				Material[] value = null;
				if (!mOldMatDic.TryGetValue(renderer, out value))
				{
					mOldMatDic.Add(renderer, renderer.sharedMaterials);
				}
			}
			mMatSeted = true;
		}

		public override void Update()
		{
			base.Update();
			if (base.Enable && CanPlay)
			{
				float num = mTime * mPercent;
				SetProperty(1f - num);
			}
		}

		protected override void RecoverMaterial()
		{
			if (!mMatSeted)
			{
				return;
			}
			mMatSeted = false;
			if (mOldMatDic == null)
			{
				return;
			}
			Dictionary<Renderer, Material[]>.Enumerator enumerator = mOldMatDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Material[] value = enumerator.Current.Value;
				if (value == null)
				{
					continue;
				}
				for (int i = 0; i < value.Length; i++)
				{
					if (null != value[i] && value[i].HasProperty("_flash"))
					{
						value[i].SetFloat("_flash", 0f);
					}
				}
			}
			mOldMatDic.Clear();
			OnSetMaterialRecoverFinished();
		}

		protected void SetProperty(float power)
		{
			if (mOldMatDic.Count == 0)
			{
				return;
			}
			Dictionary<Renderer, Material[]>.Enumerator enumerator = mOldMatDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Material[] value = enumerator.Current.Value;
				if (value == null)
				{
					continue;
				}
				for (int i = 0; i < value.Length; i++)
				{
					if (null != value[i] && value[i].HasProperty("_flash"))
					{
						value[i].SetFloat("_flash", power);
					}
				}
			}
		}
	}
}
