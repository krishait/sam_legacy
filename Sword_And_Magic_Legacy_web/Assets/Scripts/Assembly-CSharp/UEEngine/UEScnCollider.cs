using UnityEngine;

namespace UEEngine
{
	public class UEScnCollider : UEScnObject
	{
		private UECollide _Collide;

		public UEScnDataDynamicObj DynData { get; set; }

		public string ObjPathName { get; set; }

		public string ConvexPathName { get; set; }

		public uint ConvexKey { get; set; }

		public UEScnCollider()
			: base(ScnObjType.SOT_COLLIDE)
		{
		}

		public void LoadDynObj()
		{
			if (!string.IsNullOrEmpty(ObjPathName))
			{
				UEEngineRoot.ResMgrImp.GetAsset(ObjPathName, OnLoadDynObj);
			}
		}

		public bool ActiveConvex()
		{
			if (!string.IsNullOrEmpty(ConvexPathName))
			{
				if (_Collide == null)
				{
					return UEEngineRoot.ResMgrImp.GetAsset(ConvexPathName, OnLoadConvex);
				}
				ResetCollisionMan();
				return true;
			}
			if (ConvexKey != 0)
			{
				_Collide = UEEngineRoot.Scene.GetTerrData(ConvexKey, TERRAINDATA_TYPE.CONVEX_HULL) as UECollide;
				if (_Collide != null)
				{
					ResetCollisionMan();
					return true;
				}
			}
			return false;
		}

		public void DeActiveConvex()
		{
			if (!string.IsNullOrEmpty(ConvexPathName))
			{
				UEEngineRoot.ResMgrImp.ReleaseAssetCallback(ConvexPathName, OnLoadConvex);
			}
			if (_Collide != null)
			{
				if (!_Collide.Info.IsDynamic)
				{
					UEEngineRoot.Scene.RemoveTerrData(TERRAINDATA_TYPE.CONVEX_HULL, _Collide.ID);
					ResetCollisionMan();
				}
				_Collide = null;
			}
		}

		internal override void UnLoad()
		{
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(ObjPathName, OnLoadDynObj);
			if (null != _ScnObj)
			{
				UEGameObjectUtil.Destroy(_ScnObj);
				_ScnObj = null;
			}
			DeActiveConvex();
			DynData = null;
		}

		private void SetPositionInfo()
		{
			if (!(null == _ScnObj))
			{
				GameObject gameObject = GameObject.Find("Collider");
				if (null != gameObject)
				{
					_ScnObj.transform.parent = gameObject.transform;
				}
				if (DynData != null)
				{
					_ScnObj.transform.position = DynData.Position;
					_ScnObj.transform.rotation = Quaternion.LookRotation(DynData.Dir, Vector3.up);
				}
			}
		}

		private void OnLoadDynObj(string name, object obj)
		{
			if (obj != null)
			{
				_ScnObj = UEGameObjectUtil.Instantiate(obj as Object) as GameObject;
				Object.DontDestroyOnLoad(_ScnObj);
				SetPositionInfo();
				ActiveConvex();
			}
		}

		private void OnLoadConvex(string name, object obj)
		{
			TextAsset textAsset = obj as TextAsset;
			if (null == textAsset)
			{
				return;
			}
			_Collide = new UECollide();
			if (UEConvexSaveTool.LoadCollide(textAsset.bytes, _Collide))
			{
				if (null != _ScnObj)
				{
					_Collide.Transform(_ScnObj.transform.localToWorldMatrix);
				}
				UEEngineRoot.Scene.AddTerrData(_Collide);
				ResetCollisionMan();
			}
			UEEngineRoot.ResMgr.ReleaseAsset(name);
		}

		private void ResetCollisionMan()
		{
			UEEngineRoot.Scene.CollisioinMan.ResetCollisionMap();
			if (UEEngineRoot.Scene.CollisioinMan.DebugRender)
			{
				_Collide.DebugRender();
			}
		}
	}
}
