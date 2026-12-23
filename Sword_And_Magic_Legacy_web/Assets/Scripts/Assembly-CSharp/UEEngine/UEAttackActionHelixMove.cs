using System;
using UnityEngine;

namespace UEEngine
{
	public class UEAttackActionHelixMove : UEAttackActionMoveBase
	{
		public const float Missile_acc = 20f;

		public const float Missile_vel = 5f;

		public const float Missile_rot = 4.712389f;

		public const float _ang_vel = (float)Math.PI / 250f;

		private float m_fFlyTime;

		private float m_fRadius = 2f;

		private float m_fShrinkRate;

		private float m_fAngle;

		private float m_fSpeed;

		private Vector3 m_vCenter;

		private Vector3 m_vAxisX;

		private Vector3 m_vAxisY;

		public UEAttackActionHelixMove(UEMoveMode mode)
			: base(mode)
		{
		}

		public override void StartMove(Vector3 vHost, Vector3 vTarget)
		{
			if (m_bArea)
			{
				CalcRange((vTarget - vHost).normalized);
				m_vCenter = vHost + GetRandOff();
			}
			else
			{
				m_vCenter = vHost;
			}
			m_vMoveDir = vTarget - m_vCenter;
			float magnitude = m_vMoveDir.magnitude;
			float num = m_fFlySpeed * m_dwMaxFlyTime;
			if (num >= magnitude)
			{
				m_fSpeed = m_fFlySpeed;
			}
			else
			{
				m_fSpeed = magnitude / m_dwMaxFlyTime;
			}
			m_fFlyTime = magnitude / m_fSpeed;
			m_fShrinkRate = m_fRadius / m_fFlyTime;
			if (Mathf.Abs(m_vMoveDir.y) > 0.9f)
			{
				m_vAxisY = Vector3.Cross(m_vMoveDir, UEAttackActionMoveBase.Unit_x);
				m_vAxisX = Vector3.Cross(m_vAxisY, m_vMoveDir);
			}
			else
			{
				m_vAxisX = Vector3.Cross(UEAttackActionMoveBase.Unit_y, m_vMoveDir);
				m_vAxisY = Vector3.Cross(m_vMoveDir, m_vAxisX);
			}
			m_vPos = m_vCenter + m_vAxisX * m_fRadius;
			m_fAngle = 0f;
			m_bIsMoving = true;
		}

		public override bool TickMove(float dwDeltaTime, Vector3 vHostPos, Vector3 vTargetPos)
		{
			if (!m_bIsMoving)
			{
				return true;
			}
			m_vCenter += m_vMoveDir * (m_fSpeed * dwDeltaTime);
			m_fRadius -= m_fShrinkRate * dwDeltaTime;
			m_fAngle -= (float)Math.PI / 250f * dwDeltaTime;
			Vector3 vector = m_vAxisX * (Mathf.Cos(m_fAngle) * m_fRadius) + m_vAxisY * (Mathf.Sin(m_fAngle) * m_fRadius);
			m_vPos = m_vCenter + vector;
			m_fFlyTime -= dwDeltaTime;
			if (m_fFlyTime <= 0f)
			{
				m_fFlyTime = 0f;
				m_bIsMoving = false;
			}
			return false;
		}
	}
}
