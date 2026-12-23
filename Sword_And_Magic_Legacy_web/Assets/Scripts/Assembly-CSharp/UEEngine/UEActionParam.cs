using UnityEngine;

namespace UEEngine
{
	public struct UEActionParam
	{
		public string actName;

		public int playTime;

		public float clipTime;

		public float playSpeed;

		public bool restart;

		public long targetentityid;

		public Vector3 targetPos;

		public bool shakecamera;

		public EffectLV effectlv;

		public bool hideroleeffect;

		public bool showeffect;

		public bool hidehiteffect;

		public UEActionParam(string name)
		{
			actName = name;
			playTime = 0;
			clipTime = 0f;
			playSpeed = 0f;
			restart = false;
			targetentityid = 0L;
			targetPos = Vector3.zero;
			shakecamera = false;
			effectlv = EffectLV.NORMAL;
			hideroleeffect = false;
			showeffect = true;
			hidehiteffect = false;
		}
	}
}
