using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEMaid : UEPlayer
{
	public uint Tid;

	public int Mid;

	public int CurrentOutwardIndex;

	private MAID_CONFIG mConfig;

	protected string mModelPath;

	private bool mIsLoadingModel;

	private Dictionary<Action_Type, Dictionary<bool, int>> actionId = new Dictionary<Action_Type, Dictionary<bool, int>>();

	public UEMaidFSM FSM;

	public UEMaidObjMan maidObjMan;

	public UEMaid(UEMaidObjMan manager)
		: base(null)
	{
		maidObjMan = manager;
		FSM = new UEMaidFSM(this);
	}

	public bool Init(MaidInfo info)
	{
		Tid = info.Tid;
		Mid = info.Mid;
		if (!InitDataConfig())
		{
			return false;
		}
		SetOutwardIndex(info.outwardIndex);
		if (UEGlobal.GetCurWorld() != null && UEGlobal.GetCurWorld().WorldLoaded)
		{
			if (!LoadPlayerModel())
			{
				return false;
			}
			mIsLoadingModel = true;
		}
		return true;
	}

	public bool InitDataConfig()
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			DATA_TYPE dt;
			mConfig = dataMan.GetData(Tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MAID_CONFIG;
			if (mConfig != null)
			{
				mModelPath = dataMan.GetPathByID((uint)mConfig.path_id);
				base.Name = mConfig.name;
				base.Gender = mConfig.gender;
			}
		}
		return true;
	}

	public void SetOutwardIndex(int outwardIndex)
	{
		CurrentOutwardIndex = outwardIndex;
		if (mConfig != null && mConfig.outward != null && CurrentOutwardIndex < mConfig.outward.Length && mConfig.outward[CurrentOutwardIndex] != null && mConfig.outward[CurrentOutwardIndex].tid > 0)
		{
			uint tid = (uint)mConfig.outward[CurrentOutwardIndex].tid;
			SetNewSkin(tid);
		}
	}

	public new bool LoadPlayerModel()
	{
		if (string.IsNullOrEmpty(mModelPath))
		{
			mModelPath = "Model&Error&Error.mod";
		}
		if (base.PlayerEntity == null)
		{
			base.PlayerEntity = UEEngineRoot.Scene.AddActor(mModelPath);
		}
		else
		{
			base.PlayerEntity.PathName = mModelPath;
		}
		ClearResReadyFlag();
		base.LoadTime = Time.realtimeSinceStartup;
		base.PlayerEntity.Priority = LOADPRIORITY.HIGH;
		base.PlayerEntity.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
		base.PlayerEntity.OnLoadResource = OnPlayerModelLoaded;
		base.PlayerEntity.AddModelSkipFlag(UEMODEL_TYPE.SKIN);
		base.PlayerEntity.AddModelSkipFlag(UEMODEL_TYPE.ATTACH);
		base.PlayerEntity.UpdateHeadName = true;
		base.PlayerEntity.HasShadow = true;
		base.PlayerEntity.Load();
		return true;
	}

	protected override void OnPlayerModelLoaded(UEEntityMessageParam param)
	{
		base.OnPlayerModelLoaded(param);
		if (param.LoadType == UEMODEL_TYPE.ENTITY && base.PlayerEntity != null && !(base.PlayerEntity.GameObject == null))
		{
			base.ObjTransform.gameObject.name = "MaidObj_" + Tid + "_" + Mid;
			FSM.OnModelLoaded();
		}
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		FSM.Tick(deltime);
		if (!mIsLoadingModel)
		{
			LoadPlayerModel();
			mIsLoadingModel = true;
		}
	}

	public override void Release()
	{
		base.Release();
	}
}
