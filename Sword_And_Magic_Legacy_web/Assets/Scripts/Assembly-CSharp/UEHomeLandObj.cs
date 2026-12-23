using UEEngine;
using UENPCDef;
using UnityEngine;

public class UEHomeLandObj : UEObject
{
	public uint homeDateID;

	public UEHomeLandObjType type;

	protected UEActorEntity mHomelandObjEntity;

	protected string mHomelandObjModelPath;

	private bool mModelInited;

	public UEHomeLandObjMan MatterMan { get; private set; }

	public UEHomeLandObj(UEHomeLandObjMan man)
	{
		MatterMan = man;
	}

	public virtual bool Init(uint homeDateID, UEHomeLandObjType type)
	{
		this.homeDateID = homeDateID;
		this.type = type;
		if (!InitDataConfig())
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

	public virtual bool InitDataConfig()
	{
		return true;
	}

	public void SetRotation(Vector3 rotation)
	{
		base.ObjTransform.eulerAngles = rotation;
	}

	public override void SetPos(Vector3 pos)
	{
		base.SetPos(pos);
		SetServerPos(pos);
	}

	public override void SetDir(Vector3 dir)
	{
		base.SetDir(dir);
		SetServerDir(dir);
	}

	public void SetModelPath(string mPath)
	{
		mHomelandObjModelPath = mPath;
	}

	public virtual bool InitModel()
	{
		CalculateDist();
		if (mHomelandObjEntity != null)
		{
			return true;
		}
		if (string.IsNullOrEmpty(mHomelandObjModelPath))
		{
			mHomelandObjModelPath = "Model&Error&Error.mod";
		}
		if (mHomelandObjEntity == null)
		{
			mHomelandObjEntity = UEEngineRoot.Scene.AddActor(mHomelandObjModelPath);
			mHomelandObjEntity.OnLoadResource = OnMatterModelLoaded;
			mHomelandObjEntity.Priority = LOADPRIORITY.HIGH;
			mHomelandObjEntity.Position = GetPos();
			mHomelandObjEntity.Load();
		}
		return true;
	}

	protected virtual void OnMatterModelLoaded(UEEntityMessageParam param)
	{
		if (param.IsAllLoaded && mHomelandObjEntity != null)
		{
			mHomelandObjEntity.Parent = base.ObjTransform;
			mHomelandObjEntity.Position = base.ObjTransform.position;
			mHomelandObjEntity.Rotation = base.ObjTransform.rotation;
			base.ObjTransform.gameObject.name = "HomelandObj_" + homeDateID;
			Transform modelTransform = mHomelandObjEntity.GetModelTransform("NAME");
			CreateTextMan(modelTransform);
			UpdateShowEntity();
		}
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
		}
		else
		{
			base.Tick(deltime);
			CalculateDist();
		}
	}

	protected override void UpdateShowEntity()
	{
		base.UpdateShowEntity();
		if (mHomelandObjEntity != null)
		{
			mHomelandObjEntity.Visible = base.Visible;
		}
	}

	public override void Release()
	{
		if (mHomelandObjEntity != null)
		{
			UEEngineRoot.Scene.DelEntity(mHomelandObjEntity);
			mHomelandObjEntity = null;
		}
		base.Release();
	}

	public override UEActorEntity GetActiveEntity(bool noride = false)
	{
		return mHomelandObjEntity;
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
}
