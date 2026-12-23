using UnityEngine;

namespace UEEngine
{
	public struct UEAttackActionParam
	{
		public string AttName;

		public Vector3 TargetPos;

		public long TargetEntityID;

		public long CastEntityID;

		public EffectLV EffectLv;

		public bool HideRoleEffect;

		public LOADPRIORITY Priority;

		public ASSET_STAY_TYPE StayType;

		public Vector3 BeginTargetPos;

		public bool UsingBeginTargetPos;

		public bool ShowEffect;

		public bool hidehiteffect;

		public UEAttackActionParam(string name)
		{
			AttName = name;
			CastEntityID = 0L;
			TargetEntityID = 0L;
			TargetPos = Vector3.zero;
			EffectLv = EffectLV.NORMAL;
			HideRoleEffect = false;
			Priority = LOADPRIORITY.NORMAL;
			StayType = ASSET_STAY_TYPE.USE_LIFE;
			BeginTargetPos = Vector3.zero;
			UsingBeginTargetPos = false;
			ShowEffect = true;
			hidehiteffect = false;
		}

		public void SetTargetID(long id)
		{
			TargetEntityID = id;
		}

		public void SetCastID(long id)
		{
			CastEntityID = id;
		}
	}
}
