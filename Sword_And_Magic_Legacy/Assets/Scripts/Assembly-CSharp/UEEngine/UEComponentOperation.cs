using System.Collections.Generic;

namespace UEEngine
{
	public class UEComponentOperation : UEBaseComponent
	{
		protected List<UEBaseComponent> mListComponent = new List<UEBaseComponent>();

		internal T AddComponent<T>() where T : UEBaseComponent, new()
		{
			T val = new T
			{
				Owner = this
			};
			mListComponent.Add(val);
			return val;
		}

		internal T GetComponent<T>() where T : UEBaseComponent
		{
			for (int i = 0; i < mListComponent.Count; i++)
			{
				T val = mListComponent[i] as T;
				if (val != null)
				{
					return val;
				}
			}
			return (T)null;
		}

		internal T[] GetComponents<T>() where T : UEBaseComponent
		{
			List<T> list = new List<T>();
			for (int i = 0; i < mListComponent.Count; i++)
			{
				T val = mListComponent[i] as T;
				if (val != null)
				{
					list.Add(val);
				}
			}
			return list.ToArray();
		}

		internal override void Update()
		{
			int num = 0;
			while (num < mListComponent.Count)
			{
				UEBaseComponent uEBaseComponent = mListComponent[num];
				if (uEBaseComponent.Enable)
				{
					uEBaseComponent.Update();
				}
				if (uEBaseComponent.LifeOver)
				{
					mListComponent.RemoveAt(num);
					uEBaseComponent.OnDestroy();
				}
				else
				{
					num++;
				}
			}
		}

		public override void LateUpdate()
		{
			base.LateUpdate();
			for (int i = 0; i < mListComponent.Count; i++)
			{
				if (!mListComponent[i].LifeOver && mListComponent[i].Enable)
				{
					mListComponent[i].LateUpdate();
				}
			}
		}

		internal override void Start()
		{
			for (int i = 0; i < mListComponent.Count; i++)
			{
				UEBaseComponent uEBaseComponent = mListComponent[i];
				uEBaseComponent.Start();
			}
		}

		internal override void OnDestroy()
		{
			for (int i = 0; i < mListComponent.Count; i++)
			{
				UEBaseComponent uEBaseComponent = mListComponent[i];
				uEBaseComponent.OnDestroy();
			}
			ClearList();
		}

		internal void AddComponent(UEBaseComponent comp)
		{
			comp.Owner = this;
			mListComponent.Add(comp);
		}

		internal void EnableComponent<T>(bool bEnable) where T : UEBaseComponent, new()
		{
			EnableComponent<T>(this, bEnable);
		}

		internal static T Add<T>(UEComponentOperation obj) where T : UEBaseComponent, new()
		{
			T val = obj.GetComponent<T>();
			if (val == null)
			{
				val = obj.AddComponent<T>();
				val.Owner = obj;
			}
			return val;
		}

		internal static void EnableComponent<T>(UEComponentOperation obj, bool bEnable) where T : UEBaseComponent, new()
		{
			if (bEnable)
			{
				T val = Add<T>(obj);
				val.Enable = bEnable;
				return;
			}
			T component = obj.GetComponent<T>();
			if (component != null)
			{
				component.Enable = bEnable;
			}
		}

		internal void DelComponentByIndex(int i)
		{
			if (i >= 0 && i < mListComponent.Count)
			{
				mListComponent.RemoveAt(i);
			}
		}

		internal void DelComponent(UEBaseComponent com)
		{
			if (mListComponent.Contains(com))
			{
				mListComponent.Remove(com);
			}
		}

		internal UEBaseComponent GetComponentByIndex(int i)
		{
			if (i < 0 || i >= mListComponent.Count)
			{
				return null;
			}
			return mListComponent[i];
		}

		internal int GetComponentCount()
		{
			return mListComponent.Count;
		}

		internal virtual void ClearList()
		{
			mListComponent.Clear();
		}
	}
}
