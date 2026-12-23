using UnityEngine;

namespace UEEngine
{
	public class UEAttackActionParabolicMove : UEAttackActionMoveBase
	{
		protected float m_fVertVel;

		protected float m_fTotalTime;

		protected float m_fCurTime;

		protected float m_fSpeed;

		protected Vector3 m_vOrgPos;

		protected Vector3 m_vHorzVel;

		public UEAttackActionParabolicMove(UEMoveMode mode)
			: base(mode)
		{
		}

		public override void StartMove(Vector3 vHost, Vector3 vTarget)
		{
			if (m_bArea)
			{
				CalcRange((vTarget - vHost).normalized);
				m_vOrgPos = vHost + GetRandOff();
				m_vPos = vHost + GetRandOff();
			}
			else
			{
				m_vOrgPos = vHost;
				m_vPos = vHost;
			}
			m_vHorzVel = vTarget - m_vPos;
			float y = m_vHorzVel.y;
			m_vHorzVel.y = 0f;
			float magnitude = m_vHorzVel.magnitude;
			m_fSpeed = m_fFlySpeed;
			m_fTotalTime = magnitude / m_fSpeed;
			m_vHorzVel *= m_fSpeed;
			m_fVertVel = y / m_fTotalTime + 0.5f * UEAttackActionMoveBase.Gravity * m_fTotalTime;
			m_vMoveDir = (m_vHorzVel + m_fVertVel * UEAttackActionMoveBase.Unit_y).normalized;
			m_fCurTime = 0f;
			m_bIsMoving = true;
		}

		public override bool TickMove(float dwDeltaTime, Vector3 vHostPos, Vector3 vTargetPos)
		{
			if (!m_bIsMoving)
			{
				return true;
			}
			m_fCurTime += dwDeltaTime;
			if (m_fCurTime >= m_fTotalTime)
			{
				m_fCurTime = m_fTotalTime;
				m_bIsMoving = false;
			}
			float num = m_fVertVel - UEAttackActionMoveBase.Gravity * m_fCurTime;
			float num2 = 0.5f * (num + m_fVertVel) * m_fCurTime;
			m_vPos = m_vOrgPos + m_fCurTime * m_vHorzVel + num2 * UEAttackActionMoveBase.Unit_y;
			m_vMoveDir = (m_vHorzVel + num * UEAttackActionMoveBase.Unit_y).normalized;
			return false;
		}
	}
}
