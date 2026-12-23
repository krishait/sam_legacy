using System.Collections.Generic;
using GNET.Common;
using GNET.Rpcdata;
using UnityEngine;

public class DlgMap : DlgPanel
{
	public enum POINT_TYPE
	{
		TEAM = 0,
		CONFIG = 1,
		ENEMY = 2,
		HOST = 3,
		SPECIAL = 4,
		SPECIAL_PATH = 5,
		TARGET = 6
	}

	public class MapOption
	{
		public long roleId;

		public string name;

		public POINT_TYPE type;

		public string iconPath;

		public int homeTid;
	}

	public class Enemy
	{
		public EnemyInfo enemyInfo;

		public bool isShow;
	}

	public class LineInfo
	{
		public int lineId;

		public string name;

		public int load;
	}

	public const int SERVER_IDLE_MAX_LOAD = 50;

	public DlgMapChild _Map;

	public UILabel _nameLabel;

	public UILabel _postionLabel;

	public DlgButton _lineBtn;

	public UILabel _lineLabel;

	public DlgScrollView _lineScroll;

	public DlgButton _worldBtn;

	public DlgButton _backBtn;

	public DlgButton _findBtn;

	public DlgButton _posBtn;

	public DlgScrollView _pointScroll;

	public DlgScrollView _worldMemberScroll;

	public UILabel _OccupationLabel;

	private List<LineInfo> LineList = new List<LineInfo>();

	private List<MapOption> ConfigOptionList = new List<MapOption>();

	private List<MapOption> EnemyOptionList = new List<MapOption>();

	private List<MapOption> SpecialList = new List<MapOption>();

	private List<MapOption> AllOptionList = new List<MapOption>();

	private List<TeamMember> memberInfoList = new List<TeamMember>();

	private RpcDataVector<EnemyInfo> mEnemyInfo;

	private UEHostPlayer mHostPlayer;

	private string mMapName;

	private UECounter Counter;

	private const int MAPOPTIONCOUNT = 2;

	private MapOption hostHome;

	private int mShowLineId = -1;

	public override void OnInit()
	{
		base.OnInit();
		if (_lineBtn != null)
		{
			_lineBtn.SetOnClickCallback(OnLineBtnClick);
		}
		if (_findBtn != null)
		{
			_findBtn.Show(false);
		}
		if (_posBtn != null)
		{
			_posBtn.SetOnClickCallback(OnPosBtnClick);
		}
		if (_worldBtn != null)
		{
			_worldBtn.SetOnClickCallback(OnWoldBtnClick);
		}
		if ((bool)_backBtn)
		{
			_backBtn.SetOnClickCallback(OnBackBtnClick);
		}
		Counter = new UECounter();
		Counter.period = 1000u;
		Counter.pause = false;
		mHostPlayer = UEGlobal.GetHostPlayer();
		if (mHostPlayer == null)
		{
			return;
		}
		UEGameRun gameRun = UEGlobal.GetGameRun();
		if (gameRun == null || gameRun.GameWorld == null)
		{
			return;
		}
		int instanceID = gameRun.GameWorld.InstanceID;
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		if (insanceConf == null)
		{
			return;
		}
		InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(instanceID));
		ConfigOptionList.Clear();
		if (instanceInfo == null || instanceInfo.mapPointList == null)
		{
			return;
		}
		for (int i = 0; i < instanceInfo.mapPointList.Count; i++)
		{
			if (instanceInfo.mapPointList[i].showInList)
			{
				MapOption mapOption = new MapOption();
				mapOption.name = instanceInfo.mapPointList[i].name;
				mapOption.type = POINT_TYPE.CONFIG;
				mapOption.iconPath = instanceInfo.mapPointList[i].imgPath;
				mapOption.roleId = instanceInfo.mapPointList[i].id;
				mapOption.homeTid = instanceInfo.mapPointList[i].homeTid;
				ConfigOptionList.Add(mapOption);
			}
		}
		mMapName = instanceInfo.Name;
		if (_nameLabel != null)
		{
			_nameLabel.text = instanceInfo.Name;
		}
		if (_lineLabel != null && _lineScroll != null && _lineBtn != null)
		{
			if (instanceInfo.canswitchLine)
			{
				_lineLabel.text = string.Format(UEGlobal.GetString("ROLE_LINE"), UEGlobal.GetServerListMan().CurLineID.ToString());
				_lineBtn.Show(true);
				_lineScroll.Show(true);
				_lineScroll.Init(0, CreateLineCallBack, SelectLineCallBack);
				_lineScroll.UpdateView();
				UEC2SDlv.GetLineList(mHostPlayer.CID);
			}
			else
			{
				_lineBtn.Show(false);
				_lineScroll.Show(false);
			}
			if (_Map != null && _Map.IsInHomeMap())
			{
				_lineBtn.Show(false);
				_lineScroll.Show(false);
			}
		}
		if (_pointScroll != null)
		{
			_pointScroll.Show(true);
		}
		if (_worldMemberScroll != null)
		{
			_worldMemberScroll.Show(false);
		}
		UEC2SDlv.GetEnemyInfo(mHostPlayer.CID);
		if (_worldBtn != null && _backBtn != null)
		{
			if (instanceInfo.IsShowInMap)
			{
				_worldBtn.Show(true);
				_backBtn.Show(false);
			}
			else
			{
				_worldBtn.Show(false);
				_backBtn.Show(false);
			}
			if (_Map.IsInHomeMap(instanceInfo.InstID))
			{
				_worldBtn.Show(true);
				_backBtn.Show(false);
			}
		}
		if (_posBtn != null && _postionLabel != null)
		{
			if (instanceInfo.isForbidSendPos)
			{
				_posBtn.Show(false);
				_postionLabel.gameObject.SetActive(false);
			}
			else
			{
				_posBtn.Show(true);
				_postionLabel.gameObject.SetActive(true);
			}
		}
		RefreshWorldMeamberView();
		RefreshOccupationInfo();
		if (_Map != null)
		{
			_Map.SetScale(instanceInfo.coordinaterLD, instanceInfo.coordinaterRU, instanceInfo.coordinaterLU, instanceInfo.mapWidth, instanceInfo.mapHeight);
			_Map.InitInfo();
		}
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (campBattleMan != null && campBattleMan.IsInCampBattleMap())
		{
			AddCampBattlePoint(true);
			UEC2SCmd.GetCampWarProgress();
		}
	}

	private void AddCampBattlePoint(bool isPvp)
	{
		List<UIDataCampBattleMapPoint> lstCampBattleMapPoint = UIDataUtil.GetLstCampBattleMapPoint();
		if (!(_Map != null) || lstCampBattleMapPoint == null)
		{
			return;
		}
		SpecialList.Clear();
		Vector3 pos = default(Vector3);
		for (int i = 0; i < lstCampBattleMapPoint.Count; i++)
		{
			if ((isPvp && lstCampBattleMapPoint[i].ShowType != 1) || (!isPvp && lstCampBattleMapPoint[i].ShowType != 0))
			{
				continue;
			}
			pos.x = lstCampBattleMapPoint[i].PosX;
			pos.z = lstCampBattleMapPoint[i].PosZ;
			_Map.AddSpecailPoint(lstCampBattleMapPoint[i].Icon, string.Empty, pos, lstCampBattleMapPoint[i].id);
			if (lstCampBattleMapPoint[i].ShowInList == 1)
			{
				MapOption mapOption = new MapOption();
				mapOption.roleId = lstCampBattleMapPoint[i].id;
				mapOption.name = lstCampBattleMapPoint[i].pointName;
				mapOption.iconPath = lstCampBattleMapPoint[i].Icon;
				if (lstCampBattleMapPoint[i].FindPath == 0)
				{
					mapOption.type = POINT_TYPE.SPECIAL;
				}
				else
				{
					mapOption.type = POINT_TYPE.SPECIAL_PATH;
				}
				SpecialList.Add(mapOption);
			}
		}
	}

	private void RefreshOccupationInfo()
	{
		if (_OccupationLabel != null)
		{
			bool flag = false;
			string text = string.Empty;
			UEGameRun gameRun = UEGlobal.GetGameRun();
			if (gameRun != null && gameRun.GameWorld != null)
			{
				long num = 0L;
				int instanceID = gameRun.GameWorld.InstanceID;
				text = UEGlobal.GetOccupationLeagueName(instanceID);
				flag = !string.IsNullOrEmpty(text);
			}
			if (flag)
			{
				_OccupationLabel.text = text;
			}
			else
			{
				_OccupationLabel.text = string.Empty;
			}
		}
	}

	public void RefreshEnemy(RpcDataVector<EnemyInfo> infos)
	{
		mEnemyInfo = infos;
		int num = 0;
		EnemyOptionList.Clear();
		for (int i = 0; i < infos.Count; i++)
		{
			EnemyInfo enemyInfo = infos[i] as EnemyInfo;
			MapOption mapOption = new MapOption();
			mapOption.type = POINT_TYPE.ENEMY;
			mapOption.name = enemyInfo.name.getString("UNICODE");
			mapOption.roleId = enemyInfo.roleid;
			mapOption.iconPath = "map_enemy_ico";
			EnemyOptionList.Add(mapOption);
		}
		_Map.EnemyInfo = EnemyOptionList;
		RefreshPointView(true);
	}

	public void RefreshLine(RpcDataVector<GNET.Rpcdata.LineInfo> lines)
	{
		LineList.Clear();
		for (int i = 0; i < lines.Count; i++)
		{
			GNET.Rpcdata.LineInfo lineInfo = lines[i] as GNET.Rpcdata.LineInfo;
			if (UEGlobal.GetServerListMan().CurLineID != lineInfo.id)
			{
				LineInfo lineInfo2 = new LineInfo();
				lineInfo2.lineId = lineInfo.id;
				lineInfo2.load = lineInfo.load;
				lineInfo2.name = lineInfo.name.getString("UNICODE");
				LineList.Add(lineInfo2);
			}
		}
		_lineScroll.Init(LineList.Count, CreateLineCallBack, SelectLineCallBack);
		_lineScroll.UpdateView();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mHostPlayer != null)
		{
			Vector3 pos = mHostPlayer.GetPos();
			_postionLabel.text = (int)pos.x + "," + (int)pos.z;
			if (Counter != null && Counter.IncCounter((uint)(Time.deltaTime * 1000f)))
			{
				RefreshPointView();
				RefreshOccupationInfo();
				Counter.Reset();
			}
		}
	}

	private void RefreshPointView(bool showTween = false)
	{
		AllOptionList.Clear();
		AllOptionList.AddRange(ConfigOptionList);
		AllOptionList.AddRange(SpecialList);
		for (int i = 0; i < EnemyOptionList.Count; i++)
		{
			UEElsePlayer elsePlayer = UEGlobal.GetElsePlayer(EnemyOptionList[i].roleId);
			if (elsePlayer != null)
			{
				AllOptionList.Add(EnemyOptionList[i]);
			}
		}
		if (mHostPlayer.Team != null)
		{
			for (int j = 0; j < mHostPlayer.Team.memberList.Count; j++)
			{
				if (mHostPlayer.Team.memberList[j].roleid != mHostPlayer.CID && mHostPlayer.Team.MemberShowInMap(mHostPlayer.Team.memberList[j].roleid))
				{
					MapOption mapOption = new MapOption();
					mapOption.type = POINT_TYPE.TEAM;
					mapOption.name = mHostPlayer.Team.memberList[j].name.getString("UNICODE");
					mapOption.roleId = mHostPlayer.Team.memberList[j].roleid;
					if (mHostPlayer.Team.memberList[j].roleid == mHostPlayer.Team.GetLeaderId())
					{
						mapOption.iconPath = "map_teammaster_ico";
					}
					else
					{
						mapOption.iconPath = "map_teamer_ico";
					}
					AllOptionList.Add(mapOption);
				}
			}
		}
		if (_pointScroll.GetCellCount() > 0 && _pointScroll.GetCellCount() == AllOptionList.Count)
		{
			_pointScroll.UpdateViewOnly();
			return;
		}
		_pointScroll.Init(AllOptionList.Count, CreatePointBack, SelectPointBack);
		_pointScroll.PlayTweenOnUpdateView = showTween;
		_pointScroll.UpdateView();
	}

	private void CreatePointBack(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = AllOptionList[index].name;
		}
		UISprite cellComponent2 = cell.GetCellComponent<UISprite>(1);
		if (cellComponent2 != null)
		{
			UEUITools.SetSpriteName(cellComponent2, AllOptionList[index].iconPath);
		}
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		int num = int.MinValue;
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
		if (flag && AllOptionList[index].homeTid == num)
		{
			if (cellComponent2 != null)
			{
				cellComponent2.color = new Color(255f, 195f, 0f);
			}
			if (cellComponent != null)
			{
				cellComponent.text = UEGlobal.GetString("HOME_HOSTHOUSE");
			}
		}
	}

	private void SelectPointBack(DlgGridCell cell, int index)
	{
		if (AllOptionList[index].type == POINT_TYPE.CONFIG)
		{
			_Map.CheckConfigPoint(AllOptionList[index].roleId);
		}
		if (AllOptionList[index].type == POINT_TYPE.SPECIAL || AllOptionList[index].type == POINT_TYPE.SPECIAL_PATH)
		{
			_Map.CheckSpecialPoint(AllOptionList[index].roleId, AllOptionList[index].type);
		}
		if (AllOptionList[index].type == POINT_TYPE.ENEMY)
		{
			_Map.CheckEnemyPoint(AllOptionList[index].roleId);
		}
		if (AllOptionList[index].type == POINT_TYPE.TEAM)
		{
			_Map.CheckTeamPoint(AllOptionList[index].roleId);
		}
	}

	private void RefreshWorldMeamberView(bool showTween = false)
	{
		if (_worldMemberScroll == null)
		{
			return;
		}
		if (mHostPlayer != null && mHostPlayer.Team != null)
		{
			memberInfoList.Clear();
			for (int i = 0; i < mHostPlayer.Team.memberList.Count; i++)
			{
				if (mHostPlayer.Team.memberList[i].roleid != mHostPlayer.CID && mHostPlayer.Team.MemberShowInWorld(mHostPlayer.Team.memberList[i].roleid))
				{
					memberInfoList.Add(mHostPlayer.Team.memberList[i]);
				}
			}
			_worldMemberScroll.Init(memberInfoList.Count + 2, WorldMemberCreate, WorldMemberSelect);
			_worldMemberScroll.PlayTweenOnUpdateView = showTween;
			_worldMemberScroll.UpdateView();
		}
		else
		{
			_worldMemberScroll.Init(2, WorldMemberCreate, WorldMemberSelect);
			_worldMemberScroll.PlayTweenOnUpdateView = showTween;
			_worldMemberScroll.UpdateView();
		}
	}

	private void WorldMemberCreate(DlgGridCell cell, int index)
	{
		if (index < 0 || index >= memberInfoList.Count + 2)
		{
			return;
		}
		if (index >= 2)
		{
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (cellComponent != null)
			{
				cellComponent.text = memberInfoList[index - 2].name.getString("UNICODE");
			}
			UISprite cellComponent2 = cell.GetCellComponent<UISprite>(1);
			if (cellComponent2 != null)
			{
				if (memberInfoList[index - 2].roleid == mHostPlayer.Team.GetLeaderId())
				{
					cellComponent2.spriteName = "map_teammaster_ico";
				}
				else
				{
					cellComponent2.spriteName = "map_teamer_ico";
				}
			}
			return;
		}
		switch (index)
		{
		case 0:
		{
			UILabel cellComponent4 = cell.GetCellComponent<UILabel>(0);
			if (cellComponent4 != null)
			{
				cellComponent4.text = UEGlobal.GetString("ADVANTURE_MAP");
			}
			break;
		}
		case 1:
		{
			UILabel cellComponent3 = cell.GetCellComponent<UILabel>(0);
			if (cellComponent3 != null)
			{
				cellComponent3.text = UEGlobal.GetString("HOME_MAP");
			}
			break;
		}
		}
	}

	private void WorldMemberSelect(DlgGridCell cell, int index)
	{
		if (index < 0 || index >= memberInfoList.Count + 2)
		{
			return;
		}
		if (index >= 2)
		{
			_Map.CheckTeamInWorld(memberInfoList[index - 2].roleid);
			return;
		}
		switch (index)
		{
		case 0:
			if (_Map != null)
			{
				_Map.SelectMap(InstanceInfo.MapType.WorldMap);
			}
			break;
		case 1:
			if (_Map != null)
			{
				_Map.SelectMap(InstanceInfo.MapType.HomeMap);
			}
			break;
		}
	}

	private void OnLineBtnClick()
	{
		if (_Map != null && _Map.IsInHomeMap())
		{
			if (_lineScroll != null)
			{
				_lineScroll.gameObject.SetActive(false);
			}
		}
		else
		{
			bool activeSelf = _lineScroll.gameObject.activeSelf;
			_lineScroll.Show(!activeSelf);
		}
	}

	private void OnPointBtnClick()
	{
		if (!_Map.isShowWorld)
		{
			bool activeSelf = _pointScroll.gameObject.activeSelf;
			_pointScroll.Show(!activeSelf);
		}
	}

	private void OnWoldBtnClick()
	{
		_worldBtn.Show(false);
		_backBtn.Show(true);
		_Map.ShowWorld(true);
		_pointScroll.Show(false);
		_worldMemberScroll.Show(true);
		_nameLabel.text = UEGlobal.GetString("WORLD_MAP");
		_OccupationLabel.active = false;
	}

	private void OnBackBtnClick()
	{
		_worldBtn.Show(true);
		_backBtn.Show(false);
		_Map.ShowWorld(false);
		_pointScroll.Show(true);
		_worldMemberScroll.Show(false);
		_nameLabel.text = mMapName;
		_OccupationLabel.active = true;
	}

	private void OnPosBtnClick()
	{
		Close();
		if (UEGlobal.GetChatMan() != null)
		{
			UEGlobal.GetChatMan().AddPlayerCoord();
		}
	}

	private void CreateLineCallBack(DlgGridCell cell, int index)
	{
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		UILabel cellComponent2 = cell.GetCellComponent<UILabel>(1);
		Transform cellComponent3 = cell.GetCellComponent<Transform>(2);
		if (cellComponent3 != null)
		{
			cellComponent3.gameObject.SetActive(LineList[index].lineId == mShowLineId);
		}
		cellComponent.text = string.Format(UEGlobal.GetString("ROLE_LINE"), LineList[index].lineId);
		if (LineList[index].load < 50)
		{
			cellComponent2.text = UEGlobal.GetString("LINE_FREE");
		}
		else
		{
			cellComponent2.text = UEGlobal.GetString("LINE_BUSY");
		}
		if (UEGlobal.GetLeagueActivityMan() != null && UEGlobal.GetLeagueActivityMan().IsInActivityTime(UELeagueActivityMan.LeagueActivityType.War))
		{
			InstanceInfo instanceInfo = UEGlobal.GetInsanceConf().GetInstanceInfo(UEGlobal.GetGameRun().GameWorld.InstanceID);
			if (instanceInfo != null && instanceInfo.leagueWarLine == LineList[index].lineId && UEGlobal.GetLeagueActivityMan() != null && UEGlobal.GetLeagueActivityMan().IsLeagueMapActived(instanceInfo.InstID))
			{
				cellComponent2.text = UEGlobal.GetString("LINE_LEAGUE_WAR");
			}
		}
	}

	private void SelectLineCallBack(DlgGridCell cell, int index)
	{
		UECampBattleMan campBattleMan = UEGlobal.GetCampBattleMan();
		if (campBattleMan != null && campBattleMan.IsInCampBattleMap())
		{
			UEGlobal.ShowNotify("CAMP_CANT_NOT_CHANGE_LINE");
			return;
		}
		if (mShowLineId != -1)
		{
			mShowLineId = -1;
			Transform cellComponent = cell.GetCellComponent<Transform>(2);
			if (cellComponent != null)
			{
				cellComponent.gameObject.SetActive(false);
			}
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.ChangeLine(LineList[index].lineId);
		}
		Close();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		if (string.IsNullOrEmpty(str))
		{
			return;
		}
		string[] array = str.Split('|');
		if (array.Length > 0 && !string.IsNullOrEmpty(array[0]))
		{
			int result = 0;
			int.TryParse(array[0], out result);
			if (result == 1)
			{
				OnWoldBtnClick();
			}
		}
		if (array.Length > 1 && !string.IsNullOrEmpty(array[1]))
		{
			int result2 = -1;
			if (int.TryParse(array[1], out result2))
			{
				mShowLineId = result2;
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		LineList = null;
		ConfigOptionList = null;
		EnemyOptionList = null;
		AllOptionList = null;
		memberInfoList = null;
		mEnemyInfo = null;
	}

	public void ShowHomeInWorldMap(int homeworld_id)
	{
		if (_Map != null)
		{
			_Map.ShowHomeInWorldMap(homeworld_id);
		}
	}

	public void ClickWorldMap()
	{
		OnWoldBtnClick();
	}
}
