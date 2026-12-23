using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEMaterialChill : UEMaterial
	{
		private const string chillTexPath = "Texture&TexForShader&chill";

		public UEMaterialChill()
		{
			mShaderName = "shader&UEShader&Skin_chill";
			mMaterialType = UEMaterialType.CHILL;
		}

		public override void Play()
		{
			base.Play();
			UEEngineRoot.ResMgr.GetAsset("Texture&TexForShader&chill", OnMatCapLoaded);
		}

		public override bool Begin(MaterialParam param)
		{
			return base.Begin(param);
		}

		protected override void OnEnabled()
		{
			if (mParam.MatObj != null)
			{
				if (CanPlay)
				{
					SetMaterial(mShaderName);
					UEEngineRoot.ResMgr.GetAsset("Texture&TexForShader&chill", OnMatCapLoaded);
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
			UEEngineRoot.ResMgr.GetAsset("Texture&TexForShader&chill", OnMatCapLoaded);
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
					if (material != null && material.HasProperty("_ChillTex"))
					{
						material.SetTexture("_ChillTex", texture);
					}
				}
			}
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			UEEngineRoot.ResMgr.ReleaseAssetCallback("Texture&TexForShader&chill", OnMatCapLoaded);
			UEEngineRoot.ResMgrImp.ReleaseAsset("Texture&TexForShader&chill");
		}
	}
}
