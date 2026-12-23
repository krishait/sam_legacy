using UnityEngine;

namespace UEEngine
{
	public class UEShakeAlgorithm
	{
		private const float EPSINON = 1E-06f;

		private uint m_uPeriodTime = 460u;

		private Vector3 m_vOneSide = new Vector3(0f, 0f, 2f);

		private Vector3 m_vWeakValue = new Vector3(0f, 0f, 0.2f);

		private Vector3 m_vIniPoint;

		private Vector3 m_vCurRange;

		private float m_uIniCycleTime;

		private float mStartTime;

		private GameObject mShakeObj;

		private bool mEnable;

		private bool _Loop;

		internal bool Loop
		{
			get
			{
				return _Loop;
			}
			set
			{
				_Loop = value;
			}
		}

		internal bool Enable
		{
			get
			{
				return mEnable;
			}
			set
			{
				SetEnable(value);
			}
		}

		public UEShakeAlgorithm(GameObject obj)
		{
			mShakeObj = obj;
		}

		public void BeginShake(uint periodtime, Vector3 oneside, Vector3 weakvalue)
		{
			m_uPeriodTime = periodtime;
			m_vOneSide = oneside;
			m_vWeakValue = weakvalue;
			if (Enable)
			{
				OnDisabled();
				OnEnabled();
			}
			else
			{
				Enable = true;
			}
		}

		public void StopShake()
		{
			if (Enable)
			{
				Enable = false;
			}
			mShakeObj = null;
		}

		protected void OnEnabled()
		{
			if (!(null == mShakeObj))
			{
				mStartTime = Time.realtimeSinceStartup;
				m_uIniCycleTime = 0f;
				m_vCurRange = Vector3.zero;
				m_vIniPoint = mShakeObj.transform.localPosition;
			}
		}

		protected void OnDisabled()
		{
			SetLoaclPos(m_vIniPoint);
			m_vIniPoint = Vector3.zero;
		}

		internal void OnDestroy()
		{
			StopShake();
		}

		internal void Update()
		{
			if (Enable)
			{
				if (Run())
				{
					SetLoaclPos(m_vIniPoint + m_vCurRange);
				}
				else if (Loop)
				{
					OnEnabled();
				}
				else
				{
					Enable = false;
				}
			}
		}

		protected Vector3 GetLocalPos()
		{
			if (null == mShakeObj)
			{
				return m_vIniPoint;
			}
			return mShakeObj.transform.localPosition;
		}

		protected void SetLoaclPos(Vector3 pos)
		{
			if (!(null == mShakeObj))
			{
				mShakeObj.transform.localPosition = pos;
			}
		}

		private void SetEnable(bool bEnable)
		{
			if (mEnable != bEnable)
			{
				mEnable = bEnable;
				if (mEnable)
				{
					OnEnabled();
				}
				else
				{
					OnDisabled();
				}
			}
		}

		private bool IsVector3DNearZero(Vector3 v)
		{
			if (Mathf.Abs(v.x) > 1E-06f || Mathf.Abs(v.y) > 1E-06f || Mathf.Abs(v.z) > 1E-06f)
			{
				return false;
			}
			return true;
		}

		private bool AttenuationAmplitude(Vector3 vWeek, ref Vector3 vRange)
		{
			if (IsVector3DNearZero(vWeek))
			{
				return false;
			}
			if (IsVector3DNearZero(vRange))
			{
				return false;
			}
			if (Mathf.Abs(vRange.x) > 1E-06f)
			{
				vRange.x = ((!(vRange.x > 0f)) ? (vRange.x + vWeek.x) : (vRange.x - vWeek.x));
			}
			if (Mathf.Abs(vRange.y) > 1E-06f)
			{
				vRange.y = ((!(vRange.y >= 0f)) ? (vRange.y + vWeek.y) : (vRange.y - vWeek.y));
			}
			if (Mathf.Abs(vRange.z) > 1E-06f)
			{
				vRange.z = ((!(vRange.z >= 0f)) ? (vRange.z + vWeek.z) : (vRange.z - vWeek.z));
				if (vRange.z < 0f)
				{
					return false;
				}
			}
			return true;
		}

		private bool Run()
		{
			float num = (Time.realtimeSinceStartup - mStartTime) * 1000f;
			if (m_uPeriodTime != 0)
			{
				float num2 = (num - m_uIniCycleTime) / (float)m_uPeriodTime;
				if (num2 >= 1f)
				{
					m_uIniCycleTime = num2 * (float)m_uPeriodTime;
					m_vWeakValue *= 0.7f;
				}
				float num3 = num - m_uIniCycleTime;
				if (num3 < (float)m_uPeriodTime)
				{
					int[] array = new int[4] { 1, 1, -1, -1 };
					uint num4 = (uint)(4f * num3 / (float)m_uPeriodTime);
					float num5 = 0f;
					switch (num4)
					{
					case 0u:
						num5 = (float)array[num4] * (num3 * 4f / (float)m_uPeriodTime);
						break;
					case 1u:
						num5 = (float)array[num4] * (2f - num3 * 4f / (float)m_uPeriodTime);
						break;
					case 2u:
						num5 = (float)array[num4] * (num3 * 4f / (float)m_uPeriodTime - 2f);
						break;
					case 3u:
						num5 = (float)array[num4] * (4f - num3 * 4f / (float)m_uPeriodTime);
						break;
					}
					m_vCurRange = m_vOneSide * num5;
				}
				if (num2 >= 1f)
				{
					float magnitude = m_vOneSide.magnitude;
					bool flag = AttenuationAmplitude(m_vWeakValue, ref m_vOneSide);
					float magnitude2 = m_vOneSide.magnitude;
					if (flag)
					{
						m_uPeriodTime = (uint)((float)m_uPeriodTime * magnitude2 / magnitude);
					}
					else
					{
						m_uPeriodTime = 0u;
					}
				}
			}
			if (m_uPeriodTime == 0 || m_vOneSide == Vector3.zero)
			{
				return false;
			}
			return true;
		}
	}
}
