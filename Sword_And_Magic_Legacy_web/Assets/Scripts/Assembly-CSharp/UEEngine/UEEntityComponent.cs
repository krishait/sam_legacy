namespace UEEngine
{
	public class UEEntityComponent : UEBaseComponent
	{
		public UEEntity Entity
		{
			get
			{
				return base.Owner as UEEntity;
			}
		}

		internal override void OnDestroy()
		{
		}

		internal virtual void OnLoadGameObject()
		{
		}

		internal static T Add<T>(UEEntity obj) where T : UEEntityComponent, new()
		{
			T val = obj.GetComponent<T>();
			if (val == null)
			{
				val = obj.AddComponent<T>();
			}
			return val;
		}

		internal static void EnableComponent<T>(UEEntity obj, bool bEnable) where T : UEEntityComponent, new()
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
	}
}
