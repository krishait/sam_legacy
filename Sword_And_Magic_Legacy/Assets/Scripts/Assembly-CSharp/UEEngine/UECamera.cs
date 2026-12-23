using UnityEngine;

namespace UEEngine
{
	public class UECamera : UEComponentOperation
	{
		private Camera mCamera;

		private GameObject mMainObj;

		private UECameraShakeComponent _ShakeComp;

		private GameObject mEntityRelativeObj;

		private Transform mCameraTransform;

		private const int CLIP_NONE = 0;

		private const int CLIP_LEFT = 1;

		private const int CLIP_RIGHT = 2;

		private const int CLIP_TOP = 4;

		private const int CLIP_BOTTOM = 8;

		private const int CLIP_FAR = 16;

		private const int CLIP_NEAR = 32;

		public GameObject CameraMain
		{
			get
			{
				return mMainObj;
			}
		}

		public Camera Camera
		{
			get
			{
				return mCamera;
			}
			set
			{
				mCamera = value;
			}
		}

		public Vector3 MainPosition
		{
			get
			{
				return mMainObj.transform.position;
			}
			set
			{
				mMainObj.transform.position = value;
			}
		}

		public Vector3 Position
		{
			get
			{
				return (!(null == mCamera)) ? mCamera.transform.position : Vector3.zero;
			}
			set
			{
				if (null != mCamera)
				{
					mCamera.transform.position = value;
				}
			}
		}

		public float Fov
		{
			get
			{
				return mCamera.fieldOfView;
			}
			set
			{
				mCamera.fieldOfView = value;
			}
		}

		public float Near
		{
			get
			{
				return mCamera.nearClipPlane;
			}
			set
			{
				mCamera.nearClipPlane = value;
			}
		}

		public float Far
		{
			get
			{
				return mCamera.farClipPlane;
			}
			set
			{
				mCamera.farClipPlane = value;
			}
		}

		public UECameraShakeComponent ShakeComp
		{
			get
			{
				return _ShakeComp;
			}
		}

		public UECamera()
		{
			CreateMainCamera();
		}

		public Vector3 GetCameraPosition()
		{
			Vector3 result = Vector3.zero;
			if (null != mCameraTransform)
			{
				result = mCameraTransform.position;
			}
			return result;
		}

		public void Enter()
		{
			if (UEEngineRoot.IsEditor)
			{
				mCamera = Camera.main;
				return;
			}
			GameObject[] array = GameObject.FindGameObjectsWithTag("MainCamera");
			if (array == null)
			{
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].GetComponent<Camera>() != mCamera)
				{
					array[i].SetActive(false);
				}
			}
			for (int j = 0; j < mListComponent.Count; j++)
			{
				UECameraComponent uECameraComponent = mListComponent[j] as UECameraComponent;
				uECameraComponent.EnterScene();
			}
		}

		public void Leave()
		{
			mCamera.cullingMask = 0;
			OnDestroy();
		}

		public bool IsPosVisible(Vector3 pos)
		{
			int num = 255;
			if ((num & ClipWorldPos(pos)) == 0)
			{
				return true;
			}
			return false;
		}

		public bool IsPosZVisible(Vector3 pos)
		{
			Vector3 vector = WorldToViewportPoint(pos);
			if (vector.y > 0f && vector.y < 1f)
			{
				return true;
			}
			return false;
		}

		public bool IsAABBVisible(AABB aabb)
		{
			if (UEMathUtil.IsAABBInvalide(aabb))
			{
				return false;
			}
			int num = 255;
			Vector3 mins = aabb.Mins;
			num &= ClipWorldPos(mins);
			if (num == 0)
			{
				return true;
			}
			mins.z = aabb.Maxs.z;
			num &= ClipWorldPos(mins);
			if (num == 0)
			{
				return true;
			}
			mins.y = aabb.Maxs.y;
			num &= ClipWorldPos(mins);
			if (num == 0)
			{
				return true;
			}
			mins.z = aabb.Mins.z;
			num &= ClipWorldPos(mins);
			if (num == 0)
			{
				return true;
			}
			mins.x = aabb.Maxs.x;
			num &= ClipWorldPos(mins);
			if (num == 0)
			{
				return true;
			}
			mins.z = aabb.Maxs.z;
			num &= ClipWorldPos(mins);
			if (num == 0)
			{
				return true;
			}
			mins.y = aabb.Mins.y;
			num &= ClipWorldPos(mins);
			if (num == 0)
			{
				return true;
			}
			mins.z = aabb.Mins.z;
			if ((num & ClipWorldPos(mins)) == 0)
			{
				return true;
			}
			return false;
		}

		public Vector3 WorldToViewportPoint(Vector3 point)
		{
			return mCamera.WorldToViewportPoint(point);
		}

		public GameObject GetEntityRelativeObj()
		{
			if (null == mEntityRelativeObj)
			{
				mEntityRelativeObj = UEGameObjectUtil.NewGameObject("cam_anim_relative_obj");
				Object.DontDestroyOnLoad(mEntityRelativeObj);
			}
			return mEntityRelativeObj;
		}

		public void CameraShake(uint time, Vector3 oneside, Vector3 weakvalue, bool loop = false, bool bshake = true)
		{
			if (_ShakeComp == null)
			{
				_ShakeComp = GetComponent<UECameraShakeComponent>();
				if (_ShakeComp == null)
				{
					_ShakeComp = AddComponent<UECameraShakeComponent>();
				}
				_ShakeComp.Owner = this;
			}
			if (bshake)
			{
				UECameraShakeParam param = new UECameraShakeParam
				{
					Time = time,
					OneSize = oneside,
					WeakValue = weakvalue,
					Loop = loop
				};
				_ShakeComp.BeginShake(param);
			}
			else
			{
				_ShakeComp.Enable = false;
			}
		}

		public void LookAt(Vector3 pos, Vector3 up)
		{
			mCamera.transform.LookAt(pos, up);
		}

		private int ClipWorldPos(Vector3 pos)
		{
			int num = 0;
			Vector3 vector = WorldToViewportPoint(pos);
			if (vector.x < 0f)
			{
				num |= 1;
			}
			else if (vector.x > 1f)
			{
				num |= 2;
			}
			if (vector.y < 0f)
			{
				num |= 8;
			}
			else if (vector.y > 1f)
			{
				num |= 4;
			}
			if (vector.z < Near)
			{
				num |= 0x20;
			}
			else if (vector.z > Far)
			{
				num |= 0x10;
			}
			return num;
		}

		private void CreateMainCamera()
		{
			if (null == mMainObj)
			{
				mMainObj = UEGameObjectUtil.NewGameObject("MainCamera");
				if (Application.isPlaying)
				{
					Object.DontDestroyOnLoad(mMainObj);
				}
			}
			if (!UEEngineRoot.IsEditor)
			{
				GameObject gameObject = UEGameObjectUtil.NewGameObject("camera");
				mCamera = gameObject.AddComponent<Camera>();
				mCamera.tag = "MainCamera";
				mCameraTransform = mCamera.transform;
				AudioListener component = gameObject.GetComponent<AudioListener>();
				if (null == component)
				{
					gameObject.AddComponent<AudioListener>();
				}
				mCamera.depth = -1f;
				gameObject.transform.parent = mMainObj.transform;
				mCamera.nearClipPlane = 0.1f;
				mCamera.farClipPlane = 5000f;
				mCamera.fieldOfView = 50f;
				ResetCamLayers();
				mCamera.clearFlags = CameraClearFlags.Color;
				Color black = Color.black;
				black.a = 0f;
				mCamera.backgroundColor = black;
				mCamera.allowHDR = false;
				SetCullingDistance();
			}
		}

		private void SetCullingDistance()
		{
			if (!(mCamera != null))
			{
			}
		}

		public void ResetCamLayers()
		{
			if (mCamera != null)
			{
				int num = 0;
				num |= 0x10000000;
				num |= 0x10000;
				num |= 0x20000;
				num |= 0x40000;
				num |= 0x80000;
				num |= 0x100000;
				num |= int.MinValue;
				num |= 0x80;
				mCamera.cullingMask = ~num;
			}
		}

		public void OnlyLookTerAndBlds()
		{
			if (mCamera != null)
			{
				mCamera.cullingMask = 738197504;
			}
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			Destroy();
		}

		public void Destroy()
		{
			if (null != mMainObj)
			{
				UEGameObjectUtil.Destroy(mMainObj);
			}
			if (null != mEntityRelativeObj)
			{
				UEGameObjectUtil.Destroy(mEntityRelativeObj);
			}
			_ShakeComp = null;
			mCameraTransform = null;
		}

		public void OnLeaveScene()
		{
			if (null != mMainObj)
			{
				Animation component = mMainObj.GetComponent<Animation>();
				if (null != component)
				{
					UEGameObjectUtil.Destroy(component);
				}
			}
			if (null != mEntityRelativeObj)
			{
				Animation component2 = mEntityRelativeObj.GetComponent<Animation>();
				if (null != component2)
				{
					UEGameObjectUtil.Destroy(component2);
				}
			}
		}
	}
}
