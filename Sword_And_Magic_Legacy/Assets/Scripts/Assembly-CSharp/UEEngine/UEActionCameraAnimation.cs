using System;
using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	[UEActionTypeName(UEActionType.CameraCurve)]
	[UEDisplayName("Debug相机动画")]
	public class UEActionCameraAnimation : UEActionComponent
	{
		public static Action<GameObject> HeroObj = OnSetGameobj;

		private Queue<string> mQueAnimation = new Queue<string>();

		private string mCurCameraAni;

		private string _AnimName = string.Empty;

		private GameObject _RelativeObj;

		private Quaternion _quaternion;

		private Transform _mainCamTrans;

		private Vector3 _oldpos;

		private Quaternion _oldRot;

		public static GameObject RelativeP;

		private float _RelativeRot;

		private Vector3 Pos { get; set; }

		private Vector3 Dir
		{
			get
			{
				return _quaternion * Vector3.forward;
			}
			set
			{
			}
		}

		[UEDisplayName("anim名")]
		[UEEditorField(UEEditorFieldTypes.NameOfObject)]
		public string AniName
		{
			get
			{
				return _AnimName;
			}
			set
			{
				_AnimName = value;
				SetAnimName();
			}
		}

		[UEDisplayName("anim长度")]
		public float AnimLength { get; set; }

		public bool RotWithM { get; set; }

		internal GameObject RelativeObj
		{
			get
			{
				return _RelativeObj;
			}
			set
			{
				_RelativeObj = value;
			}
		}

		public UEActionCameraAnimation()
			: base(UEActionType.CameraCurve)
		{
			if (UEEngineRoot.IsEditor)
			{
				SetMainCam();
				return;
			}
			mTriggered = true;
			base.Enable = false;
		}

		internal override bool CloneData(UEActionComponent clone)
		{
			base.CloneData(clone);
			AniName = (clone as UEActionCameraAnimation).AniName;
			_mainCamTrans = (clone as UEActionCameraAnimation)._mainCamTrans;
			RotWithM = (clone as UEActionCameraAnimation).RotWithM;
			_oldpos = (clone as UEActionCameraAnimation)._oldpos;
			_oldRot = (clone as UEActionCameraAnimation)._oldRot;
			return true;
		}

		internal override bool BeginAction()
		{
			base.BeginAction();
			mQueAnimation.Clear();
			mCurCameraAni = null;
			if (AniName != null && !string.IsNullOrEmpty(AniName))
			{
				if (RotWithM)
				{
					RelativeObj = UEGameObjectUtil.NewGameObject("rot");
					RelativeObj.transform.parent = RelativeP.transform.parent;
				}
				PlayCamAnimation(AniName);
			}
			return true;
		}

		private static void OnSetGameobj(GameObject obj)
		{
			RelativeP = obj;
		}

		public void SetMainCam()
		{
		}

		public bool Reset()
		{
			AnimLength = 0f;
			mQueAnimation.Clear();
			if (mCurCameraAni != null && null != _mainCamTrans)
			{
				GameObject obj = ((!(null == _RelativeObj)) ? _RelativeObj : _mainCamTrans.gameObject);
				UEObjectAnimation.StopAnimByPathName(mCurCameraAni, obj);
				mCurCameraAni = null;
				_mainCamTrans.position = _oldpos;
				_mainCamTrans.rotation = _oldRot;
			}
			_mainCamTrans = null;
			if (null != _RelativeObj)
			{
				UEGameObjectUtil.Destroy(_RelativeObj);
				_RelativeObj = null;
			}
			RelativeP = null;
			_RelativeRot = 0f;
			return true;
		}

		internal override void Update()
		{
			if (!UEEngineRoot.IsEditor || null == _mainCamTrans)
			{
				return;
			}
			GameObject gameObject = _mainCamTrans.gameObject;
			if (gameObject == null)
			{
				return;
			}
			GameObject gameObject2 = ((!(null == _RelativeObj)) ? _RelativeObj : gameObject);
			if (mCurCameraAni != null && UEObjectAnimation.IsAnimationPlay(gameObject2, mCurCameraAni))
			{
				if (null != _RelativeObj)
				{
					Vector3 position = RelativeP.transform.position;
					Vector3 position2 = _RelativeObj.transform.position;
					Quaternion identity = Quaternion.identity;
					identity.eulerAngles = new Vector3(0f, RelativeP.transform.eulerAngles.y, 0f);
					position2 = identity * position2;
					Vector3 forward = _RelativeObj.transform.forward;
					forward = identity * forward;
					forward.Normalize();
					Vector3 pos = position + position2;
					SetPos(pos);
					Quaternion dir = Quaternion.LookRotation(forward);
					SetDir(dir);
				}
				else
				{
					SetPos(gameObject2.transform.position);
					SetDir(gameObject2.transform.rotation);
				}
				ApplyCamTrans(Pos, Dir);
			}
			else if (mQueAnimation.Count > 0)
			{
				mCurCameraAni = mQueAnimation.Dequeue();
				if (!string.IsNullOrEmpty(mCurCameraAni))
				{
					UEObjectAnimation.PlayAnimByPathName(mCurCameraAni, gameObject2);
					_RelativeRot = GetAngle();
				}
			}
			else
			{
				Reset();
			}
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			if (UEEngineRoot.IsEditor)
			{
				Reset();
			}
		}

		protected void SetAnimName()
		{
			if (UEEngineRoot.IsEditor && !string.IsNullOrEmpty(_AnimName) && !(_AnimName == "null"))
			{
				AnimationClip animationClip = UEEngineRoot.ResMgr.GetObjectInResources(_AnimName) as AnimationClip;
				if (null != animationClip)
				{
					AnimLength = animationClip.length;
				}
			}
		}

		public bool CheckEndCamAni()
		{
			if (string.IsNullOrEmpty(mCurCameraAni))
			{
				return true;
			}
			return false;
		}

		public void PlayCamAnimation(List<string> lstAni)
		{
			if (lstAni != null && lstAni.Count > 0)
			{
				for (int i = 0; i < lstAni.Count; i++)
				{
					mQueAnimation.Enqueue(lstAni[i]);
				}
			}
		}

		public void PlayCamAnimation(string ani)
		{
			mQueAnimation.Enqueue(ani);
		}

		public virtual void SetDir(Quaternion rotation)
		{
			_quaternion = rotation;
		}

		public virtual void SetPos(Vector3 pos)
		{
			Pos = pos;
		}

		private void ApplyCamTrans(Vector3 pos, Vector3 dir)
		{
			if (_mainCamTrans != null)
			{
				_mainCamTrans.position = pos;
				_mainCamTrans.forward = dir;
			}
		}

		private float GetAngle()
		{
			float result = 0f;
			Quaternion identity = Quaternion.identity;
			if (null != RelativeP)
			{
				float f = Vector3.Dot(RelativeP.transform.forward, Vector3.forward);
				result = 57.29578f * Mathf.Acos(f);
			}
			return result;
		}
	}
}
