using System;
using UnityEngine;

namespace UEEngine
{
	public class UEAttackActionMeteoricMove : UEAttackActionMoveBase
	{
		public const float _fall_height = 10f;

		public const float _fall_speed = 8f;

		private float m_fRadius = 12f;

		public UEAttackActionMeteoricMove(UEMoveMode mode)
			: base(mode)
		{
		}

		public override void StartMove(Vector3 vHost, Vector3 vTarget)
		{
			base.StartMove(vHost, vTarget);
			m_vPos = vTarget;
			m_vPos.y += 10f;
			if (m_bOneOfCluser)
			{
				float f = (float)UnityEngine.Random.Range(0, 1) * (float)Math.PI * 2f;
				float num = (float)UnityEngine.Random.Range(0, 1) * m_fRadius;
				m_vPos.x += Mathf.Cos(f) * num;
				m_vPos.z += Mathf.Sin(f) * num;
			}
			m_vMoveDir = new Vector3(0f, -1f, 0f);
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
			float num = m_fFlySpeed * dwDeltaTime;
			m_vPos += vMoveDir.normalized * num;
			if (m_vPos.y <= vTargetPos.y)
			{
				m_vPos.y = vTargetPos.y;
				m_bIsMoving = false;
			}
			m_vMoveDir = vMoveDir;
			return false;
		}
	}
}
