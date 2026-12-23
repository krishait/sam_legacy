using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEMaterialRank : UEMaterial
	{
		protected bool mIsSilver;

		private const string silverTexPath = "Texture&TexForShader&monster_silver";

		private const string goldTexPath = "Texture&TexForShader&monster_gold";

		public UEMaterialRank()
		{
			mShaderName = "shader&UEShader&Skin_Monster_GoldOrSilver";
			mMaterialType = UEMaterialType.GoldSilverRank;
		}

		public override void Play()
		{
			base.Play();
			string empty = string.Empty;
			empty = ((!mIsSilver) ? "Texture&TexForShader&monster_gold" : "Texture&TexForShader&monster_silver");
			UEEngineRoot.ResMgr.GetAsset(empty, OnMatCapLoaded);
		}

		public override bool Begin(MaterialParam param)
		{
			mIsSilver = param.IsSilver;
			return base.Begin(param);
		}

		protected override void OnEnabled()
		{
			if (mParam.MatObj != null)
			{
				if (CanPlay)
				{
					SetMaterial(mShaderName);
					string empty = string.Empty;
					empty = ((!mIsSilver) ? "Texture&TexForShader&monster_gold" : "Texture&TexForShader&monster_silver");
					UEEngineRoot.ResMgr.GetAsset(empty, OnMatCapLoaded);
				}
			}
			else
			{
				mEnable = false;
			}
		}

		public override bool ResetMaterial()
		{
			if (!base.ResetMaterial())
			{
				return false;
			}
			string empty = string.Empty;
			empty = ((!mIsSilver) ? "Texture&TexForShader&monster_gold" : "Texture&TexForShader&monster_silver");
			UEEngineRoot.ResMgr.GetAsset(empty, OnMatCapLoaded);
			return true;
		}

		private void OnMatCapLoaded(string resPath, object res)
		{
			if (res == null)
			{
				return;
			}
			Texture texture = res as Texture;
			if (texture == null)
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
				foreach (Material material in value)
				{
					if (material != null && material.HasProperty("_MatCap"))
					{
						material.SetTexture("_MatCap", texture);
					}
				}
			}
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			string empty = string.Empty;
			empty = ((!mIsSilver) ? "Texture&TexForShader&monster_gold" : "Texture&TexForShader&monster_silver");
			UEEngineRoot.ResMgr.ReleaseAssetCallback(empty, OnMatCapLoaded);
			UEEngineRoot.ResMgrImp.ReleaseAsset(empty);
		}
	}
}
