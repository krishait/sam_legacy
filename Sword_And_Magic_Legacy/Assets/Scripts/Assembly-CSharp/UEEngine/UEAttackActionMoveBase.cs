using UnityEngine;

namespace UEEngine
{
	public abstract class UEAttackActionMoveBase
	{
		public static Vector3 Unit_x = new Vector3(1f, 0f, 0f);

		public static Vector3 Unit_y = new Vector3(0f, 1f, 0f);

		public static Vector3 Unit_z = new Vector3(0f, 0f, 1f);

		public static float Gravity = 9.8E-06f;

		protected UEMoveMode mMode;

		protected UEAttackActionMoveParam m_pMoveParam;

		protected Vector3 m_vPos;

		protected Vector3 m_vMoveDir;

		protected float m_fFlySpeed;

		protected float m_dwMaxFlyTime = 2f;

		protected bool m_bIsMoving;

		protected bool m_bOneOfCluser = true;

		protected float m_CurrTime;

		protected bool m_bArea;

		protected EmitShape m_Shape;

		protected Vector3 m_vSize;

		protected Vector3 m_vXRange;

		protected Vector3 m_vYRange;

		protected Vector3 m_vZRange;

		protected float m_fSquare;

		protected float m_fSquareH;

		public UEMoveMode Mode
		{
			get
			{
				return mMode;
			}
		}

		internal UEAttackActionMoveParam MoveParam
		{
			set
			{
				m_pMoveParam = value;
			}
		}

		public UEAttackActionMoveBase(UEMoveMode mode)
		{
			mMode = mode;
		}

		public virtual void Clear()
		{
		}

		public virtual void StartMove(Vector3 vHost, Vector3 vTarget)
		{
			m_CurrTime = 0f;
		}

		public virtual bool TickMove(float dwDeltaTime, Vector3 vHostPos, Vector3 vTargetPos)
		{
			m_CurrTime += dwDeltaTime;
			if (m_CurrTime >= m_dwMaxFlyTime)
			{
				m_bIsMoving = false;
				m_CurrTime = 0f;
				return true;
			}
			return false;
		}

		public Vector3 GetPos()
		{
			return m_vPos;
		}

		public Vector3 GetMoveDir()
		{
			return m_vMoveDir;
		}

		public void SetFlySpeed(float fSpeed)
		{
			m_fFlySpeed = fSpeed;
		}

		public virtual void SetFlyAccSpeed(float acc)
		{
		}

		public void SetMaxFlyTime(float dwTime)
		{
			m_dwMaxFlyTime = dwTime;
		}

		public float Normalize(Vector3 v)
		{
			float num = v.magnitude;
			if (UEMathUtil.FloatEqual(num, 0f))
			{
				num = 0f;
			}
			else
			{
				float num2 = 1f / num;
				v.x *= num2;
				v.y *= num2;
				v.z *= num2;
			}
			return num;
		}

		protected void CalcRange(Vector3 vDir)
		{
			m_vYRange = Unit_y;
			m_vZRange.Set(vDir.x, 0f, vDir.z);
			if (m_vZRange.magnitude < 0.01f)
			{
				m_vZRange = Unit_z;
			}
			m_vXRange = Vector3.Cross(m_vYRange, m_vZRange);
			m_vXRange *= m_vSize.x;
			m_vYRange *= m_vSize.y;
			m_vZRange *= m_vSize.z;
			m_fSquare = Vector3.SqrMagnitude(m_vSize);
			m_fSquareH = m_vSize.x * m_vSize.x + m_vSize.z * m_vSize.z;
		}

		protected Vector3 GetRandOff()
		{
			if (m_Shape == EmitShape.enumBox)
			{
				Vector3 vector = UEMathUtil.SymmetricRandom() * m_vXRange;
				Vector3 vector2 = UEMathUtil.SymmetricRandom() * m_vYRange;
				Vector3 vector3 = UEMathUtil.SymmetricRandom() * m_vZRange;
				return vector + vector2 + vector3;
			}
			if (m_Shape == EmitShape.enumSphere)
			{
				float num;
				float num2;
				float num3;
				do
				{
					num = UEMathUtil.SymmetricRandom();
					num2 = UEMathUtil.SymmetricRandom();
					num3 = UEMathUtil.SymmetricRandom();
				}
				while (!(num * num + num2 * num2 + num3 * num3 <= 1f));
				return num * m_vXRange + num2 * m_vYRange + num3 * m_vZRange;
			}
			if (m_Shape == EmitShape.enumCylinder)
			{
				float num4 = UEMathUtil.SymmetricRandom();
				float num5;
				float num6;
				do
				{
					num5 = UEMathUtil.SymmetricRandom();
					num6 = UEMathUtil.SymmetricRandom();
				}
				while (!(num5 * num5 + num6 * num6 <= 1f));
				return num5 * m_vXRange + num4 * m_vYRange + num6 * m_vZRange;
			}
			return Vector3.zero;
		}

		protected bool IsPosInRange(Vector3 vPos)
		{
			if (m_Shape == EmitShape.enumBox)
			{
				if (Mathf.Abs(vPos.x) > m_vSize.x)
				{
					return false;
				}
				if (Mathf.Abs(vPos.y) > m_vSize.y)
				{
					return false;
				}
				if (Mathf.Abs(vPos.z) > m_vSize.z)
				{
					return false;
				}
				return true;
			}
			if (m_Shape == EmitShape.enumSphere)
			{
				return vPos.sqrMagnitude <= m_fSquare;
			}
			if (m_Shape == EmitShape.enumCylinder)
			{
				if (Mathf.Abs(vPos.y) > m_vSize.y)
				{
					return false;
				}
				if (vPos.x * vPos.x + vPos.z * vPos.z > m_fSquareH)
				{
					return false;
				}
				return true;
			}
			return true;
		}

		protected Quaternion ConvertFromAxisAngle(Vector3 vecAxis, float vAngle)
		{
			Quaternion q = default(Quaternion);
			AxisAngleToQuad(vecAxis, vAngle, ref q);
			return q;
		}

		protected void AxisAngleToQuad(Vector3 vecAxis, float vAngle, ref Quaternion q)
		{
			vAngle *= 0.5f;
			float num = Mathf.Sin(vAngle);
			float w = Mathf.Cos(vAngle);
			q.w = w;
			q.x = vecAxis.x * num;
			q.y = vecAxis.y * num;
			q.z = vecAxis.z * num;
		}

		public static UEAttackActionMoveBase CreateMoveMethod(UEMoveMode mode)
		{
			switch (mode)
			{
			case UEMoveMode.enumLinearMove:
				return new UEAttackActionLinearMove(mode);
			case UEMoveMode.enumParabolicMove:
				return new UEAttackActionParabolicMove(mode);
			case UEMoveMode.enumMissileMove:
				return new UEAttackActionMissibleMove(mode);
			case UEMoveMode.enumAccMove:
				return new UEAttackActionAccMove(mode);
			case UEMoveMode.enumHelixMove:
				return new UEAttackActionHelixMove(mode);
			case UEMoveMode.enumCustomMeteoricMove:
				return new UEAttackActionMeteoricMove(mode);
			default:
				return null;
			}
		}
	}
}
