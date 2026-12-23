using UnityEngine;

namespace YunvaDirFlow
{
	public abstract class YvMonoSingleton<T> : MonoBehaviour where T : YvMonoSingleton<T>
	{
		private static T m_Instance;

		public static T Instance
		{
			get
			{
				if (m_Instance == null)
				{
					m_Instance = Object.FindAnyObjectByType(typeof(T)) as T;
					if (m_Instance == null)
					{
						m_Instance = new GameObject("YvSingleton of " + typeof(T).ToString(), typeof(T)).GetComponent<T>();
						m_Instance.Init();
					}
				}
				return m_Instance;
			}
		}

		public virtual void Init()
		{
		}

		private void OnApplicationQuit()
		{
		}
	}
}
