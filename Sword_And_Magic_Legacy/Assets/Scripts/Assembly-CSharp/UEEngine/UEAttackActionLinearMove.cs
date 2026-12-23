using UnityEngine;

namespace UEEngine
{
	public class UEAttackActionLinearMove : UEAttackActionMoveBase
	{
		protected float mfSpeed;

		public UEAttackActionLinearMove(UEMoveMode mode)
			: base(mode)
		{
		}

		public override void StartMove(Vector3 vHost, Vector3 vTarget)
		{
			base.StartMove(vHost, vTarget);
			m_vPos = vHost;
			m_vMoveDir = (vTarget - m_vPos).normalized;
			mfSpeed = m_fFlySpeed;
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
			float num = mfSpeed * dwDeltaTime;
			if (num >= magnitude)
			{
				num = magnitude;
				m_bIsMoving = false;
			}
			m_vPos += vMoveDir.normalized * num;
			m_vMoveDir = vMoveDir;
			return false;
		}
	}
}
