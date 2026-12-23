using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEShadowManager
	{
		public enum ShadowLv
		{
			CIRCLE_ALL = 0,
			HOST_REALTIME_OTHER_CIRCLE = 1,
			REALTIME_ALL = 2
		}

		public class ShadowData
		{
			public UEActorEntity _shadowCaster;

			public ShadowPlaneData _shadowPlaneObj;

			public int lastLayer = -1;

			public void OnDestroy()
			{
				if (_shadowPlaneObj != null)
				{
					_shadowPlaneObj.shadowCaster = null;
					_shadowPlaneObj = null;
				}
				if (lastLayer >= 0 && _shadowCaster != null && _shadowCaster != null)
				{
					_shadowCaster.Layer = lastLayer;
					lastLayer = -1;
				}
				_shadowCaster = null;
			}
		}

		public class ShadowPlaneData
		{
			public GameObject plane;

			public UEActorEntity shadowCaster;

			public void Destroy()
			{
				if (plane != null)
				{
					UEMonoTools.Destroy(plane);
					plane = null;
				}
				shadowCaster = null;
			}

			public bool IsFree()
			{
				return plane != null && shadowCaster == null;
			}

			public void SetPlaneScale(float scale)
			{
				plane.transform.localScale = Vector3.one * scale;
			}

			public void SetVisible(bool visible)
			{
				if (plane != null && plane.activeInHierarchy != visible)
				{
					plane.SetActive(visible);
				}
			}

			public void SetPos(Vector3 pos)
			{
				if (plane != null)
				{
					plane.transform.position = pos;
				}
			}
		}

		private static UEShadowManager instance;

		public const float SHOW_SHADOW_RADIUS_SQR = 400f;

		public List<ShadowData> _shadowData = new List<ShadowData>();

		public List<ShadowPlaneData> _shadowPlanePool = new List<ShadowPlaneData>();

		public Matrix4x4 BiasMatrix;

		private int shadowPlanePoolMaxCount = 30;

		private GameObject _shadowPrefab;

		private Transform _shadowRoot;

		private ShadowLv shadowLvl;

		private int realTimeTexSize_low = 1024;

		private int realTimeTexSize_high = 4096;

		private Camera _shadowCam;

		private Camera _shadowCam2;

		private RenderTexture _shadowRt;

		private bool _shadowEnable;

		private Mesh receiverMesh;

		private float createMeshDistance = 10f;

		private Vector3 lastCreateMeshPos = Vector3.zero;

		private Vector3 shadowRegionSize = new Vector3(90f, 24f, 90f);

		private Vector3 shadowRegionPos = Vector3.zero;

		private MeshFilter shadowMeshFilter;

		private MeshRenderer shadowMeshRenderer;

		private GameObject shadowMeshObj;

		private Quaternion sunDir;

		private List<ShadowData> deleteData = new List<ShadowData>();

		private Vector3 offset = new Vector3(0f, 0.02f, 0f);

		private List<Material> shadowReceiverMaterials;

		private Material _projectorMaterial;

		private Shader shadowRenderShader;

		private Shader shadowSecondRenderShader;

		private List<CombineInstance> mCombineInstances = new List<CombineInstance>();

		public Material ProjectorMaterial
		{
			get
			{
				if (_projectorMaterial == null || _projectorMaterial.shader == null || _projectorMaterial.shader.name == "Hidden/InternalErrorShader")
				{
					shadowRenderShader = UEMacroConf.GetShader("shader&Shadow&ShadowRender") ?? Shader.Find("Hidden/ShadowCam_Render");
					Shader projShader = UEMacroConf.GetShader("shader&Shadow&ShaderForShadowReceiver") ?? Shader.Find("Shadow/Shadow_Receiver");
					if (projShader != null)
					{
						if (_projectorMaterial == null)
						{
							_projectorMaterial = new Material(projShader);
						}
						else
						{
							_projectorMaterial.shader = projShader;
						}
					}
				}
				return _projectorMaterial;
			}
		}

		public UEShadowManager()
		{
			shadowLvl = ShadowLv.REALTIME_ALL;
			shadowRenderShader = UEMacroConf.GetShader("shader&Shadow&ShadowRender") ?? Shader.Find("Hidden/ShadowCam_Render");
			shadowSecondRenderShader = UEMacroConf.GetShader("shader&Shadow&ShadowRenderSecond") ?? Shader.Find("Hidden/ShadowCamSecond_Render");
			Shader projShader = UEMacroConf.GetShader("shader&Shadow&ShaderForShadowReceiver") ?? Shader.Find("Shadow/Shadow_Receiver");
			if (projShader != null)
			{
				_projectorMaterial = new Material(projShader);
			}
			LoadShadowPlaneRes("Effect&Program&Prefabs&Shadow");
			BiasMatrix = default(Matrix4x4);
			BiasMatrix.SetRow(0, new Vector4(0.5f, 0f, 0f, 0.5f));
			BiasMatrix.SetRow(1, new Vector4(0f, 0.5f, 0f, 0.5f));
			BiasMatrix.SetRow(2, new Vector4(0f, 0f, 0.5f, 0.5f));
			BiasMatrix.SetRow(3, new Vector4(0f, 0f, 0f, 1f));
		}

		public static UEShadowManager GetInstance()
		{
			if (instance == null)
			{
				instance = new UEShadowManager();
			}
			return instance;
		}

		public ShadowLv GetShadowLv()
		{
			return shadowLvl;
		}

		public float GetShadowRadiusSqr()
		{
			return (shadowLvl == ShadowLv.REALTIME_ALL) ? 2025f : 625f;
		}

		public void DestroyShadowRt(ref RenderTexture shadowRt)
		{
			if (shadowRt != null)
			{
				shadowRt.DiscardContents();
				UnityEngine.Object.Destroy(shadowRt);
				shadowRt = null;
			}
		}

		private void CreateShadowCamAndRt(ref RenderTexture shadowRt, ref Camera shadowCam, bool isBase)
		{
			int num = ((shadowLvl != ShadowLv.HOST_REALTIME_OTHER_CIRCLE) ? realTimeTexSize_high : realTimeTexSize_low);
			if (SystemInfo.maxTextureSize > 0)
			{
				num = Mathf.Min(num, SystemInfo.maxTextureSize);
			}
			if (shadowRt != null && shadowRt.width != num)
			{
				UnityEngine.Object.Destroy(shadowRt);
				shadowRt = null;
			}
			if (shadowRt == null)
			{
				RenderTextureFormat format = RenderTextureFormat.ARGBHalf;
				if (!SystemInfo.SupportsRenderTextureFormat(format))
				{
					format = RenderTextureFormat.Default;
				}
				shadowRt = new RenderTexture(num, num, 16, format);
				shadowRt.useMipMap = false;
				shadowRt.filterMode = FilterMode.Bilinear;
				shadowRt.wrapMode = TextureWrapMode.Clamp;
				shadowRt.name = "ShadowRt";
			}
			if (shadowCam == null)
			{
				GameObject gameObject = UEMonoTools.NewGameObject();
				gameObject.name = "ShadowCam";
				shadowCam = gameObject.AddComponent<Camera>();
				shadowCam.enabled = false;
				shadowCam.orthographic = true;
				shadowCam.clearFlags = ((!isBase) ? CameraClearFlags.Nothing : CameraClearFlags.Color);
				shadowCam.backgroundColor = new Color(1f, 0f, 0f, 0f);
				shadowCam.cullingMask = 1024;
				shadowCam.nearClipPlane = -25f;
				shadowCam.farClipPlane = 25f;
				shadowCam.aspect = 1f;
				shadowCam.depthTextureMode = DepthTextureMode.None;
				shadowCam.allowMSAA = false;
				shadowCam.allowHDR = false;
				shadowCam.useOcclusionCulling = false;
				shadowCam.SetReplacementShader((!isBase) ? shadowSecondRenderShader : shadowRenderShader, string.Empty);
				ShadowBlurCamera shadowBlurCamera = gameObject.AddComponent<ShadowBlurCamera>();
				shadowBlurCamera._shadowManager = this;
				shadowBlurCamera.isBase = isBase;
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			if (shadowCam != null)
			{
				shadowCam.backgroundColor = new Color(1f, 0f, 0f, 0f);
				shadowCam.transform.rotation = sunDir;
			}
			if (shadowRt != null && shadowCam != null)
			{
				shadowCam.targetTexture = shadowRt;
			}
		}

		public void SetShadowLv(ShadowLv lv)
		{
			shadowLvl = lv;
			ResetData();
			if (_shadowRoot == null)
			{
				GameObject gameObject = UEMonoTools.NewGameObject();
				gameObject.name = "ShadowRoot";
				_shadowRoot = gameObject.transform;
				_shadowRoot.position = Vector3.zero;
				_shadowRoot.rotation = Quaternion.identity;
				_shadowRoot.localScale = Vector3.one;
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			if (shadowLvl >= ShadowLv.HOST_REALTIME_OTHER_CIRCLE)
			{
				CreateShadowCamAndRt(ref _shadowRt, ref _shadowCam, true);
				if (shadowMeshFilter == null || shadowMeshRenderer == null)
				{
					shadowMeshObj = UEMonoTools.NewGameObject();
					shadowMeshObj.name = "ShadowMesh";
					shadowMeshFilter = shadowMeshObj.AddComponent<MeshFilter>();
					shadowMeshRenderer = shadowMeshObj.AddComponent<MeshRenderer>();
					shadowMeshObj.SetActive(false);
					UnityEngine.Object.DontDestroyOnLoad(shadowMeshObj);
				}
				if (shadowMeshRenderer != null)
				{
					shadowMeshRenderer.transform.position = -Vector3.Normalize(_shadowCam.transform.forward) * 0.01f;
				}
			}
			else
			{
				DestroyShadowRt(ref _shadowRt);
				if (receiverMesh != null)
				{
					receiverMesh.Clear();
				}
			}
		}

		public void LoadShadowPlaneRes(string respath)
		{
			if (null == _shadowPrefab)
			{
				UEEngineRoot.ResMgr.GetAsset(respath, OnLoadShadowPlaneRes);
			}
		}

		private void OnLoadShadowPlaneRes(string resName, object res)
		{
			if (res != null)
			{
				_shadowPrefab = res as GameObject;
			}
		}

		public void SetShadowEnable(bool enable)
		{
			_shadowEnable = enable;
			if (!_shadowEnable)
			{
				ResetData();
			}
		}

		public void OnEnterScene(float shadowRotationX, float shadowRotationY, bool enableShadow)
		{
			sunDir = new Quaternion
			{
				eulerAngles = new Vector3(shadowRotationX, shadowRotationY, 0f)
			};
			_shadowEnable = enableShadow;
			SetShadowLv(shadowLvl);
		}

		private void TickShadowPlanePool()
		{
			int num = 0;
			for (int num2 = _shadowPlanePool.Count - 1; num2 >= 0; num2--)
			{
				if (_shadowPlanePool[num2] == null)
				{
					UELogMan.LogError("_shadowPlanePool has null cell ? i = " + num2);
					_shadowPlanePool.RemoveAt(num2);
				}
				else if (_shadowPlanePool[num2].plane == null)
				{
					UELogMan.LogError("_shadowPlanePool has null plane ? i = " + num2);
				}
				else if (_shadowPlanePool[num2].shadowCaster != null)
				{
					_shadowPlanePool[num2].SetPos(_shadowPlanePool[num2].shadowCaster.Position + offset);
				}
				else if (num + 1 > shadowPlanePoolMaxCount)
				{
					_shadowPlanePool[num2].Destroy();
					_shadowPlanePool.RemoveAt(num2);
				}
				else
				{
					num++;
					_shadowPlanePool[num2].SetVisible(false);
				}
			}
		}

		private ShadowPlaneData GetFreeShadowPlane()
		{
			for (int i = 0; i < _shadowPlanePool.Count; i++)
			{
				if (_shadowPlanePool[i] != null && _shadowPlanePool[i].IsFree())
				{
					_shadowPlanePool[i].SetVisible(true);
					return _shadowPlanePool[i];
				}
			}
			if (_shadowPrefab != null)
			{
				ShadowPlaneData shadowPlaneData = new ShadowPlaneData();
				shadowPlaneData.plane = UEMonoTools.Instantiate(_shadowPrefab) as GameObject;
				shadowPlaneData.plane.transform.parent = _shadowRoot;
				shadowPlaneData.plane.name = "shadowPlane";
				_shadowPlanePool.Add(shadowPlaneData);
				return shadowPlaneData;
			}
			return null;
		}

		private void HandleCircle_all(ShadowData curShadowData)
		{
		}

		public void Tick(Vector3 pos, int shadowLevel)
		{
			shadowRegionPos = pos;
			if (_shadowEnable && shadowLevel != (int)shadowLvl)
			{
				SetShadowLv((ShadowLv)shadowLevel);
			}
			if (_shadowEnable)
			{
				deleteData.Clear();
				if (shadowLvl >= ShadowLv.HOST_REALTIME_OTHER_CIRCLE && _shadowCam != null)
				{
					UEScene scene = UEEngineRoot.Scene;
					_shadowCam.transform.rotation = sunDir;
				}
				float num = 10f;
				float maxRadiusSqr = GetShadowRadiusSqr();
				for (int i = 0; i < _shadowData.Count; i++)
				{
					ShadowData shadowData = _shadowData[i];
					if (shadowData == null || shadowData._shadowCaster == null)
					{
						deleteData.Add(shadowData);
						continue;
					}
					UEActorEntity shadowCaster = shadowData._shadowCaster;
					if (shadowCaster == null || shadowCaster.GameObject == null || !shadowCaster.Visible || shadowCaster.SqrDistToCamera > maxRadiusSqr)
					{
						deleteData.Add(shadowData);
						continue;
					}
					switch (shadowLvl)
					{
					case ShadowLv.CIRCLE_ALL:
						HandleCircle_all(shadowData);
						break;
					case ShadowLv.HOST_REALTIME_OTHER_CIRCLE:
						if (shadowCaster.EntityType == 1)
						{
							if (_shadowCam == null || _shadowRt == null)
							{
								shadowData.lastLayer = -1;
								break;
							}
							shadowData.lastLayer = shadowCaster.Layer;
							shadowCaster.SetRenderLayer(10, "Wing");
						}
						else
						{
							HandleCircle_all(shadowData);
						}
						break;
					case ShadowLv.REALTIME_ALL:
						if (_shadowCam == null || _shadowRt == null)
						{
							shadowData.lastLayer = -1;
							break;
						}
						if (shadowCaster.EntityType == 1)
						{
							num = Mathf.Sqrt(shadowCaster.SqrDistToCamera);
						}
						shadowData.lastLayer = shadowCaster.Layer;
						shadowCaster.SetRenderLayer(10, "Wing");
						break;
					}
				}
				for (int j = 0; j < deleteData.Count; j++)
				{
					_shadowData.Remove(deleteData[j]);
					deleteData[j].OnDestroy();
				}
				if (_shadowData.Count == 0 && _shadowCam != null && _shadowRt != null)
				{
					_shadowCam.Render();
				}
				if (shadowLvl != ShadowLv.CIRCLE_ALL && _shadowData.Count > 0)
				{
					float num2 = ((!(shadowRegionPos != Vector3.zero)) ? 0f : UEMathUtil.MagnitudeH(shadowRegionPos - lastCreateMeshPos));
					if (receiverMesh == null || num2 > createMeshDistance || receiverMesh.vertexCount == 0 || UEShadowReceiverMan.isShadowReceiverChanged)
					{
						CreateMeshForShadow();
					}
					Camera camera = UEEngineRoot.UECamera.Camera;
					float num3 = Mathf.Tan((float)Math.PI / 180f * (camera.fieldOfView * 0.5f));
					float tanHalfHFOV = num3 * camera.aspect;
					Matrix4x4 localToWorldMatrix = camera.transform.localToWorldMatrix;
					float farDist = ((shadowLvl == ShadowLv.REALTIME_ALL) ? Mathf.Max(26f, 16f + num) : ((!(num > 7f)) ? 12f : (5f + num)));
					CalculateBoxBoundShadowCamera(0.1f, farDist, num3, tanHalfHFOV, localToWorldMatrix, _shadowCam, true);
					Matrix4x4 bpv = BiasMatrix * _shadowCam.projectionMatrix * _shadowCam.worldToCameraMatrix;
					Shader.SetGlobalMatrix("_ShadowProjectorMatrix", bpv);
					Vector3 sunFwd = _shadowCam.transform.forward.normalized;
					float depthRange = Mathf.Max(1f, _shadowCam.farClipPlane - _shadowCam.nearClipPlane);
					Shader.SetGlobalVector("_ShadowLightDir", new Vector4(sunFwd.x, sunFwd.y, sunFwd.z, depthRange));
					_shadowCam.SetReplacementShader(shadowRenderShader, string.Empty);
					_shadowCam.Render();
					if (shadowLvl == ShadowLv.REALTIME_ALL || shadowLvl == ShadowLv.HOST_REALTIME_OTHER_CIRCLE)
					{
						for (int k = 0; k < _shadowData.Count; k++)
						{
							ShadowData shadowData2 = _shadowData[k];
							if (shadowData2.lastLayer >= 0 && shadowData2._shadowCaster != null && shadowData2._shadowCaster != null)
							{
								shadowData2._shadowCaster.SetRenderLayer(shadowData2.lastLayer, "Wing");
								shadowData2.lastLayer = -1;
							}
						}
					}
				}
			}
			TickShadowPlanePool();
		}

		private void CalculateCircleBoundShadowCamera(float near, float far, Camera shadowCam)
		{
			Camera camera = UEEngineRoot.UECamera.Camera;
			Vector3 vector = camera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, near));
			Vector3 vector2 = camera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, far));
			Vector3 vector3 = camera.ViewportToWorldPoint(new Vector3(0f, 0f, near));
			Vector3 vector4 = camera.ViewportToWorldPoint(new Vector3(0f, 0f, far));
			Vector3 normalized = (vector2 - vector).normalized;
			Vector3 normalized2 = (vector4 - vector3).normalized;
			Vector3 lhs = (vector3 + vector4) * 0.5f;
			float num = (Vector3.Dot(lhs, normalized2) - Vector3.Dot(vector, normalized2)) / Vector3.Dot(normalized, normalized2);
			Vector3 vector5 = vector + normalized * num;
			float magnitude = (vector3 - vector5).magnitude;
			shadowCam.transform.position = vector5;
			shadowCam.orthographicSize = magnitude;
			shadowCam.nearClipPlane = 0f - magnitude - 5f;
			shadowCam.farClipPlane = magnitude;
		}

		private void CalculateBoxBoundShadowCamera(float near, float far, float tanHalfVFOV, float tanHalfHFOV, Matrix4x4 mainCameraToWorld, Camera shadowCam, bool second)
		{
			float num = near * tanHalfHFOV;
			float num2 = far * tanHalfHFOV;
			float num3 = near * tanHalfVFOV;
			float num4 = far * tanHalfVFOV;
			Matrix4x4 matrix4x = shadowCam.transform.worldToLocalMatrix * mainCameraToWorld;
			Vector3 vector = Vector3.one * 10000f;
			Vector3 vector2 = Vector3.one * -10000f;
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < 4; j++)
				{
					int num5 = (((j & 1) > 0) ? 1 : (-1));
					int num6 = (((j & 2) > 0) ? 1 : (-1));
					float num7 = ((i <= 0) ? num : num2);
					float num8 = ((i <= 0) ? num3 : num4);
					Vector3 v = new Vector3(num7 * (float)num5, num8 * (float)num6, (i <= 0) ? near : far);
					Vector3 rhs = matrix4x.MultiplyPoint3x4(v);
					vector2 = Vector3.Max(vector2, rhs);
					vector = Vector3.Min(vector, rhs);
				}
			}
			Vector3 vector3 = vector2 - vector;
			shadowCam.transform.position = shadowCam.transform.localToWorldMatrix.MultiplyPoint3x4((vector + vector2) * 0.5f);
			shadowCam.orthographicSize = Mathf.Max(vector3.x, vector3.y) * 0.5f;
			shadowCam.nearClipPlane = (0f - vector3.z) * 0.5f - 12f;
			shadowCam.farClipPlane = vector3.z * 0.5f + 10f;
		}

		public RenderTexture GetShadowRT()
		{
			return _shadowRt;
		}

		public void AddShadowCaster(UEActorEntity caster)
		{
			for (int i = 0; i < _shadowData.Count; i++)
			{
				if (_shadowData[i]._shadowCaster == caster)
				{
					return;
				}
			}
			ShadowData shadowData = new ShadowData();
			shadowData._shadowCaster = caster;
			_shadowData.Add(shadowData);
		}

		public void RemoveShadowCaster(UEActorEntity caster)
		{
			for (int i = 0; i < _shadowData.Count; i++)
			{
				if (_shadowData[i]._shadowCaster == caster)
				{
					_shadowData[i].OnDestroy();
					break;
				}
			}
		}

		private void ResetData()
		{
			for (int i = 0; i < _shadowData.Count; i++)
			{
				_shadowData[i].OnDestroy();
			}
			_shadowData.Clear();
			if (receiverMesh != null)
			{
				receiverMesh.Clear();
			}
			lastCreateMeshPos = new Vector3(-99999f, -99999f, -99999f);
		}

		public void OnLeaveScene()
		{
			if (shadowMeshRenderer != null)
			{
				shadowMeshRenderer.sharedMaterial = null;
			}
			if (shadowMeshObj != null)
			{
				shadowMeshObj.SetActive(false);
			}
			if (_projectorMaterial != null)
			{
				UEGameObjectUtil.Destroy(_projectorMaterial);
				_projectorMaterial = null;
			}
			UEShadowReceiverMan.Clear();
			ResetData();
			_shadowEnable = false;
		}

		private bool CreateMeshForShadow()
		{
			if (!_shadowEnable)
			{
				return false;
			}
			mCombineInstances.Clear();
			List<UEShadowReceiver> shadowReceiverMesh = UEShadowReceiverMan.GetShadowReceiverMesh(new Bounds(shadowRegionPos, shadowRegionSize));
			if (shadowReceiverMesh != null && _shadowCam != null)
			{
				Quaternion q = new Quaternion
				{
					eulerAngles = new Vector3(-90f, 0f, 0f)
				};
				Matrix4x4 matrix4x = default(Matrix4x4);
				matrix4x.SetTRS(new Vector3(0f, 0f, 0f), q, new Vector3(1f, 1f, 1f));
				for (int i = 0; i < shadowReceiverMesh.Count; i++)
				{
					UEShadowReceiver uEShadowReceiver = shadowReceiverMesh[i];
					Mesh mesh = uEShadowReceiver.GetMeshForShadow();
					if (!(mesh == null))
					{
						Matrix4x4 trs = (uEShadowReceiver.isSkinRender() ? (uEShadowReceiver.transform.localToWorldMatrix * matrix4x) : uEShadowReceiver.transform.localToWorldMatrix);
						int subCount = Mathf.Max(1, mesh.subMeshCount);
						for (int s = 0; s < subCount; s++)
						{
							if (uEShadowReceiver.IsSubMeshValid(s))
							{
								CombineInstance item = default(CombineInstance);
								item.mesh = mesh;
								item.subMeshIndex = s;
								item.transform = trs;
								mCombineInstances.Add(item);
							}
						}
					}
				}
			}
			if (receiverMesh != null)
			{
				receiverMesh.Clear();
			}
			else
			{
				receiverMesh = new Mesh();
				UnityEngine.Object.DontDestroyOnLoad(receiverMesh);
			}
			receiverMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
			if (mCombineInstances.Count > 0)
			{
				receiverMesh.CombineMeshes(mCombineInstances.ToArray());
				receiverMesh.RecalculateNormals();
			}
			lastCreateMeshPos = shadowRegionPos;
			shadowMeshFilter.mesh = receiverMesh;
			return true;
		}

		public void SetShadowReceiverObjMaterial()
		{
			if (!(shadowMeshRenderer == null))
			{
				shadowMeshRenderer.sharedMaterial = ProjectorMaterial;
				if (!shadowMeshRenderer.enabled)
				{
					shadowMeshRenderer.enabled = true;
				}
				if (!shadowMeshObj.activeSelf)
				{
					shadowMeshObj.SetActive(true);
					shadowMeshRenderer.gameObject.SetActive(true);
				}
			}
		}

		public void SetShadowReceiverMaterials(List<Material> matList)
		{
			shadowReceiverMaterials = matList;
		}

		public List<Material> GetShadowReceiverMaterials()
		{
			return shadowReceiverMaterials;
		}
	}
}
