using UnityEngine;

namespace UEEngine
{
	public struct UEChainParam
	{
		public float StartWidth;

		public float EndWidth;

		public float SetpLength;

		public float MoveTime;

		public Vector3 StartPos;

		public Vector3 EndPos;

		public void SetPos(Vector3 start, Vector3 end)
		{
			StartPos = start;
			EndPos = end;
		}

		public void SetParamInfo(UEChainParam param)
		{
			StartWidth = param.StartWidth;
			EndWidth = param.EndWidth;
			SetpLength = param.SetpLength;
			MoveTime = param.MoveTime;
			StartPos = param.StartPos;
			EndPos = param.EndPos;
		}
	}
}
