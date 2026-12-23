using UEEngine;
using UnityEngine;

public class UEMatterDynObj : UEMatter
{
	private UEDynCollideData mDynCollideData;

	public UEScnDataDynamicObj DynData { get; set; }

	public UEMatterDynObj(UEMatterMan man)
		: base(man)
	{
	}

	public override bool InitModel(InfoMatter info)
	{
		DynData = UEEngineRoot.Scene.GetScnData(ScnDataType.SDT_DYNOBJ, info.tid) as UEScnDataDynamicObj;
		if (DynData == null)
		{
			UELogMan.LogError("load dyndata error: " + info.tid);
			return false;
		}
		mMatterModelPath = DynData.DynPathName;
		Vector3 pos = info.pos;
		if (info.positionType == 0)
		{
			float groundHeight = base.MatterMan.masterWorld.GetGroundHeight(pos);
			if (pos.y < groundHeight)
			{
				pos.y = groundHeight;
			}
		}
		Vector3 dir = Vector3.right;
		if (info.sdir > 0)
		{
			dir = UEMathUtil.DecompressDirH(info.sdir);
		}
		SetPos(pos);
		SetDir(dir);
		CalculateDist();
		LoadConvex();
		if (mMatterEntity != null)
		{
			return true;
		}
		if (string.IsNullOrEmpty(mMatterModelPath))
		{
			return true;
		}
		if (mMatterEntity == null)
		{
			mMatterEntity = UEEngineRoot.Scene.AddActor(mMatterModelPath);
			mMatterEntity.OnLoadResource = OnMatterModelLoaded;
			mMatterEntity.Position = GetPos();
			mMatterEntity.Load();
		}
		Vector3 pos2 = GetPos();
		pos2.y += 0.3f;
		EffectParam effectParam = new EffectParam();
		effectParam.Name = mPickFlyEffectPath;
		effectParam.Position = pos2;
		effectParam.CanRelease = true;
		effectParam.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
		base.PickFlyEffect = UEGlobal.AddSceneEffect(effectParam);
		if (base.PickFlyEffect != null)
		{
			base.PickFlyEffect.Visible = false;
		}
		return true;
	}

	public override void Release()
	{
		base.Release();
		UnLoadConvex();
		DynData = null;
	}

	public bool LoadConvex()
	{
		if (DynData == null)
		{
			return false;
		}
		UnLoadConvex();
		if (!string.IsNullOrEmpty(DynData.DynConvexPathName))
		{
			if (mDynCollideData == null)
			{
				return UEEngineRoot.ResMgrImp.GetAsset(DynData.DynConvexPathName, OnLoadConvex);
			}
			ResetCollisionMan();
			return true;
		}
		if (DynData.ConvexKey != 0)
		{
			mDynCollideData = UEEngineRoot.Scene.GetTerrData(DynData.ConvexKey, TERRAINDATA_TYPE.DYN_CONVEX_DATA) as UEDynCollideData;
			if (mDynCollideData != null)
			{
				mDynCollideData.Info.IsDynamic = false;
				ResetCollisionMan();
				return true;
			}
		}
		return false;
	}

	public void UnLoadConvex()
	{
		if (DynData == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(DynData.DynConvexPathName))
		{
			UEEngineRoot.ResMgrImp.ReleaseAssetCallback(DynData.DynConvexPathName, OnLoadConvex);
			if (mDynCollideData != null)
			{
				UEEngineRoot.Scene.RemoveTerrData(TERRAINDATA_TYPE.DYN_CONVEX_DATA, mDynCollideData.ID);
			}
		}
		else if (mDynCollideData != null)
		{
			mDynCollideData.Info.IsDynamic = true;
		}
		ResetCollisionMan();
		mDynCollideData = null;
	}

	private void OnLoadConvex(string name, object obj)
	{
		TextAsset textAsset = obj as TextAsset;
		if (null == textAsset)
		{
			UEEngineRoot.ResMgr.ReleaseAsset(name);
			UELogMan.LogError("OnLoadConvex error convex name: " + name + " dynobj tid: " + base.TID + " dynobj mid: " + base.MID);
			return;
		}
		mDynCollideData = new UEDynCollideData();
		if (UEConvexSaveTool.LoadCollide(textAsset.bytes, mDynCollideData))
		{
			mDynCollideData.Transform(base.ObjTransform.localToWorldMatrix);
			mDynCollideData.ID = DynData.ID;
			UEEngineRoot.Scene.AddTerrData(mDynCollideData);
			ResetCollisionMan();
		}
		else
		{
			mDynCollideData = null;
		}
		if (string.IsNullOrEmpty(mMatterModelPath))
		{
			base.ObjTransform.gameObject.name = "MATTAR_CONVEX_" + base.TID + "_" + base.MID;
		}
		UEEngineRoot.ResMgr.ReleaseAsset(name);
	}

	private void ResetCollisionMan()
	{
		UEEngineRoot.Scene.CollisioinMan.ResetCollisionMap();
		if (UEEngineRoot.Scene.CollisioinMan.DebugRender && mDynCollideData != null)
		{
			mDynCollideData.DebugRender();
		}
	}
}
