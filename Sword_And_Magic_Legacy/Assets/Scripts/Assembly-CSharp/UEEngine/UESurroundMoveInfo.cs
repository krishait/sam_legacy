using UnityEngine;

namespace UEEngine
{
	public class UESurroundMoveInfo
	{
		public const float OFFSET_Y = 2.4f;

		public readonly Vector3 ROTATE_VECTOR = new Vector3(-1.5f, 0f, 0f);

		public SURROUNDSTATE CurState;

		public Vector3 CurPos = Vector3.zero;

		public Vector3 CurDir = Vector3.forward;

		public uint StateCnt;

		public uint IdleAllowCnt;

		public float Speed;

		public float SpeedMax = 20f;

		public float Acceleration = 15f;

		protected UEModelAttach Parent { get; set; }

		public bool InUse { get; set; }

		public UEEntity TargetEntity { get; set; }

		public UESurroundMoveInfo(UEModelAttach attach)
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
			CurState = SURROUNDSTATE.IDLE;
			CurPos = Parent.GetAttachPos();
			CurDir = Vector3.forward;
			StateCnt = 0u;
			IdleAllowCnt = (uint)(1000 + Random.Range(0, 1000));
			Speed = 0f;
			InUse = false;
			TargetEntity = null;
		}

		public void TickSurroundFollow(float deltime)
		{
			if (!InUse || TargetEntity == null)
			{
				return;
			}
			Vector3 vector = Parent.GetSurroundTargetPos();
			StateCnt += (uint)(deltime * 1000f);
			if (CurState == SURROUNDSTATE.IDLE)
			{
				if (StateCnt > IdleAllowCnt)
				{
					CurState = (SURROUNDSTATE)(2 + Random.Range(0, 6));
					StateCnt = 0u;
				}
			}
			else if (CurState >= SURROUNDSTATE.TRICK1 && CurState <= SURROUNDSTATE.TRICK6)
			{
				if (StateCnt > 5000)
				{
					CurState = SURROUNDSTATE.CHASE;
					StateCnt = 0u;
				}
				else
				{
					float angle = UEMathUtil.RadianToDegree((float)StateCnt * 0.002f);
					float num = (float)StateCnt * 0.0005f;
					if (CurState == SURROUNDSTATE.TRICK1)
					{
						vector = TargetEntity.Position;
						vector.y += 2.4f;
						vector += Quaternion.AngleAxis(angle, Vector3.up) * ROTATE_VECTOR;
						vector.y += num - 2.6f;
					}
					else if (CurState == SURROUNDSTATE.TRICK2)
					{
						vector = TargetEntity.Position;
						vector.y += 2.4f;
						vector += Quaternion.AngleAxis(angle, Vector3.up) * ROTATE_VECTOR;
						vector.y -= num;
					}
					else if (CurState == SURROUNDSTATE.TRICK3)
					{
						vector = TargetEntity.Position;
						vector.y += 2.4f;
						vector += Quaternion.AngleAxis(angle, Vector3.up) * ROTATE_VECTOR;
						vector.y -= 1.5f;
					}
					if (CurState == SURROUNDSTATE.TRICK4)
					{
						vector = TargetEntity.Position;
						vector.y += 2.4f;
						vector += Quaternion.AngleAxis(angle, Vector3.up) * ROTATE_VECTOR;
						vector.y += num - 2.6f;
					}
					else if (CurState == SURROUNDSTATE.TRICK5)
					{
						vector = TargetEntity.Position;
						vector.y += 2.4f;
						vector += Quaternion.AngleAxis(angle, Vector3.up) * ROTATE_VECTOR;
						vector.y -= num;
					}
					else if (CurState == SURROUNDSTATE.TRICK6)
					{
						vector = TargetEntity.Position;
						vector.y += 2.4f;
						vector += Quaternion.AngleAxis(angle, Vector3.up) * ROTATE_VECTOR;
						vector.y -= 1.5f;
					}
				}
			}
			Vector3 vec = vector - CurPos;
			float num2 = UEMathUtil.Normalize(ref vec);
			CalocPosByState(num2, deltime, vector, ref vec);
			CurDir += vec * (num2 + 1f) * 0.1f;
			CurDir.Normalize();
			CurPos += Speed * deltime * CurDir;
			if (InUse)
			{
				Parent.SetAttachPos(CurPos);
				Parent.SetAttachDir(CurDir);
			}
		}

		private void CalocPosByState(float dist, float delsec, Vector3 targetpos, ref Vector3 destdir)
		{
			if (CurState == SURROUNDSTATE.CHASE || CurState == SURROUNDSTATE.IDLE)
			{
				if (dist > 15f)
				{
					CurPos = targetpos - destdir * 10f;
					Speed = 0f;
				}
				else if (dist > 3f)
				{
					if (Speed < SpeedMax)
					{
						Speed += delsec * Acceleration;
					}
					UEMathUtil.ClampFloor(ref Speed, dist);
				}
				else if (dist > 0.3f || Speed > 0.5f)
				{
					if (Speed > 0f)
					{
						Speed -= delsec * Acceleration;
					}
					UEMathUtil.ClampFloor(ref Speed, dist);
				}
				else if (dist > 0.005f)
				{
					Speed = 0f;
					CurPos += destdir * 0.3f * delsec;
					destdir = TargetEntity.Direction;
					if (CurState != SURROUNDSTATE.IDLE)
					{
						CurState = SURROUNDSTATE.IDLE;
						StateCnt = 0u;
						IdleAllowCnt = (uint)(1000 + Random.Range(0, 1000));
					}
				}
			}
			else
			{
				if (CurState < SURROUNDSTATE.TRICK1 || CurState > SURROUNDSTATE.TRICK6)
				{
					return;
				}
				if (dist > 4f)
				{
					CurState = SURROUNDSTATE.CHASE;
					StateCnt = 0u;
				}
				else if (dist > 0.5f)
				{
					UEMathUtil.ClampFloor(ref Speed, dist);
				}
				else if (dist > 0.3f)
				{
					if (Speed > 0f)
					{
						Speed -= delsec * Acceleration;
					}
					UEMathUtil.ClampFloor(ref Speed, dist);
				}
				else if (dist > 0.005f)
				{
					Speed = 0f;
					CurPos += destdir * 0.3f * delsec;
					destdir = TargetEntity.Direction;
					CurState = SURROUNDSTATE.IDLE;
					StateCnt = 0u;
					IdleAllowCnt = (uint)(1000 + Random.Range(0, 1000));
				}
			}
		}
	}
}
