using UnityEngine;

namespace UEEngine
{
	public class UEScnSkillAffectedObjParam
	{
		public float effectRadius;

		public float power;

		public Vector3 centerPos;

		public UEScnSkillAffectedObjParam(float _effectRadius, float _power, Vector3 _centerPos)
		{
			effectRadius = _effectRadius;
			power = _power;
			centerPos = _centerPos;
		}
	}
}
