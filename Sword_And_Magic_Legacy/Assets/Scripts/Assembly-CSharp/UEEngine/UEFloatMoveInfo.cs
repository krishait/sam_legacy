using UnityEngine;

namespace UEEngine
{
	public class UEFloatMoveInfo
	{
		public static float EXPANSION_MULTIPLE = 100f;

		public static float MOST_DISTANT = 10f;

		public Vector3 CurPos = Vector3.zero;

		public Vector3 CurDir = Vector3.forward;

		public float Speed;

		protected UEModelAttach Parent { get; set; }

		public bool InUse { get; set; }

		public UEFloatMoveInfo(UEModelAttach attach)
		{
			Parent = attach;
		}

		public void Begin(UEEntity target)
		{
			InUse = true;
		}

		public void Reset()
		{
			CurPos = Parent.GetAttachPos();
			Speed = 0f;
			InUse = false;
		}

		public void TickFloatFollow(float deltime)
		{
			if (InUse)
			{
				Vector3 floatTargetPos = Parent.GetFloatTargetPos();
				Parent.SetAttachPos(floatTargetPos);
			}
		}

		private float CalocSpeedByDist(float dist)
		{
			float num = dist * EXPANSION_MULTIPLE;
			float num2 = num * num * num;
			return num2 / (EXPANSION_MULTIPLE * EXPANSION_MULTIPLE * EXPANSION_MULTIPLE);
		}

		private float CalocSpeedByExp(float dist)
		{
			return 0f;
		}
	}
}
