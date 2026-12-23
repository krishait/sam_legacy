using System;
using UnityEngine;

namespace UEEngine
{
	public class UEAttackActionMissibleMove : UEAttackActionMoveBase
	{
		public const float Missile_acc = 20f;

		public const float Missile_vel = 5f;

		public const float Missile_rot = 4.712389f;

		protected float m_fCurVel;

		protected Vector3 m_vOrgPos;

		public UEAttackActionMissibleMove(UEMoveMode mode)
			: base(mode)
		{
		}

		public override void StartMove(Vector3 vHost, Vector3 vTarget)
		{
			if (m_bArea)
			{
				CalcRange((vTarget - vHost).normalized);
				m_vOrgPos = (m_vPos = vHost + GetRandOff());
			}
			else
			{
				m_vOrgPos = (m_vPos = vHost);
			}
			m_vMoveDir = vTarget - m_vPos;
			m_vMoveDir.y = 0f;
			m_vMoveDir.Normalize();
			float vAngle = (float)Math.PI / 2f + (float)Math.PI * (float)UnityEngine.Random.Range(0, 1);
			Quaternion q = ConvertFromAxisAngle(UEAttackActionMoveBase.Unit_y, vAngle);
			m_vMoveDir = RotateVec(q, m_vMoveDir);
			m_fCurVel = 5f;
			m_bIsMoving = true;
		}

		public override bool TickMove(float dwDeltaTime, Vector3 vHostPos, Vector3 vTargetPos)
		{
			if (!m_bIsMoving)
			{
				return true;
			}
			float num = Mathf.Cos((float)Math.PI / 12f);
			float num2 = dwDeltaTime / 1000f;
			Vector3 vector = vTargetPos - m_vPos;
			float num3 = m_fCurVel * num2;
			float magnitude = vector.magnitude;
			if (num3 >= magnitude)
			{
				num3 = magnitude;
				m_bIsMoving = false;
			}
			float num4 = Vector3.Dot(m_vMoveDir, vector);
			if (num4 > num)
			{
				m_fCurVel += 20f * num2;
				m_vPos += vector * num3;
				m_vMoveDir = vector;
			}
			else
			{
				m_vPos += m_vMoveDir * num3;
				Vector3 vecAxis = Vector3.Cross(m_vMoveDir, vector);
				vecAxis.Normalize();
				Quaternion q = ConvertFromAxisAngle(vecAxis, 4.712389f * num2);
				m_vMoveDir = RotateVec(q, m_vMoveDir);
			}
			return false;
		}

		protected Vector3 RotateVec(Quaternion q, Vector3 v)
		{
			Vector3 lhs = new Vector3(q.x, q.y, q.z);
			Vector3 vector = Vector3.Cross(lhs, v);
			Vector3 vector2 = Vector3.Cross(lhs, vector);
			vector *= 2f * q.w;
			vector2 *= 2f;
			return v + vector + vector2;
		}
	}
}
