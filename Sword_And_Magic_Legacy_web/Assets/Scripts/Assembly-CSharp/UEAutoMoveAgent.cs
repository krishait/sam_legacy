using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEAutoMoveAgent
{
	public class AutoMoveGoalNode
	{
		public int instanceID;

		public Vector3 goalPos;

		public float radius;
	}

	private List<AutoMoveGoalNode> _moveGoalNodeList = new List<AutoMoveGoalNode>();

	private List<Vector3> _curInstancePath = new List<Vector3>();

	private UEDebugRender _MoveObj;

	private bool showDebugPath;

	public bool isCrossInstance { get; private set; }

	public void Reset()
	{
		isCrossInstance = false;
		_moveGoalNodeList.Clear();
		_curInstancePath.Clear();
		if (_MoveObj != null)
		{
			_MoveObj.PosList.Clear();
		}
	}

	public void ShowDebugPath()
	{
		showDebugPath = !showDebugPath;
		if (!showDebugPath && _MoveObj != null)
		{
			_MoveObj.PosList.Clear();
		}
	}

	public void Tick()
	{
		if (_MoveObj != null)
		{
			_MoveObj.Update();
		}
	}

	public void ClearCurrentInstancePath()
	{
		_curInstancePath.Clear();
	}

	private void SetPoint(List<Vector3> list)
	{
		if (showDebugPath)
		{
			if (_MoveObj == null)
			{
				_MoveObj = new UEDebugRender();
				_MoveObj.CreateLineRender();
			}
			_MoveObj.PosList.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				_MoveObj.SetPoint(i, list[i]);
			}
		}
	}

	public bool FindPathToPos(int fromInstanceID, Vector3 fromPos, int destInstanceID, Vector3 destPos, bool showNotify = false)
	{
		if (!GenerateMoveGoalNodeList(fromInstanceID, fromPos, destInstanceID, destPos, showNotify))
		{
			return false;
		}
		if (!FindPathToCurGoalNode())
		{
			if (showNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("JUMP_MAP_CANNOT_FIND_PATH"));
			}
			return false;
		}
		return true;
	}

	public bool GetNextPosInCurrentMap(ref int index, ref Vector3 nextPos)
	{
		if (_curInstancePath.Count < 1)
		{
			if (!FindPathToCurGoalNode())
			{
				return false;
			}
			index = 0;
			nextPos = _curInstancePath[index];
		}
		else
		{
			if (index >= _curInstancePath.Count)
			{
				return false;
			}
			nextPos = _curInstancePath[index];
		}
		return true;
	}

	public List<Vector3> GetCurrentMapRoute()
	{
		return _curInstancePath;
	}

	public bool IsMoveIndexIsLastInCurMap(int index)
	{
		if (_curInstancePath.Count < 1)
		{
			return true;
		}
		if (index == _curInstancePath.Count - 1)
		{
			return true;
		}
		return false;
	}

	public int GetGoalNodeNum()
	{
		return _moveGoalNodeList.Count;
	}

	public void RemoveGoalNode()
	{
		if (_moveGoalNodeList.Count >= 1)
		{
			_moveGoalNodeList.RemoveAt(0);
		}
	}

	public bool IsMoveIndexIsLastOfTheMove(int index)
	{
		if (_moveGoalNodeList.Count == 1)
		{
			if (_curInstancePath.Count < 1)
			{
				return true;
			}
			if (index == _curInstancePath.Count - 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetCurTransRadius(ref float radius)
	{
		if (_moveGoalNodeList.Count < 1)
		{
			return false;
		}
		radius = _moveGoalNodeList[0].radius;
		return true;
	}

	public void FinishedOnLoadWorld()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null || !hostPlayer.IsAutoMoving())
		{
			Reset();
			return;
		}
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (_moveGoalNodeList.Count < 1 || curWorld == null)
		{
			Reset();
			return;
		}
		List<AutoMoveGoalNode> list = new List<AutoMoveGoalNode>();
		for (int i = 0; i < _moveGoalNodeList.Count && _moveGoalNodeList[i].instanceID != curWorld.InstanceID; i++)
		{
			list.Add(_moveGoalNodeList[i]);
		}
		for (int j = 0; j < list.Count; j++)
		{
			_moveGoalNodeList.Remove(list[j]);
		}
		_curInstancePath.Clear();
		isCrossInstance = false;
		if (_moveGoalNodeList.Count > 0)
		{
			hostPlayer.FSM.AutoMove.ResetCnt();
			AutoMoveGoalNode autoMoveGoalNode = _moveGoalNodeList[_moveGoalNodeList.Count - 1];
			hostPlayer.NavToPos(autoMoveGoalNode.goalPos, autoMoveGoalNode.instanceID, hostPlayer.FSM.AfterMoveInstr);
		}
	}

	public bool GetTransDestInfo(ref int instanceID, ref int transPointID)
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (_moveGoalNodeList.Count < 2 || curWorld == null)
		{
			return false;
		}
		if (_moveGoalNodeList[0].instanceID != _moveGoalNodeList[1].instanceID)
		{
			instanceID = _moveGoalNodeList[1].instanceID;
			UEInstance insanceConf = UEGlobal.GetInsanceConf();
			InstanceInfo instanceInfo = insanceConf.GetInstanceInfo(instanceID);
			if (instanceInfo == null)
			{
				return false;
			}
			InstanceInfo.TransPoint transPoint = instanceInfo.FindNearestTransPos(_moveGoalNodeList[1].goalPos);
			if (transPoint == null)
			{
				return false;
			}
			transPointID = transPoint.id;
		}
		return true;
	}

	public bool FindPathToCurGoalNode()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (_moveGoalNodeList.Count < 1 || curWorld == null)
		{
			return false;
		}
		_curInstancePath = curWorld.GetPathListBetweenTwoPosForHost(_moveGoalNodeList[0].goalPos);
		if (_curInstancePath.Count < 1)
		{
			return false;
		}
		List<Vector3> list = new List<Vector3>(_curInstancePath);
		list.Insert(0, UEGlobal.GetHostPlayer().GetPos());
		SetPoint(list);
		return true;
	}

	private bool GenerateMoveGoalNodeList(int fromInstanceID, Vector3 fromPos, int destInstanceID, Vector3 destPos, bool showNotify = false)
	{
		_moveGoalNodeList.Clear();
		_curInstancePath.Clear();
		isCrossInstance = false;
		if (fromInstanceID != destInstanceID)
		{
			isCrossInstance = true;
			UEInstance insanceConf = UEGlobal.GetInsanceConf();
			InstanceInfo instanceInfo = insanceConf.GetInstanceInfo(fromInstanceID);
			if (instanceInfo == null)
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("JUMP_MAP_NO_CUR_MAP"));
				}
				return false;
			}
			InstanceInfo.TransPoint transPoint = instanceInfo.FindNearestTransPos(fromPos);
			if (transPoint == null)
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("JUMP_MAP_NO_CUR_MAP_TRANS_POINT"));
				}
				return false;
			}
			InstanceInfo instanceInfo2 = insanceConf.GetInstanceInfo(destInstanceID);
			if (instanceInfo2 == null)
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("JUMP_MAP_NO_TARGET_MAP"));
				}
				return false;
			}
			if (UEGlobal.GetHostPlayer() == null || UEGlobal.GetHostPlayer().Level < instanceInfo2.needLv)
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("JUMP_MAP_LV_LESS"), instanceInfo2.needLv.ToString()));
				}
				return false;
			}
			InstanceInfo.TransPoint transPoint2 = instanceInfo2.FindNearestTransPos(destPos);
			if (transPoint2 == null)
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("JUMP_MAP_NO_TARGET_MAP_TRANS_POINT"));
				}
				return false;
			}
			AutoMoveGoalNode autoMoveGoalNode = new AutoMoveGoalNode();
			autoMoveGoalNode.instanceID = fromInstanceID;
			autoMoveGoalNode.goalPos = transPoint.pos;
			autoMoveGoalNode.radius = transPoint.radius;
			_moveGoalNodeList.Add(autoMoveGoalNode);
		}
		else
		{
			Vector3 pos = UEGlobal.GetHostPlayer().GetPos();
			bool flag = UEEngineRoot.Scene.CheckPass(UEGlobal.GetHostPlayer().PlayerEntity, pos, destPos);
			UEInstance insanceConf2 = UEGlobal.GetInsanceConf();
			if (!flag && insanceConf2 != null)
			{
				InstanceInfo instanceInfo3 = insanceConf2.GetInstanceInfo(fromInstanceID);
				if (instanceInfo3 != null && instanceInfo3.pathMovePointDic != null)
				{
					List<InstanceInfo.PathMovePoint> list = new List<InstanceInfo.PathMovePoint>();
					List<InstanceInfo.PathMovePoint> list2 = new List<InstanceInfo.PathMovePoint>();
					Dictionary<int, InstanceInfo.PathMovePoint>.Enumerator enumerator = instanceInfo3.pathMovePointDic.GetEnumerator();
					FindPathSimple findPathSimple = new FindPathSimple();
					while (enumerator.MoveNext())
					{
						if (UEEngineRoot.Scene.CheckPass(UEGlobal.GetHostPlayer().PlayerEntity, pos, enumerator.Current.Value.pos))
						{
							list.Add(enumerator.Current.Value);
							UELogMan.LogError("begin PathMovePoint id ==" + enumerator.Current.Value.id);
						}
						if (UEEngineRoot.Scene.CheckPass(UEGlobal.GetHostPlayer().PlayerEntity, enumerator.Current.Value.tpos, destPos))
						{
							list2.Add(enumerator.Current.Value);
							UELogMan.LogError("end PathMovePoint id ==" + enumerator.Current.Value.id);
						}
						findPathSimple.AddNode(enumerator.Current.Value);
					}
					if (findPathSimple.FindPath(list, list2))
					{
						for (int i = 0; i < findPathSimple.realPath.Count; i++)
						{
							AutoMoveGoalNode autoMoveGoalNode2 = new AutoMoveGoalNode();
							autoMoveGoalNode2.instanceID = destInstanceID;
							autoMoveGoalNode2.goalPos = findPathSimple.realPath[i].pos;
							_moveGoalNodeList.Add(autoMoveGoalNode2);
							UELogMan.LogError("havePath pathList id ==" + findPathSimple.realPath[i].id);
						}
					}
				}
			}
		}
		AutoMoveGoalNode autoMoveGoalNode3 = new AutoMoveGoalNode();
		autoMoveGoalNode3.instanceID = destInstanceID;
		autoMoveGoalNode3.goalPos = destPos;
		_moveGoalNodeList.Add(autoMoveGoalNode3);
		return true;
	}
}
