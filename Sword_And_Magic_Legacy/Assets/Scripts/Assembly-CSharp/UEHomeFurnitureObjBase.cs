using System.Collections.Generic;
using UEEngine;
using UENPCDef;
using UnityEngine;

public class UEHomeFurnitureObjBase : UEObject
{
	protected UEActorEntity mHomeFurnitureObjEntity;

	public FURNITURE_CONFIG mFurnitureConfig;

	public UEHomeFurnitureType type;

	protected string mFurnitureName;

	protected string mHomeFurnitureModelPath;

	protected string mHomeFurniturePutValidSounds;

	protected string mHomeFurniturePutInValidSounds;

	protected string mHomeFurnitureSelectSounds;

	public long PositionMask;

	public float ConfigHeight;

	private UEDynCollideData mDynCollideData;

	private const int DynNumStar = 10000;

	public UEShadowReceiver receiver;

	public float InitHeight;

	public bool mModelInited;

	public bool mModelLoadAll;

	public bool isModelLoadErr;

	public bool isBuy;

	private bool useSelectShader;

	private bool isLoadingInit;

	public UEHangInteractOperate InteractOperate;

	public int MID { get; set; }

	public uint TID { get; set; }

	public UEHomeFurnitureMan FurnitureMan { get; private set; }

	public UEHomeFurnitureObjBase(UEHomeFurnitureMan man)
	{
		FurnitureMan = man;
	}

	public virtual bool Init(FurnitureInitInfo info)
	{
		MID = info.mid;
		TID = info.tid;
		isLoadingInit = info.isLoadingInit;
		if (!InitDataConfig(TID, MID))
		{
			return false;
		}
		if (UEGlobal.GetCurWorld() != null && UEGlobal.GetCurWorld().WorldLoaded)
		{
			if (!InitModel())
			{
				return false;
			}
			mModelInited = true;
		}
		return true;
	}

	public virtual bool InitDataConfig(uint tid, long mid)
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			DATA_TYPE dt;
			mFurnitureConfig = dataMan.GetData(TID, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
			if (mFurnitureConfig != null)
			{
				mHomeFurnitureModelPath = dataMan.GetPathByID(mFurnitureConfig.model_path);
				mHomeFurnitureSelectSounds = dataMan.GetPathByID(mFurnitureConfig.select_sound);
				mHomeFurniturePutValidSounds = dataMan.GetPathByID(mFurnitureConfig.valid_put_sound);
				mHomeFurniturePutInValidSounds = dataMan.GetPathByID(mFurnitureConfig.invalid_put_sound);
				mFurnitureName = mFurnitureConfig.name;
				type = (UEHomeFurnitureType)mFurnitureConfig.furniture_type;
				ConfigHeight = mFurnitureConfig.height;
				PositionMask = mFurnitureConfig.put_mask;
				InteractOperate = new UEInteractFurnitureActionOperate(this);
				if (InteractOperate != null)
				{
					InteractOperate.Init(tid);
				}
				return true;
			}
		}
		return false;
	}

	public virtual void ResetDynCov()
	{
		if (mHomeFurnitureObjEntity != null && mHomeFurnitureObjEntity.transform != null && mModelLoadAll)
		{
			uint id = (uint)(MID + 10000);
			if (!mHomeFurnitureObjEntity.SetDynCovTransform(mHomeFurnitureObjEntity.transform.localToWorldMatrix, id))
			{
				UELogMan.LogError("No convex! " + mFurnitureName + " tid is: " + TID);
			}
		}
	}

	public override UEActorEntity GetActiveEntity(bool noride = false)
	{
		return mHomeFurnitureObjEntity;
	}

	protected override void UpdateShowEntity()
	{
		base.UpdateShowEntity();
		if (GetActiveEntity() != null)
		{
			GetActiveEntity().Visible = base.Visible;
		}
	}

	public bool isPutFurniture()
	{
		return UEHomeFurnitureMan.GetLogicType(type) == FurnitureLogicType.Normal;
	}

	public bool isSingleFixed()
	{
		return UEHomeFurnitureMan.GetLogicType(type) == FurnitureLogicType.SingleFixed;
	}

	public void SetRotation(Vector3 rotation)
	{
		base.ObjTransform.eulerAngles = rotation;
	}

	public override void SetPos(Vector3 pos)
	{
		base.SetPos(pos);
		SetServerPos(pos);
		ResetDynCov();
	}

	public override void SetDir(Vector3 dir)
	{
		base.SetDir(dir);
		SetServerDir(dir);
		ResetDynCov();
	}

	public virtual bool InitModel()
	{
		Debug.Log(mFurnitureName + "starTime:" + Time.realtimeSinceStartup);
		if (mHomeFurnitureObjEntity != null)
		{
			return true;
		}
		if (string.IsNullOrEmpty(mHomeFurnitureModelPath))
		{
			mHomeFurnitureModelPath = "Model&Error&Error.mod";
		}
		mModelLoadAll = false;
		if (mHomeFurnitureObjEntity == null)
		{
			mHomeFurnitureObjEntity = UEEngineRoot.Scene.AddActor(mHomeFurnitureModelPath);
			if (isLoadingInit)
			{
				mHomeFurnitureObjEntity.LoadType = UEENTITY_LOAD_TYPE.NO_WAITING;
				mHomeFurnitureObjEntity.AsyncType = LOAD_ASYNC.SYNC;
			}
			mHomeFurnitureObjEntity.HasShadow = CanAddShaow();
			mHomeFurnitureObjEntity.OnLoadResource = OnMatterModelLoaded;
			mHomeFurnitureObjEntity.Priority = LOADPRIORITY.HIGH;
			mHomeFurnitureObjEntity.Position = GetPos();
			mHomeFurnitureObjEntity.Load();
			mHomeFurnitureObjEntity.Parent = base.ObjTransform;
			mHomeFurnitureObjEntity.Position = base.ObjTransform.position;
			mHomeFurnitureObjEntity.Rotation = base.ObjTransform.rotation;
		}
		return true;
	}

	protected virtual void OnMatterModelLoaded(UEEntityMessageParam param)
	{
		if (!param.LoadSuccess)
		{
			isModelLoadErr = true;
		}
		if (!param.IsAllLoaded || mHomeFurnitureObjEntity == null)
		{
			return;
		}
		mHomeFurnitureObjEntity.Parent = base.ObjTransform;
		mHomeFurnitureObjEntity.Position = base.ObjTransform.position;
		mHomeFurnitureObjEntity.Rotation = base.ObjTransform.rotation;
		base.ObjTransform.gameObject.name = "FurnitureObj_" + TID + "_" + MID;
		Transform modelTransform = mHomeFurnitureObjEntity.GetModelTransform("NAME");
		CreateTextMan(modelTransform);
		UpdateShowEntity();
		mModelLoadAll = true;
		Debug.Log(mFurnitureName + "EndTime:" + Time.realtimeSinceStartup);
		SetRendering();
		if (isBuy)
		{
			if (InteractOperate != null)
			{
				InteractOperate.SetFurnitureHang();
			}
			PlayAction(NPC_ACTION.ACT_STAND);
		}
		SetSelectShader(useSelectShader);
	}

	public virtual void SetRendering()
	{
		if (isBuy || !CanUseTransparent())
		{
			ResetFurnitureMesh();
		}
	}

	public void SetSelectShader(bool Blink)
	{
		switch (type)
		{
		case UEHomeFurnitureType.DROPLIGHT:
		case UEHomeFurnitureType.FIREPLACE:
		case UEHomeFurnitureType.WALL:
		case UEHomeFurnitureType.CEILING:
		case UEHomeFurnitureType.FLOOR:
		case UEHomeFurnitureType.WINDOW:
		case UEHomeFurnitureType.DOOR:
			return;
		}
		useSelectShader = Blink;
		if (mHomeFurnitureObjEntity != null && mModelLoadAll)
		{
			mHomeFurnitureObjEntity.Blink(useSelectShader);
		}
	}

	public void ResetFurnitureMesh()
	{
		if (CanReceiverShaow())
		{
			ResetMesh();
		}
	}

	private void ResetMesh()
	{
		if (!mModelLoadAll || mHomeFurnitureObjEntity == null || !(mHomeFurnitureObjEntity.GameObject != null))
		{
			return;
		}
		if (receiver == null)
		{
			receiver = base.ObjTransform.gameObject.AddComponent<UEShadowReceiver>();
			if (mHomeFurnitureObjEntity.GameObject.GetComponent<MeshFilter>() != null)
			{
				receiver._mesh = mHomeFurnitureObjEntity.GameObject.GetComponent<MeshFilter>().mesh;
			}
			else if (mHomeFurnitureObjEntity.GameObject.GetComponent<SkinnedMeshRenderer>() != null)
			{
				receiver._mesh = mHomeFurnitureObjEntity.GameObject.GetComponent<SkinnedMeshRenderer>().sharedMesh;
			}
		}
		else
		{
			receiver.Reset();
		}
	}

	public virtual bool CanReceiverShaow()
	{
		return false;
	}

	public virtual bool CanUseTransparent()
	{
		return true;
	}

	public override void Tick(uint deltime)
	{
		if (!mModelInited)
		{
			if (UEGlobal.GetCurWorld() != null && UEGlobal.GetCurWorld().WorldLoaded)
			{
				InitModel();
				mModelInited = true;
			}
			return;
		}
		base.Tick(deltime);
		CalculateDist();
		if (isBuy && InteractOperate != null)
		{
			InteractOperate.Tick(deltime);
		}
	}

	public override void Release()
	{
		if (InteractOperate != null)
		{
			InteractOperate.Release();
		}
		if (mHomeFurnitureObjEntity != null)
		{
			UEEngineRoot.Scene.DelEntity(mHomeFurnitureObjEntity);
			mHomeFurnitureObjEntity = null;
			if (receiver != null)
			{
				receiver._mesh = null;
			}
		}
		base.Release();
	}

	public void PlaySkillAction(string Skillname, bool queue = false, bool restart = false, float clipsec = 0f, float speedratio = 1f)
	{
		if (mHomeFurnitureObjEntity == null || !mHomeFurnitureObjEntity.IsLoaded())
		{
			return;
		}
		if (!string.IsNullOrEmpty(Skillname))
		{
			if (!restart && mHomeFurnitureObjEntity.IsActionPlaying(Skillname))
			{
				mHomeFurnitureObjEntity.ResetActionAnimSpeed(Skillname, speedratio);
				return;
			}
			UEActionParam param = new UEActionParam(Skillname);
			param.playTime = 0;
			param.restart = restart;
			param.clipTime = clipsec;
			param.playSpeed = speedratio;
			UEObjectUtil.EntityPlayQueueAction(mHomeFurnitureObjEntity, param, queue);
		}
	}

	public void PlayAction(NPC_ACTION act, bool queue = false, bool restart = false, float clipsec = 0f, float speedratio = 1f)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity == null || !activeEntity.IsLoaded())
		{
			return;
		}
		string text = null;
		text = UEGlobal.GetActionNames().GetNPCActionName(act);
		if (!string.IsNullOrEmpty(text))
		{
			if (!restart && activeEntity.IsActionPlaying(text))
			{
				activeEntity.ResetActionAnimSpeed(text, speedratio);
				return;
			}
			UEActionParam param = new UEActionParam(text);
			param.playTime = 0;
			param.restart = restart;
			param.clipTime = clipsec;
			param.playSpeed = speedratio;
			UEObjectUtil.EntityPlayQueueAction(activeEntity, param, queue);
		}
	}

	protected override void TickPateText()
	{
		base.TickPateText();
		if (HeadDlgMan != null)
		{
			HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.Name, mFurnitureName);
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Name, false);
			if (UEGlobal.GetConfig().DebugSet.showID)
			{
				HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.ID, "ID:" + MID + ", tid:" + TID);
			}
		}
	}

	protected override void UpdatePateName()
	{
		base.UpdatePateName();
		if (HeadDlgMan != null && HeadDlgMan.gameObject.activeInHierarchy)
		{
			HeadDlgMan.SetColor(UEHeadDlgMan.HeadDlgType.Name, GetNameColor());
		}
	}

	public string GetMatterName()
	{
		return mFurnitureName;
	}

	public virtual void OnClick()
	{
	}

	public virtual bool CanAddShaow()
	{
		return false;
	}

	public void DebugRender(bool bdebug)
	{
		UEDynCollideData collide = mHomeFurnitureObjEntity.GetCollide();
		if (collide != null)
		{
			collide.DebugRender(bdebug);
		}
	}

	public override bool BrushTrace(BrushTraceInfo pInfo)
	{
		bool result = false;
		UEDynCollideData collide = mHomeFurnitureObjEntity.GetCollide();
		if (collide != null && !collide.Info.IsDynamic && pInfo.Fraction > 0f)
		{
			AABB bound = collide.GetBound();
			if (pInfo.IsPoint)
			{
				if (!BrushTraceInfo.RayAABBCollision(pInfo, bound))
				{
					return false;
				}
			}
			else if (!UECollisionUtil.AABBAABBOverlap(bound.Center, bound.Extents, pInfo.Bound.Center, pInfo.Bound.Extents))
			{
				return false;
			}
			List<CDBrush> lstBrush = collide.LstBrush;
			float fraction = pInfo.Fraction;
			bool startSolid = pInfo.StartSolid;
			bool allSolid = pInfo.AllSolid;
			HalfSpace clipPlane = pInfo.ClipPlane;
			for (int i = 0; i < lstBrush.Count; i++)
			{
				CDBrush cDBrush = lstBrush[i];
				if (cDBrush.Trace(pInfo) && pInfo.Fraction < fraction)
				{
					result = true;
					fraction = pInfo.Fraction;
					startSolid = pInfo.StartSolid;
					allSolid = pInfo.AllSolid;
					clipPlane = pInfo.ClipPlane;
					if (pInfo.Fraction == 0f)
					{
						break;
					}
				}
			}
			pInfo.Fraction = fraction;
			pInfo.StartSolid = startSolid;
			pInfo.AllSolid = allSolid;
			pInfo.ClipPlane = clipPlane;
		}
		return result;
	}
}
