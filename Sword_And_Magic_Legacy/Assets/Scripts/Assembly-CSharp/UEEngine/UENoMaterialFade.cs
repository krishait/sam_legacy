using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UENoMaterialFade : UEMaterial
	{
		private const string FADE_PARAM_NAME = "_alpha";

		protected float mPercent = 1f;

		protected bool mIsFadeIn;

		protected bool Hide;

		protected bool mInfluenceChild = true;

		public UENoMaterialFade()
		{
			mMaterialType = UEMaterialType.NoMaterialFade;
		}

		public override bool Begin(MaterialParam param)
		{
			if (base.Begin(param))
			{
				FadeParam fadeParam = param as FadeParam;
				if (fadeParam != null)
				{
					Hide = fadeParam.Hide;
					mIsFadeIn = fadeParam.IsFadeIn;
					mInfluenceChild = fadeParam.InfluenceChild;
					mPercent = 1f / param.TotalTime;
					if (fadeParam.Entity != null && mIsFadeIn)
					{
						fadeParam.Entity.Visible = true;
					}
					InitFade();
				}
				else
				{
					base.Enable = false;
				}
				return true;
			}
			return false;
		}

		public override void Play()
		{
			base.Play();
			InitFade();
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
					if (value[i] != null && value[i].HasProperty("_alpha"))
					{
						float value2 = ((!mIsFadeIn) ? 0f : 1f);
						value[i].SetFloat("_alpha", value2);
					}
				}
			}
			mOldMatDic.Clear();
			OnSetMaterialRecoverFinished();
		}

		public override void Update()
		{
			base.Update();
			if (base.Enable && CanPlay)
			{
				float num = mTime * mPercent;
				if (mIsFadeIn)
				{
					num = 1f - num;
				}
				SetMaterialPower(num);
			}
		}

		protected void SetMaterialPower(float power)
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
					if (value[i] != null && value[i].HasProperty("_alpha"))
					{
						value[i].SetFloat("_alpha", power);
					}
				}
			}
		}

		protected void InitFade()
		{
			if (CanPlay)
			{
				if (mIsFadeIn)
				{
					SetMaterialPower(0f);
				}
				else
				{
					SetMaterialPower(1f);
				}
			}
		}
	}
}
