using UnityEngine;

namespace UEEngine
{
	public class UETrickSurroundMoveInfo
	{
		public readonly Vector3 ROTATE_VECTOR = new Vector3(-0.5f, 0f, -0.5f);

		public const float BEGIN_STATE_CNT = 5442f;

		public const float CLOCKWISE_CNT = 3141.594f;

		public const float DOUBLE_CLOCKWISE_CNT = 6283.188f;

		public const float ONE_TICK_TIME = 0.00034f;

		public SURROUNDSTATE CurState = SURROUNDSTATE.TRICK1;

		public Vector3 CurPos = Vector3.zero;

		public Vector3 CurDir = Vector3.forward;

		public float StateCnt;

		private float mDegree;

		protected UEModelAttach Parent { get; set; }

		public bool InUse { get; set; }

		public UEEntity TargetEntity { get; set; }

		public UETrickSurroundMoveInfo(UEModelAttach attach)
		{
			Parent = attach;
		}

		public void Begin(UEEntity target)
		{
			InUse = true;
			TargetEntity = target;
		}

		public void Reset()
		{
			CurState = SURROUNDSTATE.TRICK1;
			StateCnt = 5442f;
			InUse = false;
			TargetEntity = null;
			mDegree = 0f;
		}

		public void TickSurroundFollow(float deltime)
		{
			if (InUse && TargetEntity != null)
			{
				Vector3 position = TargetEntity.Position;
				if (StateCnt >= 3141.594f && StateCnt < 6283.188f)
				{
					CurState = SURROUNDSTATE.TRICK2;
				}
				else if (StateCnt >= 6283.188f)
				{
					float num = UEMathUtil.DegreeToRadian(360f);
					StateCnt -= 6283.188f;
					CurState = SURROUNDSTATE.TRICK1;
				}
				StateCnt += deltime * 1000f;
				mDegree = UEMathUtil.RadianToDegree(StateCnt * 0.002f);
				mDegree %= 360f;
				if (CurState == SURROUNDSTATE.TRICK1)
				{
					float num2 = StateCnt * 0.00034f;
					position.y += 1.76f;
					position += Quaternion.AngleAxis(mDegree, Vector3.up) * ROTATE_VECTOR;
					position.y += num2 - 1.06f;
				}
				else if (CurState == SURROUNDSTATE.TRICK2)
				{
					float num3 = (6283.188f - StateCnt) * 0.00034f;
					position.y += 1.76f;
					position += Quaternion.AngleAxis(mDegree, Vector3.up) * ROTATE_VECTOR;
					position.y += num3 - 1.06f;
				}
				Parent.SetAttachPos(position);
			}
		}
	}
}
