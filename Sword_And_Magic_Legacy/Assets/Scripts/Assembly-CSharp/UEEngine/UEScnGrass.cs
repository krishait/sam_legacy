using UnityEngine;

namespace UEEngine
{
	public class UEScnGrass : UEScnObject
	{
		private UEScnSkillAffectedObjBase _GrassAnim;

		public UEScnGrass()
			: base(ScnObjType.SOT_GRASS)
		{
		}

		internal Material GetGrassMaterial()
		{
			if (null == _GrassAnim)
			{
				return null;
			}
			return _GrassAnim.GetMaterial();
		}

		internal bool IsInRange(Vector3 pos, float radio)
		{
			if (null == _ScnObj)
			{
				return false;
			}
			return UEMathUtil.SqrMagnitudeH(_ScnObj.transform.position - pos) <= radio * radio;
		}

		internal bool IsGrassType<T>()
		{
			if (null == _GrassAnim)
			{
				return false;
			}
			return _GrassAnim.GetType() == typeof(T);
		}

		internal override void Load(GameObject obj)
		{
			base.Load(obj);
			if (null != obj)
			{
				_GrassAnim = obj.GetComponent<UEScnSkillAffectedObjBase>();
			}
		}

		internal override void UnLoad()
		{
			base.UnLoad();
			_GrassAnim = null;
		}

		internal void OnEvent(UEScnSkillAffectedObjParam param)
		{
			UEScnSkillAffectedPlayAniObj uEScnSkillAffectedPlayAniObj = _GrassAnim as UEScnSkillAffectedPlayAniObj;
			if (null != uEScnSkillAffectedPlayAniObj && !uEScnSkillAffectedPlayAniObj._isPlayed && uEScnSkillAffectedPlayAniObj._activePower <= param.power && UEMathUtil.SqrMagnitudeH(uEScnSkillAffectedPlayAniObj.transform.position - param.centerPos) <= param.effectRadius)
			{
				uEScnSkillAffectedPlayAniObj.OnEvent(param);
			}
		}

		internal bool CombineGrassMesh(ref CombineInstance instance)
		{
			UEScnSkillAffectedGrass uEScnSkillAffectedGrass = _GrassAnim as UEScnSkillAffectedGrass;
			if (null != uEScnSkillAffectedGrass)
			{
				instance.mesh = uEScnSkillAffectedGrass.GetMesh();
				instance.transform = uEScnSkillAffectedGrass.transform.localToWorldMatrix;
				return true;
			}
			return false;
		}
	}
}
