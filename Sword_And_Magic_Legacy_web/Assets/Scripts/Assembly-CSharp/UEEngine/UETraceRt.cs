using UnityEngine;

namespace UEEngine
{
	public class UETraceRt
	{
		public Vector3 hitPos;

		public Vector3 hitNormal;

		public float hitDist;

		public uint hitEntity;

		public long objectID;

		public Vector2 hituv;

		public bool StartSolid;

		public UETraceRt()
		{
			Reset();
		}

		public void Reset()
		{
			hitPos = Vector3.zero;
			hitNormal = Vector3.up;
			hitDist = float.MaxValue;
			hitEntity = 0u;
			StartSolid = false;
			objectID = 0L;
		}
	}
}
