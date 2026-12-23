using System;
using System.Reflection;
using UEEngine;
using UnityEngine;

[Obfuscation(Exclude = true)]
public class UEMaterialTextureConf : MonoBehaviour
{
	private Renderer mPs;

	private MeshRenderer mMr;

	private TrailRenderer mTr;

	public string TexturePathName = string.Empty;

	private bool mDestroy;

	private void Awake()
	{
		if (!string.IsNullOrEmpty(TexturePathName))
		{
			SetRenderInfo();
			SetRenderEnable(false);
			UEEngineRoot.ResMgr.GetAsset(TexturePathName, OnLoadTexture);
		}
	}

	public void SetMatPathName(string pathname)
	{
		TexturePathName = pathname;
	}

	protected void SetRenderInfo()
	{
		ParticleSystem component = base.gameObject.GetComponent<ParticleSystem>();
		if (null != component)
		{
			mPs = component.GetComponent<Renderer>();
		}
		MeshRenderer component2 = base.gameObject.GetComponent<MeshRenderer>();
		if (null != component2)
		{
			mMr = component2;
		}
		TrailRenderer component3 = base.gameObject.GetComponent<TrailRenderer>();
		if (null != component3)
		{
			mTr = component3;
		}
	}

	public void SetRenderEnable(bool enable)
	{
		if (null != mPs)
		{
			mPs.enabled = enable;
		}
		if (null != mMr)
		{
			mMr.enabled = enable;
		}
		if (null != mTr)
		{
			mTr.enabled = enable;
		}
	}

	private void OnDestroy()
	{
		if (!string.IsNullOrEmpty(TexturePathName))
		{
			if (UEEngineRoot.ResMgr != null)
			{
				UEEngineRoot.ResMgr.ReleaseAssetCallback(TexturePathName, OnLoadTexture);
				UEEngineRoot.ResMgr.ReleaseAsset(TexturePathName);
			}
			TexturePathName = null;
		}
		mDestroy = true;
	}

	private void OnLoadTexture(string name, object obj)
	{
		try
		{
			Material material = obj as Material;
			if (null != material && !mDestroy && null != base.gameObject)
			{
				if (null != mPs)
				{
					mPs.sharedMaterial = material;
				}
				if (null != mMr)
				{
					mMr.sharedMaterial = material;
				}
				if (null != mTr)
				{
					mTr.sharedMaterial = material;
				}
				SetRenderEnable(true);
			}
			else
			{
				UEEngineRoot.ResMgr.ReleaseAsset(TexturePathName);
				TexturePathName = null;
			}
			UEGameObjectUtil.Destroy(this);
		}
		catch (Exception ex)
		{
			UELogMan.LogException(ex);
		}
	}
}
