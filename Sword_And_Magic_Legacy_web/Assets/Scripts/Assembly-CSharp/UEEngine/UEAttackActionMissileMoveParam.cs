namespace UEEngine
{
	public class UEAttackActionMissileMoveParam : UEAttackActionMoveParam
	{
		private float m_fInitYaw;

		private int m_nCurveTime = 400;

		private float m_fCurveAmplitude = 1f;

		private bool m_bAverage;

		private bool m_bHalfAverage;

		private int m_nCurveStayTime;

		private float m_fCurveStayAmplitude = 1f;

		private float m_fAngleSpeedStay = 1f;

		private bool m_bSelfRotate;

		public UEAttackActionMissileMoveParam(UEMoveMode mode)
			: base(mode)
		{
		}

		protected override void Clone(UEAttackActionMoveParam pParam)
		{
			UEAttackActionMissileMoveParam uEAttackActionMissileMoveParam = pParam as UEAttackActionMissileMoveParam;
			if (uEAttackActionMissileMoveParam != null)
			{
				m_fInitYaw = uEAttackActionMissileMoveParam.m_fInitYaw;
				m_nCurveTime = uEAttackActionMissileMoveParam.m_nCurveTime;
				m_fCurveAmplitude = uEAttackActionMissileMoveParam.m_fCurveAmplitude;
				m_bAverage = uEAttackActionMissileMoveParam.m_bAverage;
				m_bHalfAverage = uEAttackActionMissileMoveParam.m_bHalfAverage;
				m_nCurveStayTime = uEAttackActionMissileMoveParam.m_nCurveStayTime;
				m_fCurveStayAmplitude = uEAttackActionMissileMoveParam.m_fCurveStayAmplitude;
				m_fAngleSpeedStay = uEAttackActionMissileMoveParam.m_fAngleSpeedStay;
				m_bSelfRotate = uEAttackActionMissileMoveParam.m_bSelfRotate;
			}
		}
	}
}
