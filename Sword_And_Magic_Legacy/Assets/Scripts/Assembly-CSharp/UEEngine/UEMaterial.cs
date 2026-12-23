using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEMaterial
	{
		protected bool mEnable;

		protected Shader mShader;

		protected Material mMaterial;

		protected float mTime;

		protected string mShaderName = string.Empty;

		protected bool mLasting = true;

		protected bool mMatSeted;

		protected UEMaterialType mMaterialType;

		protected bool CanPlay = true;

		protected MaterialParam mParam;

		protected List<RenderMatinfo> mLstOldMat = new List<RenderMatinfo>();

		protected List<RenderMatinfo> mLstNewMat = new List<RenderMatinfo>();

		protected Dictionary<Renderer, Material[]> mOldMatDic = new Dictionary<Renderer, Material[]>();

		protected Dictionary<Renderer, Material[]> mNewMatDic = new Dictionary<Renderer, Material[]>();

		public UEMaterialType MaterialType
		{
			get
			{
				return mMaterialType;
			}
		}

		public Action<MaterialParam> OnRecoverCallBack { get; set; }

		public bool Enable
		{
			get
			{
				return mEnable;
			}
			set
			{
				SetEnable(value);
			}
		}

		public bool Continued
		{
			get
			{
				return mLasting;
			}
		}

		public bool MaterialSeted
		{
			get
			{
				return mMatSeted;
			}
		}

		public virtual void Play()
		{
			if (Enable)
			{
				RecoverMaterial();
			}
			CanPlay = true;
			SetMaterial(mShaderName);
		}

		public virtual void Pause()
		{
			RecoverMaterial();
		}

		public virtual bool ResetMaterial()
		{
			if (!mMatSeted)
			{
				return false;
			}
			if (null == mMaterial || null == mParam.MatObj)
			{
				mEnable = false;
				return false;
			}
			if (mOldMatDic == null || mNewMatDic == null)
			{
				return false;
			}
			List<Renderer> activeRender = GetActiveRender();
			if (activeRender != null)
			{
				for (int i = 0; i < activeRender.Count; i++)
				{
					Renderer renderer = activeRender[i];
					if (mNewMatDic.ContainsKey(renderer) && IsTheSameMaterial(mNewMatDic[renderer], renderer.sharedMaterials))
					{
						Material[] value = null;
						if (mOldMatDic.TryGetValue(renderer, out value))
						{
							renderer.sharedMaterials = value;
						}
					}
				}
			}
			mOldMatDic.Clear();
			ChangeMaterial();
			return true;
		}

		protected bool IsTheSameMaterial(Material[] left, Material[] right)
		{
			if (left == null || right == null)
			{
				return false;
			}
			if (left.Length != right.Length)
			{
				return false;
			}
			bool result = true;
			for (int i = 0; i < left.Length; i++)
			{
				if (left[i] != right[i])
				{
					result = false;
					break;
				}
			}
			return result;
		}

		protected virtual void SetMaterial(string shaderName)
		{
			if (!CreateMaterial(shaderName))
			{
				mEnable = false;
				return;
			}
			if (null == mMaterial || null == mParam.MatObj)
			{
				mEnable = false;
				return;
			}
			ChangeMaterial();
			mMatSeted = true;
		}

		protected void ChangeMaterial()
		{
			List<Renderer> activeRender = GetActiveRender();
			if (activeRender == null)
			{
				mEnable = false;
				return;
			}
			ClearMaterial();
			for (int i = 0; i < activeRender.Count; i++)
			{
				Renderer renderer = activeRender[i];
				Material[] value = null;
				if (!mOldMatDic.TryGetValue(renderer, out value))
				{
					mOldMatDic.Add(renderer, renderer.sharedMaterials);
				}
				value = null;
				if (!mNewMatDic.TryGetValue(renderer, out value))
				{
					value = new Material[renderer.sharedMaterials.Length];
					for (int j = 0; j < renderer.sharedMaterials.Length; j++)
					{
						Material material = InstantiateMaterial(renderer.sharedMaterials[j]);
						if (material != null)
						{
							value[j] = material;
						}
					}
					mNewMatDic.Add(renderer, value);
				}
				else
				{
					value = mNewMatDic[renderer];
				}
				renderer.sharedMaterials = value;
			}
		}

		protected virtual bool CreateMaterial(string shaderName)
		{
			if (null != mShader)
			{
				return true;
			}
			mShader = UEMacroConf.GetShader(shaderName + "_Android");
			if (mShader == null)
			{
				mShader = UEMacroConf.GetShader(shaderName);
			}
			if (null == mShader)
			{
				return false;
			}
			if (null != mMaterial)
			{
				UnityEngine.Object.Destroy(mMaterial);
				mMaterial = null;
			}
			mMaterial = new Material(mShader);
			return true;
		}

		protected virtual void RecoverMaterial()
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
			List<Renderer> activeRender = GetActiveRender();
			if (activeRender != null)
			{
				for (int i = 0; i < activeRender.Count; i++)
				{
					Renderer renderer = activeRender[i];
					if (mOldMatDic.ContainsKey(renderer))
					{
						renderer.sharedMaterials = mOldMatDic[renderer];
					}
				}
			}
			mOldMatDic.Clear();
			OnSetMaterialRecoverFinished();
		}

		internal virtual void OnSetMaterialFinished()
		{
		}

		protected virtual void OnSetMaterialRecoverFinished()
		{
			if (OnRecoverCallBack != null)
			{
				OnRecoverCallBack(mParam);
			}
		}

		public virtual void OnDestroy()
		{
			RecoverMaterial();
			mParam = null;
			mShader = null;
			if (null != mMaterial)
			{
				UEGameObjectUtil.Destroy(mMaterial);
				mMaterial = null;
			}
			Dictionary<Renderer, Material[]>.Enumerator enumerator = mOldMatDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				int num = enumerator.Current.Value.Length;
				for (int i = 0; i < num; i++)
				{
					if (enumerator.Current.Value[i] != null)
					{
						UEGameObjectUtil.Destroy(enumerator.Current.Value[i]);
						enumerator.Current.Value[i] = null;
					}
				}
			}
			mOldMatDic.Clear();
			enumerator = mNewMatDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				int num2 = enumerator.Current.Value.Length;
				for (int j = 0; j < num2; j++)
				{
					if (enumerator.Current.Value[j] != null)
					{
						UEGameObjectUtil.Destroy(enumerator.Current.Value[j]);
						enumerator.Current.Value[j] = null;
					}
				}
			}
			mNewMatDic.Clear();
		}

		public virtual bool Begin(MaterialParam param)
		{
			if (param == null)
			{
				return false;
			}
			mParam = param;
			CanPlay = param.CanPlay;
			mTime = param.TotalTime;
			mLasting = param.Continued;
			Enable = true;
			return true;
		}

		public virtual void Update()
		{
			if (!mLasting && Enable)
			{
				mTime -= UEEngineRoot.RealTime.DeltaTime;
				if (mTime < 0f)
				{
					Enable = false;
				}
			}
		}

		protected List<Renderer> GetActiveRender()
		{
			if (mParam.Entity != null)
			{
				return mParam.Entity.GetActiveRenderer();
			}
			List<Renderer> list = new List<Renderer>();
			if (null == mParam.MatObj)
			{
				return list;
			}
			Renderer[] componentsInChildren = mParam.MatObj.GetComponentsInChildren<Renderer>(true);
			if (componentsInChildren == null)
			{
				return null;
			}
			foreach (Renderer renderer in componentsInChildren)
			{
				if (renderer.transform.gameObject.layer != 9 && renderer.transform.gameObject.layer != 8 && (renderer is MeshRenderer || renderer is SkinnedMeshRenderer))
				{
					if (renderer.GetComponent<HuTiUVAnimation>() != null || renderer.GetComponentInParent<HuTiUVAnimation>() != null)
					{
						continue;
					}
					list.Add(renderer);
				}
			}
			return list;
		}

		protected Material InstantiateMaterial(Material mat)
		{
			if (null == mat)
			{
				return null;
			}
			Material material = null;
			if (mat.shader.name.EndsWith("_Android"))
			{
				if (null == mMaterial)
				{
					return null;
				}
				material = UEGameObjectUtil.Instantiate(mMaterial) as Material;
				if (material.HasProperty("_AlphaTex") && mat.HasProperty("_AlphaTex"))
				{
					material.SetTexture("_AlphaTex", mat.GetTexture("_AlphaTex"));
				}
			}
			else
			{
				if (null == mMaterial)
				{
					return null;
				}
				material = UEGameObjectUtil.Instantiate(mMaterial) as Material;
			}
			material.SetTexture("_MainTex", mat.mainTexture);
			if (mat.HasProperty("_MainTex_ST"))
			{
				material.SetVector("_MainTex_ST", mat.GetVector("_MainTex_ST"));
			}
			return material;
		}

		protected void ClearMaterial()
		{
			mOldMatDic.Clear();
			Dictionary<Renderer, Material[]>.Enumerator enumerator = mNewMatDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				int num = enumerator.Current.Value.Length;
				for (int i = 0; i < num; i++)
				{
					if (enumerator.Current.Value[i] != null)
					{
						UEGameObjectUtil.Destroy(enumerator.Current.Value[i]);
						enumerator.Current.Value[i] = null;
					}
				}
			}
			mNewMatDic.Clear();
		}

		private void SetEnable(bool bEnable)
		{
			if (mEnable != bEnable)
			{
				mEnable = bEnable;
				if (mEnable)
				{
					OnEnabled();
				}
				else
				{
					OnDisabled();
				}
			}
		}

		protected virtual void OnEnabled()
		{
			if (mParam.MatObj != null)
			{
				if (CanPlay)
				{
					SetMaterial(mShaderName);
				}
			}
			else
			{
				mEnable = false;
			}
		}

		protected virtual void OnDisabled()
		{
			RecoverMaterial();
			mParam.HideEntity();
		}

		public static UEMaterial CreateMat(UEMaterialType type)
		{
			UEMaterial result = null;
			switch (type)
			{
			case UEMaterialType.GoldSilverRank:
				result = new UEMaterialRank();
				break;
			case UEMaterialType.Dissolve:
				result = new UEMaterialDissolve();
				break;
			case UEMaterialType.Fade:
				result = new UEMaterialFade();
				break;
			case UEMaterialType.Invincible:
				result = new UEMaterialInvincible();
				break;
			case UEMaterialType.Voilent:
				result = new UEMaterialVoilent();
				break;
			case UEMaterialType.Transparent:
				result = new UEMaterialTransparent();
				break;
			case UEMaterialType.Gray:
				result = new UEMaterialGray();
				break;
			case UEMaterialType.HighLight:
				result = new UEMaterialHighLight();
				break;
			case UEMaterialType.CHILL:
				result = new UEMaterialChill();
				break;
			case UEMaterialType.Shield:
				result = new UEMaterialShield();
				break;
			case UEMaterialType.Immune:
				result = new UEMaterialImmune();
				break;
			case UEMaterialType.NoMaterialFade:
				result = new UENoMaterialFade();
				break;
			case UEMaterialType.ReflectDamage:
				result = new UEMaterialReflectDamage();
				break;
			case UEMaterialType.Blink:
				result = new UEMaterialBlink();
				break;
			case UEMaterialType.TransparentOneMinusAlpha:
				result = new UEMaterialTransparentOneMinusAlpha();
				break;
			}
			return result;
		}
	}
}
