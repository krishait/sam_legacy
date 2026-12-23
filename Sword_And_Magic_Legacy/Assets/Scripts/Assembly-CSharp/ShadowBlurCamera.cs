using System.Collections.Generic;
using UEEngine;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class ShadowBlurCamera : MonoBehaviour
{
	public UEShadowManager _shadowManager;

	public bool isEnableBlur;

	public bool isBase = true;

	private Matrix4x4 _BPV;

	private Material mShadowBlurMaterial;

	protected Camera mCurCamera;

	protected Material shadowBlurMaterial
	{
		get
		{
			if (mShadowBlurMaterial == null || mShadowBlurMaterial.shader == null || mShadowBlurMaterial.shader.name == "Hidden/InternalErrorShader")
			{
				Shader shader = UEMacroConf.GetShader("shader&ImageEffect&ShadowBlur");
				if (shader == null)
				{
					shader = Shader.Find("Hidden/RTShadow");
				}
				if (shader != null)
				{
					if (mShadowBlurMaterial == null)
					{
						mShadowBlurMaterial = new Material(shader);
					}
					else
					{
						mShadowBlurMaterial.shader = shader;
					}
				}
			}
			return mShadowBlurMaterial;
		}
	}

	public bool IsShadowSupported()
	{
		if (!shadowBlurMaterial)
		{
			return false;
		}
		if (!shadowBlurMaterial.shader || shadowBlurMaterial.shader.name == "Hidden/InternalErrorShader")
		{
			return false;
		}
		return shadowBlurMaterial.shader.isSupported;
	}

	private void Awake()
	{
		mCurCamera = GetComponent<Camera>();
	}

	private void OnPostRender()
	{
		if (_shadowManager == null || _shadowManager.ProjectorMaterial == null || mCurCamera == null || _shadowManager.GetShadowLv() == UEShadowManager.ShadowLv.CIRCLE_ALL)
		{
			return;
		}
		if (isBase)
		{
			if (isEnableBlur && IsShadowSupported())
			{
				Graphics.Blit(mCurCamera.targetTexture, mCurCamera.targetTexture, shadowBlurMaterial, 0);
			}
			_shadowManager.ProjectorMaterial.SetTexture(UEMaterialUtil.Property_ShadowTex, mCurCamera.targetTexture);
			List<Material> shadowReceiverMaterials = _shadowManager.GetShadowReceiverMaterials();
			if (shadowReceiverMaterials != null)
			{
				for (int i = 0; i < shadowReceiverMaterials.Count; i++)
				{
					if (shadowReceiverMaterials[i] != null)
					{
						shadowReceiverMaterials[i].SetTexture(UEMaterialUtil.Property_ShadowTex, _shadowManager.GetShadowRT());
					}
				}
			}
		}
		if (_shadowManager.GetShadowLv() == UEShadowManager.ShadowLv.CIRCLE_ALL || _shadowManager._shadowData.Count <= 0)
		{
			return;
		}
		_BPV = UEShadowManager.GetInstance().BiasMatrix * mCurCamera.projectionMatrix * mCurCamera.worldToCameraMatrix;
		if (isBase)
		{
			Shader.SetGlobalMatrix("_ShadowProjectorMatrix", _BPV);
			Vector3 sunFwd = mCurCamera.transform.forward.normalized;
			float depthRange = Mathf.Max(1f, mCurCamera.farClipPlane - mCurCamera.nearClipPlane);
			Shader.SetGlobalVector("_ShadowLightDir", new Vector4(sunFwd.x, sunFwd.y, sunFwd.z, depthRange));
		}
		_shadowManager.ProjectorMaterial.SetMatrix((!isBase) ? UEMaterialUtil.Property_ProjectorMatrix2 : UEMaterialUtil.Property_ProjectorMatrix, _BPV);
		List<Material> shadowReceiverMaterials2 = _shadowManager.GetShadowReceiverMaterials();
		if (shadowReceiverMaterials2 != null)
		{
			for (int j = 0; j < shadowReceiverMaterials2.Count; j++)
			{
				if (shadowReceiverMaterials2[j] != null && isBase)
				{
					shadowReceiverMaterials2[j].SetMatrix(UEMaterialUtil.Property_ProjectorMatrix, _BPV);
				}
			}
		}
		_shadowManager.SetShadowReceiverObjMaterial();
	}

	private void OnDestroy()
	{
		if (mShadowBlurMaterial != null)
		{
			UEMonoTools.Destroy(mShadowBlurMaterial);
			mShadowBlurMaterial = null;
		}
	}
}
