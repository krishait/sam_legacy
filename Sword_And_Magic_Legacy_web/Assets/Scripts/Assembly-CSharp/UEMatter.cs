using UEEngine;
using UEMatterDef;
using UnityEngine;

public class UEMatter : UEObject
{
	public class GATHER_CHECK
	{
		public const uint CHECK_OK = 0u;

		public const uint CHECK_DIST = 1u;

		public const uint CHECK_STATUS = 2u;

		public const uint CHECK_OCCUPY = 4u;

		public const uint CHECK_TASK = 8u;

		public const uint CHECK_LEAGUE = 16u;

		public const uint CHECK_TEAM = 32u;

		public const uint CHECK_TEAM_LEADER = 64u;

		public const uint CHECK_BATTLE_CAMP = 128u;

		public const uint CHECK_HOME_GIFT = 256u;

		public const uint CHECK_NO = uint.MaxValue;
	}

	public enum DISAPPEAR_TYPE
	{
		NORMAL = 0,
		FADEOUT = 1
	}

	public const int FadeInTime = 3000;

	private InfoMatter mMatterInfo;

	protected string mMatterName;

	protected string mMatterModelPath;

	protected string mPickFlyEffectPath;

	protected string mBornEffectPath;

	protected string mShowEffectPath;

	protected UEActorEntity mMatterEntity;

	protected UECounter mCntShowName;

	private DISAPPEAR_TYPE mDisappearType;

	private UECounter mCntDisappear;

	private uint mCntTrigFadeOut;

	private bool mModelInited;

	public UEMatterMan MatterMan { get; private set; }

	public long MID { get; set; }

	public uint TID { get; set; }

	public int MapIndex { get; set; }

	public bool ShouldRemove { get; protected set; }

	public UEEffect PickFlyEffect { get; set; }

	public string PickHitEffectPath { get; set; }

	public InfoMatter MatterInfo
	{
		get
		{
			return mMatterInfo;
		}
	}

	public UEMatter(UEMatterMan man)
	{
		mCntDisappear = new UECounter();
		mCntDisappear.period = 2000u;
		MatterMan = man;
		base.ClassID = OBJECT_CLASS.OCID_MATTER;
		MapIndex = -1;
		mCntShowName = new UECounter();
		mCntShowName.period = 10000u;
		mCntShowName.Reset();
	}

	public void Reset()
	{
		if (mMatterEntity != null)
		{
			mMatterEntity.StopAllMaterialChanges();
			mMatterEntity.Visible = true;
		}
		mCntDisappear = new UECounter();
		mCntDisappear.period = 2000u;
		mCntDisappear.counter = 0u;
		ShouldRemove = false;
	}

	public virtual bool Init(InfoMatter info)
	{
		MID = info.mid;
		TID = info.tid;
		mMatterInfo = info;
		if (!InitDataConfig(info.tid, info.mid))
		{
			return false;
		}
		if (UEGlobal.GetCurWorld() != null && UEGlobal.GetCurWorld().WorldLoaded)
		{
			if (!InitModel(info))
			{
				return false;
			}
			mModelInited = true;
		}
		return true;
	}

	public virtual bool InitDataConfig(uint tid, long mid)
	{
		return true;
	}

	public virtual uint GatherCheck(bool keeping = false, uint checkmask = uint.MaxValue)
	{
		return uint.MaxValue;
	}

	public virtual bool CanTouch()
	{
		return false;
	}

	public override UEActorEntity GetActiveEntity(bool noride = false)
	{
		return mMatterEntity;
	}

	public bool IsMine()
	{
		return mMatterInfo != null && mMatterInfo.type == 0;
	}

	public bool IsItem()
	{
		return mMatterInfo != null && mMatterInfo.type == 2;
	}

	public bool IsMoney()
	{
		return mMatterInfo != null && mMatterInfo.type == 16;
	}

	public bool IsDynObj()
	{
		return mMatterInfo != null && mMatterInfo.type == 1;
	}

	public virtual bool InitModel(InfoMatter info)
	{
		Vector3 pos = info.pos;
		if (info.positionType == 0)
		{
			float groundHeight = MatterMan.masterWorld.GetGroundHeight(pos);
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
		if (mMatterEntity != null)
		{
			return true;
		}
		if (string.IsNullOrEmpty(mMatterModelPath))
		{
			mMatterModelPath = "Model&Error&Error.mod";
		}
		if (mMatterEntity == null)
		{
			mMatterEntity = UEEngineRoot.Scene.AddActor(mMatterModelPath);
			mMatterEntity.OnLoadResource = OnMatterModelLoaded;
			mMatterEntity.Priority = LOADPRIORITY.HIGH;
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
		PickFlyEffect = UEGlobal.AddSceneEffect(effectParam);
		if (PickFlyEffect != null)
		{
			PickFlyEffect.Visible = false;
		}
		return true;
	}

	protected virtual void OnMatterModelLoaded(UEEntityMessageParam param)
	{
		if (param.IsAllLoaded && mMatterEntity != null)
		{
			mMatterEntity.Parent = base.ObjTransform;
			mMatterEntity.Position = base.ObjTransform.position;
			mMatterEntity.Rotation = base.ObjTransform.rotation;
			base.ObjTransform.gameObject.name = "MATTER_" + mMatterName + "_" + TID + "_" + MID;
			Transform modelTransform = mMatterEntity.GetModelTransform("NAME");
			CreateTextMan(modelTransform);
			UpdateShowEntity();
		}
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

	public override void Tick(uint deltime)
	{
		if (!mModelInited)
		{
			if (UEGlobal.GetCurWorld() != null && UEGlobal.GetCurWorld().WorldLoaded)
			{
				InitModel(MatterInfo);
				mModelInited = true;
			}
			return;
		}
		base.Tick(deltime);
		CalculateDist();
		if (mCntDisappear.counter != 0)
		{
			mCntDisappear.IncCounter(deltime);
			if (mDisappearType == DISAPPEAR_TYPE.FADEOUT)
			{
				UEActorEntity activeEntity = GetActiveEntity();
				if (activeEntity != null)
				{
					activeEntity.Fade(3000u, false);
				}
				if (mCntDisappear.counter >= mCntTrigFadeOut)
				{
					ShouldRemove = true;
				}
			}
		}
		mCntShowName.IncCounter(deltime);
	}

	protected override void UpdateShowEntity()
	{
		base.UpdateShowEntity();
		if (mMatterEntity != null)
		{
			mMatterEntity.Visible = base.Visible;
		}
	}

	public override void Release()
	{
		if (mMatterEntity != null)
		{
			UEEngineRoot.Scene.DelEntity(mMatterEntity);
			mMatterEntity = null;
		}
		if (PickFlyEffect != null)
		{
			UEScene.RemoveSceneEffect(PickFlyEffect);
			PickFlyEffect = null;
		}
		base.Release();
	}

	public virtual void Disappear(DISAPPEAR_TYPE distype = DISAPPEAR_TYPE.NORMAL)
	{
		mCntDisappear.Reset();
		mCntDisappear.period = 0u;
		mDisappearType = distype;
		if (distype == DISAPPEAR_TYPE.NORMAL)
		{
			ShouldRemove = true;
		}
		if (mDisappearType == DISAPPEAR_TYPE.FADEOUT)
		{
			mCntDisappear.period = 3000u;
			mCntTrigFadeOut = mCntDisappear.period;
		}
		mCntDisappear.IncCounter(1u);
	}

	public void PlayAction(MATTER_ACTION act, bool queue = false, bool restart = false, float clipsec = 0f, float speedratio = 1f)
	{
		if (mMatterEntity == null || !mMatterEntity.IsLoaded())
		{
			return;
		}
		string matterActionName = UEGlobal.GetActionNames().GetMatterActionName(act);
		if (!string.IsNullOrEmpty(matterActionName))
		{
			if (!restart && mMatterEntity.IsActionPlaying(matterActionName))
			{
				mMatterEntity.ResetActionAnimSpeed(matterActionName, speedratio);
				return;
			}
			UEActionParam param = new UEActionParam(matterActionName);
			param.playTime = 0;
			param.restart = restart;
			param.clipTime = clipsec;
			param.playSpeed = speedratio;
			UEObjectUtil.EntityPlayQueueAction(mMatterEntity, param, queue);
		}
	}

	public void PlaySkillAction(string Skillname, bool queue = false, bool restart = false, float clipsec = 0f, float speedratio = 1f)
	{
		if (mMatterEntity == null || !mMatterEntity.IsLoaded())
		{
			return;
		}
		if (!string.IsNullOrEmpty(Skillname))
		{
			if (!restart && mMatterEntity.IsActionPlaying(Skillname))
			{
				mMatterEntity.ResetActionAnimSpeed(Skillname, speedratio);
				return;
			}
			UEActionParam param = new UEActionParam(Skillname);
			param.playTime = 0;
			param.restart = restart;
			param.clipTime = clipsec;
			param.playSpeed = speedratio;
			UEObjectUtil.EntityPlayQueueAction(mMatterEntity, param, queue);
		}
	}

	public void Touch()
	{
	}

	protected override void TickPateText()
	{
		base.TickPateText();
		if (HeadDlgMan != null)
		{
			HeadDlgMan.ShowAll(base.Visible);
			HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.Name, mMatterName);
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Name, ShowTitleName());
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
		return mMatterName;
	}

	public virtual bool ShowTitleName()
	{
		return true;
	}
}
