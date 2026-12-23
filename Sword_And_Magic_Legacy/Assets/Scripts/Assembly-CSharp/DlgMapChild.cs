using System.Collections.Generic;
using GNET.Rpcdata;
using UEPlatform;
using UnityEngine;

public class DlgMapChild : DlgChild
{
	public class PathPoint
	{
		public GameObject Obj;

		public Vector3 Postion;

		public int PathIndex;
	}

	public GameObject Occupation_Node;

	public GameObject _worldMapContainer;

	public GameObject _mapContainer;

	public UITexture _worldMapTexture;

	public UITexture _mapTexture;

	public DlgButton _mapTextureBtn;

	public GameObject _mapPointRoot;

	public GameObject _worldMapPointRoot;

	public DlgMapPoint _pointInstance;

	public DlgMapPoint _playerPointInstance;

	public DlgMapSceneInstance _sceneInstance;

	public GameObject _pathInstance;

	public GameObject _targetInstance;

	public GameObject _mapCheck;

	public GameObject _worldCheck;

	public DlgMap.POINT_TYPE SelectType = DlgMap.POINT_TYPE.HOST;

	public long SelectId;

	public bool isShowWorld;

	public List<DlgMap.MapOption> EnemyInfo;

	public UISprite saveArea;

	private UEMapInfo mapInfo;

	private List<DlgMapPoint> mEnemyList = new List<DlgMapPoint>();

	private List<DlgMapPoint> mTeamList = new List<DlgMapPoint>();

	private List<DlgMapPoint> mConfigList = new List<DlgMapPoint>();

	private List<DlgMapPoint> mFactionList = new List<DlgMapPoint>();

	private List<DlgMapPoint> mSpecialList = new List<DlgMapPoint>();

	private List<DlgMapSceneInstance> mMapSceneList = new List<DlgMapSceneInstance>();

	private DlgMapPoint mHostPoint;

	public GameObject _homeMapPointRoot;

	public GameObject _homeCheck;

	private List<DlgMapSceneInstance> mHomeSceneList = new List<DlgMapSceneInstance>();

	private int selectedMapType;

	private bool isInHomeMap;

	private Vector3 homeMapPosition;

	private Vector3 worldMapPosition;

	private List<Vector3> mPathPostionList;

	private Dictionary<int, List<Vector3>> mPathPointPos;

	private List<PathPoint> pathsGameObjectList = new List<PathPoint>();

	private Dictionary<int, GameObject> PosGO = new Dictionary<int, GameObject>();

	private Vector3 mfirstpath = new Vector3(float.MinValue, float.MinValue, float.MinValue);

	private string mMapImgBase = "Interface&Atlas&Textures&Texture_Map&";

	private string mMapImgPath;

	private Vector2 mMapPosInWorld;

	private TweenPosition mMapPosTween;

	private TweenPosition mWorldPosTween;

	private TweenScale mMapScaleTween;

	private TweenScale mWorldScaleTween;

	private TweenAlpha mMapAlphaTween;

	private TweenAlpha mWorldAlphaTween;

	private bool isShowFactionPlayer;

	private float mScale;

	private GameObject mSceneInstance;

	private UECounter Counter;

	public void InitInfo()
	{
		if (UEGlobal.IsServerCentral() && UEGlobal.GetDungeon() != null && (UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE || UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR))
		{
			isShowFactionPlayer = true;
		}
		_mapTextureBtn.SetOnClickCallback(OnClickMap);
		if (Platform.UseDebugSet)
		{
			_mapTextureBtn.SetOnLongPressCallback(OnLongPressMap);
		}
		_pointInstance.gameObject.SetActive(false);
		_pathInstance.SetActive(false);
		_sceneInstance.gameObject.SetActive(false);
		_targetInstance.gameObject.SetActive(false);
		_playerPointInstance.gameObject.SetActive(false);
		mMapPosTween = _mapContainer.GetComponent<TweenPosition>();
		mMapScaleTween = _mapContainer.GetComponent<TweenScale>();
		mMapAlphaTween = _mapContainer.GetComponent<TweenAlpha>();
		mWorldPosTween = _worldMapContainer.GetComponent<TweenPosition>();
		mWorldScaleTween = _worldMapContainer.GetComponent<TweenScale>();
		mWorldAlphaTween = _worldMapContainer.GetComponent<TweenAlpha>();
		mMapPosTween.AddOnFinished(ShowTweenFinish);
		Counter = new UECounter();
		Counter.period = 1000u;
		Counter.pause = false;
		isShowWorld = false;
		_worldMapContainer.SetActive(false);
		_mapContainer.SetActive(true);
		int instanceID = UEGlobal.GetGameRun().GameWorld.InstanceID;
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(instanceID));
		if (instanceInfo == null || instanceInfo.mapPath == null)
		{
			return;
		}
		mMapImgPath = mMapImgBase + instanceInfo.mapPath;
		UEGlobal.GetUIAsset(mMapImgPath, MapTextureLoaded);
		UEGlobal.GetUIAsset("Interface&Atlas&Textures&Texture_Map&world", WorldTextureLoaded);
		mMapPosInWorld = instanceInfo.mapPos;
		mScale = instanceInfo.mapScale;
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		int num = int.MinValue;
		isInHomeMap = false;
		homeMapPosition = new Vector3(0f, 0f, 0f);
		worldMapPosition = new Vector3(0f, 0f, 0f);
		bool flag = false;
		if (homelandMan != null && homelandMan.IsHostHaveHome())
		{
			UEHomeLandMan.HostHouseInfo hostHomeInfo = homelandMan.GetHostHomeInfo();
			if (hostHomeInfo != null && UEGlobal.GetGameRun().GameWorld.InstanceID == hostHomeInfo.world_id)
			{
				num = hostHomeInfo.tid;
				flag = true;
			}
		}
		mConfigList.Clear();
		for (int i = 0; i < instanceInfo.mapPointList.Count; i++)
		{
			DlgMapPoint dlgMapPoint = GetDlgMapPoint();
			dlgMapPoint.transform.parent = _mapPointRoot.transform;
			dlgMapPoint.isFill = true;
			dlgMapPoint.transform.localPosition = mapInfo.GetMapLocalPosByWorldPos(instanceInfo.mapPointList[i].pos);
			dlgMapPoint.SetName(instanceInfo.mapPointList[i].name);
			dlgMapPoint.SetSpriteName(instanceInfo.mapPointList[i].imgPath);
			dlgMapPoint.SetWorldPos(instanceInfo.mapPointList[i].pos);
			dlgMapPoint.roleId = instanceInfo.mapPointList[i].id;
			if (flag && instanceInfo.mapPointList[i].homeTid == num)
			{
				dlgMapPoint.SetName(UEGlobal.GetString("HOME_HOSTHOUSE"));
				if (dlgMapPoint._nameLabel != null)
				{
					dlgMapPoint._nameLabel.gameObject.SetActive(true);
				}
				dlgMapPoint._pointSp.color = new Color(255f, 195f, 0f);
			}
			mConfigList.Add(dlgMapPoint);
		}
		GameObject gameObject = UEMonoTools.CreateChild(_mapPointRoot, _playerPointInstance.gameObject);
		if (gameObject != null)
		{
			gameObject.SetActive(true);
			mHostPoint = gameObject.GetComponent<DlgMapPoint>();
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (mHostPoint != null && hostPlayer != null)
			{
				mHostPoint.transform.parent = _mapPointRoot.transform;
				mHostPoint.roleId = UEGlobal.GetHostPlayerID();
				mHostPoint.isFill = true;
				mHostPoint.SetName(UEGlobal.GetHostPlayerName());
				mHostPoint.SetWorldPos(hostPlayer.GetPos());
			}
		}
		List<int> list = new List<int>();
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null && clientSpecialConf.homeLandInstanceIds != null)
		{
			list.AddRange(clientSpecialConf.homeLandInstanceIds);
		}
		Dictionary<int, InstanceInfo>.Enumerator enumerator = insanceConf._instanceContainer.GetEnumerator();
		if (_homeCheck != null)
		{
			_homeCheck.gameObject.SetActive(false);
		}
		if (_worldCheck.gameObject.activeSelf)
		{
			_worldCheck.gameObject.SetActive(false);
		}
		while (enumerator.MoveNext())
		{
			InstanceInfo value = enumerator.Current.Value;
			if (UEPlayerUtil.IsDungeonInstanceId(value.InstID) || value.mapPath == null)
			{
				continue;
			}
			if (list.Contains(value.InstID))
			{
				mSceneInstance = UEMonoTools.CreateChild(_homeMapPointRoot, _sceneInstance.gameObject);
				mSceneInstance.name = "Map_" + value.InstID;
				mSceneInstance.SetActive(true);
				DlgMapSceneInstance component = mSceneInstance.GetComponent<DlgMapSceneInstance>();
				if (component != null)
				{
					component.transform.parent = _homeMapPointRoot.transform;
					component.SetName(value.Name);
					component.SceneId = value.InstID;
					component.NeedLv = value.needLv;
					mSceneInstance.transform.localPosition = new Vector3(value.mapPos.x, value.mapPos.y, 0f);
				}
				if (value.transPointList.Count > 0)
				{
					component.TransPostion = value.transPointList[0].pos;
				}
				if (component.SceneId == UEGlobal.GetGameRun().GameWorld.InstanceID)
				{
					isInHomeMap = true;
					homeMapPosition = mSceneInstance.transform.localPosition;
					if (_homeCheck != null)
					{
						_homeCheck.transform.localPosition = homeMapPosition;
					}
					if (_homeCheck != null)
					{
						_homeCheck.gameObject.SetActive(true);
					}
				}
				component.Init();
				mHomeSceneList.Add(component);
			}
			else
			{
				if (!value.IsShowInMap)
				{
					continue;
				}
				mSceneInstance = UEMonoTools.CreateChild(_worldMapPointRoot, _sceneInstance.gameObject);
				mSceneInstance.name = "Map_" + value.InstID;
				mSceneInstance.SetActive(true);
				DlgMapSceneInstance component2 = mSceneInstance.GetComponent<DlgMapSceneInstance>();
				component2.transform.parent = _worldMapPointRoot.transform;
				component2.SetName(value.Name);
				component2.SceneId = value.InstID;
				component2.NeedLv = value.needLv;
				mSceneInstance.transform.localPosition = new Vector3(value.mapPos.x, value.mapPos.y, 0f);
				if (value.transPointList.Count > 0)
				{
					component2.TransPostion = value.transPointList[0].pos;
				}
				if (component2.SceneId == UEGlobal.GetGameRun().GameWorld.InstanceID)
				{
					worldMapPosition = mSceneInstance.transform.localPosition;
					isInHomeMap = false;
					_worldCheck.transform.localPosition = mSceneInstance.transform.localPosition;
					if (!_worldCheck.gameObject.activeSelf)
					{
						_worldCheck.gameObject.SetActive(true);
					}
				}
				component2.Init();
				mMapSceneList.Add(component2);
			}
		}
		if (saveArea != null)
		{
			saveArea.active = false;
		}
		selectedMapType = 0;
		if (_homeMapPointRoot != null)
		{
			_homeMapPointRoot.SetActive(false);
		}
		isShowWorld = false;
		_worldMapContainer.SetActive(false);
		_mapContainer.SetActive(true);
		Counter.Reset(true);
	}

	public void SetScale(Vector3 LD, Vector3 RU, Vector3 LU, float width, float height)
	{
		if (mapInfo == null)
		{
			mapInfo = new UEMapInfo();
		}
		mapInfo.init(LD, RU, LU, width, height);
	}

	public void RefeshSaveArea()
	{
		if (!(saveArea != null) || UEGlobal.GetChaorsWarMan() == null || UEGlobal.GetChaorsWarMan().mUIChaosWar == null)
		{
			return;
		}
		if ((UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR && UEGlobal.GetChaorsWarMan().showSaveArenaMap) || UEGlobal.GetChaorsWarMan().CmdMapShowSaveArean)
		{
			saveArea.active = true;
		}
		else
		{
			saveArea.active = false;
		}
		saveArea.transform.localPosition = mapInfo.GetMapLocalPosByWorldPos(UEGlobal.GetChaorsWarMan().mUIChaosWar.worldCenter);
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun == null || gameRun.GameWorld == null)
		{
			return;
		}
		int instanceID = gameRun.GameWorld.InstanceID;
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		if (insanceConf != null)
		{
			int num = 0;
			int num2 = 0;
			InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(instanceID));
			if (instanceInfo.isMapLengthXAxis())
			{
				num = (int)UEGlobal.GetChaorsWarMan().mUIChaosWar.length;
				num2 = (int)UEGlobal.GetChaorsWarMan().mUIChaosWar.width;
			}
			else
			{
				num = (int)UEGlobal.GetChaorsWarMan().mUIChaosWar.width;
				num2 = (int)UEGlobal.GetChaorsWarMan().mUIChaosWar.length;
			}
			saveArea.SetDimensions(num, num2);
		}
	}

	public void RefreshTeam()
	{
		for (int i = 0; i < mTeamList.Count; i++)
		{
			mTeamList[i].Clear();
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.Team == null)
		{
			return;
		}
		int num = 0;
		for (int j = 0; j < hostPlayer.Team.memberList.Count; j++)
		{
			TeamMember teamMember = hostPlayer.Team.memberList[j];
			if (teamMember.roleid != hostPlayer.CID && hostPlayer.Team.MemberShowInMap(teamMember.roleid))
			{
				DlgMapPoint dlgMapPoint;
				if (num < mTeamList.Count)
				{
					dlgMapPoint = mTeamList[num];
				}
				else
				{
					dlgMapPoint = GetDlgMapPoint();
					mTeamList.Add(dlgMapPoint);
				}
				num++;
				dlgMapPoint.isFill = true;
				dlgMapPoint.roleId = teamMember.roleid;
				dlgMapPoint.SetName(teamMember.name.getString("UNICODE"));
				dlgMapPoint.gameObject.SetActive(true);
				Vector3 pos;
				UEElsePlayer.ELSEPLAYER_TEAMSTATE state;
				hostPlayer.Team.GetTeamMemberPosInfo(teamMember.roleid, out pos, out state);
				if (state == UEElsePlayer.ELSEPLAYER_TEAMSTATE.INTEAM_STATE_LEADER)
				{
					dlgMapPoint.SetSpriteName("map_teammaster_ico");
				}
				else
				{
					dlgMapPoint.SetSpriteName("map_teamer_ico");
				}
				dlgMapPoint.transform.localPosition = mapInfo.GetPlayerMapPos(pos);
				dlgMapPoint.SetWorldPos(pos);
			}
		}
	}

	public void RefreshFaction()
	{
		for (int i = 0; i < mFactionList.Count; i++)
		{
			mFactionList[i].Clear();
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || UEGlobal.GetPlayerMan() == null)
		{
			return;
		}
		Dictionary<long, UEElsePlayer> playerDict = UEGlobal.GetPlayerMan().GetPlayerDict();
		Dictionary<long, UEElsePlayer>.Enumerator enumerator = playerDict.GetEnumerator();
		int num = 0;
		while (enumerator.MoveNext())
		{
			UEElsePlayer value = enumerator.Current.Value;
			if ((value.CampMask & UEGlobal.GetHostPlayer().EnemyCampMask) == 0)
			{
				DlgMapPoint dlgMapPoint;
				if (num < mFactionList.Count)
				{
					dlgMapPoint = mFactionList[num];
				}
				else
				{
					dlgMapPoint = GetDlgMapPoint();
					mFactionList.Add(dlgMapPoint);
				}
				num++;
				dlgMapPoint.isFill = true;
				dlgMapPoint.roleId = value.CID;
				dlgMapPoint.SetName(value.Name);
				dlgMapPoint.gameObject.SetActive(true);
				if (value.ChangedShapeConf != null && value.ChangedShapeConf.id == 6983)
				{
					dlgMapPoint.SetSpriteName("battle_ZhanChe_Ico");
				}
				else
				{
					dlgMapPoint.SetSpriteName("map_teamer_ico");
				}
				dlgMapPoint.transform.localPosition = mapInfo.GetPlayerMapPos(value.GetPos());
				dlgMapPoint.SetWorldPos(value.GetPos());
			}
		}
	}

	public void RefreshEnemy()
	{
		if (EnemyInfo == null)
		{
			return;
		}
		for (int i = 0; i < mEnemyList.Count; i++)
		{
			mEnemyList[i].Clear();
		}
		for (int j = 0; j < EnemyInfo.Count; j++)
		{
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(EnemyInfo[j].roleId);
			if (elsePlayer != null)
			{
				DlgMapPoint dlgMapPoint;
				if (j < mEnemyList.Count)
				{
					dlgMapPoint = mEnemyList[j];
				}
				else
				{
					dlgMapPoint = GetDlgMapPoint();
					mEnemyList.Add(dlgMapPoint);
				}
				dlgMapPoint.SetName(EnemyInfo[j].name);
				dlgMapPoint.isFill = true;
				dlgMapPoint.SetSpriteName("map_enemy_ico");
				dlgMapPoint.roleId = EnemyInfo[j].roleId;
				dlgMapPoint.transform.localPosition = mapInfo.GetPlayerMapPos(elsePlayer.GetPos());
				dlgMapPoint.gameObject.SetActive(true);
			}
		}
	}

	public void CheckConfigPoint(long ptid)
	{
		for (int i = 0; i < mConfigList.Count; i++)
		{
			if (mConfigList[i].roleId == ptid)
			{
				FindPath(mConfigList[i].GetWorldPos());
				_mapCheck.transform.localPosition = mConfigList[i].transform.localPosition;
				SelectType = DlgMap.POINT_TYPE.CONFIG;
			}
		}
	}

	public void CheckSpecialPoint(long ptid, DlgMap.POINT_TYPE sType)
	{
		for (int i = 0; i < mSpecialList.Count; i++)
		{
			if (mSpecialList[i].roleId == ptid)
			{
				SelectType = sType;
				if (SelectType == DlgMap.POINT_TYPE.SPECIAL_PATH)
				{
					FindPath(mSpecialList[i].GetWorldPos());
				}
				_mapCheck.transform.localPosition = mSpecialList[i].transform.localPosition;
				break;
			}
		}
	}

	public void CheckEnemyPoint(long roleId)
	{
		SelectType = DlgMap.POINT_TYPE.ENEMY;
		SelectId = roleId;
	}

	public void CheckTeamPoint(long roleId)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		UETeamMan.MEMBERSTATE teamMemberStatu = hostPlayer.Team.GetTeamMemberStatu(roleId);
		if (teamMemberStatu != UETeamMan.MEMBERSTATE.OFF_LINE && teamMemberStatu != UETeamMan.MEMBERSTATE.OHTER_LINE && teamMemberStatu != UETeamMan.MEMBERSTATE.IN_DUNGEON)
		{
			int teamMembeMapId = hostPlayer.Team.GetTeamMembeMapId(roleId);
			if (teamMembeMapId == UEGlobal.GetGameRun().GameWorld.InstanceID)
			{
				SelectType = DlgMap.POINT_TYPE.TEAM;
				SelectId = roleId;
			}
		}
	}

	public void CheckTeamInWorld(long roleId)
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || hostPlayer.Team == null)
		{
			return;
		}
		int teamMembeMapId = hostPlayer.Team.GetTeamMembeMapId(roleId);
		if (_worldCheck != null)
		{
			_worldCheck.gameObject.SetActive(false);
		}
		if (_homeCheck != null)
		{
			_homeCheck.gameObject.SetActive(false);
		}
		for (int i = 0; i < mMapSceneList.Count; i++)
		{
			if (mMapSceneList[i].SceneId == teamMembeMapId)
			{
				_worldCheck.transform.localPosition = mMapSceneList[i].transform.localPosition;
				_worldCheck.gameObject.SetActive(true);
				break;
			}
		}
		for (int j = 0; j < mHomeSceneList.Count; j++)
		{
			if (mHomeSceneList[j].SceneId == teamMembeMapId)
			{
				_homeCheck.transform.localPosition = mHomeSceneList[j].transform.localPosition;
				_homeCheck.SetActive(true);
				break;
			}
		}
	}

	private DlgMapPoint GetDlgMapPoint()
	{
		GameObject gameObject = UEMonoTools.CreateChild(_mapPointRoot, _pointInstance.gameObject);
		if (gameObject != null)
		{
			gameObject.SetActive(true);
			DlgMapPoint component = gameObject.GetComponent<DlgMapPoint>();
			gameObject.transform.parent = _mapPointRoot.transform;
			return component;
		}
		return null;
	}

	protected override void Tick()
	{
		base.Tick();
		if (mHostPoint == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		Vector3 pos = hostPlayer.GetPos();
		mHostPoint.transform.localPosition = mapInfo.GetPlayerMapPos(pos);
		float faceAngle = mapInfo.GetFaceAngle(hostPlayer.ObjTransform.forward);
		mHostPoint._pointSp.transform.eulerAngles = new Vector3(0f, 0f, faceAngle);
		if (Counter.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			if (isShowFactionPlayer)
			{
				RefreshFaction();
			}
			RefeshSaveArea();
			RefreshTeam();
			RefreshEnemy();
			Counter.Reset();
		}
		if (hostPlayer.IsAutoMoving() && UEGlobal.GetAutoMoveAgent() != null)
		{
			List<Vector3> currentMapRoute = UEGlobal.GetAutoMoveAgent().GetCurrentMapRoute();
			if (currentMapRoute.Count > 0 && !currentMapRoute[0].Equals(mfirstpath))
			{
				DrawLine();
			}
			else if (hostPlayer.FSM.AutoMove.Path < currentMapRoute.Count)
			{
				Vector3 mapLocalPosByWorldPos = mapInfo.GetMapLocalPosByWorldPos(currentMapRoute[hostPlayer.FSM.AutoMove.Path]);
				Vector3 mapLocalPosByWorldPos2 = mapInfo.GetMapLocalPosByWorldPos(hostPlayer.GetPos());
				Vector3 vector = mapLocalPosByWorldPos - mapLocalPosByWorldPos2;
				for (int i = 0; i < pathsGameObjectList.Count; i++)
				{
					if (!pathsGameObjectList[i].Obj.activeSelf)
					{
						continue;
					}
					if (pathsGameObjectList[i].PathIndex < hostPlayer.FSM.AutoMove.Path)
					{
						pathsGameObjectList[i].Obj.SetActive(false);
					}
					else if (pathsGameObjectList[i].PathIndex == hostPlayer.FSM.AutoMove.Path)
					{
						Vector3 vector2 = pathsGameObjectList[i].Obj.transform.localPosition - mapLocalPosByWorldPos2;
						if (pathsGameObjectList[i].Obj.activeSelf && (vector2.x * vector.x < 0f || vector2.y * vector.y < 0f))
						{
							pathsGameObjectList[i].Obj.SetActive(false);
						}
					}
				}
			}
		}
		else
		{
			mfirstpath.x = float.MinValue;
			mfirstpath.y = float.MinValue;
			mfirstpath.z = float.MinValue;
			for (int j = 0; j < pathsGameObjectList.Count; j++)
			{
				pathsGameObjectList[j].Obj.SetActive(false);
			}
			_targetInstance.SetActive(false);
			if (SelectType == DlgMap.POINT_TYPE.TARGET)
			{
				SelectType = DlgMap.POINT_TYPE.HOST;
			}
		}
		switch (SelectType)
		{
		case DlgMap.POINT_TYPE.HOST:
		case DlgMap.POINT_TYPE.SPECIAL:
			_mapCheck.transform.localPosition = mHostPoint.transform.localPosition;
			break;
		case DlgMap.POINT_TYPE.CONFIG:
		case DlgMap.POINT_TYPE.SPECIAL_PATH:
		case DlgMap.POINT_TYPE.TARGET:
			if (hostPlayer.IsAutoMoving())
			{
				_mapCheck.transform.localPosition = _targetInstance.transform.localPosition;
				break;
			}
			SelectType = DlgMap.POINT_TYPE.HOST;
			_mapCheck.transform.localPosition = mHostPoint.transform.localPosition;
			break;
		case DlgMap.POINT_TYPE.ENEMY:
		{
			bool flag2 = false;
			for (int l = 0; l < mEnemyList.Count; l++)
			{
				if (mEnemyList[l].roleId == SelectId)
				{
					flag2 = true;
					_mapCheck.transform.localPosition = mEnemyList[l].transform.localPosition;
				}
			}
			if (!flag2)
			{
				SelectType = DlgMap.POINT_TYPE.HOST;
				_mapCheck.transform.localPosition = mHostPoint.transform.localPosition;
			}
			break;
		}
		case DlgMap.POINT_TYPE.TEAM:
		{
			bool flag = false;
			for (int k = 0; k < mTeamList.Count; k++)
			{
				if (mTeamList[k].roleId == SelectId)
				{
					flag = true;
					_mapCheck.transform.localPosition = mTeamList[k].transform.localPosition;
				}
			}
			if (!flag)
			{
				SelectType = DlgMap.POINT_TYPE.HOST;
				_mapCheck.transform.localPosition = mHostPoint.transform.localPosition;
			}
			break;
		}
		}
	}

	private void DrawLine()
	{
		if (UEGlobal.GetAutoMoveAgent() == null)
		{
			return;
		}
		List<Vector3> currentMapRoute = UEGlobal.GetAutoMoveAgent().GetCurrentMapRoute();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		for (int i = 0; i < pathsGameObjectList.Count; i++)
		{
			pathsGameObjectList[i].Obj.SetActive(false);
		}
		mfirstpath = currentMapRoute[0];
		mPathPointPos = mapInfo.GetPointVectors(hostPlayer.FSM.AutoMove.Path, hostPlayer.GetPos(), currentMapRoute);
		if (mPathPointPos != null)
		{
			Dictionary<int, List<Vector3>>.Enumerator enumerator = mPathPointPos.GetEnumerator();
			while (enumerator.MoveNext())
			{
				for (int j = 0; j < enumerator.Current.Value.Count; j++)
				{
					PathPoint pointSp = GetPointSp();
					pointSp.Obj.transform.localPosition = enumerator.Current.Value[j];
					pointSp.PathIndex = enumerator.Current.Key;
				}
			}
		}
		_targetInstance.SetActive(true);
		_targetInstance.transform.localPosition = mapInfo.GetMapLocalPosByWorldPos(currentMapRoute[currentMapRoute.Count - 1]);
	}

	private void OnClickMap()
	{
		if (mapInfo != null)
		{
			SelectType = DlgMap.POINT_TYPE.TARGET;
			Vector3 clickLocalPos = UEMapInfo.GetClickLocalPos(_mapTexture.transform);
			Vector3 worldPosByMapLocal = mapInfo.GetWorldPosByMapLocal(new Vector3(clickLocalPos.x, clickLocalPos.y, 0f));
			FindPath(worldPosByMapLocal);
		}
	}

	private void OnLongPressMap()
	{
		if (Platform.UseDebugSet)
		{
			Vector3 clickLocalPos = UEMapInfo.GetClickLocalPos(_mapTexture.transform);
			Vector3 worldPosByMapLocal = mapInfo.GetWorldPosByMapLocal(clickLocalPos);
			ConsoleCommand consoleCmdInfo = UEDebugCmd.instance.GetConsoleCmdInfo("trans");
			if (consoleCmdInfo != null && consoleCmdInfo.handler != null)
			{
				string[] args = new string[3]
				{
					UEGlobal.GetGameRun().GameWorld.InstanceID.ToString(),
					((int)worldPosByMapLocal.x/*cast due to constrained. prefix*/).ToString(),
					((int)worldPosByMapLocal.z/*cast due to constrained. prefix*/).ToString()
				};
				consoleCmdInfo.handler(args);
			}
		}
	}

	private void FindPath(Vector3 worldPos)
	{
		if (mapInfo != null && UEGlobal.GetHostPlayer() != null)
		{
			if (UEGlobal.GetHostPlayer().FSM != null && UEGlobal.GetHostPlayer().FSM.curState != null && UEGlobal.GetHostPlayer().FSM.curState.idState == STATE_ID.STATE_WEDDINGPARADE)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("MARRY_PARADE_FORBIT"));
				return;
			}
			worldPos.y = UEGlobal.GetCurWorld().GetGroundHeight(worldPos);
			UEGlobal.GetHostPlayer().NavToPos(worldPos, -1, null, false, true, true);
		}
	}

	private PathPoint GetPointSp()
	{
		for (int i = 0; i < pathsGameObjectList.Count; i++)
		{
			if (!pathsGameObjectList[i].Obj.activeSelf)
			{
				pathsGameObjectList[i].Obj.SetActive(true);
				return pathsGameObjectList[i];
			}
		}
		PathPoint pathPoint = new PathPoint();
		(pathPoint.Obj = UEMonoTools.CreateChild(_mapPointRoot, _pathInstance)).SetActive(true);
		pathsGameObjectList.Add(pathPoint);
		return pathPoint;
	}

	public void AddSpecailPoint(string icon, string desc, Vector3 pos, long ptid)
	{
		DlgMapPoint dlgMapPoint = null;
		for (int i = 0; i < mSpecialList.Count; i++)
		{
			if (!mSpecialList[i].isFill)
			{
				dlgMapPoint = mSpecialList[i];
				break;
			}
		}
		if (dlgMapPoint == null)
		{
			dlgMapPoint = GetDlgMapPoint();
		}
		if (dlgMapPoint != null)
		{
			dlgMapPoint.SetInfo(desc);
			dlgMapPoint.SetSpriteName(icon);
			dlgMapPoint.SetWorldPos(pos);
			dlgMapPoint.gameObject.SetActive(true);
			dlgMapPoint.transform.localPosition = mapInfo.GetPlayerMapPos(pos);
			dlgMapPoint.isFill = true;
			dlgMapPoint.roleId = ptid;
			mSpecialList.Add(dlgMapPoint);
		}
	}

	public void ClearSpecailPoint()
	{
		for (int i = 0; i < mSpecialList.Count; i++)
		{
			if (mSpecialList[i] != null)
			{
				mSpecialList[i].Clear();
			}
		}
	}

	public void ReSetSpecailPoint(int ptid, string icon, string desc)
	{
		for (int i = 0; i < mSpecialList.Count; i++)
		{
			if (mSpecialList[i].roleId == ptid && mSpecialList[i] != null)
			{
				mSpecialList[i].SetInfo(desc);
				mSpecialList[i].SetSpriteName(icon);
				break;
			}
		}
	}

	public void ShowWorld(bool b)
	{
		isShowWorld = b;
		_mapPointRoot.SetActive(false);
		_worldMapPointRoot.SetActive(false);
		if (_homeMapPointRoot != null)
		{
			_homeMapPointRoot.SetActive(false);
		}
		if (b)
		{
			mWorldPosTween.from = new Vector3((0f - mMapPosInWorld.x) / mScale, (0f - mMapPosInWorld.y) / mScale, 0f);
			mWorldPosTween.to = new Vector3(0f, 0f, 0f);
			mWorldScaleTween.from = new Vector3(1f / mScale, 1f / mScale, 1f);
			mWorldScaleTween.to = new Vector3(1f, 1f, 1f);
			mWorldAlphaTween.from = 0f;
			mWorldAlphaTween.to = 1f;
			mMapPosTween.from = new Vector3(0f, 0f, 0f);
			mMapPosTween.to = new Vector3(mMapPosInWorld.x, mMapPosInWorld.y, 0f);
			mMapScaleTween.from = new Vector3(1f, 1f, 1f);
			mMapScaleTween.to = new Vector3(mScale, mScale, mScale);
			mMapAlphaTween.from = 1f;
			mMapAlphaTween.to = 0f;
			_worldMapContainer.gameObject.SetActive(true);
			mMapAlphaTween.ResetToBeginning();
			mWorldAlphaTween.ResetToBeginning();
			mWorldPosTween.ResetToBeginning();
			mWorldScaleTween.ResetToBeginning();
			mMapPosTween.ResetToBeginning();
			mMapScaleTween.ResetToBeginning();
			mWorldPosTween.Play(true);
			mWorldScaleTween.Play(true);
			mMapPosTween.Play(true);
			mMapScaleTween.Play(true);
			mWorldAlphaTween.Play(true);
			mMapAlphaTween.Play(true);
		}
		else
		{
			mWorldPosTween.from = new Vector3(0f, 0f, 0f);
			mWorldPosTween.to = new Vector3((0f - mMapPosInWorld.x) / mScale, (0f - mMapPosInWorld.y) / mScale, 0f);
			mWorldScaleTween.from = new Vector3(1f, 1f, 1f);
			mWorldScaleTween.to = new Vector3(1f / mScale, 1f / mScale, 1f);
			mWorldAlphaTween.from = 1f;
			mWorldAlphaTween.to = 0f;
			mMapPosTween.transform.localScale = new Vector3(mScale, mScale, mScale);
			mMapPosTween.transform.localPosition = new Vector3(mMapPosInWorld.x, mMapPosInWorld.y, 0f);
			mMapPosTween.from = new Vector3(mMapPosInWorld.x, mMapPosInWorld.y, 0f);
			mMapPosTween.to = new Vector3(0f, 0f, 0f);
			mMapScaleTween.from = new Vector3(mScale, mScale, mScale);
			mMapScaleTween.to = new Vector3(1f, 1f, 1f);
			mMapAlphaTween.from = 0f;
			mMapAlphaTween.to = 1f;
			_mapContainer.gameObject.SetActive(true);
			mMapAlphaTween.ResetToBeginning();
			mWorldAlphaTween.ResetToBeginning();
			mWorldPosTween.ResetToBeginning();
			mWorldScaleTween.ResetToBeginning();
			mMapPosTween.ResetToBeginning();
			mMapScaleTween.ResetToBeginning();
			mWorldPosTween.Play(true);
			mWorldScaleTween.Play(true);
			mMapPosTween.Play(true);
			mMapScaleTween.Play(true);
			mWorldAlphaTween.Play(true);
			mMapAlphaTween.Play(true);
		}
	}

	private void ShowTweenFinish()
	{
		if (isShowWorld)
		{
			if (selectedMapType == 0)
			{
				if (_worldMapPointRoot != null)
				{
					_worldMapPointRoot.SetActive(true);
				}
			}
			else if (selectedMapType == 1 && _homeMapPointRoot != null)
			{
				_homeMapPointRoot.SetActive(true);
			}
		}
		else
		{
			_mapPointRoot.SetActive(true);
		}
	}

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			_mapTexture.mainTexture = obj as Texture;
			UEUITools.SnapTexure(_mapTexture);
		}
	}

	private void WorldTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			_worldMapTexture.mainTexture = obj as Texture;
			UEUITools.SnapTexure(_worldMapTexture);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		_worldMapTexture.mainTexture = null;
		_mapTexture.mainTexture = null;
		UEUITools.ReleaseAsset("Interface&Atlas&Textures&Texture_Map&world", WorldTextureLoaded);
		UEUITools.ReleaseAsset(mMapImgPath, MapTextureLoaded);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mEnemyList = null;
		mTeamList = null;
		mConfigList = null;
		mFactionList = null;
		mMapSceneList = null;
		mHomeSceneList = null;
		mPathPostionList = null;
		mPathPointPos = null;
		pathsGameObjectList = null;
		mSpecialList = null;
		PosGO = null;
	}

	public void SelectMap(InstanceInfo.MapType maptype)
	{
		switch (maptype)
		{
		case InstanceInfo.MapType.WorldMap:
			selectedMapType = 0;
			if (_homeMapPointRoot != null)
			{
				_homeMapPointRoot.SetActive(false);
			}
			if (_worldMapPointRoot != null)
			{
				_worldMapPointRoot.SetActive(true);
			}
			if (Occupation_Node != null)
			{
				Occupation_Node.gameObject.SetActive(true);
			}
			RefreshCheckPostion();
			break;
		case InstanceInfo.MapType.HomeMap:
			selectedMapType = 1;
			if (_homeMapPointRoot != null)
			{
				_homeMapPointRoot.SetActive(true);
			}
			if (_worldMapPointRoot != null)
			{
				_worldMapPointRoot.SetActive(false);
			}
			if (Occupation_Node != null)
			{
				Occupation_Node.gameObject.SetActive(false);
			}
			RefreshCheckPostion();
			break;
		}
	}

	public bool IsInHomeMap()
	{
		List<int> list = new List<int>();
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null && clientSpecialConf.homeLandInstanceIds != null)
		{
			list.AddRange(clientSpecialConf.homeLandInstanceIds);
		}
		if (list.Contains(UEGlobal.GetGameRun().GameWorld.InstanceID))
		{
			return true;
		}
		return false;
	}

	public bool IsInHomeMap(int instID)
	{
		List<int> list = new List<int>();
		UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
		if (clientSpecialConf != null && clientSpecialConf.homeLandInstanceIds != null)
		{
			list.AddRange(clientSpecialConf.homeLandInstanceIds);
		}
		if (list.Contains(instID))
		{
			return true;
		}
		return false;
	}

	public void ShowHomeInWorldMap(int homeworldid)
	{
		if (mHomeSceneList == null)
		{
			return;
		}
		for (int i = 0; i < mHomeSceneList.Count; i++)
		{
			if (mHomeSceneList[i] != null && mHomeSceneList[i].SceneId == homeworldid)
			{
				homeMapPosition = mHomeSceneList[i].transform.localPosition;
				isInHomeMap = true;
				SelectMap(InstanceInfo.MapType.HomeMap);
			}
		}
	}

	private void RefreshCheckPostion()
	{
		if (!(_homeCheck == null) && !(_mapCheck == null))
		{
			if (isInHomeMap)
			{
				_worldCheck.gameObject.SetActive(false);
				_homeCheck.gameObject.SetActive(true);
				_homeCheck.transform.localPosition = homeMapPosition;
			}
			else
			{
				_homeCheck.gameObject.SetActive(false);
				_worldCheck.gameObject.SetActive(true);
				_worldCheck.transform.localPosition = worldMapPosition;
			}
		}
	}
}
