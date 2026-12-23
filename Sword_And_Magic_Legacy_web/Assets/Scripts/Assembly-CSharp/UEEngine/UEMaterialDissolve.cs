using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEMaterialDissolve : UEMaterial
	{
		protected float mPercent = 1f;

		protected Texture2D mDissolveTexture;

		public Color DissolveColor = Color.red;

		public DissolveType DissolveType;

		public string DissolveTexture;

		public bool Hide;

		public bool AntiSolvent;

		protected float mTotalTime;

		public UEMaterialDissolve()
		{
			mShaderName = "shader&Geometry&MobileDissolveUnlit";
			mMaterialType = UEMaterialType.Dissolve;
		}

		public override bool Begin(MaterialParam param)
		{
			DissolveParam dissolveParam = param as DissolveParam;
			if (dissolveParam == null)
			{
				return false;
			}
			if (dissolveParam.isBuilding)
			{
				mShaderName = "shader&Geometry&MobileDissolveUnlitBuilding";
			}
			DissolveColor = dissolveParam.DissolveColor;
			DissolveType = dissolveParam.DissolveType;
			DissolveTexture = dissolveParam.DissolveTexture;
			Hide = dissolveParam.Hide;
			AntiSolvent = dissolveParam.AntiSolvent;
			mTotalTime = dissolveParam.TotalTime;
			mPercent = 1f / mTotalTime;
			SetShaderNameByType();
			return base.Begin(param);
		}

		protected override bool CreateMaterial(string shaderName)
		{
			base.CreateMaterial(shaderName);
			if (null != mMaterial)
			{
				if (mMaterial.HasProperty("_DissolveEmissionColor"))
				{
					mMaterial.SetColor("_DissolveEmissionColor", DissolveColor);
				}
				if (mMaterial.HasProperty("_DissolveTex"))
				{
					mMaterial.SetTexture("_DissolveTex", mDissolveTexture);
				}
			}
			return true;
		}

		protected override void OnDisabled()
		{
			if (mParam.MatObj != null && Hide)
			{
				mParam.MatObj.SetActive(false);
			}
			base.OnDisabled();
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			UEEngineRoot.ResMgrImp.ReleaseAsset("Texture&Dissolve&dissolvePatternUniform");
			mDissolveTexture = null;
		}

		public override void Update()
		{
			base.Update();
			if (base.Enable && null != mMaterial && CanPlay)
			{
				float num = mTime;
				if (!AntiSolvent)
				{
					num = mTotalTime - num;
				}
				SetMaterialPower(num * mPercent);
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
					if (null != value[i] && value[i].HasProperty("_DissolvePower"))
					{
						value[i].SetFloat("_DissolvePower", power);
					}
				}
			}
		}

		protected void SetShaderNameByType()
		{
			string assetname = "Texture&Dissolve&dissolvePatternUniform";
			UEEngineRoot.ResMgr.GetAsset(assetname, OnLoadTexture);
		}

		protected void OnLoadTexture(string name, object obj)
		{
			mDissolveTexture = obj as Texture2D;
			if (null == mDissolveTexture)
			{
				UELogMan.LogError("Load Dissolve Texture error!");
				base.Enable = false;
			}
		}
	}
}
