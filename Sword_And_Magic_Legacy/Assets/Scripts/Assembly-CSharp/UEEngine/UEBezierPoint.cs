using UnityEngine;

namespace UEEngine
{
	public class UEBezierPoint
	{
		public Vector3 Pos { get; set; }

		public Vector3 Dir { get; set; }

		public float Speed { get; set; }

		public SPECIAL_MOVE MoveActFlag { get; set; }

		public UEBezierPoint()
		{
			Speed = 3f;
			MoveActFlag = SPECIAL_MOVE.SPECIAL_PM_NONE;
		}

		public void CloneData(UEBezierPoint point)
		{
			Pos = point.Pos;
			Dir = point.Dir;
			Speed = point.Speed;
			MoveActFlag = point.MoveActFlag;
		}
	}
}
