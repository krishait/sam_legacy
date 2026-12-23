using UnityEngine;

namespace UEEngine
{
	public class UEScnDynBuilding : UEScnObject
	{
		private UEMaterialDissolve mDissolve;

		private UEMaterialFade mFade;

		private UEScnSkillAffectedPlayAniObj skillAni;

		public UEScnDynBuilding()
			: base(ScnObjType.SOT_DYNBUILDING)
		{
		}

		internal override void Update()
		{
			base.Update();
			if (mDissolve != null)
			{
				mDissolve.Update();
			}
			if (mFade != null)
			{
				mFade.Update();
			}
		}

		internal override void UnLoad()
		{
			base.UnLoad();
			if (mDissolve != null)
			{
				mDissolve.OnDestroy();
				mDissolve = null;
			}
			if (mFade != null)
			{
				mFade.OnDestroy();
				mFade = null;
			}
		}

		internal override void Load(GameObject obj)
		{
			base.Load(obj);
			base.ID = (uint)obj.GetHashCode();
			base.Name = obj.name;
			skillAni = obj.GetComponent<UEScnSkillAffectedPlayAniObj>();
		}

		public void OnEvent(UEScnSkillAffectedObjParam param)
		{
			if (skillAni != null && param.power >= skillAni._activePower && !skillAni._isPlayed)
			{
				float num = UEMathUtil.SqrMagnitudeH(skillAni.transform.position - param.centerPos);
				if (num <= param.effectRadius)
				{
					skillAni.OnEvent(param);
				}
			}
		}

		public bool DissolveDynBuild(DissolveParam param)
		{
			StopDissolve();
			if (param == null || null == _ScnObj)
			{
				return false;
			}
			if (!_ScnObj.activeSelf)
			{
				_ScnObj.SetActive(true);
				StaticBatchingUtility.Combine(_ScnObj);
			}
			if (mDissolve == null)
			{
				mDissolve = new UEMaterialDissolve();
			}
			param.MatObj = _ScnObj;
			param.CanPlay = true;
			mDissolve.Begin(param);
			return true;
		}

		public void StopDissolve()
		{
			if (mDissolve != null)
			{
				mDissolve.Enable = false;
			}
		}

		public bool FadeDynBuild(FadeParam param)
		{
			if (mFade == null)
			{
				mFade = new UEMaterialFade();
			}
			param.MatObj = _ScnObj;
			param.CanPlay = true;
			mFade.Begin(param);
			return true;
		}

		public void StopFade()
		{
			if (mFade != null)
			{
				mFade.Enable = false;
			}
		}

		public bool PlayAnimation(string ani)
		{
			if (_ScnObj == null || string.IsNullOrEmpty(ani))
			{
				UELogMan.LogError("uescndynbuilding.PlayAnimation() dynbuilding is null or ani is: " + ani);
				return false;
			}
			_ScnObj.SetActive(true);
			Animator component = _ScnObj.GetComponent<Animator>();
			if (null != component)
			{
				component.Play(ani);
				return true;
			}
			Animation component2 = _ScnObj.GetComponent<Animation>();
			if (null != component2)
			{
				component2.Play(ani);
				return true;
			}
			return false;
		}

		public Transform GetLookAtTrans()
		{
			return UEGameObjectUtil.GetGameObjectTransform(_ScnObj, "LOOK");
		}

		protected void OnDissolveOverCallBack(MaterialParam param)
		{
			if (param != null && _ScnObj.activeInHierarchy)
			{
				StaticBatchingUtility.Combine(_ScnObj);
			}
		}
	}
}
