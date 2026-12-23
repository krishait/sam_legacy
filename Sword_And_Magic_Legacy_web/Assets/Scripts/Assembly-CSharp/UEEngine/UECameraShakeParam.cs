using UnityEngine;

namespace UEEngine
{
	public struct UECameraShakeParam
	{
		public uint Time;

		public Vector3 OneSize;

		public Vector3 WeakValue;

		public bool Loop;

		public UECameraShakeParam(bool loop = false)
		{
			Time = 0u;
			OneSize = Vector3.zero;
			WeakValue = Vector3.zero;
			Loop = loop;
		}
	}
}
