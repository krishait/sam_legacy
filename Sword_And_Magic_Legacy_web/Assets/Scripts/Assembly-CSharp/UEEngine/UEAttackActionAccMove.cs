using UnityEngine;

namespace UEEngine
{
	public class UEAttackActionAccMove : UEAttackActionMoveBase
	{
		private float m_fAcc;

		private float m_fSpeed;

		public UEAttackActionAccMove(UEMoveMode mode)
			: base(mode)
		{
		}

		public override void SetFlyAccSpeed(float acc)
		{
			m_fAcc = acc;
		}

		public override void StartMove(Vector3 vHost, Vector3 vTarget)
		{
			base.StartMove(vHost, vTarget);
			m_fSpeed = 0f;
			if (m_bArea)
			{
				CalcRange((vTarget - vHost).normalized);
				m_vPos = vHost + GetRandOff();
			}
			else
			{
				m_vPos = vHost;
			}
			m_vMoveDir = (vTarget - m_vPos).normalized;
			m_bIsMoving = true;
		}

		public override bool TickMove(float dwDeltaTime, Vector3 vHostPos, Vector3 vTargetPos)
		{
			base.TickMove(dwDeltaTime, vHostPos, vTargetPos);
			if (!m_bIsMoving)
			{
				return true;
			}
			Vector3 vMoveDir = vTargetPos - m_vPos;
			float magnitude = vMoveDir.magnitude;
			float num = m_fSpeed + m_fAcc * dwDeltaTime;
			float num2 = (m_fSpeed + num) * dwDeltaTime * 0.5f;
			m_fSpeed = num;
			if (num2 >= magnitude)
			{
				num2 = magnitude;
				m_bIsMoving = false;
			}
			m_vPos += vMoveDir.normalized * num2;
			m_vMoveDir = vMoveDir;
			return false;
		}
	}
}
