using System.Text;
using UnityEngine;

namespace UEEngine
{
	public class UEGameObjectResource : UEObjectResource
	{
		protected GameObject mGameObject;

		protected bool mAutoDelete = true;

		[UEEditorField(UEEditorFieldTypes.UnEditable)]
		public GameObject GameObject
		{
			get
			{
				return mGameObject;
			}
			set
			{
				SetGameObject(value);
			}
		}

		protected override bool OnLoadRes(string name)
		{
			base.OnLoadRes(name);
			if (mObject != null)
			{
				mGameObject = UEGameObjectUtil.Instantiate(mObject) as GameObject;
			}
			if (null == mGameObject)
			{
				mResStatus = ResStatus.ERROR;
				return false;
			}
			mGameObject.transform.localPosition = Vector3.zero;
			mGameObject.transform.localScale = Vector3.one;
			mGameObject.transform.localRotation = Quaternion.identity;
			StringBuilder stringBuilder = new StringBuilder(mGameObject.name);
			stringBuilder.Append("_");
			stringBuilder.Append(base.GUID.ToString());
			mGameObject.name = stringBuilder.ToString();
			return true;
		}

		protected override void DestoryObject()
		{
			if (mGameObject != null)
			{
				if (!UEEngineRoot.IsEditor)
				{
					UEGameObjectUtil.Destroy(mGameObject);
				}
				else
				{
					UEGameObjectUtil.Destroy(mGameObject);
				}
				mGameObject = null;
			}
			base.DestoryObject();
		}

		private void SetGameObject(GameObject obj)
		{
			if (!(mGameObject == obj) && !(null == obj))
			{
				DestoryObject();
				mResStatus = ResStatus.OK;
				mGameObject = obj;
				OnLoadRes(obj.name);
			}
		}

		public virtual void SetGameObjectState()
		{
		}

		internal T AddUnityComponent<T>() where T : Component
		{
			if (base.ResStatus != ResStatus.OK || null == GameObject)
			{
				return (T)null;
			}
			return mGameObject.AddComponent<T>();
		}

		internal T GetUnityComponent<T>() where T : Component
		{
			if (base.ResStatus != ResStatus.OK)
			{
				return (T)null;
			}
			return mGameObject.GetComponent<T>();
		}

		internal T[] GetUnityComponentsInChildren<T>(bool includeInactive) where T : Component
		{
			if (base.ResStatus != ResStatus.OK)
			{
				return null;
			}
			if (GameObject == null)
			{
				return null;
			}
			return GameObject.GetComponentsInChildren<T>(includeInactive);
		}
	}
}
