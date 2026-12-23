using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEReflectionObj : MonoBehaviour
{
	public int m_TextureSize = 256;

	public float m_ClipPlaneOffset = 0.07f;

	public LayerMask m_ReflectLayers = -1;

	private Dictionary<Camera, Camera> m_ReflectionCameras = new Dictionary<Camera, Camera>();

	private RenderTexture m_ReflectionTexture;

	private int m_OldReflectionTextureSize;

	private static bool s_InsideWater;

	private Material _new_mat;

	public void OnWillRenderObject()
	{
		if (!base.enabled || !GetComponent<Renderer>() || !GetComponent<Renderer>().sharedMaterial || !GetComponent<Renderer>().enabled)
		{
			return;
		}
		Camera main = Camera.main;
		if ((bool)main && !s_InsideWater)
		{
			s_InsideWater = true;
			if (!FindHardwareWaterSupport())
			{
				base.enabled = false;
			}
			Camera reflectionCamera;
			CreateWaterObjects(main, out reflectionCamera);
			Vector3 position = base.transform.position;
			Vector3 up = base.transform.up;
			UpdateCameraModes(main, reflectionCamera);
			float w = 0f - Vector3.Dot(up, position) - m_ClipPlaneOffset;
			Vector4 plane = new Vector4(up.x, up.y, up.z, w);
			Matrix4x4 reflectionMat = Matrix4x4.zero;
			CalculateReflectionMatrix(ref reflectionMat, plane);
			Vector3 position2 = main.transform.position;
			Vector3 position3 = reflectionMat.MultiplyPoint(position2);
			reflectionCamera.worldToCameraMatrix = main.worldToCameraMatrix * reflectionMat;
			reflectionCamera.cullingMask = -2321 & m_ReflectLayers.value;
			reflectionCamera.targetTexture = m_ReflectionTexture;
			GL.invertCulling = true;
			reflectionCamera.transform.position = position3;
			Vector3 eulerAngles = main.transform.eulerAngles;
			reflectionCamera.transform.eulerAngles = new Vector3(0f - eulerAngles.x, eulerAngles.y, eulerAngles.z);
			reflectionCamera.Render();
			GL.invertCulling = false;
			if (_new_mat != null)
			{
				_new_mat.SetTexture("_ReflectionTex", m_ReflectionTexture);
			}
			s_InsideWater = false;
		}
	}

	private void OnDisable()
	{
		if (m_ReflectionTexture != null)
		{
			m_ReflectionTexture.Release();
			UEGameObjectUtil.Destroy(m_ReflectionTexture);
			m_ReflectionTexture = null;
		}
		if (_new_mat != null)
		{
			_new_mat = null;
		}
		foreach (KeyValuePair<Camera, Camera> reflectionCamera in m_ReflectionCameras)
		{
			if (reflectionCamera.Value != null)
			{
				if (reflectionCamera.Value.targetTexture != null)
				{
					reflectionCamera.Value.targetTexture.Release();
					reflectionCamera.Value.targetTexture = null;
				}
				if (reflectionCamera.Value.gameObject != null)
				{
					UEGameObjectUtil.Destroy(reflectionCamera.Value.gameObject);
				}
			}
		}
		m_ReflectionCameras.Clear();
	}

	private void UpdateCameraModes(Camera src, Camera dest)
	{
		if (!(dest == null))
		{
			dest.clearFlags = src.clearFlags;
			dest.backgroundColor = src.backgroundColor;
			dest.farClipPlane = src.farClipPlane;
			dest.nearClipPlane = src.nearClipPlane;
			dest.orthographic = src.orthographic;
			dest.fieldOfView = src.fieldOfView;
			dest.aspect = src.aspect;
			dest.orthographicSize = src.orthographicSize;
		}
	}

	private void CreateWaterObjects(Camera currentCamera, out Camera reflectionCamera)
	{
		reflectionCamera = null;
		if (m_ReflectionTexture == null || m_OldReflectionTextureSize != m_TextureSize)
		{
			if (m_ReflectionTexture != null)
			{
				m_ReflectionTexture.DiscardContents();
				m_ReflectionTexture.Release();
				UEGameObjectUtil.Destroy(m_ReflectionTexture);
				m_ReflectionTexture = null;
			}
			RenderTextureFormat format = RenderTextureFormat.ARGB4444;
			if (!SystemInfo.SupportsRenderTextureFormat(format))
			{
				format = RenderTextureFormat.Default;
			}
			m_ReflectionTexture = new RenderTexture(m_TextureSize, m_TextureSize, 16, format);
			m_ReflectionTexture.name = "__WaterReflection" + GetHashCode();
			m_ReflectionTexture.isPowerOfTwo = true;
			m_OldReflectionTextureSize = m_TextureSize;
		}
		m_ReflectionCameras.TryGetValue(currentCamera, out reflectionCamera);
		if (reflectionCamera == null)
		{
			GameObject gameObject = UEGameObjectUtil.NewGameObject("Water Refl Camera id" + GetHashCode() + " for " + currentCamera.GetHashCode(), typeof(Camera));
			reflectionCamera = gameObject.GetComponent<Camera>();
			reflectionCamera.enabled = false;
			reflectionCamera.useOcclusionCulling = true;
			reflectionCamera.transform.position = base.transform.position;
			reflectionCamera.transform.rotation = base.transform.rotation;
			m_ReflectionCameras.Add(currentCamera, reflectionCamera);
		}
	}

	private bool FindHardwareWaterSupport()
	{
		if (GetComponent<Renderer>() == null)
		{
			return false;
		}
		_new_mat = GetComponent<Renderer>().material;
		if (_new_mat == null)
		{
			return false;
		}
		return true;
	}

	private static float sgn(float a)
	{
		if (a > 0f)
		{
			return 1f;
		}
		if (a < 0f)
		{
			return -1f;
		}
		return 0f;
	}

	private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
	{
		Vector3 v = pos + normal * m_ClipPlaneOffset;
		Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
		Vector3 lhs = worldToCameraMatrix.MultiplyPoint(v);
		Vector3 rhs = worldToCameraMatrix.MultiplyVector(normal).normalized * sideSign;
		return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
	}

	private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
	{
		reflectionMat.m00 = 1f - 2f * plane[0] * plane[0];
		reflectionMat.m01 = -2f * plane[0] * plane[1];
		reflectionMat.m02 = -2f * plane[0] * plane[2];
		reflectionMat.m03 = -2f * plane[3] * plane[0];
		reflectionMat.m10 = -2f * plane[1] * plane[0];
		reflectionMat.m11 = 1f - 2f * plane[1] * plane[1];
		reflectionMat.m12 = -2f * plane[1] * plane[2];
		reflectionMat.m13 = -2f * plane[3] * plane[1];
		reflectionMat.m20 = -2f * plane[2] * plane[0];
		reflectionMat.m21 = -2f * plane[2] * plane[1];
		reflectionMat.m22 = 1f - 2f * plane[2] * plane[2];
		reflectionMat.m23 = -2f * plane[3] * plane[2];
		reflectionMat.m30 = 0f;
		reflectionMat.m31 = 0f;
		reflectionMat.m32 = 0f;
		reflectionMat.m33 = 1f;
	}
}
