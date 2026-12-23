using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEMaterialFade : UEMaterial
	{
		protected float mPercent = 1f;

		protected bool mIsFadeIn;

		protected bool Hide;

		protected bool mInfluenceChild = true;

		protected float mFull = 1f;

		public UEMaterialFade()
		{
			mShaderName = "shader&UEShader&Transparent&Skin_rgb_fade";
			mMaterialType = UEMaterialType.Fade;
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
					mFull = fadeParam.Full;
					if (fadeParam.Entity != null && mIsFadeIn)
					{
						fadeParam.Entity.Visible = true;
					}
					mPercent = mFull / param.TotalTime;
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

		public override void Update()
		{
			base.Update();
			if (base.Enable && null != mMaterial && CanPlay)
			{
				float num = mTime * mPercent;
				if (mIsFadeIn)
				{
					num = mFull - num;
				}
				SetMaterialPower(num);
			}
		}

		protected void SetMaterialPower(float power)
		{
			if (mNewMatDic.Count == 0)
			{
				return;
			}
			Dictionary<Renderer, Material[]>.Enumerator enumerator = mNewMatDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Material[] value = enumerator.Current.Value;
				if (value == null)
				{
					continue;
				}
				for (int i = 0; i < value.Length; i++)
				{
					if (value[i] != null)
					{
						value[i].SetFloat("_Factor", power);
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
					SetMaterialPower(mFull);
				}
			}
		}
	}
}
