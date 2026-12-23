using System.Collections.Generic;
using UEEngine;
using UENPCDef;
using UEPlayerDef;
using UnityEngine;

public class UEPlayer : UEObject
{
	public class CURE_RELATE_PARAM
	{
		public bool isBeingCured;

		public long idDoctorPlayer;

		public bool isCuringOther;

		public long idDyingPlayer;

		public UECounter cureCnt;

		public CURE_RELATE_PARAM()
		{
			Reset();
		}

		public void Reset()
		{
			isBeingCured = false;
			idDoctorPlayer = -1L;
			isCuringOther = false;
			idDyingPlayer = -1L;
			cureCnt = null;
		}
	}

	public class GATHER_PARAM
	{
		public bool isGathering;

		public long midGathering;

		public long midToGather;

		public UECounter cntStart;

		public string GatherActionName;

		public GATHER_PARAM()
		{
			cntStart = new UECounter();
			cntStart.period = 1000u;
			Reset();
		}

		public void Reset()
		{
			GatherActionName = string.Empty;
			isGathering = false;
			midGathering = 0L;
			midToGather = 0L;
			cntStart.Reset();
		}
	}

	public enum DUEL_SPEAK_TYPE
	{
		DUEL_REQUEST = 0,
		DUEL_ACCEPT = 1,
		DUEL_WIN = 2,
		DUEL_LOSE = 3,
		DUEL_DRAW = 4
	}

	public class DUEL_INFO
	{
		public enum DUEL_STATE
		{
			STATE_NONE = 0,
			STATE_PREPARE = 1,
			STATE_IN_DUEL = 2
		}

		public DUEL_STATE DuelState;

		public long DuelTarget;

		public int DuelTimeCnt;

		public void Reset()
		{
			DuelState = DUEL_STATE.STATE_NONE;
			DuelTarget = 0L;
			DuelTimeCnt = 0;
		}
	}

	public class FurnitureInteract
	{
		public int furnitureId;

		public int hangInteractId;

		public void Reset()
		{
			furnitureId = -1;
			hangInteractId = -1;
		}

		public bool isInFurnitureInteraction()
		{
			return furnitureId >= 0 && hangInteractId >= 0;
		}
	}

	public uint[] Equips = new uint[10];

	private bool mIsInRageState;

	public int[] Reputation = new int[64];

	public byte[] ReputationFlag = new byte[8];

	protected UISprite mTeamLeaderFlag;

	protected UISprite mTeamMemberFlag;

	public bool Fighting;

	private LEAGUE_CASTES mLeagueCaste;

	protected List<BuffInfo> mLstBuffInfo;

	protected uint mShapeTidToChange;

	protected uint mEquipCRC;

	protected uint[] mNewEquips = new uint[10];

	protected uint mNewEquipMask;

	protected uint mNewSkinID;

	protected uint mSimpleChangeShowSkin;

	protected uint mHorcruxId;

	protected uint mCurShowWeapon;

	protected uint mCurShowHorcrux;

	// Claude: active Animus (weapon essence id of the Animus package). Its aura effect is attached to the
	// character's feet (CC_Stand) as an extra attacher; the weapon stays as it is.
	protected uint mAnimusId;

	private bool mAnimusDirty;

	private const string ANIMUS_HANGER = "Animus";

	protected int mPathMoveModelType;

	protected string mPathMoveModelPath;

	protected bool mPathMoveChangeShape;

	protected SPECIAL_MOVE mSpeicalPathMoveFlag;

	protected UECounter mCntPathMoveFlyAct;

	protected PLAYER_ACTION mLastPathMoveAct;

	protected uint mCampMask;

	protected UELeague mLeague;

	protected BIND_MODE mCandBindMode;

	protected long mCandBindBuddyID;

	protected uint mCandServantShapeID;

	protected uint mServServantShapeID;

	public bool mRideOnInSight;

	private uint mCandidateMountID;

	public long MultiMountLeader;

	public int MultiMountPos;

	private bool mCandidateMultiMount;

	public Dictionary<int, long> MultiMountTakers = new Dictionary<int, long>();

	public uint mCandidateWingID;

	public UECounter WingCounter;

	public bool WingFadeIn;

	public bool WingFadeOut;

	private bool isLoadingEffect;

	protected UEEffect weaponEnhanceEffectL;

	protected UEEffect weaponEnhanceEffectR;

	protected Texture weaponEffectTexL;

	protected Texture weaponEffectTexR;

	protected Texture weaponDistortTexL;

	protected Texture weaponDistortTexR;

	protected string weaponEffectTexResNameL = string.Empty;

	protected string weaponEffectTexResNameR = string.Empty;

	protected string weaponDistortTexResNameL = string.Empty;

	protected string weaponDistortTexResNameR = string.Empty;

	protected bool LeftWeaponLoaded;

	protected bool RightweaponLoaded;

	private bool mIsUpdateHeadTeam;

	protected UECounter effectCnt;

	protected int mMilitaryTitleBigLevel;

	protected int mMilitaryTitleSmallLevel;

	public UEPlayerMan PlayerMan { get; set; }

	public long CID { get; set; }

	public string Name { get; set; }

	public int RenameTime { get; set; }

	public int Gender { get; set; }

	public int Profession { get; set; }

	public int Branch { get; set; }

	public uint SkinID { get; protected set; }

	public int CurShownEffectLvl { get; protected set; }

	public int ServerEffectLvl { get; protected set; }

	public ulong States { get; set; }

	public uint CampMask
	{
		get
		{
			return mCampMask;
		}
		set
		{
			SetCampMask(value);
		}
	}

	public UENetDef.BATTLE_CAMP BattleCamp { get; set; }

	public int Level { get; set; }

	public int PKLevel { get; set; }

	public int PKValue { get; set; }

	public int CurHP { get; set; }

	public int CurMP { get; set; }

	public int CurRage { get; set; }

	public int MaxHP { get; set; }

	public int MaxMP { get; set; }

	public int MaxRage { get; set; }

	public bool IsInRageState
	{
		get
		{
			return mIsInRageState;
		}
		set
		{
			if (value == mIsInRageState)
			{
				return;
			}
			if (value)
			{
				UEActorEntity playerEntity = PlayerEntity;
				if (playerEntity != null && IsPlayerEntitySet)
				{
					playerEntity.Voilent();
				}
			}
			else
			{
				UEActorEntity playerEntity2 = PlayerEntity;
				if (playerEntity2 != null)
				{
					playerEntity2.Voilent(false);
				}
			}
			mIsInRageState = value;
		}
	}

	public int AtkType { get; set; }

	public int CombatVal { get; set; }

	public int FightPower { get; set; }

	public bool InSanctuary { get; set; }

	public bool InFreePVP { get; set; }

	public int Achievement { get; set; }

	public MARRIAGE_STATE MarriageState { get; set; }

	public long SpouseId { get; set; }

	public UEActorEntity PlayerEntity { get; set; }

	public bool IsPlayerEntitySet { get; set; }

	public UEActorEntity MountEntity { get; set; }

	public UEActorEntity ChangedEntity { get; set; }

	public UEActorEntity PathMoveEntity { get; set; }

	public UEActorEntity WingEntity { get; set; }

	public UETeam Team { get; set; }

	public LEAGUE_CASTES LeagueCaste
	{
		get
		{
			return mLeagueCaste;
		}
		set
		{
			if (mLeagueCaste != value)
			{
				mLeagueCaste = value;
				OnPlayerLeagueCasteChanged();
			}
		}
	}

	public BODY_TRANSFORM_CONFIG ChangedShapeConf { get; private set; }

	public List<byte> BuffVisualStates { get; set; }

	public Dictionary<int, BuffVisualGFX> DictBuffVisual { get; set; }

	public CURE_RELATE_PARAM CureParam { get; set; }

	public GATHER_PARAM GatherParam { get; set; }

	public AABB PlayerAABB { get; set; }

	public uint PathMoveTID { get; set; }

	public int PathMoveIndex { get; set; }

	public float PathMoveLean { get; set; }

	public float PathMovePushPitch { get; set; }

	public int PathMoveType { get; protected set; }

	public List<BuffInfo> LstBuffInfo
	{
		get
		{
			return mLstBuffInfo;
		}
	}

	public UEBezierWalker PathMoveWalker { get; private set; }

	public UEServant Servant { get; protected set; }

	public UEFollowing Following { get; protected set; }

	public BIND_MODE BindMode { get; set; }

	public long BindBuddyID { get; set; }

	public bool isFirstAchievementSyn { get; set; }

	public DUEL_INFO DuelInfo { get; set; }

	public uint HorcruxId
	{
		get
		{
			return mHorcruxId;
		}
		set
		{
			if (mHorcruxId != value)
			{
				mHorcruxId = value;
				mNewEquipMask |= 1u;
			}
		}
	}

	public uint AnimusId
	{
		get
		{
			return mAnimusId;
		}
		set
		{
			if (mAnimusId != value)
			{
				mAnimusId = value;
				mAnimusDirty = true;
			}
		}
	}

	// aura effect of an Animus weapon essence: the RenWu_HuTi preview model name -> CommonEffect prefab
	public static string GetAnimusEffectPath(uint animusTid, int gender)
	{
		EQUIPMENT_ESSENCE equipEssence = UEDataUtil.GetEquipEssence(animusTid);
		if (equipEssence == null)
		{
			return string.Empty;
		}
		uint idpath = ((gender != 0) ? equipEssence.file_model_female : equipEssence.file_model_male);
		string text = UEGlobal.GetDataMan().GetPathByID(idpath);
		if (string.IsNullOrEmpty(text))
		{
			text = UEGlobal.GetDataMan().GetPathByID(equipEssence.file_model_male);
		}
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		text = text.Replace('/', '&');
		int num = text.LastIndexOf('&');
		string text2 = ((num >= 0) ? text.Substring(num + 1) : text);
		if (text2.EndsWith(".prefab"))
		{
			text2 = text2.Substring(0, text2.Length - 7);
		}
		if (text2.StartsWith("WuNiangWuQi100_"))
		{
			return "Effect&CommonEffect&RenWu_HuTi&Prefabs&HuTi_" + text2.Substring("WuNiangWuQi100_".Length);
		}
		if (text2 == "61_HuTi" || text2 == "WuNiangWuQi_61_HuTi")
		{
			return "Effect&CommonEffect&61HuTi&Prefabs&61_HuTi";
		}
		if (text2 == "WuYi_HuTi")
		{
			return "Effect&CommonEffect&HuTi&Prefabs&WuYi_HuTi";
		}
		return "Effect&CommonEffect&RenWu_HuTi&Prefabs&" + text2;
	}

	private void ShowAnimus()
	{
		mAnimusDirty = false;
		PlayerEntity.RemoveAttacher(ANIMUS_HANGER);
		if (mAnimusId == 0)
		{
			return;
		}
		string animusEffectPath = GetAnimusEffectPath(mAnimusId, Gender);
		if (!string.IsNullOrEmpty(animusEffectPath))
		{
			string cc = animusEffectPath.Substring(animusEffectPath.LastIndexOf('&') + 1);
			PlayerEntity.AddObjectAttacher(ANIMUS_HANGER, animusEffectPath, "CC_Stand", cc);
		}
	}

	public UECounter CntRageUpdate { get; set; }

	public UECounter CntOutOfFighting { get; set; }

	public uint MountID { get; private set; }

	public uint CurShowWingID { get; set; }

	public uint WingID { get; set; }

	public UETitleInfo mTitleInfo { get; set; }

	public uint Flowers { get; set; }

	public byte HelpSacrificeTime { get; set; }

	public FurnitureInteract furnitureInteract { get; set; }

	public int MilitaryTitleBigLevel
	{
		get
		{
			return mMilitaryTitleBigLevel;
		}
		set
		{
			mMilitaryTitleBigLevel = value;
		}
	}

	public int MilitaryTitleSmallLevel
	{
		get
		{
			return mMilitaryTitleSmallLevel;
		}
		set
		{
			mMilitaryTitleSmallLevel = value;
		}
	}

	public UEPlayer(UEPlayerMan manager)
	{
		base.ClassID = OBJECT_CLASS.OCID_PLAYER;
		PlayerMan = manager;
		DictBuffVisual = new Dictionary<int, BuffVisualGFX>();
		CureParam = new CURE_RELATE_PARAM();
		GatherParam = new GATHER_PARAM();
		mLstBuffInfo = new List<BuffInfo>();
		BuffVisualStates = new List<byte>();
		PlayerAABB = new AABB();
		PlayerAABB.Center = Vector3.zero;
		PlayerAABB.Extents = new Vector3(0.2f, 0.9f, 0.2f);
		base.DieInSight = false;
		PathMoveWalker = new UEBezierWalker();
		mCntPathMoveFlyAct = new UECounter();
		mCntPathMoveFlyAct.period = 3000u;
		mCntPathMoveFlyAct.Reset();
		mLastPathMoveAct = PLAYER_ACTION.ACT_INVALID;
		CampMask = 3u;
		BattleCamp = UENetDef.BATTLE_CAMP.NONE;
		isFirstAchievementSyn = true;
		mSpeicalPathMoveFlag = SPECIAL_MOVE.SPECIAL_PM_NONE;
		WingCounter = new UECounter();
		uint period = 5000u;
		UESystemSettingConfig config = UEXmlConfigMan.GetInstance().GetConfig<UESystemSettingConfig>(UEXmlConfigMan.ConfigType.SystemSetting);
		if (config != null)
		{
			period = (uint)config.mLowLevelSetting.playerEffectCheckPeriod;
		}
		effectCnt = new UECounter();
		effectCnt.period = period;
		effectCnt.pause = true;
		effectCnt.Reset();
		CntRageUpdate = new UECounter();
		CntRageUpdate.period = 100u;
		CntRageUpdate.Reset();
		CntRageUpdate.pause = true;
		CntOutOfFighting = new UECounter();
		CntOutOfFighting.period = 7000u;
		CntOutOfFighting.Reset();
		CntOutOfFighting.pause = true;
		IsPlayerEntitySet = false;
		MarriageState = MARRIAGE_STATE.SINGLE;
		SpouseId = 0L;
		DuelInfo = new DUEL_INFO();
		furnitureInteract = new FurnitureInteract();
		furnitureInteract.Reset();
	}

	public bool isInvader()
	{
		return DoHaveState(64uL);
	}

	public bool DoHaveState(ulong objState)
	{
		return (States & objState) != 0;
	}

	public bool TestCheckHaveSkin()
	{
		return SkinID != 0 || mNewSkinID != 0;
	}

	public bool TestCheckHaveWeapon()
	{
		return Equips[0] != 0 || (mNewEquipMask != 0 && mNewEquips[0] != 0);
	}

	public bool TestCheckHaveMount()
	{
		return MountID != 0 || mCandidateMountID != 0;
	}

	public virtual bool IsMoving()
	{
		return false;
	}

	public virtual bool ShouldPlayFightingAction()
	{
		return Fighting;
	}

	public bool IsPathMoving()
	{
		return DoHaveState(549755813888uL);
	}

	public void EndFurnitureInteraction()
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan != null)
		{
			UEHomeFurnitureObjBase furnitureObj = furnitureMan.GetFurnitureObj(furnitureInteract.furnitureId);
			if (furnitureObj != null && furnitureObj.InteractOperate != null && furnitureObj.GetActiveEntity() != null)
			{
				furnitureObj.GetActiveEntity().DettachEntityHanger(UEModelBoneDef.HomeFurnitureHanger[furnitureInteract.hangInteractId]);
				UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT fURNITTURE_HANG_POINT_INTERACT = furnitureObj.InteractOperate.GetFurnitureHang(furnitureInteract.hangInteractId) as UEInteractFurnitureActionOperate.FURNITTURE_HANG_POINT_INTERACT;
				if (fURNITTURE_HANG_POINT_INTERACT != null && fURNITTURE_HANG_POINT_INTERACT.interactTransform != null)
				{
					if (fURNITTURE_HANG_POINT_INTERACT.end_face_to == 0)
					{
						SetDir(fURNITTURE_HANG_POINT_INTERACT.interactTransform.right);
					}
					else
					{
						SetDir(-fURNITTURE_HANG_POINT_INTERACT.interactTransform.right);
					}
					fURNITTURE_HANG_POINT_INTERACT.isUsingPlayerId = 0L;
					furnitureObj.PlayAction(fURNITTURE_HANG_POINT_INTERACT.ending_operation);
				}
				furnitureInteract.Reset();
				if (PlayerEntity != null)
				{
					PlayerEntity.Parent = base.ObjTransform;
				}
				StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
			}
		}
		if (PlayerEntity != null)
		{
			PlayerEntity.RecoverChannelActionForce(UEACTIONLAYER.STANDBY_LAYER);
		}
	}

	public bool isRidingMultiMountWithOther()
	{
		UEPlayer player = UEGlobal.GetPlayer(MultiMountLeader);
		if (player != null && player.MountID != 0 && player.MountEntity != null && player.MountEntity.IsLoaded() && player.MultiMountTakers.Count > 0)
		{
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostMount != null && hostMount.isMountMulti(player.MountID))
			{
				return true;
			}
		}
		return false;
	}

	public bool isMultiMountLeader()
	{
		if (isRidingMultiMountWithOther() && MultiMountLeader == CID)
		{
			return true;
		}
		return false;
	}

	public bool isMultiMountTaker()
	{
		if (isRidingMultiMountWithOther() && MultiMountLeader != CID)
		{
			return true;
		}
		return false;
	}

	public List<UEPlayer> GetMultiMountPlayerList(bool withLeader = true)
	{
		List<UEPlayer> list = new List<UEPlayer>();
		if (isMultiMountLeader())
		{
			Dictionary<int, long>.Enumerator enumerator = MultiMountTakers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value != CID || withLeader)
				{
					UEPlayer uEPlayer = ((PlayerMan == null) ? null : PlayerMan.GetPlayer(enumerator.Current.Value));
					if (uEPlayer != null)
					{
						list.Add(uEPlayer);
					}
				}
			}
		}
		return list;
	}

	public void LeaderRemoveBind()
	{
		List<UEPlayer> multiMountPlayerList = GetMultiMountPlayerList(false);
		for (int i = 0; i < multiMountPlayerList.Count; i++)
		{
			multiMountPlayerList[i].MountPetForTaker(false);
		}
		MultiMountLeader = 0L;
		MultiMountPos = 0;
		MultiMountTakers.Clear();
	}

	public virtual Vector3 GetMoveDir()
	{
		return GetDir();
	}

	public void SetNewSkin(uint skin)
	{
		mNewSkinID = skin;
	}

	public bool LoadPlayerModel()
	{
		string playerModelPath = UEPlayerUtil.GetPlayerModelPath(Gender, Profession);
		if (string.IsNullOrEmpty(playerModelPath))
		{
			return false;
		}
		if (PlayerEntity == null)
		{
			PlayerEntity = UEEngineRoot.Scene.AddActor(playerModelPath);
		}
		else
		{
			PlayerEntity.PathName = playerModelPath;
		}
		ClearResReadyFlag();
		base.LoadTime = Time.realtimeSinceStartup;
		if (IsHostPlayer())
		{
			PlayerEntity.Priority = LOADPRIORITY.HIGHEST;
			PlayerEntity.StayType = ASSET_STAY_TYPE.GAME_LIFE;
			PlayerEntity.EntityType = 1;
		}
		else
		{
			PlayerEntity.Priority = LOADPRIORITY.HIGH;
			PlayerEntity.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
			PlayerEntity.EntityType = 2;
		}
		PlayerEntity.OnLoadResource = OnPlayerModelLoaded;
		PlayerEntity.AddModelSkipFlag(UEMODEL_TYPE.SKIN);
		PlayerEntity.AddModelSkipFlag(UEMODEL_TYPE.ATTACH);
		PlayerEntity.UpdateHeadName = true;
		PlayerEntity.HasShadow = true;
		PlayerEntity.Load();
		return true;
	}

	public bool LoadChangedModel(string modelpath)
	{
		if (string.IsNullOrEmpty(modelpath))
		{
			return false;
		}
		if (ChangedEntity != null)
		{
			UEEngineRoot.Scene.DelEntity(ChangedEntity);
		}
		ChangedEntity = UEEngineRoot.Scene.AddActor("PlayerChangedEntity");
		ChangedEntity.OnLoadResource = OnChangedModelLoaded;
		ChangedEntity.PathName = modelpath;
		ChangedEntity.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
		if (IsHostPlayer())
		{
			ChangedEntity.Priority = LOADPRIORITY.HIGHEST;
		}
		else
		{
			ChangedEntity.Priority = LOADPRIORITY.HIGH;
		}
		ChangedEntity.Load();
		return true;
	}

	public bool LoadMountModel(uint tid)
	{
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig(tid);
		if (mountConfig == null)
		{
			return false;
		}
		string pathByID = UEGlobal.GetDataMan().GetPathByID(mountConfig.file_model);
		if (string.IsNullOrEmpty(pathByID))
		{
			return false;
		}
		if (MountEntity != null && MountEntity.PathName != pathByID)
		{
			MountEntity.DettachEntityHanger("Rider");
			UEEngineRoot.Scene.DelEntity(MountEntity);
			MountEntity = null;
		}
		if (MountEntity == null)
		{
			MountEntity = UEEngineRoot.Scene.AddActor(pathByID);
			MountEntity.OnLoadResource = OnMountModelLoaded;
			MountEntity.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
			if (IsHostPlayer() || mountConfig.link_limit > 1)
			{
				MountEntity.Priority = LOADPRIORITY.HIGHEST;
			}
			else
			{
				MountEntity.Priority = LOADPRIORITY.HIGH;
			}
			MountEntity.Load();
			MountEntity.HasShadow = true;
			return true;
		}
		return false;
	}

	public bool LoadWingModel(uint tid)
	{
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig(tid);
		if (PlayerEntity == null || wingConfig == null)
		{
			return false;
		}
		string pathByID = UEGlobal.GetDataMan().GetPathByID(wingConfig.file_model);
		if (string.IsNullOrEmpty(pathByID))
		{
			return false;
		}
		if (WingEntity != null && WingEntity.PathName != pathByID)
		{
			PlayerEntity.DettachEntityHanger("Wing");
			UEEngineRoot.Scene.DelEntity(WingEntity);
			WingEntity = null;
		}
		if (WingEntity == null)
		{
			WingEntity = UEEngineRoot.Scene.AddActor(pathByID);
			WingEntity.OnLoadResource = OnWingModelLoaded;
			WingEntity.LoadType = UEENTITY_LOAD_TYPE.NO_WAITING;
			WingEntity.StayType = ASSET_STAY_TYPE.SCENE_LIEF;
			if (IsHostPlayer())
			{
				WingEntity.Priority = LOADPRIORITY.HIGHEST;
			}
			else
			{
				WingEntity.Priority = LOADPRIORITY.HIGH;
			}
			WingEntity.Load();
			return true;
		}
		return false;
	}

	public void ShowSkin(uint tidSkin, BODY_TRANSFORM_CONFIG transinfo)
	{
		if (PlayerEntity == null || PlayerEntity.Model == null || !PlayerEntity.IsLoaded())
		{
			return;
		}
		if (transinfo != null && transinfo.transform_type == 0)
		{
			if (transinfo.skin_id != 0)
			{
				if (transinfo.skin_id != mSimpleChangeShowSkin)
				{
					mSimpleChangeShowSkin = transinfo.skin_id;
					SetModelSkin(mSimpleChangeShowSkin);
				}
			}
			else
			{
				if ((mSimpleChangeShowSkin != 0 && mSimpleChangeShowSkin != tidSkin) || SkinID != tidSkin)
				{
					SetModelSkin(tidSkin);
				}
				mSimpleChangeShowSkin = 0u;
			}
		}
		else if (mSimpleChangeShowSkin != 0)
		{
			if (mSimpleChangeShowSkin != tidSkin)
			{
				SetModelSkin(tidSkin);
			}
			mSimpleChangeShowSkin = 0u;
		}
		else if (SkinID != tidSkin)
		{
			SetModelSkin(tidSkin);
		}
		SkinID = tidSkin;
		if (IsHostPlayer() && UEGlobal.GetDemoPlayerMan() != null)
		{
			UEGlobal.GetDemoPlayerMan().HostSkinDirty = true;
		}
	}

	public void AttachWeapon(uint tidweapon)
	{
		string weaponPathL = string.Empty;
		string weaponPahtR = string.Empty;
		EQUIPMENT_ESSENCE equipEssence = UEDataUtil.GetEquipEssence(tidweapon);
		if (equipEssence != null)
		{
			uint idpath = ((Gender != 0) ? equipEssence.file_model_female : equipEssence.file_model_male);
			weaponPahtR = UEGlobal.GetDataMan().GetPathByID(idpath);
			uint idpath2 = ((Gender != 0) ? equipEssence.file_model_female_l : equipEssence.file_model_male_l);
			weaponPathL = UEGlobal.GetDataMan().GetPathByID(idpath2);
		}
		AttachWeaponByModelPath(weaponPathL, weaponPahtR);
	}

	private void AttachWeaponByModelPath(string weaponPathL, string weaponPahtR)
	{
		SetWeaponFinished(null, true);
		isLoadingEffect = true;
		if (PlayerEntity == null || !PlayerEntity.IsLoaded())
		{
			return;
		}
		RemoveResReadyFlag(UEMODEL_TYPE.ATTACH);
		if (string.IsNullOrEmpty(weaponPathL) && string.IsNullOrEmpty(weaponPahtR))
		{
			PlayerEntity.RemoveAttacher("RightHand");
			PlayerEntity.RemoveAttacher("LeftHand");
			ShowWeaponEffect(ChangedShapeConf);
			return;
		}
		if (string.IsNullOrEmpty(weaponPahtR))
		{
			PlayerEntity.RemoveAttacher("RightHand");
		}
		else
		{
			PlayerEntity.EquipAttacher("RightHand", weaponPahtR, "HH_RightHandWeapon", "CC_Weapon");
		}
		if (string.IsNullOrEmpty(weaponPathL))
		{
			PlayerEntity.RemoveAttacher("LeftHand");
		}
		else
		{
			PlayerEntity.EquipAttacher("LeftHand", weaponPathL, "HH_LeftHandWeapon", "CC_Weapon");
		}
	}

	public void SetModelSkin(uint tidSkin)
	{
		if (PlayerEntity == null || !PlayerEntity.IsLoaded())
		{
			return;
		}
		RemoveResReadyFlag(UEMODEL_TYPE.SKIN);
		DATA_TYPE dt;
		SKIN_CONFIG sKIN_CONFIG = UEGlobal.GetDataMan().GetData(tidSkin, ID_SPACE.ID_SPACE_CONFIG, out dt) as SKIN_CONFIG;
		if (dt != DATA_TYPE.DT_SKIN_CONFIG)
		{
			PlayerEntity.SetModelSkin(null);
			return;
		}
		if (sKIN_CONFIG == null)
		{
			PlayerEntity.SetModelSkin(null);
			return;
		}
		uint idpath = ((Gender != 0) ? sKIN_CONFIG.female_model : sKIN_CONFIG.male_model);
		string pathByID = UEGlobal.GetDataMan().GetPathByID(idpath);
		if (string.IsNullOrEmpty(pathByID))
		{
			PlayerEntity.SetModelSkin(null);
		}
		else
		{
			PlayerEntity.SetModelSkin(pathByID);
		}
	}

	public bool ShowEquipments(uint[] equips, BODY_TRANSFORM_CONFIG transinfo)
	{
		if (PlayerEntity == null || PlayerEntity.Model == null || !PlayerEntity.IsLoaded())
		{
			return false;
		}
		int num = 0;
		bool flag = false;
		if (transinfo != null && transinfo.transform_type == 0 && transinfo.skin_id != 0)
		{
			if (transinfo.weapon_id != mCurShowWeapon)
			{
				mCurShowWeapon = transinfo.weapon_id;
				mCurShowHorcrux = 0u;
				flag = true;
				AttachWeapon(mCurShowWeapon);
			}
		}
		else if (equips[num] != 0)
		{
			if (mHorcruxId != 0)
			{
				if (mCurShowHorcrux != mHorcruxId)
				{
					mCurShowHorcrux = mHorcruxId;
					mCurShowWeapon = 0u;
					string modelpahtL = string.Empty;
					string modelpathR = string.Empty;
					UEHostHorcrux.GetModelPath(mHorcruxId, Profession, Gender, ref modelpahtL, ref modelpathR);
					AttachWeaponByModelPath(modelpahtL, modelpathR);
					flag = true;
				}
			}
			else if (mCurShowWeapon != equips[num])
			{
				mCurShowWeapon = equips[num];
				mCurShowHorcrux = 0u;
				flag = true;
				AttachWeapon(equips[num]);
			}
		}
		else
		{
			mCurShowWeapon = 0u;
			mCurShowHorcrux = 0u;
			flag = true;
			AttachWeapon(0u);
		}
		if (IsHostPlayer() && UEGlobal.GetDemoPlayerMan() != null && flag)
		{
			UEGlobal.GetDemoPlayerMan().HostEquipDirty = true;
		}
		for (int i = 0; i < 10; i++)
		{
			if (equips[i] != Equips[i])
			{
				Equips[i] = equips[i];
			}
		}
		return true;
	}

	protected void ShowWeaponEffect(BODY_TRANSFORM_CONFIG transinfo)
	{
		int num = ServerEffectLvl;
		if (transinfo != null && transinfo.transform_type == 0 && transinfo.effect_lvl > 0)
		{
			num = transinfo.effect_lvl;
		}
		if (num == CurShownEffectLvl)
		{
			return;
		}
		CurShownEffectLvl = num;
		isLoadingEffect = true;
		if (weaponEnhanceEffectL != null)
		{
			weaponEnhanceEffectL.Destroy();
			weaponEnhanceEffectL = null;
		}
		if (weaponEnhanceEffectR != null)
		{
			weaponEnhanceEffectR.Destroy();
			weaponEnhanceEffectR = null;
		}
		UEWeaponEnhanceConf.WeaponEnhanceSetting weaponEnhanceSetting = UEGlobal.GetWeaponEnhanceSetting(Profession, CurShownEffectLvl);
		if (weaponEnhanceSetting != null)
		{
			if (weaponEnhanceSetting.LeftWeapon != null)
			{
				string value = "Texture&TexForWeapon&" + weaponEnhanceSetting.LeftWeapon.effectTex;
				string value2 = "Texture&TexForWeapon&" + weaponEnhanceSetting.LeftWeapon.distortTex;
				if (!weaponEffectTexResNameL.Equals(value))
				{
					UEEngineRoot.ResMgr.ReleaseAssetCallback(weaponEffectTexResNameL, GetWeaponEffectTexCallBackL);
					weaponEffectTexL = null;
					weaponEffectTexResNameL = value;
					UEEngineRoot.ResMgr.GetAsset(weaponEffectTexResNameL, GetWeaponEffectTexCallBackL);
				}
				if (!weaponDistortTexResNameL.Equals(value2))
				{
					UEEngineRoot.ResMgr.ReleaseAssetCallback(weaponDistortTexResNameL, GetWeaponDistortTexCallBackL);
					weaponDistortTexL = null;
					weaponDistortTexResNameL = value2;
					UEEngineRoot.ResMgr.GetAsset(weaponDistortTexResNameL, GetWeaponDistortTexCallBackL);
				}
			}
			if (weaponEnhanceSetting.RightWeapon != null)
			{
				string value3 = "Texture&TexForWeapon&" + weaponEnhanceSetting.RightWeapon.effectTex;
				string value4 = "Texture&TexForWeapon&" + weaponEnhanceSetting.RightWeapon.distortTex;
				if (!weaponEffectTexResNameR.Equals(value3))
				{
					UEEngineRoot.ResMgr.ReleaseAssetCallback(weaponEffectTexResNameR, GetWeaponEffectTexCallBackR);
					weaponEffectTexR = null;
					weaponEffectTexResNameR = value3;
					UEEngineRoot.ResMgr.GetAsset(weaponEffectTexResNameR, GetWeaponEffectTexCallBackR);
				}
				if (!weaponDistortTexResNameR.Equals(value4))
				{
					UEEngineRoot.ResMgr.ReleaseAssetCallback(weaponDistortTexResNameR, GetWeaponDistortTexCallBackR);
					weaponDistortTexR = null;
					weaponDistortTexResNameR = value4;
					UEEngineRoot.ResMgr.GetAsset(weaponDistortTexResNameR, GetWeaponDistortTexCallBackR);
				}
			}
		}
		if (UEGlobal.GetDemoPlayerMan() != null)
		{
			UEGlobal.GetDemoPlayerMan().HostEquipDirty = true;
		}
	}

	protected virtual void OnPlayerModelLoaded(UEEntityMessageParam param)
	{
		SetResReadyFlag(param.LoadType);
		if (param.LoadType == UEMODEL_TYPE.ATTACH)
		{
			SetWeaponFinished(param.HangerName);
		}
		if (param.LoadType != UEMODEL_TYPE.ENTITY || PlayerEntity == null || PlayerEntity.GameObject == null)
		{
			return;
		}
		UEPerformance.GetInstance().AddLoadPlayerTime(Name, Time.realtimeSinceStartup - base.LoadTime);
		if (param.LoadType == UEMODEL_TYPE.ENTITY)
		{
			PlayerEntity.Parent = base.ObjTransform;
			Transform modelTransform = PlayerEntity.GetModelTransform("NAME");
			CreateTextMan(modelTransform);
			IsPlayerEntitySet = true;
			if (mAnimusId != 0)
			{
				mAnimusDirty = true;
			}
			if (DoHaveState(8uL))
			{
				SetSneak(true, 0u);
			}
		}
		else if (param.LoadType == UEMODEL_TYPE.ATTACH)
		{
			ShowWeaponEffect(ChangedShapeConf);
		}
		if (WingEntity != null && CurShowWingID != 0)
		{
			PlayerEntity.AddEntityAttacher("Wing", WingEntity, "HH_shenti", "CC_Spine");
			WING_CONFIG wingConfig = UEDataUtil.GetWingConfig(CurShowWingID);
			WingCounter.period = (wingConfig.show_time + wingConfig.hide_time) * 1000;
			WingCounter.Reset();
			if (wingConfig.fadeIn_time != 0)
			{
				WingEntity.NoMaterialFade(wingConfig.fadeIn_time * 1000, true, true);
				WingFadeIn = true;
				WingFadeOut = false;
			}
			PlayWingAction();
		}
		UpdateShowEntity();
		RefreshBuffVisual();
	}

	protected virtual void OnChangedModelLoaded(UEEntityMessageParam param)
	{
		if (param.LoadType != UEMODEL_TYPE.ENTITY || ChangedEntity == null || ChangedEntity.GameObject == null || !param.IsAllLoaded)
		{
			return;
		}
		ChangedEntity.GameObject.transform.parent = base.ObjTransform;
		ChangedEntity.GameObject.transform.position = base.ObjTransform.position;
		ChangedEntity.GameObject.transform.rotation = base.ObjTransform.rotation;
		if (ChangedShapeConf != null && ChangedShapeConf.is_disable_name_info != 0)
		{
			UEHeadDlgManPool.GetInstance().ReleaseObjHeadRef(this);
			ReleaseHeadDlgMan();
		}
		else
		{
			Transform modelTransform = ChangedEntity.GetModelTransform("NAME");
			CreateTextMan(modelTransform);
		}
		UpdateShowEntity();
		if (mPathMoveModelType == 1)
		{
			if (PathMoveTID == 0 || PathMoveIndex == -1)
			{
				SetPathMoveModel(0, null);
			}
			else
			{
				StartPathMoveActions();
			}
		}
		else
		{
			PlayStandAction();
		}
		RefreshBuffVisual();
	}

	public virtual void PlayMountAction(bool rideinsight)
	{
		if (rideinsight)
		{
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostMount == null)
			{
				return;
			}
			if (MountID != 0 && hostMount.isMountMulti(MountID))
			{
				PlayAction(hostMount.GetMountAction(MountID, MultiMountPos));
			}
			else
			{
				PlayAction(PLAYER_ACTION.ACT_RIDE_UP);
			}
		}
		PlayAction(PLAYER_ACTION.ACT_STAND);
	}

	public virtual void PlayWingAction()
	{
		if (WingEntity != null && UEGlobal.GetActionNames() != null)
		{
			UEActionParam param = new UEActionParam(UEGlobal.GetActionNames().GetWingAct(WING_ACTION.WINGACT_FLY));
			param.playTime = 0;
			param.restart = false;
			param.clipTime = 0f;
			param.playSpeed = 1f;
			WingEntity.PlayAction(param);
		}
	}

	protected virtual void OnMountModelLoaded(UEEntityMessageParam param)
	{
		if (param.LoadType != UEMODEL_TYPE.ENTITY || MountEntity == null || MountEntity.GameObject == null || PlayerEntity == null || !PlayerEntity.IsLoaded() || !param.IsAllLoaded)
		{
			return;
		}
		MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig(MountID);
		if (mountConfig == null)
		{
			return;
		}
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			SetUseGroundNormal(mountConfig != null && mountConfig.stand_type == 1);
			SetDestObjScale(1f, 0u);
			if (IsHostPlayer())
			{
				hostMount.CameraZoomForMount(MountID);
			}
			if (MountID != 0 && hostMount.isMountMulti(MountID))
			{
				MountEntity.AddEntityAttacher(UEModelBoneDef.MulitiRideHanger[MultiMountPos], PlayerEntity, UEModelBoneDef.HHMulitiRide[MultiMountPos], hostMount.GetMultiMountPlayerHangStr(MountID, MultiMountPos));
			}
			else
			{
				MountEntity.AddEntityAttacher("Rider", PlayerEntity, "HH_Ride", "CC_Ride");
			}
			MountEntity.Parent = base.ObjTransform;
			if (mRideOnInSight)
			{
				MountEntity.Fade(1000u, true, true, false);
			}
			UpdateShowEntity();
			PlayMountAction(mRideOnInSight);
			RefreshBuffVisual();
		}
	}

	protected virtual void OnWingModelLoaded(UEEntityMessageParam param)
	{
		if (param.LoadType != UEMODEL_TYPE.ENTITY || WingEntity == null || WingEntity.GameObject == null || PlayerEntity == null || !PlayerEntity.IsLoaded())
		{
			return;
		}
		if (param.IsAllLoaded)
		{
		}
		if (WingEntity == null)
		{
			return;
		}
		PlayerEntity.AddEntityAttacher("Wing", WingEntity, "HH_shenti", "CC_Spine");
		WING_CONFIG wingConfig = UEDataUtil.GetWingConfig(CurShowWingID);
		if (wingConfig != null)
		{
			WingCounter.period = (wingConfig.show_time + wingConfig.hide_time) * 1000;
			WingCounter.Reset();
			if (wingConfig.fadeIn_time != 0)
			{
				WingEntity.NoMaterialFade(wingConfig.fadeIn_time * 1000, true, true);
				WingFadeIn = true;
				WingFadeOut = false;
			}
		}
		UpdateShowEntity();
		PlayWingAction();
	}

	protected virtual void OnPathMoveModelLoaded(UEEntityMessageParam param)
	{
		if (param.LoadType == UEMODEL_TYPE.ENTITY && PathMoveEntity != null && !(PathMoveEntity.GameObject == null) && PlayerEntity != null && PlayerEntity.IsLoaded())
		{
			if (param.IsAllLoaded)
			{
			}
			SetDestObjScale(1f, 0u);
			if (PathMoveType == 1)
			{
				PathMoveEntity.AddEntityAttacher("Stander", PlayerEntity, "HH_Stand", "CC_Stand");
			}
			else
			{
				PathMoveEntity.AddEntityAttacher("Rider", PlayerEntity, "HH_Ride", "CC_Ride");
			}
			PathMoveEntity.Parent = base.ObjTransform;
			if (PathMoveTID == 0 || PathMoveIndex == -1)
			{
				SetPathMoveModel(0, null);
			}
			else
			{
				StartPathMoveActions();
			}
			UpdateShowEntity();
			RefreshBuffVisual();
		}
	}

	public override bool IsDead()
	{
		return DoHaveState(1uL);
	}

	protected virtual void SetCampMask(uint mask)
	{
		mCampMask = mask;
	}

	private bool IsWeaponLoaded()
	{
		if (Profession != 2)
		{
			return RightweaponLoaded;
		}
		return RightweaponLoaded && LeftWeaponLoaded;
	}

	private void SetWeaponFinished(string weaponHanger, bool reset = false)
	{
		if (reset)
		{
			RightweaponLoaded = false;
			LeftWeaponLoaded = false;
		}
		else if (!string.IsNullOrEmpty(weaponHanger))
		{
			if (weaponHanger.Equals("RightHand"))
			{
				RightweaponLoaded = true;
			}
			if (weaponHanger.Equals("LeftHand"))
			{
				LeftWeaponLoaded = true;
			}
		}
	}

	public bool GetWeaponAttacher(out GameObject left, out GameObject right)
	{
		left = null;
		right = null;
		if (PlayerEntity == null || !PlayerEntity.IsLoaded())
		{
			return false;
		}
		switch (Profession)
		{
		case 1:
		case 3:
		case 4:
		case 5:
			right = PlayerEntity.GetModelAttacher("RightHand") as GameObject;
			return right != null;
		case 2:
		case 6:
			right = PlayerEntity.GetModelAttacher("RightHand") as GameObject;
			left = PlayerEntity.GetModelAttacher("LeftHand") as GameObject;
			return left != null && right != null;
		default:
			return false;
		}
	}

	public override void Tick(uint deltime)
	{
		base.Tick(deltime);
		CalculateDist();
		if (effectCnt != null && !effectCnt.IsFull())
		{
			effectCnt.IncCounter(deltime);
		}
		TickBuff(deltime);
		bool flag = false;
		if (UEGlobal.GetHomelandMan() != null)
		{
			flag = UEGlobal.GetHomelandMan().IsInHomeInstance();
		}
		if (PlayerEntity == null)
		{
			return;
		}
		if (IsResReady(UEMODEL_TYPE.ENTITY) && (base.Visible || !UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_SIMPLIFY_SKEME_1)) && mNewSkinID != 0)
		{
			ShowSkin(mNewSkinID, ChangedShapeConf);
			mNewSkinID = 0u;
		}
		if (IsResReady(UEMODEL_TYPE.SKIN) && mNewEquipMask != 0)
		{
			if (IsHostPlayer())
			{
				UELogMan.LogMsg(string.Format("Host Show Equipment, weapon {0}", mNewEquips[0]));
			}
			ShowEquipments(mNewEquips, ChangedShapeConf);
			mNewEquipMask = 0u;
		}
		if (mAnimusDirty && IsResReady(UEMODEL_TYPE.SKIN) && PlayerEntity != null && PlayerEntity.IsLoaded())
		{
			ShowAnimus();
		}
		if (PlayerEntity != null)
		{
			PlayerEntity.SetHideWeapon(flag);
		}
		if (weaponEnhanceEffectR != null)
		{
			weaponEnhanceEffectR.Update();
		}
		if (weaponEnhanceEffectL != null)
		{
			weaponEnhanceEffectL.Update();
		}
		if (mShapeTidToChange != 0 && PlayerEntity != null && IsResReady(UEMODEL_TYPE.ENTITY))
		{
			if (ChangedShapeConf != null)
			{
				if (ChangedShapeConf.transform_type == 1)
				{
					string pathByID = UEGlobal.GetDataMan().GetPathByID(ChangedShapeConf.whole_trans_model);
					LoadChangedModel(pathByID);
				}
				else if (ChangedShapeConf.transform_type == 0)
				{
					SimpleChangeShape(ChangedShapeConf);
				}
			}
			mShapeTidToChange = 0u;
		}
		GameObject left;
		GameObject right;
		if (isLoadingEffect && PlayerEntity != null && !PlayerEntity.MaterialMan.IsInMaterialActive() && IsWeaponLoaded() && GetWeaponAttacher(out left, out right))
		{
			UEWeaponEnhanceConf.WeaponEnhanceSetting weaponEnhanceSetting = UEGlobal.GetWeaponEnhanceSetting(Profession, CurShownEffectLvl);
			if (weaponEnhanceSetting != null)
			{
				if (left != null)
				{
					UEPlayerUtil.HandelWeaponEnhanceData(left, Profession, weaponEffectTexL, weaponDistortTexL, weaponEnhanceSetting.LeftWeapon, CurShownEffectLvl, ref weaponEnhanceEffectL, ref weaponEnhanceEffectR);
				}
				if (right != null)
				{
					UEPlayerUtil.HandelWeaponEnhanceData(right, Profession, weaponEffectTexR, weaponDistortTexR, weaponEnhanceSetting.RightWeapon, CurShownEffectLvl, ref weaponEnhanceEffectR, ref weaponEnhanceEffectL);
				}
			}
			isLoadingEffect = false;
			OnObjScaleChanged();
		}
		if (mCandBindBuddyID > 0 && BindBuddy(mCandBindBuddyID))
		{
			mCandBindBuddyID = 0L;
			mCandBindMode = BIND_MODE.BIND_NONE;
		}
		if (mCandidateMountID != 0 && IsResReady(UEMODEL_TYPE.SKIN))
		{
			LoadMountModel(mCandidateMountID);
			mCandidateMountID = 0u;
		}
		if (mCandidateMultiMount)
		{
			UEPlayer player = UEGlobal.GetPlayer(MultiMountLeader);
			if (player != null && player.MountEntity != null && player.MountEntity.IsLoaded() && MultiMountLeader != CID)
			{
				player.MultiMountLeader = MultiMountLeader;
				player.MultiMountPos = 0;
				player.MultiMountTakers[MultiMountPos] = CID;
				MountID = player.MountID;
				MOUNT_CONFIG mountConfig = UEDataUtil.GetMountConfig(MountID);
				if (mountConfig == null)
				{
					return;
				}
				SetUseGroundNormal(mountConfig != null && mountConfig.stand_type == 1);
				SetDestObjScale(1f, 0u);
				UEHostMount hostMount = UEGlobal.GetHostMount();
				if (hostMount == null)
				{
					return;
				}
				player.MountEntity.AddEntityAttacher(UEModelBoneDef.MulitiRideHanger[MultiMountPos], PlayerEntity, UEModelBoneDef.HHMulitiRide[MultiMountPos], hostMount.GetMultiMountPlayerHangStr(MountID, MultiMountPos));
				UpdateShowEntity();
				PlayMountAction(mRideOnInSight);
				RefreshBuffVisual();
				SetPos(player.GetPos());
				if (IsHostPlayer())
				{
					hostMount.CameraZoomForMount(MountID);
					UEHostPlayer uEHostPlayer = this as UEHostPlayer;
					if (uEHostPlayer != null)
					{
						uEHostPlayer.LeavePrepareFighting();
					}
				}
				mCandidateMultiMount = false;
			}
		}
		if (mCandidateWingID != 0 && IsResReady(UEMODEL_TYPE.SKIN))
		{
			LoadWingModel(mCandidateWingID);
			mCandidateWingID = 0u;
		}
		else if (WingEntity != null && WingEntity.IsLoaded())
		{
			if (flag)
			{
				WingEntity.Visible = false;
			}
			else
			{
				WING_CONFIG wingConfig = UEDataUtil.GetWingConfig(CurShowWingID);
				if (wingConfig != null && WingCounter != null && wingConfig.hide_time != 0)
				{
					uint num = 0u;
					if (Fighting)
					{
						num = wingConfig.show_time * 1000 / 3;
						WingCounter.period = (wingConfig.show_time + wingConfig.hide_time) * 1000 * 3;
					}
					else
					{
						num = wingConfig.show_time * 1000;
						WingCounter.period = (wingConfig.show_time + wingConfig.hide_time) * 1000;
					}
					if (!WingCounter.IsFull())
					{
						WingCounter.IncCounter(UEGlobal.GetTickTime());
						if (WingCounter.counter > num && wingConfig.fadeOut_time != 0 && !WingFadeOut)
						{
							WingEntity.NoMaterialFade(wingConfig.fadeOut_time * 1000, false, true);
							WingFadeOut = true;
							WingFadeIn = false;
						}
					}
					else
					{
						WingCounter.Reset();
						WingEntity.Visible = true;
						if (wingConfig.fadeIn_time != 0 && !WingFadeIn)
						{
							WingEntity.NoMaterialFade(wingConfig.fadeIn_time * 1000, true, true);
							WingFadeIn = true;
							WingFadeOut = false;
						}
						PlayWingAction();
					}
				}
			}
		}
		if (mCandServantShapeID != 0 && IsResReady(UEMODEL_TYPE.SKIN))
		{
			if (Servant != null && (Servant.ShapeConf == null || Servant.ShapeConf.id != mCandServantShapeID))
			{
				Servant.Release();
				Servant = null;
			}
			if (Servant == null)
			{
				Servant = new UEServant();
			}
			Servant.SetServant(mCandServantShapeID, this);
			mCandServantShapeID = 0u;
		}
		if (Servant != null)
		{
			Servant.Tick(deltime);
		}
		if (Following != null)
		{
			Following.Tick(deltime);
		}
		TickRageState(deltime);
	}

	public int GetRageDecRate()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig != null)
		{
			return specialIDConfig.dec_rage;
		}
		return 20;
	}

	protected void TickRageState(uint deltime)
	{
		if (CntRageUpdate == null)
		{
			return;
		}
		bool flag = (IsInRageState || !Fighting) && CurRage > 0;
		bool flag2 = !CntRageUpdate.pause;
		if (flag != flag2)
		{
			if (!flag)
			{
				if (!CntRageUpdate.pause)
				{
					CntRageUpdate.pause = true;
				}
				return;
			}
			if (CntRageUpdate.pause)
			{
				CntRageUpdate.Reset();
				CntRageUpdate.pause = false;
			}
		}
		if (!CntRageUpdate.pause && CntRageUpdate.IncCounter(deltime))
		{
			float num = (float)CntRageUpdate.period / 1000f;
			float num2 = CurRage;
			num2 -= num * (float)GetRageDecRate();
			if (num2 <= 0f)
			{
				CurRage = 0;
			}
			else
			{
				CurRage = (int)num2;
			}
			CntRageUpdate.Reset();
		}
	}

	protected override void UpdateShowEntity()
	{
		base.UpdateShowEntity();
		bool flag = true;
		bool visible = base.Visible;
		if (ChangedEntity != null)
		{
			ChangedEntity.Visible = visible;
			flag = false;
		}
		flag = flag && visible;
		bool hideWeapon = false;
		if (UEGlobal.GetHomelandMan() != null)
		{
			hideWeapon = UEGlobal.GetHomelandMan().IsInHomeInstance();
		}
		if (PlayerEntity != null)
		{
			PlayerEntity.SetHideWeapon(hideWeapon);
			PlayerEntity.Visible = flag;
		}
		if (MountEntity != null)
		{
			MountEntity.Visible = flag;
		}
		if (PathMoveEntity != null)
		{
			PathMoveEntity.Visible = flag;
		}
		if (WingEntity != null)
		{
			WingEntity.Visible = flag && WingFadeIn;
		}
	}

	public override void SetPos(Vector3 pos)
	{
		base.SetPos(pos);
		if (BindMode == BIND_MODE.BIND_HUG)
		{
			UEPlayer uEPlayer = ((PlayerMan == null) ? null : PlayerMan.GetPlayer(BindBuddyID));
			if (uEPlayer != null)
			{
				uEPlayer.SetPos(pos);
			}
		}
		if (isMultiMountLeader())
		{
			List<UEPlayer> multiMountPlayerList = GetMultiMountPlayerList(false);
			for (int i = 0; i < multiMountPlayerList.Count; i++)
			{
				multiMountPlayerList[i].SetPos(GetPos());
			}
		}
		PlayerAABB.Center = pos + PlayerAABB.Extents.y * Vector3.up;
		PlayerAABB.CompleteMinsMaxs();
	}

	public override void SetDir(Vector3 dir, Vector3 up)
	{
		base.SetDir(dir, up);
		if (BindMode == BIND_MODE.BIND_HUG)
		{
			UEPlayer uEPlayer = ((PlayerMan == null) ? null : PlayerMan.GetPlayer(BindBuddyID));
			if (uEPlayer != null)
			{
				uEPlayer.SetDir(dir, up);
			}
		}
		if (isMultiMountLeader())
		{
			List<UEPlayer> multiMountPlayerList = GetMultiMountPlayerList(false);
			for (int i = 0; i < multiMountPlayerList.Count; i++)
			{
				multiMountPlayerList[i].SetDir(GetDir());
			}
		}
	}

	public override bool RayTrace(UERayTrace traceInfo)
	{
		bool result = false;
		bool flag = false;
		if (IsHostPlayer())
		{
			return false;
		}
		if (PlayerEntity == null || PlayerEntity.ResStatus != ResStatus.OK)
		{
			return false;
		}
		float hitDist = traceInfo.traceRt.hitDist;
		float hitDist2 = 0f;
		if (PlayerEntity.IntersectRay(traceInfo, out hitDist2) && hitDist2 < hitDist)
		{
			traceInfo.traceRt.objectID = CID;
			traceInfo.traceRt.hitEntity = 3u;
			traceInfo.traceRt.hitDist = hitDist2;
			result = true;
			flag = true;
		}
		if (MountEntity != null && !flag && MountEntity.IntersectRay(traceInfo, out hitDist2) && hitDist2 < hitDist && !isRidingMultiMountWithOther())
		{
			traceInfo.traceRt.objectID = CID;
			traceInfo.traceRt.hitEntity = 3u;
			traceInfo.traceRt.hitDist = hitDist2;
			result = true;
		}
		return result;
	}

	public void PlayAction(PLAYER_ACTION act, bool queue = false, bool restart = false, float clipsec = 0f, float speedratio = 1f)
	{
		bool showeffect = true;
		if (ChangedEntity != null && ChangedEntity.IsLoaded())
		{
			NPC_ACTION playerToNPCAtcion = UEGlobal.GetActionNames().GetPlayerToNPCAtcion(act);
			string text = ((playerToNPCAtcion == NPC_ACTION.ACT_INVALID) ? null : UEGlobal.GetActionNames().GetNPCActionName(playerToNPCAtcion));
			if (!string.IsNullOrEmpty(text))
			{
				if (!restart && ChangedEntity.IsActionPlaying(text))
				{
					ChangedEntity.ResetActionAnimSpeed(text, speedratio);
					return;
				}
				UEActionParam param = new UEActionParam(text);
				param.playTime = 0;
				param.restart = restart;
				param.clipTime = clipsec;
				param.playSpeed = speedratio;
				param.showeffect = showeffect;
				UEObjectUtil.EntityPlayQueueAction(ChangedEntity, param, queue);
			}
		}
		else
		{
			if (PlayerEntity == null || !PlayerEntity.IsLoaded())
			{
				return;
			}
			if (PathMoveEntity != null && PathMoveEntity.IsLoaded())
			{
				NPC_ACTION playerToMountAtcion = UEGlobal.GetActionNames().GetPlayerToMountAtcion(act);
				string text2 = ((playerToMountAtcion == NPC_ACTION.ACT_INVALID) ? null : UEGlobal.GetActionNames().GetNPCActionName(playerToMountAtcion));
				if (!string.IsNullOrEmpty(text2))
				{
					UEActionParam param2 = new UEActionParam(text2);
					param2.playTime = 0;
					param2.restart = restart;
					param2.clipTime = clipsec;
					param2.playSpeed = speedratio;
					param2.showeffect = showeffect;
					UEObjectUtil.EntityPlayQueueAction(PathMoveEntity, param2, queue);
				}
			}
			else if (MountID != 0 && MountEntity != null && MountEntity.IsLoaded())
			{
				NPC_ACTION playerToMountAtcion2 = UEGlobal.GetActionNames().GetPlayerToMountAtcion(act);
				string text3 = ((playerToMountAtcion2 == NPC_ACTION.ACT_INVALID) ? null : UEGlobal.GetActionNames().GetNPCActionName(playerToMountAtcion2));
				if (!string.IsNullOrEmpty(text3))
				{
					if (!restart && MountEntity.IsActionPlaying(text3))
					{
						MountEntity.ResetActionAnimSpeed(text3, speedratio);
					}
					else
					{
						UEActionParam param3 = new UEActionParam(text3);
						param3.playTime = 0;
						param3.restart = restart;
						param3.clipTime = clipsec;
						param3.playSpeed = speedratio;
						param3.showeffect = showeffect;
						UEObjectUtil.EntityPlayQueueAction(MountEntity, param3, queue);
					}
				}
			}
			MOUNT_MODE riding = MOUNT_MODE.MOUNT_NONE;
			UEHostMount hostMount = UEGlobal.GetHostMount();
			if (hostMount != null)
			{
				if (isRidingMultiMountWithOther())
				{
					riding = hostMount.GetMultiMountPlayerMountMode(MountID, MultiMountPos);
				}
				else if (MountEntity != null && MountEntity.IsLoaded())
				{
					riding = ((!hostMount.isMountMulti(MountID)) ? MOUNT_MODE.MOUNT_RIDE : hostMount.GetMultiMountPlayerMountMode(MountID, MultiMountPos));
				}
			}
			string playerActionName = UEGlobal.GetActionNames().GetPlayerActionName(act, riding, BindMode);
			if (!string.IsNullOrEmpty(playerActionName))
			{
				if (!restart && PlayerEntity.IsActionPlaying(playerActionName))
				{
					PlayerEntity.ResetActionAnimSpeed(playerActionName, speedratio);
				}
				else
				{
					UEActionParam param4 = new UEActionParam(playerActionName);
					param4.playTime = 0;
					param4.restart = restart;
					param4.clipTime = clipsec;
					param4.playSpeed = speedratio;
					param4.showeffect = showeffect;
					if (BindMode == BIND_MODE.BIND_HUGGED)
					{
						param4.hideroleeffect = true;
					}
					UEObjectUtil.EntityPlayQueueAction(PlayerEntity, param4, queue);
					SyncWeaponAction(param4, queue);
				}
			}
			if (BindBuddyID == 0 || BindMode != BIND_MODE.BIND_HUG)
			{
				return;
			}
			UEPlayer uEPlayer = ((PlayerMan == null) ? null : PlayerMan.GetPlayer(BindBuddyID));
			if (uEPlayer != null)
			{
				if (act == PLAYER_ACTION.ACT_STAND)
				{
					uEPlayer.StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
				}
				uEPlayer.PlayAction(act, queue, restart, clipsec, speedratio);
			}
		}
	}

	public void StopAction(PLAYER_ACTION act)
	{
		if (ChangedEntity != null && ChangedEntity.IsLoaded())
		{
			NPC_ACTION playerToNPCAtcion = UEGlobal.GetActionNames().GetPlayerToNPCAtcion(act);
			string text = ((playerToNPCAtcion == NPC_ACTION.ACT_INVALID) ? null : UEGlobal.GetActionNames().GetNPCActionName(playerToNPCAtcion));
			if (!string.IsNullOrEmpty(text))
			{
				ChangedEntity.StopActionByName(text);
			}
			return;
		}
		MOUNT_MODE riding = MOUNT_MODE.MOUNT_NONE;
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount != null)
		{
			if (isRidingMultiMountWithOther())
			{
				riding = hostMount.GetMultiMountPlayerMountMode(MountID, MultiMountPos);
			}
			else if (MountEntity != null && MountEntity.IsLoaded())
			{
				riding = ((!hostMount.isMountMulti(MountID)) ? MOUNT_MODE.MOUNT_RIDE : hostMount.GetMultiMountPlayerMountMode(MountID, MultiMountPos));
			}
		}
		if (MountEntity != null && MountEntity.IsLoaded())
		{
			riding = MOUNT_MODE.MOUNT_RIDE;
			NPC_ACTION playerToMountAtcion = UEGlobal.GetActionNames().GetPlayerToMountAtcion(act);
			string text2 = ((playerToMountAtcion == NPC_ACTION.ACT_INVALID) ? null : UEGlobal.GetActionNames().GetNPCActionName(playerToMountAtcion));
			if (!string.IsNullOrEmpty(text2))
			{
				MountEntity.StopActionByName(text2);
			}
		}
		string playerActionName = UEGlobal.GetActionNames().GetPlayerActionName(act, riding, BindMode);
		if (!string.IsNullOrEmpty(playerActionName) && PlayerEntity != null)
		{
			PlayerEntity.StopActionByName(playerActionName);
		}
	}

	public override void StopLayerAction(UEACTIONLAYER layer)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			activeEntity.StopChannelAction(layer);
		}
	}

	public override void StopAllLayerAction()
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			activeEntity.StopAllChannelAction();
		}
	}

	public override void StopActionExceptDeath()
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			activeEntity.StopChannelExceptDeath();
		}
	}

	private void SyncWeaponAction(UEActionParam param, bool queue = false)
	{
		if (Profession != 4 || PlayerEntity == null || !PlayerEntity.IsLoaded())
		{
			return;
		}
		bool flag = param.playSpeed > 0f;
		UEActorEntity uEActorEntity = PlayerEntity.GetModelAttacher("RightHand") as UEActorEntity;
		if (uEActorEntity != null)
		{
			if (!param.restart && flag && uEActorEntity.IsActionPlaying(param.actName))
			{
				uEActorEntity.ResetActionAnimSpeed(param.actName, param.playSpeed);
			}
			else
			{
				UEObjectUtil.EntityPlayQueueAction(uEActorEntity, param, queue);
			}
		}
		UEActorEntity uEActorEntity2 = PlayerEntity.GetModelAttacher("LeftHand") as UEActorEntity;
		if (uEActorEntity2 != null)
		{
			if (!param.restart && flag && uEActorEntity2.IsActionPlaying(param.actName))
			{
				uEActorEntity2.ResetActionAnimSpeed(param.actName, param.playSpeed);
			}
			else
			{
				UEObjectUtil.EntityPlayQueueAction(uEActorEntity2, param, queue);
			}
		}
	}

	public int PlayAtt(string attPath, UEEntity target)
	{
		if (target == null || string.IsNullOrEmpty(attPath))
		{
			return -1;
		}
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity == null)
		{
			return -1;
		}
		UEActionParam param = new UEActionParam(attPath);
		param.playTime = 0;
		param.restart = true;
		param.targetentityid = target.ID;
		param.shakecamera = IsHostPlayer();
		param.effectlv = GetEffectLvl();
		param.showeffect = CanShowSkillEffect();
		param.hidehiteffect = !CanShowHitEffect();
		return activeEntity.PlayAttackActionByName(param);
	}

	public override void PlaySkillAction(string actname, bool restart = false, int time = 0, SkillATTParam att = null)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			if (effectCnt != null && effectCnt.pause)
			{
				effectCnt.pause = false;
			}
			UEActionParam param = new UEActionParam(actname);
			param.playTime = time;
			param.restart = restart;
			param.targetentityid = ((att == null) ? 0 : att.GetTargetID());
			param.targetPos = ((att == null) ? Vector3.zero : att.targetPos);
			param.shakecamera = IsHostPlayer();
			param.effectlv = GetEffectLvl();
			param.showeffect = CanShowSkillEffect();
			param.hidehiteffect = !CanShowHitEffect();
			UEObjectUtil.EntityPlayQueueAction(activeEntity, param);
			SyncWeaponAction(param);
		}
	}

	private EffectLV GetEffectLvl()
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config == null)
		{
			return EffectLV.LESS;
		}
		if (IsHostPlayer())
		{
			switch (config.SysSet.GeneralLevel)
			{
			case 0:
				return EffectLV.LESS;
			case 1:
			case 2:
				return EffectLV.NORMAL;
			default:
				return EffectLV.LESS;
			}
		}
		return EffectLV.LESS;
	}

	private bool CanShowHitEffect()
	{
		if (!base.Visible)
		{
			return false;
		}
		if (SamClientSettings.HideOtherEffects && IsElsePlayer())
		{
			return false;
		}
		UEConfig config = UEGlobal.GetConfig();
		if (config == null)
		{
			return false;
		}
		if (config.SysSet.FastMode)
		{
			return false;
		}
		if (!IsHostPlayer() && config.SysSet.GeneralLevel < 2)
		{
			return false;
		}
		return true;
	}

	private bool CanShowSkillEffect()
	{
		if (!base.Visible)
		{
			return false;
		}
		if (SamClientSettings.HideOtherEffects && IsElsePlayer())
		{
			return false;
		}
		bool result = true;
		if (UEGlobal.IsLowLevelDevice() && IsElsePlayer())
		{
			UEPlayerMan playerMan = UEGlobal.GetPlayerMan();
			int num = 10;
			UESystemSettingConfig config = UEXmlConfigMan.GetInstance().GetConfig<UESystemSettingConfig>(UEXmlConfigMan.ConfigType.SystemSetting);
			if (config != null)
			{
				num = config.mLowLevelSetting.maxShowEffectPlayerNum;
			}
			if (playerMan == null || playerMan.GetMapPlayer() == null || !effectCnt.IsFull() || playerMan.GetMapPlayer().Count > num)
			{
				result = false;
			}
		}
		return result;
	}

	public void PlayPreviewSkillAction(string actname, bool restart = false, int time = 0, SkillATTParam att = null)
	{
		UEActorEntity activeEntity = GetActiveEntity();
		if (activeEntity != null)
		{
			UEActionParam param = new UEActionParam(actname);
			param.playTime = time;
			param.restart = restart;
			param.targetentityid = ((att == null) ? 0 : att.GetTargetID());
			param.targetPos = ((att == null) ? Vector3.zero : att.targetPos);
			param.shakecamera = IsHostPlayer();
			param.effectlv = EffectLV.PREVIEW;
			UEObjectUtil.EntityPlayQueueAction(activeEntity, param);
			SyncWeaponAction(param);
		}
	}

	public void PlayStandAction(bool born = false, bool revive = false)
	{
		PLAYER_ACTION act = PLAYER_ACTION.ACT_STAND;
		GameObject left;
		GameObject right;
		if (GetWeaponAttacher(out left, out right))
		{
			if (IsDying())
			{
				act = PLAYER_ACTION.ACT_DYING_STAND;
			}
			else if (ShouldPlayFightingAction())
			{
				act = ((!IsFloating()) ? PLAYER_ACTION.ACT_FIGHT_STAND : PLAYER_ACTION.ACT_FLOAT_STAND);
			}
		}
		if (revive)
		{
			PlayAction(PLAYER_ACTION.ACT_REVIVE, false, true);
			PlayAction(act, true);
		}
		else
		{
			PlayAction(act);
		}
	}

	public void PlayMoveAction(Vector3 moveDir, float playSpeed = 1f)
	{
		PLAYER_ACTION act = PLAYER_ACTION.ACT_RUN;
		if (MountID == 0)
		{
			GameObject left;
			GameObject right;
			if (!GetWeaponAttacher(out left, out right))
			{
				act = PLAYER_ACTION.ACT_COMMON_RUN;
			}
			else if (base.LockingFace)
			{
				float num = Vector3.Angle(GetDir(), moveDir);
				if (IsDying())
				{
					act = ((num < 30f) ? PLAYER_ACTION.ACT_DYING_FIGHT_RUN_F : ((num > 150f) ? PLAYER_ACTION.ACT_DYING_FIGHT_RUN_B : ((!(Vector3.Dot(GetRight(), moveDir) > 0f)) ? PLAYER_ACTION.ACT_DYING_FIGHT_RUN_L : PLAYER_ACTION.ACT_DYING_FIGHT_RUN_R)));
				}
				else if (ShouldPlayFightingAction())
				{
					act = (IsFloating() ? ((num < 30f) ? PLAYER_ACTION.ACT_FLOAT_FIGHT_RUN_F : ((num > 150f) ? PLAYER_ACTION.ACT_FLOAT_FIGHT_RUN_B : ((!(Vector3.Dot(GetRight(), moveDir) > 0f)) ? PLAYER_ACTION.ACT_FLOAT_FIGHT_RUN_L : PLAYER_ACTION.ACT_FLOAT_FIGHT_RUN_R))) : ((num < 30f) ? PLAYER_ACTION.ACT_FIGHT_RUN_F : ((num > 150f) ? PLAYER_ACTION.ACT_FIGHT_RUN_B : ((!(Vector3.Dot(GetRight(), moveDir) > 0f)) ? PLAYER_ACTION.ACT_FIGHT_RUN_L : PLAYER_ACTION.ACT_FIGHT_RUN_R))));
				}
			}
			else if (IsDying())
			{
				act = ((!ShouldPlayFightingAction()) ? PLAYER_ACTION.ACT_DYING_RUN : PLAYER_ACTION.ACT_DYING_FIGHT_RUN_F);
			}
			else if (ShouldPlayFightingAction())
			{
				act = ((!IsFloating()) ? PLAYER_ACTION.ACT_FIGHT_RUN_F : PLAYER_ACTION.ACT_FLOAT_FIGHT_RUN_F);
			}
		}
		if (UEGlobal.GetHomelandMan() != null && UEGlobal.GetHomelandMan().IsInHomeInstance())
		{
			act = PLAYER_ACTION.ACT_HOME_WALK;
			playSpeed = 1f;
		}
		PlayAction(act, false, false, 0f, playSpeed);
	}

	public void PlaySpecialPathMoveAction(SPECIAL_MOVE spmove)
	{
		if (mSpeicalPathMoveFlag != spmove)
		{
			PLAYER_ACTION specialPathMoveAction = UEGlobal.GetActionNames().GetSpecialPathMoveAction(spmove);
			PlayAction(specialPathMoveAction);
			mSpeicalPathMoveFlag = spmove;
		}
	}

	public override void Release()
	{
		if (furnitureInteract.isInFurnitureInteraction())
		{
			EndFurnitureInteraction();
		}
		if (BindMode == BIND_MODE.BIND_HUG)
		{
			BindBuddy(0L);
		}
		if (isMultiMountLeader())
		{
			LeaderRemoveBind();
		}
		if (Servant != null)
		{
			Servant.Release();
			Servant = null;
		}
		if (Following != null)
		{
			Following.Release();
			Following = null;
		}
		weaponEffectTexL = null;
		weaponEffectTexR = null;
		weaponDistortTexL = null;
		weaponDistortTexR = null;
		if (!string.IsNullOrEmpty(weaponEffectTexResNameL))
		{
			UEEngineRoot.ResMgr.ReleaseAssetCallback(weaponEffectTexResNameL, GetWeaponEffectTexCallBackL);
			UEEngineRoot.ResMgr.ReleaseAsset(weaponEffectTexResNameL);
			weaponEffectTexResNameL = string.Empty;
		}
		if (!string.IsNullOrEmpty(weaponEffectTexResNameR))
		{
			UEEngineRoot.ResMgr.ReleaseAssetCallback(weaponEffectTexResNameR, GetWeaponEffectTexCallBackR);
			UEEngineRoot.ResMgr.ReleaseAsset(weaponEffectTexResNameR);
			weaponEffectTexResNameR = string.Empty;
		}
		if (!string.IsNullOrEmpty(weaponDistortTexResNameR))
		{
			UEEngineRoot.ResMgr.ReleaseAssetCallback(weaponDistortTexResNameR, GetWeaponDistortTexCallBackR);
			UEEngineRoot.ResMgr.ReleaseAsset(weaponDistortTexResNameR);
			weaponDistortTexResNameR = string.Empty;
		}
		weaponEffectTexResNameL = string.Empty;
		weaponEffectTexResNameR = string.Empty;
		weaponDistortTexResNameL = string.Empty;
		weaponDistortTexResNameR = string.Empty;
		if (weaponEnhanceEffectL != null)
		{
			weaponEnhanceEffectL.Destroy();
		}
		if (weaponEnhanceEffectR != null)
		{
			weaponEnhanceEffectR.Destroy();
		}
		if (UEEngineRoot.Scene != null)
		{
			UEEngineRoot.Scene.DelEntity(MountEntity);
			UEEngineRoot.Scene.DelEntity(PlayerEntity);
			UEEngineRoot.Scene.DelEntity(ChangedEntity);
			UEEngineRoot.Scene.DelEntity(PathMoveEntity);
			UEEngineRoot.Scene.DelEntity(WingEntity);
		}
		MountEntity = null;
		PlayerEntity = null;
		ChangedEntity = null;
		PathMoveEntity = null;
		WingEntity = null;
		IsPlayerEntitySet = false;
		base.Release();
	}

	public void SetNewBuffVisualStates(List<byte> newState)
	{
		if (newState == null)
		{
			return;
		}
		if (IsResReady(UEMODEL_TYPE.ENTITY))
		{
			for (int i = 0; i < newState.Count; i++)
			{
				if (!BuffVisualStates.Contains(newState[i]))
				{
					UEBuffVisual buffVisualById = UEBuffVisualConfig.GetBuffVisualById(newState[i]);
					if (buffVisualById != null)
					{
						HandleBuffVisualChange(buffVisualById, true);
					}
				}
			}
			for (int j = 0; j < BuffVisualStates.Count; j++)
			{
				if (!newState.Contains(BuffVisualStates[j]))
				{
					UEBuffVisual buffVisualById2 = UEBuffVisualConfig.GetBuffVisualById(BuffVisualStates[j]);
					if (buffVisualById2 != null)
					{
						HandleBuffVisualChange(buffVisualById2, false);
					}
				}
			}
			UEObjectUtil.SetMatEffect(newState, this);
		}
		BuffVisualStates = newState;
	}

	private void HandleBuffVisualChange(UEBuffVisual buffVisual, bool isAdd)
	{
		if (buffVisual == null)
		{
			return;
		}
		if (isAdd)
		{
			UEActorEntity buffVisualEntity = GetBuffVisualEntity();
			if (buffVisualEntity == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(buffVisual.effectName))
			{
				EffectParam effectParam = new EffectParam();
				effectParam.Name = buffVisual.effectName;
				effectParam.BindPoint = buffVisual.bindPoint;
				effectParam.FollowBindPoint = buffVisual.isFollow;
				long gfxID = buffVisualEntity.AddEffect(effectParam);
				BuffVisualGFX value = null;
				if (DictBuffVisual.TryGetValue(buffVisual.id, out value))
				{
					if (value.entity != null)
					{
						value.entity.RemoveEffect(value.gfxID);
					}
					if (!string.IsNullOrEmpty(buffVisual.actName) && value.entity != null)
					{
						value.entity.StopActionByName(buffVisual.actName);
					}
					DictBuffVisual.Remove(buffVisual.id);
				}
				BuffVisualGFX buffVisualGFX = new BuffVisualGFX();
				buffVisualGFX.entity = buffVisualEntity;
				buffVisualGFX.gfxID = gfxID;
				DictBuffVisual.Add(buffVisual.id, buffVisualGFX);
			}
			if (!string.IsNullOrEmpty(buffVisual.actName))
			{
				PlaySkillAction(buffVisual.actName, true, buffVisual.actDuration);
				if (!DictBuffVisual.ContainsKey(buffVisual.id))
				{
					BuffVisualGFX buffVisualGFX2 = new BuffVisualGFX();
					buffVisualGFX2.entity = buffVisualEntity;
					buffVisualGFX2.gfxID = 0L;
					DictBuffVisual.Add(buffVisual.id, buffVisualGFX2);
				}
			}
			if (buffVisual.setScale != 1f && BindMode == BIND_MODE.BIND_NONE && MountID == 0 && PathMoveTID == 0)
			{
				SetDestObjScale(buffVisual.setScale, 500u);
			}
			return;
		}
		BuffVisualGFX value2 = null;
		if (DictBuffVisual.TryGetValue(buffVisual.id, out value2))
		{
			if (value2.entity != null)
			{
				value2.entity.RemoveEffect(value2.gfxID);
			}
			if (!string.IsNullOrEmpty(buffVisual.actName) && value2.entity != null)
			{
				value2.entity.StopActionByName(buffVisual.actName);
			}
			DictBuffVisual.Remove(buffVisual.id);
		}
		if (buffVisual.setScale != 1f)
		{
			SetDestObjScale(1f, 500u);
		}
	}

	public virtual void Damaged(long idFrom, int nDamage, UENetDef.GP_DAMAGE_FLAG flags)
	{
		UEBubbleDecalList.BUBBLE_TYPE bUBBLE_TYPE = UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN;
		if (flags == UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_SKILL_DAMAGE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_CRIT) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_CRITICAL_STRIKE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_MISS) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_HITMISSED;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_IMMUNE) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_IMMUNE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_INVINCIBLE) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_INVINCIBLE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_PIERCE) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_PIERCE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_BLOCK) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_BLOCK;
		}
		AddBubbleText(bUBBLE_TYPE, nDamage.ToString(), idFrom);
	}

	public virtual void Healed(long idFrom, int healLife)
	{
		if (healLife > 0)
		{
			UEBubbleDecalList.BUBBLE_TYPE bubbleType = UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_HEAL;
			AddBubbleText(bubbleType, healLife.ToString(), -1L, 0);
		}
	}

	public void AddBubbleText(UEBubbleDecalList.BUBBLE_TYPE bubbleType, string content, long idFrom = -1L, int debuff = -1)
	{
		Vector3 pos = GetPos();
		if (idFrom < 0)
		{
			if (PlayerEntity != null)
			{
				Transform transform = ((idFrom != -2) ? PlayerEntity.GetModelTransform("NAME") : PlayerEntity.GetModelTransform("Bip001 Footsteps"));
				if (transform != null)
				{
					pos = transform.position;
				}
			}
		}
		else
		{
			UEObject obj = UEGlobal.GetObj(idFrom);
			if (obj != null)
			{
				Transform transform2 = ((PlayerEntity == null) ? null : PlayerEntity.GetNearestBJHangPoint(obj.GetPos()));
				pos = ((!(transform2 != null)) ? GetPos() : transform2.position);
			}
		}
		UEBubbleDecalList.BubbleArg bubbleArg = new UEBubbleDecalList.BubbleArg();
		bubbleArg._type = bubbleType;
		bubbleArg._content = content;
		bubbleArg._col = GetBubbleTextColor(bubbleType);
		bubbleArg._pos = pos;
		bubbleArg._scale = 0.5f;
		bubbleArg._idFrom = idFrom;
		bubbleArg.debuff = debuff;
		UEBubbleDecalMan.GetInstance().ShowBubbleDecal(bubbleArg);
	}

	protected virtual Color GetBubbleTextColor(UEBubbleDecalList.BUBBLE_TYPE type)
	{
		return Color.red;
	}

	public override bool IsDying()
	{
		return DoHaveState(4294967296uL);
	}

	public bool IsFloating()
	{
		return DoHaveState(8589934592uL);
	}

	public bool IsInLeagueWarState()
	{
		return DoHaveState(8388608uL);
	}

	public void UpdateCureCounter(uint deltime)
	{
		if (CureParam != null && CureParam.cureCnt != null)
		{
			CureParam.cureCnt.IncCounter(deltime);
			if (CureParam.cureCnt.IsFull())
			{
				CureParam.cureCnt = null;
			}
		}
	}

	public virtual void SetBeingCured(long idDoctor, uint time = 4000u)
	{
		CureParam.isBeingCured = true;
		CureParam.idDoctorPlayer = idDoctor;
	}

	public virtual void SetCuringDying(long idDying, uint time = 4000u)
	{
		CureParam.isCuringOther = true;
		CureParam.idDyingPlayer = idDying;
		LockFaceTo(idDying, time);
		PlayAction(PLAYER_ACTION.ACT_CURING);
	}

	public virtual void StopBeingCured()
	{
		States &= 18446744069414584319uL;
		CureParam.Reset();
	}

	public virtual void StopCuringDying()
	{
		LockFaceTo(0L, 0u);
		CureParam.Reset();
		StopAction(PLAYER_ACTION.ACT_CURING);
	}

	public override UEActorEntity GetActiveEntity(bool excluderide = false)
	{
		UEActorEntity result = PlayerEntity;
		if (ChangedEntity != null && ChangedEntity.IsLoaded())
		{
			result = ChangedEntity;
		}
		else if (!excluderide)
		{
			if (PathMoveEntity != null && PathMoveEntity.IsLoaded())
			{
				result = PathMoveEntity;
			}
			else if (MountEntity != null && MountEntity.IsLoaded())
			{
				result = MountEntity;
			}
		}
		return result;
	}

	public UEActorEntity GetBuffVisualEntity()
	{
		UEActorEntity result = PlayerEntity;
		if (ChangedEntity != null && ChangedEntity.IsLoaded())
		{
			result = ChangedEntity;
		}
		return result;
	}

	public virtual void StartGatherOperation(long mid, uint time = 2000u, string actionSkill = "")
	{
		GatherParam.GatherActionName = actionSkill;
		GatherParam.isGathering = true;
		GatherParam.midGathering = mid;
		GatherParam.midToGather = 0L;
		LockFaceTo(mid, time);
		if (MountID == 0)
		{
			if (GatherParam.GatherActionName == string.Empty || GatherParam.GatherActionName == null)
			{
				PlayAction(PLAYER_ACTION.ACT_GATHER);
			}
			else
			{
				PlaySkillAction(actionSkill);
			}
		}
	}

	public virtual void StopGatherOperation()
	{
		if (PlayerEntity != null)
		{
			if (GatherParam.GatherActionName != string.Empty && GatherParam.GatherActionName != null)
			{
				PlayerEntity.StopActionByName(GatherParam.GatherActionName);
			}
			else
			{
				StopAction(PLAYER_ACTION.ACT_GATHER);
			}
			GatherParam.Reset();
		}
	}

	public virtual void EndGatherOperation()
	{
		if (PlayerEntity != null)
		{
			if (GatherParam.GatherActionName != string.Empty && GatherParam.GatherActionName != null)
			{
				PlayerEntity.StopActionByName(GatherParam.GatherActionName);
			}
			else
			{
				StopAction(PLAYER_ACTION.ACT_GATHER);
			}
			GatherParam.Reset();
		}
	}

	private void TickBuff(uint deltime)
	{
		if (mLstBuffInfo == null)
		{
			return;
		}
		for (int i = 0; i < mLstBuffInfo.Count; i++)
		{
			BuffInfo buffInfo = mLstBuffInfo[i];
			if (buffInfo != null && buffInfo.buffCounter != null && !buffInfo.buffCounter.pause)
			{
				buffInfo.buffCounter.DecCounter(deltime);
			}
		}
	}

	public void OnBuffTakeEffect(ushort buffId)
	{
		string buffTakeEffectDesById = UEBuff.GetBuffTakeEffectDesById(buffId);
		SkillExpTypes.SKILL_BUFF buffById = UEBuff.GetBuffById(buffId);
		if (!string.IsNullOrEmpty(buffTakeEffectDesById) && buffById != null)
		{
			AddBubbleText(UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_BUFF, buffTakeEffectDesById, -1L, buffById.debuff);
		}
	}

	public void OnFightBubbleNotify(UENetDef.GP_DAMAGE_FLAG flags)
	{
		UEBubbleDecalList.BUBBLE_TYPE bUBBLE_TYPE = UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN;
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_IMMUNE) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_IMMUNE;
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_INVINCIBLE) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_INVINCIBLE;
			UEActorEntity activeEntity = GetActiveEntity();
			if (activeEntity != null)
			{
				activeEntity.Invincible();
			}
		}
		if ((flags & UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_MISS) != UENetDef.GP_DAMAGE_FLAG.GP_DAMAGE_SKILL)
		{
			bUBBLE_TYPE |= UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_HITMISSED;
		}
		AddBubbleText(bUBBLE_TYPE, string.Empty, -1L);
	}

	public bool DoHaveBuff(uint buffId)
	{
		if (mLstBuffInfo == null)
		{
			return false;
		}
		for (int i = 0; i < mLstBuffInfo.Count; i++)
		{
			if (mLstBuffInfo[i].id == buffId)
			{
				return true;
			}
		}
		return false;
	}

	public BuffInfo GetBuffInfo(uint buffId)
	{
		if (mLstBuffInfo == null)
		{
			return null;
		}
		for (int i = 0; i < mLstBuffInfo.Count; i++)
		{
			if (mLstBuffInfo[i].id == buffId)
			{
				return mLstBuffInfo[i];
			}
		}
		return null;
	}

	public override void GetHDirToSelTarget(ref Vector3 dir)
	{
		UEObject uEObject = UEGlobal.GetObject(GetSelTarget());
		if (uEObject != null)
		{
			Vector3 vector = uEObject.GetPos() - GetPos();
			vector.y = 0f;
			dir = vector;
		}
	}

	protected override void OnObjScaleChanged()
	{
		base.OnObjScaleChanged();
		if (PlayerEntity != null)
		{
			Vector3 scale = GetObjScale() * Vector3.one;
			PlayerEntity.Scale = scale;
		}
	}

	public override void ChangeShape(uint tid)
	{
		base.ChangeShape(tid);
		if (ChangedShapeConf != null && ChangedShapeConf.id == tid)
		{
			return;
		}
		if (ChangedShapeConf != null && tid == 0)
		{
			Transform transform = null;
			if (PlayerEntity != null)
			{
				transform = PlayerEntity.GetModelTransform("NAME");
				CreateTextMan(transform);
			}
			base.UseGroundNormal = false;
			if (ChangedShapeConf.transform_type == 1)
			{
				UEEngineRoot.Scene.DelEntity(ChangedEntity);
				ChangedEntity = null;
				PlayStandAction();
			}
			else if (ChangedShapeConf.transform_type == 0)
			{
				SimpleChangeShape(null);
			}
			UpdateShowEntity();
		}
		mShapeTidToChange = tid;
		if (tid != 0)
		{
			States |= 2uL;
			DATA_TYPE dt;
			ChangedShapeConf = UEGlobal.GetDataMan().GetData(tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as BODY_TRANSFORM_CONFIG;
		}
		else
		{
			States &= 18446744073709551613uL;
			ChangedShapeConf = null;
		}
		RefreshBuffVisual();
	}

	public void SimpleChangeShape(BODY_TRANSFORM_CONFIG conf)
	{
		uint skinID = SkinID;
		if (!base.Visible && mNewSkinID != 0)
		{
			skinID = mNewSkinID;
		}
		SetNewSkin(skinID);
		if (!base.Visible)
		{
			for (int i = 0; i < Equips.Length; i++)
			{
				mNewEquips[i] = ((mNewEquipMask == 0) ? Equips[i] : mNewEquips[i]);
			}
		}
		mNewEquipMask = uint.MaxValue;
		if (IsHostPlayer())
		{
			UELogMan.LogMsg(string.Format("Host Simple Change Shape, mask {0}", mNewEquipMask));
		}
		ShowWeaponEffect(conf);
		SetWing(WingID, conf);
	}

	private string GetPateName()
	{
		if (ChangedShapeConf != null && ChangedShapeConf.transform_name_text_id != 0)
		{
			return UEGlobal.GetDataMan().GetTextByID(ChangedShapeConf.transform_name_text_id);
		}
		return Name;
	}

	protected override void TickPateText()
	{
		base.TickPateText();
		if (HeadDlgMan != null)
		{
			HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.Name, GetPateName());
			if (RenameTime == 0)
			{
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Name, false);
			}
			else
			{
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Name, true);
			}
			if (UEGlobal.GetConfig().DebugSet.showID)
			{
				HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.ID, "ID:" + CID);
			}
			if (mLeague != null && !string.IsNullOrEmpty(mLeague.GetName()))
			{
				string arg = string.Empty;
				if (LeagueCaste > LEAGUE_CASTES.CASTE_MEMBER)
				{
					arg = UELeagueUtils.GetCasteName((int)LeagueCaste);
				}
				string text = string.Format(UEGlobal.GetString("LEAGUE_NAME_FORMAT"), mLeague.GetName(), arg);
				HeadDlgMan.SetText(UEHeadDlgMan.HeadDlgType.LeagueName, text);
				HeadDlgMan.SetColor(UEHeadDlgMan.HeadDlgType.LeagueName, GetLeagueNameColor());
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.LeagueName, true);
			}
			else
			{
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.LeagueName, false);
			}
			if (mTitleInfo != null)
			{
				bool isShow = HeadDlgMan.SetTitleID(UEHeadDlgMan.HeadDlgType.PlayerTitle, mTitleInfo.id, CID);
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.PlayerTitle, isShow);
			}
			else
			{
				HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.PlayerTitle, false);
			}
			if (Level >= UEDataUtil.GetSpecialIDConfig().military_title_open_need_level)
			{
				HeadDlgMan.SetMilitaryTitle(UEHeadDlgMan.HeadDlgType.Name, mMilitaryTitleBigLevel, mMilitaryTitleSmallLevel);
			}
		}
		TickHeadTeamFlag();
	}

	public virtual Color32 GetLeagueNameColor()
	{
		if (mLeague != null && UEGlobal.IsLeagueOccupation(mLeague.mID))
		{
			if (UEGlobal.GetOccupationLeagueID(9) == mLeague.mID)
			{
				return UEUtility.GetLeagueNameColor(1);
			}
			return UEUtility.GetLeagueNameColor(2);
		}
		return UEUtility.GetLeagueNameColor(0);
	}

	private void SetPathMoveModel(int type, string path)
	{
		if (type == mPathMoveModelType && path == mPathMoveModelPath)
		{
			return;
		}
		mLastPathMoveAct = PLAYER_ACTION.ACT_INVALID;
		bool flag = false;
		if (mPathMoveModelType != 0)
		{
			if (mPathMoveModelType == 1 && ChangedEntity != null)
			{
				UEEngineRoot.Scene.DelEntity(ChangedEntity);
				ChangedEntity = null;
				mPathMoveChangeShape = false;
				flag = true;
			}
			else if (mPathMoveModelType == 2 && PathMoveEntity != null)
			{
				if (PathMoveEntity.IsLoaded() && PlayerEntity != null)
				{
					if (PathMoveType == 1)
					{
						PathMoveEntity.DettachEntityHanger("Stander");
					}
					else
					{
						PathMoveEntity.DettachEntityHanger("Rider");
					}
					PlayerEntity.Parent = base.ObjTransform;
				}
				UEEngineRoot.Scene.DelEntity(PathMoveEntity);
				PathMoveEntity = null;
			}
		}
		mPathMoveModelType = type;
		mPathMoveModelPath = path;
		if (mPathMoveModelType != 0 && !string.IsNullOrEmpty(mPathMoveModelPath))
		{
			if (mPathMoveModelType == 1)
			{
				LoadChangedModel(mPathMoveModelPath);
				mPathMoveChangeShape = true;
				flag = false;
			}
			else if (mPathMoveModelType == 2)
			{
				if (PathMoveEntity == null)
				{
					PathMoveEntity = UEEngineRoot.Scene.AddActor("PathMoveEntity");
				}
				PathMoveEntity.OnLoadResource = OnPathMoveModelLoaded;
				PathMoveEntity.PathName = mPathMoveModelPath;
				PathMoveEntity.Load();
			}
		}
		if (flag && ChangedShapeConf != null && ChangedShapeConf.transform_type == 1)
		{
			string pathByID = UEGlobal.GetDataMan().GetPathByID(ChangedShapeConf.whole_trans_model);
			LoadChangedModel(pathByID);
		}
	}

	public virtual bool SetPathMove(uint tid, int idx)
	{
		PATH_MOVE_CONFIG pathMoveConfig = UEDataUtil.GetPathMoveConfig(tid);
		if (pathMoveConfig == null || idx < 0 || idx >= 5)
		{
			PathMoveTID = 0u;
			mSpeicalPathMoveFlag = SPECIAL_MOVE.SPECIAL_PM_NONE;
			SetPathMoveModel(0, null);
			return false;
		}
		PathMoveIndex = idx;
		PathMoveTID = tid;
		PathMoveType = pathMoveConfig.check_points[idx].move_env;
		string pathByID = UEGlobal.GetDataMan().GetPathByID(pathMoveConfig.check_points[idx].path_move_model);
		SetPathMoveModel(pathMoveConfig.check_points[idx].model_use_type, pathByID);
		return true;
	}

	public virtual void OnEndPathMove()
	{
		SetPathMove(0u, -1);
		States &= 18446743523953737727uL;
	}

	private void StartPathMoveActions()
	{
		if (mLastPathMoveAct != PLAYER_ACTION.ACT_INVALID)
		{
			return;
		}
		if (mPathMoveModelType == 1)
		{
			if (ChangedEntity == null || !ChangedEntity.IsLoaded())
			{
				return;
			}
		}
		else if (mPathMoveModelType == 2 && (PlayerEntity == null || !PlayerEntity.IsLoaded() || PathMoveEntity == null || !PathMoveEntity.IsLoaded()))
		{
			return;
		}
		mSpeicalPathMoveFlag = SPECIAL_MOVE.SPECIAL_PM_NONE;
	}

	public void StartPathMovePose(Vector3 movedir)
	{
		float fYaw = UEUtility.Vector3ToYaw(movedir);
		UEUtility.ClampYaw(ref fYaw);
		PathMoveLean = Mathf.Asin(movedir.y);
		if (PathMoveLean < UEMathUtil.DegreeToRadian(-45f))
		{
			PathMoveLean = UEMathUtil.DegreeToRadian(-45f);
		}
		else if (PathMoveLean > UEMathUtil.DegreeToRadian(45f))
		{
			PathMoveLean = UEMathUtil.DegreeToRadian(45f);
		}
		Vector3 dir = movedir;
		dir.y = 0f;
		dir.Normalize();
		SetDir(dir);
		StartPathMoveActions();
	}

	public void TickPathMoveGround(Vector3 pushdir, SPECIAL_MOVE spmove)
	{
		SetDestDir(pushdir);
		PlaySpecialPathMoveAction(spmove);
	}

	public void TickPathMoveFlyPose(uint deltime, Vector3 dir, SPECIAL_MOVE spmove)
	{
		float num = (float)deltime * 0.001f;
		Vector3 vector = dir;
		vector.Normalize();
		Vector3 vector2 = vector;
		Vector3 up = Vector3.up;
		vector2.y = 0f;
		vector2.Normalize();
		float fYaw = UEUtility.Vector3ToYaw(GetDir());
		UEUtility.ClampYaw(ref fYaw);
		float fYaw2 = UEUtility.Vector3ToYaw(vector);
		UEUtility.ClampYaw(ref fYaw2);
		float num2 = 0.5f;
		float fYaw3 = fYaw - fYaw2;
		UEUtility.ClampYaw(ref fYaw3);
		float num3 = ((!(fYaw3 > 0f)) ? (0f - fYaw3) : fYaw3);
		fYaw3 = num2 * num3;
		fYaw3 = ((fYaw3 < 20f) ? 20f : ((!(fYaw3 > 360f)) ? fYaw3 : 360f));
		float val = Mathf.Asin(vector.y);
		UEMathUtil.Clamp(ref val, UEMathUtil.DegreeToRadian(-45f), UEMathUtil.DegreeToRadian(45f));
		if (Mathf.Abs(val) < UEMathUtil.DegreeToRadian(3f))
		{
			val = 0f;
		}
		if (Mathf.Abs(val - PathMoveLean) > UEMathUtil.DegreeToRadian(0.5f))
		{
			PathMoveLean += ((!(val - PathMoveLean > 0f)) ? (-0.25f) : 0.25f) * num;
		}
		else
		{
			PathMoveLean = val;
		}
		if (Mathf.Abs(PathMoveLean) > UEMathUtil.DegreeToRadian(0.1f))
		{
			Vector3 axis = Vector3.Cross(vector2, Vector3.up);
			Quaternion quaternion = Quaternion.AngleAxis(UEMathUtil.RadianToDegree(PathMoveLean), axis);
			vector2 = quaternion * vector2;
			up = quaternion * up;
		}
		else
		{
			up = Vector3.up;
		}
		bool flag = false;
		bool flag2 = false;
		if (Vector3.Dot(vector, GetDir()) < 0.99998f && num3 > 1f)
		{
			flag = true;
			Vector3 lhs = Vector3.Cross(vector, GetDir());
			lhs.Normalize();
			if (Vector3.Dot(lhs, Vector3.up) > 0f)
			{
				flag2 = true;
			}
		}
		num3 = ((!(num3 >= 20f)) ? num3 : 20f);
		num2 = num3 / 10f;
		UEMathUtil.ClampFloor(ref num2, 0.15f);
		float num4 = 1.3962634f * num * num2;
		if (flag)
		{
			if (flag2)
			{
				PathMovePushPitch += num4;
			}
			else
			{
				PathMovePushPitch -= num4;
			}
		}
		else if (PathMovePushPitch > num4)
		{
			PathMovePushPitch -= num4;
		}
		else if (PathMovePushPitch < 0f - num4)
		{
			PathMovePushPitch += num4;
		}
		else
		{
			PathMovePushPitch = 0f;
		}
		float num5 = 0.6981317f;
		if (PathMovePushPitch < 0f - num5)
		{
			PathMovePushPitch = 0f - num5;
		}
		else if (PathMovePushPitch > num5)
		{
			PathMovePushPitch = num5;
		}
		if (Mathf.Abs(PathMovePushPitch) > UEMathUtil.DegreeToRadian(1f))
		{
			up = Quaternion.AngleAxis(UEMathUtil.RadianToDegree(PathMovePushPitch), vector2) * up;
		}
		vector2.Normalize();
		SetDestDir(vector2, up);
		PlaySpecialPathMoveAction(spmove);
	}

	public void OnPathMoveFailedAction()
	{
	}

	public void UpdateShowControlBuff(List<BuffInfo> lstbuff)
	{
		BuffInfo buffInfo = null;
		for (int i = 0; i < lstbuff.Count; i++)
		{
			if (lstbuff[i] != null && lstbuff[i].CanBuffDisplay() && lstbuff[i].BuffType == BuffInfo.BUFF_TYPE.CONTROL)
			{
				if (buffInfo == null)
				{
					buffInfo = lstbuff[i];
				}
				else if (lstbuff[i].priority > buffInfo.priority || (lstbuff[i].priority == buffInfo.priority && lstbuff[i].persistTime > buffInfo.persistTime))
				{
					buffInfo = lstbuff[i];
				}
			}
		}
		if (HeadDlgMan != null)
		{
			HeadDlgMan.SetShow(UEHeadDlgMan.HeadDlgType.Buff, buffInfo != null);
			DlgBuffCell buffCell = HeadDlgMan.GetBuffCell();
			if (buffCell != null)
			{
				buffCell.SetInfo(buffInfo);
			}
		}
	}

	public override void SetGrayEffect(bool flag)
	{
		if (PlayerEntity != null)
		{
			PlayerEntity.ChangeToGray(flag);
		}
	}

	public void MountPet(uint tid, bool insight = false)
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount == null || (MultiMountLeader != 0 && MultiMountLeader != CID))
		{
			return;
		}
		if (tid == 0)
		{
			GetOffMountController();
			if (IsHostPlayer())
			{
				hostMount.CameraRecover();
			}
		}
		else
		{
			RideMountController(tid, insight);
		}
	}

	public void MountPetForTaker(bool getOn, bool insight = false)
	{
		UEHostMount hostMount = UEGlobal.GetHostMount();
		if (hostMount == null)
		{
			return;
		}
		if (!getOn)
		{
			GetOffMountTaker();
			if (IsHostPlayer())
			{
				hostMount.CameraRecover();
			}
		}
		else
		{
			RideMountTaker(insight);
		}
	}

	public void ClearCurMount()
	{
		if (MountEntity != null)
		{
			MountEntity.DettachEntityHanger("Rider");
			UEEngineRoot.Scene.DelEntity(MountEntity);
			MountEntity = null;
			if (PlayerEntity != null)
			{
				PlayerEntity.Parent = base.ObjTransform;
			}
		}
	}

	public void GetOffMountTaker()
	{
		ClearCurMount();
		UEPlayer player = UEGlobal.GetPlayer(MultiMountLeader);
		if (player != null && player.MountEntity != null)
		{
			player.MountEntity.DettachEntityHanger(UEModelBoneDef.MulitiRideHanger[MultiMountPos]);
			if (PlayerEntity != null)
			{
				PlayerEntity.Parent = base.ObjTransform;
			}
			player.MultiMountTakers.Remove(MultiMountPos);
		}
		MultiMountPos = 0;
		MultiMountLeader = 0L;
		MultiMountTakers.Clear();
		if (MountID != 0)
		{
			MountID = 0u;
			mCandidateMountID = 0u;
			SetUseGroundNormal(false);
			SetPos(GetPos());
			PlayStandAction();
		}
	}

	public void RideMountTaker(bool insight = false)
	{
		ClearCurMount();
		mCandidateMultiMount = true;
		mRideOnInSight = insight;
		SetUseGroundNormal(false);
	}

	public void GetOffMountController()
	{
		LeaderRemoveBind();
		ClearCurMount();
		if (MountID != 0)
		{
			MountID = 0u;
			mCandidateMountID = 0u;
			SetUseGroundNormal(false);
			SetPos(GetPos());
			PlayStandAction();
		}
	}

	public void RideMountController(uint tid, bool insight = false)
	{
		ClearCurMount();
		MountID = tid;
		mCandidateMountID = tid;
		mRideOnInSight = insight;
		SetUseGroundNormal(false);
	}

	public void SetServant(uint shapeid)
	{
		if (shapeid == 0 && Servant != null)
		{
			Servant.Release();
			Servant = null;
		}
		mCandServantShapeID = shapeid;
		mServServantShapeID = shapeid;
	}

	public uint GetServServantShapeID()
	{
		return mServServantShapeID;
	}

	public void SetFollowing(uint confid)
	{
		if (confid == 0)
		{
			if (Following != null)
			{
				Following.Release();
				Following = null;
			}
			return;
		}
		if (Following != null && (Following.DataConf == null || Following.DataConf.id != confid))
		{
			Following.Release();
			Following = null;
		}
		if (Following == null)
		{
			Following = new UEFollowing();
		}
		Following.SetFollowing(confid, this);
	}

	public void SetWing(uint wingID, BODY_TRANSFORM_CONFIG transinfo)
	{
		WingID = wingID;
		uint num = 0u;
		num = ((transinfo == null || transinfo.transform_type != 0 || transinfo.wing_id == 0) ? WingID : transinfo.wing_id);
		if (num == 0)
		{
			if (WingEntity != null && PlayerEntity != null)
			{
				PlayerEntity.DettachEntityHanger("Wing");
				UEEngineRoot.Scene.DelEntity(WingEntity);
				WingEntity = null;
			}
			CurShowWingID = 0u;
		}
		else if (num != CurShowWingID)
		{
			CurShowWingID = num;
			if (WingEntity != null && PlayerEntity != null)
			{
				PlayerEntity.DettachEntityHanger("Wing");
				UEEngineRoot.Scene.DelEntity(WingEntity);
				WingEntity = null;
			}
			mCandidateWingID = CurShowWingID;
		}
	}

	private void GetWeaponEffectTexCallBackL(string resName, object res)
	{
		if (res != null)
		{
			weaponEffectTexL = res as Texture;
		}
	}

	private void GetWeaponEffectTexCallBackR(string resName, object res)
	{
		if (res != null)
		{
			weaponEffectTexR = res as Texture;
		}
	}

	private void GetWeaponDistortTexCallBackL(string resName, object res)
	{
		if (res != null)
		{
			weaponDistortTexL = res as Texture;
		}
	}

	private void GetWeaponDistortTexCallBackR(string resName, object res)
	{
		if (res != null)
		{
			weaponDistortTexR = res as Texture;
		}
	}

	private bool IsWeaponEnhanceTexResReady()
	{
		bool flag = false;
		bool flag2 = false;
		if (string.IsNullOrEmpty(weaponEffectTexResNameL) || weaponEffectTexResNameL.Equals("Texture&TexForWeapon&"))
		{
			flag = true;
		}
		else if (weaponEffectTexL != null)
		{
			flag = true;
		}
		if (string.IsNullOrEmpty(weaponDistortTexResNameL) || weaponDistortTexResNameL.Equals("Texture&TexForWeapon&"))
		{
			flag2 = true;
		}
		else if (weaponDistortTexL != null)
		{
			flag2 = true;
		}
		return flag && flag2;
	}

	public override bool CanSelect()
	{
		return !DoHaveState(17179869184uL);
	}

	public int GetReputaionByIndex(UEHostDef.ReputationIndex index)
	{
		return Reputation[(int)index];
	}

	public void SetLeague(UELeague league)
	{
		mLeague = league;
	}

	public long GetLeagueID()
	{
		return (GetLeague() == null) ? 0 : GetLeague().GetId();
	}

	public UELeague GetLeague()
	{
		return mLeague;
	}

	public virtual void StartHug(long hug, long hugged)
	{
		mCandBindMode = ((CID == hug) ? BIND_MODE.BIND_HUG : BIND_MODE.BIND_HUGGED);
		mCandBindBuddyID = ((CID != hug) ? hug : hugged);
	}

	public virtual void StopHug()
	{
		if (BindMode == BIND_MODE.BIND_HUG)
		{
			BindBuddy(0L);
			BindMode = BIND_MODE.BIND_NONE;
		}
		else if (BindMode == BIND_MODE.BIND_HUGGED)
		{
			BindMode = BIND_MODE.BIND_HUGGED_DETEACH;
		}
		BindBuddyID = 0L;
		mCandBindBuddyID = 0L;
		mCandBindMode = BIND_MODE.BIND_NONE;
	}

	public bool BindBuddy(long idbuddy)
	{
		if (PlayerEntity == null || !PlayerEntity.IsLoaded())
		{
			return false;
		}
		if (idbuddy <= 0)
		{
			if (BindMode == BIND_MODE.BIND_HUG)
			{
				PlayerEntity.StopAllMaterialChanges();
				PlayerEntity.DettachEntityHanger("Hug");
				UEPlayer uEPlayer = ((PlayerMan == null) ? null : PlayerMan.GetPlayer(BindBuddyID));
				if (uEPlayer != null)
				{
					uEPlayer.BindBuddy(0L);
					if (uEPlayer.IsHostPlayer())
					{
						uEPlayer.SetPos(GetServerPos());
					}
				}
			}
			else if (BindMode == BIND_MODE.BIND_HUGGED || BindMode == BIND_MODE.BIND_HUGGED_DETEACH)
			{
				PlayerEntity.Parent = base.ObjTransform;
				UpdateShowEntity();
				StopLayerAction(UEACTIONLAYER.MOVE_LAYER);
			}
			BindMode = BIND_MODE.BIND_NONE;
			BindBuddyID = 0L;
			PlayStandAction();
			if (IsHostPlayer() && BindMode != BIND_MODE.BIND_NONE)
			{
				UERobot robot = UEGlobal.GetRobot();
				if (robot != null)
				{
					robot.SetRun(false);
				}
			}
			return true;
		}
		if (mCandBindMode != BIND_MODE.BIND_HUG)
		{
			return true;
		}
		UEPlayer uEPlayer2 = ((PlayerMan == null) ? null : PlayerMan.GetPlayer(idbuddy));
		if (uEPlayer2 == null || uEPlayer2.PlayerEntity == null || !uEPlayer2.PlayerEntity.IsLoaded())
		{
			return false;
		}
		SetDestObjScale(1f, 0u);
		PlayerEntity.AddEntityAttacher("Hug", uEPlayer2.PlayerEntity, "HH_Bind", "CC_Bind");
		BindMode = BIND_MODE.BIND_HUG;
		BindBuddyID = idbuddy;
		uEPlayer2.BindMode = BIND_MODE.BIND_HUGGED;
		uEPlayer2.BindBuddyID = CID;
		uEPlayer2.SetPos(GetPos());
		uEPlayer2.SetDestObjScale(1f, 0u);
		PlayStandAction();
		return true;
	}

	public void SetServerEffectLv(int serverEffectLv)
	{
		ServerEffectLvl = serverEffectLv;
		ShowWeaponEffect(ChangedShapeConf);
		DlgFlash dialog = UEGlobal.GetUIMan().GetDialog<DlgFlash>();
		if (dialog != null)
		{
			dialog.UpdateScrollCellState();
			dialog.RefreshUI();
		}
	}

	public override bool IsHide()
	{
		return base.IsHide();
	}

	public virtual void ClearTeam()
	{
		Team = null;
		UpdateHeadTeamFlag();
	}

	private void RefreshBuffVisual()
	{
		if (BuffVisualStates.Count > 0)
		{
			List<byte> newBuffVisualStates = new List<byte>(BuffVisualStates);
			SetNewBuffVisualStates(new List<byte>());
			SetNewBuffVisualStates(newBuffVisualStates);
		}
		UpdateShowControlBuff(mLstBuffInfo);
	}

	public void UpdateHeadTeamFlag()
	{
		if (!(HeadDlgMan != null))
		{
			return;
		}
		UEHeadDlgName uEHeadDlgName = HeadDlgMan.Get3DTextInstance(UEHeadDlgMan.HeadDlgType.Name) as UEHeadDlgName;
		if (uEHeadDlgName == null)
		{
			return;
		}
		if (Team == null)
		{
			if (mTeamMemberFlag != null)
			{
				uEHeadDlgName.DeleteHeadSp(mTeamMemberFlag);
			}
			if (mTeamLeaderFlag != null)
			{
				uEHeadDlgName.DeleteHeadSp(mTeamLeaderFlag);
			}
		}
		else if (Team.GetLeaderId() == CID)
		{
			if (mTeamMemberFlag != null)
			{
				uEHeadDlgName.DeleteHeadSp(mTeamMemberFlag);
			}
			if (mTeamLeaderFlag == null)
			{
				mTeamLeaderFlag = uEHeadDlgName.AddHeadSP("map_teammaster_ico");
			}
		}
		else
		{
			if (mTeamMemberFlag == null)
			{
				mTeamMemberFlag = uEHeadDlgName.AddHeadSP("map_teamer_ico");
			}
			if (mTeamLeaderFlag != null)
			{
				uEHeadDlgName.DeleteHeadSp(mTeamLeaderFlag);
			}
		}
	}

	protected override void CreateTextMan(Transform nametrans)
	{
		base.CreateTextMan(nametrans);
		UpdateHeadTeamFlag();
	}

	public bool IsTransparent()
	{
		if (BuffVisualStates != null)
		{
			for (int i = 0; i < BuffVisualStates.Count; i++)
			{
				UEBuffVisual buffVisualById = UEBuffVisualConfig.GetBuffVisualById(BuffVisualStates[i]);
				if (buffVisualById != null && buffVisualById.shaderType == BuffVisualShaderType.TRANSPARENT)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsMeetProfMask(uint prof_mask)
	{
		return (prof_mask & (1 << Profession)) != 0;
	}

	protected void TickHeadTeamFlag()
	{
		if (HeadDlgMan == null)
		{
			mIsUpdateHeadTeam = false;
		}
		else if (!mIsUpdateHeadTeam)
		{
			mIsUpdateHeadTeam = true;
			UpdateHeadTeamFlag();
		}
	}

	public void PopDuelSpeakInfo(DUEL_SPEAK_TYPE type, string targetname = "")
	{
		string str = string.Empty;
		switch (type)
		{
		case DUEL_SPEAK_TYPE.DUEL_REQUEST:
		{
			string str2 = string.Format("DUEL_REQUEST_SPEAK_PROF_{0}", Profession);
			str = string.Format(UEGlobal.GetString(str2), targetname);
			break;
		}
		case DUEL_SPEAK_TYPE.DUEL_ACCEPT:
		{
			string str2 = string.Format("DUEL_ACCEPT_SPEAK_PROF_{0}", Profession);
			str = string.Format(UEGlobal.GetString(str2), targetname);
			break;
		}
		case DUEL_SPEAK_TYPE.DUEL_WIN:
		{
			string str2 = string.Format("DUEL_WIN_SPEAK_PROF_{0}", Profession);
			str = string.Format(UEGlobal.GetString(str2), targetname);
			break;
		}
		case DUEL_SPEAK_TYPE.DUEL_LOSE:
		{
			string str2 = string.Format("DUEL_LOSE_SPEAK_PROF_{0}", Profession);
			str = UEGlobal.GetString(str2);
			break;
		}
		case DUEL_SPEAK_TYPE.DUEL_DRAW:
		{
			string str2 = string.Format("DUEL_DRAW_SPEAK_PROF_{0}", Profession);
			str = UEGlobal.GetString(str2);
			break;
		}
		}
		PopInfo(str);
	}

	protected virtual void OnPlayerLeagueCasteChanged()
	{
	}

	public int GetOfflineRobotMinute()
	{
		return GetReputaionByIndex(UEHostDef.ReputationIndex.PLAYER_REPU_OFFLINE_ROBOT);
	}

	public bool ShowDetailTarget()
	{
		if (ChangedShapeConf != null)
		{
			return ChangedShapeConf.is_detail_target == 1;
		}
		return true;
	}

	public void ShowHead(bool show)
	{
		if (!show)
		{
			UEHeadDlgManPool.GetInstance().ReleaseObjHeadRef(this);
			ReleaseHeadDlgMan();
		}
		else if (PlayerEntity != null)
		{
			Transform modelTransform = PlayerEntity.GetModelTransform("NAME");
			CreateTextMan(modelTransform);
		}
	}
}
