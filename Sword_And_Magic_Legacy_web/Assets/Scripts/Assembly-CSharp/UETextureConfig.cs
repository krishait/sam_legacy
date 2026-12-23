using System;
using System.Collections.Generic;
using System.Reflection;
using UEEngine;
using UnityEngine;

[Obfuscation(Exclude = true)]
public class UETextureConfig : MonoBehaviour
{
	[SerializeField]
	public List<MaterialTextureArray> TextureArray;

	private Renderer mPs;

	private bool mDestroy;

	public Action IsLoaded;

	public void Start()
	{
		if (TextureArray != null && TextureArray.Count != 0)
		{
			SetRenderInfo();
			SetRenderEnable(false);
			for (int i = 0; i < TextureArray.Count; i++)
			{
				TextureArray[i].Loaded = false;
				UEEngineRoot.ResMgr.GetAsset(TextureArray[i].TexturePathName, OnLoadTexture);
			}
		}
	}

	public void StartLoad(LOAD_ASYNC async)
	{
		if (TextureArray != null && TextureArray.Count != 0)
		{
			SetRenderInfo();
			SetRenderEnable(false);
			for (int i = 0; i < TextureArray.Count; i++)
			{
				TextureArray[i].Loaded = false;
				UEEngineRoot.ResMgr.GetAsset(TextureArray[i].TexturePathName, OnLoadTexture, LOADPRIORITY.NORMAL, ASSET_STAY_TYPE.USE_LIFE, async);
			}
		}
	}

	public void Clone(UETextureConfig conf)
	{
		if (!(null == conf))
		{
			TextureArray = new List<MaterialTextureArray>(conf.TextureArray);
		}
	}

	protected void SetRenderInfo()
	{
		ParticleSystem component = base.gameObject.GetComponent<ParticleSystem>();
		if (null != component)
		{
			mPs = component.GetComponent<Renderer>();
			return;
		}
		MeshRenderer component2 = base.gameObject.GetComponent<MeshRenderer>();
		if (null != component2)
		{
			mPs = component2;
			return;
		}
		TrailRenderer component3 = base.gameObject.GetComponent<TrailRenderer>();
		if (null != component3)
		{
			mPs = component3;
			return;
		}
		SkinnedMeshRenderer component4 = base.gameObject.GetComponent<SkinnedMeshRenderer>();
		if (null != component4)
		{
			mPs = component4;
		}
	}

	public void SetRenderEnable(bool enable)
	{
		if (null != mPs)
		{
			mPs.enabled = enable;
		}
		else
		{
			UELogMan.LogError("set render enable error :" + base.gameObject.name);
		}
	}

	public void OnDestroy()
	{
		mDestroy = true;
		if (TextureArray == null || TextureArray.Count == 0)
		{
			return;
		}
		if (UEEngineRoot.ResMgr != null)
		{
			for (int i = 0; i < TextureArray.Count; i++)
			{
				if (!UEEngineRoot.ResMgr.ReleaseAssetCallback(TextureArray[i].TexturePathName, OnLoadTexture))
				{
					UEEngineRoot.ResMgr.ReleaseAsset(TextureArray[i].TexturePathName);
				}
			}
		}
		TextureArray.Clear();
		TextureArray = null;
		IsLoaded = null;
	}

	private void OnLoadTexture(string name, object obj)
	{
		Texture2D value = obj as Texture2D;
		if (obj == null || mDestroy || null == base.gameObject)
		{
			return;
		}
		if (null != mPs && mPs.sharedMaterials != null)
		{
			for (int i = 0; i < mPs.sharedMaterials.Length; i++)
			{
				Material material = mPs.sharedMaterials[i];
				if (!(null == material))
				{
					MaterialTextureArray materialTextureArray = GetMaterialTextureArray(material.name, name);
					if (materialTextureArray == null)
					{
						UELogMan.LogError("get mat error by mat name: " + material.name + " texname: " + name);
						continue;
					}
					if (!material.HasProperty(materialTextureArray.TextureName))
					{
						UELogMan.LogError("mat not has property by mat name: " + material.name + " texname: " + name);
						continue;
					}
					material.SetTexture(materialTextureArray.TextureName, value);
					materialTextureArray.Loaded = true;
				}
			}
		}
		if (IsAllLoaded())
		{
			SetRenderEnable(true);
			if (IsLoaded != null)
			{
				IsLoaded();
			}
		}
	}

	public bool IsAllLoaded()
	{
		for (int i = 0; i < TextureArray.Count; i++)
		{
			if (!TextureArray[i].Loaded)
			{
				return false;
			}
		}
		return true;
	}

	private MaterialTextureArray GetMaterialTextureArray(string matname, string texturepathname)
	{
		for (int i = 0; i < TextureArray.Count; i++)
		{
			if (matname.Contains(TextureArray[i].MaterialName) && TextureArray[i].TexturePathName.Equals(texturepathname))
			{
				return TextureArray[i];
			}
		}
		return null;
	}

	private string GetTextureName(string texturepathname)
	{
		if (TextureArray == null)
		{
			return null;
		}
		for (int i = 0; i < TextureArray.Count; i++)
		{
			if (TextureArray[i].TexturePathName.Equals(texturepathname))
			{
				return TextureArray[i].TextureName;
			}
		}
		return null;
	}
}
