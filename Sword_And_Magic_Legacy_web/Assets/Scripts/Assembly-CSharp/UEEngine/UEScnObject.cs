using UnityEngine;

namespace UEEngine
{
	public class UEScnObject
	{
		protected GameObject _ScnObj;

		protected int mRefCount;

		public ScnObjType ObjType { get; private set; }

		public uint ID { get; set; }

		public string Name { get; set; }

		public UEScnObject(ScnObjType type)
		{
			ObjType = type;
		}

		internal bool IsActive()
		{
			if (null == _ScnObj)
			{
				return true;
			}
			return _ScnObj.activeSelf;
		}

		internal virtual void SetActive(bool active)
		{
			if (null != _ScnObj)
			{
				_ScnObj.SetActive(active);
			}
		}

		internal int IncRef()
		{
			return ++mRefCount;
		}

		internal int DecRef()
		{
			if (mRefCount > 0)
			{
				mRefCount--;
			}
			return mRefCount;
		}

		internal virtual void Load(GameObject obj)
		{
			_ScnObj = obj;
		}

		internal virtual void UnLoad()
		{
			_ScnObj = null;
		}

		internal virtual bool AfterLoad()
		{
			return true;
		}

		internal virtual bool BeforeUnLoad()
		{
			return true;
		}

		internal virtual void Update()
		{
		}

		public static UEScnObject CreateScnObject(ScnObjType type)
		{
			UEScnObject result = null;
			switch (type)
			{
			case ScnObjType.SOT_COLLIDE:
				result = new UEScnCollider();
				break;
			case ScnObjType.SOT_GRASS:
				result = new UEScnGrass();
				break;
			case ScnObjType.SOT_DYNBUILDING:
				result = new UEScnDynBuilding();
				break;
			}
			return result;
		}
	}
}
