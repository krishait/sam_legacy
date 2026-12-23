using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UEHostHorcruxLattice
{
	public enum LatticeNodeState
	{
		Locked = 0,
		Unlocked = 1,
		Inactive = 2
	}

	public enum EdgeColor
	{
		Yellow = 0,
		Pink = 1,
		Green = 2,
		Red = 3,
		Blue = 4,
		Gray = 5,
		Count = 6
	}

	public class NodeEdge
	{
		public int id;

		public int associate_edge_id;

		public int associate_link_id;

		public EdgeColor color;

		public bool shown;
	}

	public class LatticeNode
	{
		public int id;

		public LatticeNodeState state;

		public NodeEdge[] edge;

		public int PowerUpAttrID;

		public int PowerUpLevel;

		public LatticeNode()
		{
			edge = new NodeEdge[4];
			for (int i = 0; i < 4; i++)
			{
				edge[i] = new NodeEdge();
			}
		}
	}

	public class LatticeLink
	{
		public int id;

		public EdgeColor color;

		public bool isActivated;

		public bool isHidden;
	}

	public class Lattice
	{
		public uint HorcruxID;

		public LatticeNode[] _nodeList;

		public LatticeLink[] _linkList;

		public Lattice()
		{
			_nodeList = new LatticeNode[8];
			_linkList = new LatticeLink[15];
			for (int i = 0; i < 8; i++)
			{
				_nodeList[i] = new LatticeNode();
			}
			for (int j = 0; j < 15; j++)
			{
				_linkList[j] = new LatticeLink();
			}
		}
	}

	private class _CppCeiling
	{
		public static bool is_integer_value(float value)
		{
			return (double)Math.Abs(value - (float)(int)value) < 0.001;
		}

		public static int ceiling(float f)
		{
			int num = 0;
			if (!is_integer_value(f))
			{
				return (int)f + 1;
			}
			return (int)f;
		}
	}

	private List<Lattice> _latticeList = new List<Lattice>();

	private List<UIDataHorcrux> _HorcruxList;

	private Dictionary<int, string> latticeSpriteDic;

	public bool Init()
	{
		_latticeList.Clear();
		_HorcruxList = UIDataUtil.GetLstHorcrux();
		InitSpriteDic();
		foreach (UIDataHorcrux horcrux in _HorcruxList)
		{
			Lattice lattice = new Lattice();
			lattice.HorcruxID = horcrux.tid;
			for (int i = 0; i < lattice._linkList.Length; i++)
			{
				lattice._linkList[i].isActivated = false;
				lattice._linkList[i].color = EdgeColor.Gray;
				lattice._linkList[i].isHidden = false;
				lattice._linkList[i].id = i + 1;
			}
			for (int j = 0; j < lattice._nodeList.Length; j++)
			{
				lattice._nodeList[j].state = LatticeNodeState.Locked;
				lattice._nodeList[j].id = j + 1;
				for (int k = 0; k < 4; k++)
				{
					lattice._nodeList[j].edge[k].id = j * 4 + k + 1;
					lattice._nodeList[j].edge[k].color = EdgeColor.Gray;
					lattice._nodeList[j].edge[k].shown = true;
				}
				lattice._nodeList[j].PowerUpLevel = -1;
				lattice._nodeList[j].PowerUpAttrID = 0;
			}
			_latticeList.Add(lattice);
		}
		_SetUpNodeRelation();
		return true;
	}

	private void InitSpriteDic()
	{
		latticeSpriteDic = new Dictionary<int, string>();
		latticeSpriteDic.Add(1, "Lattice_Attribute_31");
		latticeSpriteDic.Add(2, "Lattice_Attribute_31");
		latticeSpriteDic.Add(5, "Lattice_Attribute_17");
		latticeSpriteDic.Add(6, "Lattice_Attribute_17");
		latticeSpriteDic.Add(9, "Lattice_Attribute_28");
		latticeSpriteDic.Add(10, "Lattice_Attribute_28");
		latticeSpriteDic.Add(11, "Lattice_Attribute_30");
		latticeSpriteDic.Add(12, "Lattice_Attribute_30");
		latticeSpriteDic.Add(13, "Lattice_Attribute_2");
		latticeSpriteDic.Add(15, "Lattice_Attribute_26");
		latticeSpriteDic.Add(17, "Lattice_Attribute_7");
		latticeSpriteDic.Add(20, "Lattice_Attribute_32");
		latticeSpriteDic.Add(21, "Lattice_Attribute_22");
		latticeSpriteDic.Add(22, "Lattice_Attribute_9");
		latticeSpriteDic.Add(23, "Lattice_Attribute_20");
		latticeSpriteDic.Add(24, "Lattice_Attribute_0");
		latticeSpriteDic.Add(25, "Lattice_Attribute_33");
		latticeSpriteDic.Add(26, "Lattice_Attribute_23");
		latticeSpriteDic.Add(27, "Lattice_Attribute_10");
		latticeSpriteDic.Add(28, "Lattice_Attribute_21");
		latticeSpriteDic.Add(29, "Lattice_Attribute_1");
		latticeSpriteDic.Add(30, "Lattice_Attribute_15");
		latticeSpriteDic.Add(31, "Lattice_Attribute_14");
		latticeSpriteDic.Add(32, "Lattice_Attribute_12");
		latticeSpriteDic.Add(33, "Lattice_Attribute_13");
		latticeSpriteDic.Add(34, "Lattice_Attribute_11");
		latticeSpriteDic.Add(59, "Lattice_Attribute_4");
		latticeSpriteDic.Add(61, "Lattice_Attribute_39");
		latticeSpriteDic.Add(62, "Lattice_Attribute_37");
		latticeSpriteDic.Add(63, "Lattice_Attribute_38");
		latticeSpriteDic.Add(65, "Lattice_Attribute_24");
		latticeSpriteDic.Add(66, "Lattice_Attribute_16");
		latticeSpriteDic.Add(67, "Lattice_Attribute_3");
		latticeSpriteDic.Add(68, "Lattice_Attribute_29");
		latticeSpriteDic.Add(69, "Lattice_Attribute_25");
		latticeSpriteDic.Add(70, "Lattice_Attribute_27");
		latticeSpriteDic.Add(71, "Lattice_Attribute_41");
		latticeSpriteDic.Add(72, "Lattice_Attribute_35");
		latticeSpriteDic.Add(73, "Lattice_Attribute_34");
		latticeSpriteDic.Add(74, "Lattice_Attribute_18");
		latticeSpriteDic.Add(75, "Lattice_Attribute_19");
	}

	public string GetSpriteName(int key)
	{
		string value = string.Empty;
		if (latticeSpriteDic != null)
		{
			latticeSpriteDic.TryGetValue(key, out value);
		}
		return value;
	}

	private void _SetUpNodeRelation()
	{
		_HorcruxList = UIDataUtil.GetLstHorcrux();
		foreach (UIDataHorcrux horcrux in _HorcruxList)
		{
			Lattice latticeByHorcruxID = GetLatticeByHorcruxID((int)horcrux.tid);
			LATTICE_HORCRUX_CONFIG latticeHorcruxConfig = GetLatticeHorcruxConfig((int)horcrux.tid);
			LATTICE_GENERAL_CONFIG latticeGeneralConfig = UEDataUtil.GetLatticeGeneralConfig();
			if (latticeHorcruxConfig == null || latticeGeneralConfig == null || latticeByHorcruxID == null)
			{
				continue;
			}
			for (int i = 0; i < latticeByHorcruxID._nodeList.Length; i++)
			{
				latticeByHorcruxID._nodeList[i].PowerUpAttrID = latticeHorcruxConfig.attrs[i].attr_id;
				LATTICE_GENERAL_CONFIG.lattice_node.edges[] theEdges = latticeGeneralConfig.theNodes[i].theEdges;
				foreach (LATTICE_GENERAL_CONFIG.lattice_node.edges edges in theEdges)
				{
					NodeEdge nodeEdgeByID = GetNodeEdgeByID(latticeByHorcruxID, edges.edge_id);
					if (nodeEdgeByID != null)
					{
						nodeEdgeByID.associate_edge_id = edges.edge_link_to_id;
						nodeEdgeByID.associate_link_id = edges.link_id;
						if (nodeEdgeByID.associate_link_id <= 0)
						{
							nodeEdgeByID.shown = false;
						}
					}
				}
				if (latticeHorcruxConfig.attrs[i].attr_isOpen)
				{
					continue;
				}
				latticeByHorcruxID._nodeList[i].state = LatticeNodeState.Inactive;
				NodeEdge[] edge = latticeByHorcruxID._nodeList[i].edge;
				foreach (NodeEdge nodeEdge in edge)
				{
					nodeEdge.shown = false;
				}
				LATTICE_GENERAL_CONFIG.lattice_node.edges[] theEdges2 = latticeGeneralConfig.theNodes[i].theEdges;
				foreach (LATTICE_GENERAL_CONFIG.lattice_node.edges edges2 in theEdges2)
				{
					int edge_link_to_id = edges2.edge_link_to_id;
					NodeEdge nodeEdgeByID2 = GetNodeEdgeByID(latticeByHorcruxID, edge_link_to_id);
					if (nodeEdgeByID2 != null)
					{
						nodeEdgeByID2.shown = false;
					}
					int link_id = edges2.link_id;
					LatticeLink latticeLinkByID = GetLatticeLinkByID(latticeByHorcruxID, link_id);
					if (latticeLinkByID != null)
					{
						latticeLinkByID.isHidden = true;
					}
				}
			}
		}
	}

	public void HorcruxLatticeInfoRe(UEGSS2CHorcruxLatticeInfo latticeInfo)
	{
		for (int i = 0; i < latticeInfo.horcLatticeInfoSize; i++)
		{
			UEGSS2CHorcruxLatticeInfo.HorcruxLatticeInfo horcruxLatticeInfo = latticeInfo.theHorcLatticeInfo[i];
			Lattice latticeByHorcruxID = GetLatticeByHorcruxID(horcruxLatticeInfo.horcrux_id);
			if (latticeByHorcruxID == null)
			{
				continue;
			}
			for (int j = 0; j < horcruxLatticeInfo.unlocked_node_size; j++)
			{
				UEGSS2CHorcruxLatticeInfo.nodeInfo nodeInfo = horcruxLatticeInfo.unlocked_node_info[j];
				LatticeNode latticeNodeByID = GetLatticeNodeByID(latticeByHorcruxID, nodeInfo.nodeID);
				if (latticeNodeByID != null)
				{
					latticeNodeByID.PowerUpLevel = nodeInfo.nodePowerUpLevel;
					latticeNodeByID.state = LatticeNodeState.Unlocked;
				}
			}
			for (int k = 0; k < horcruxLatticeInfo.link_size; k++)
			{
				UEGSS2CHorcruxLatticeInfo.linkInfo linkInfo = horcruxLatticeInfo.link_info[k];
				LatticeLink latticeLinkByID = GetLatticeLinkByID(latticeByHorcruxID, linkInfo.linkID);
				if (latticeLinkByID != null)
				{
					if (linkInfo.edge_size == 2 && linkInfo.edge[0].edge_color == linkInfo.edge[1].edge_color)
					{
						latticeLinkByID.isActivated = true;
						latticeLinkByID.color = (EdgeColor)linkInfo.edge[0].edge_color;
					}
					for (int l = 0; l < linkInfo.edge_size; l++)
					{
						int edge_id = linkInfo.edge[l].edge_id;
						NodeEdge nodeEdgeByID = GetNodeEdgeByID(latticeByHorcruxID, edge_id);
						nodeEdgeByID.color = (EdgeColor)linkInfo.edge[l].edge_color;
					}
				}
			}
		}
		RefreshUI();
	}

	private void _UpdateInfo(UEGSS2CHorcruxLattice_Re replayInfo)
	{
		Lattice latticeByHorcruxID = GetLatticeByHorcruxID(replayInfo.horcrux_id);
		if (latticeByHorcruxID == null)
		{
			return;
		}
		for (int i = 0; i < replayInfo.unlocked_node_size; i++)
		{
			UEGSS2CHorcruxLattice_Re.nodeInfo nodeInfo = replayInfo.node_info[i];
			LatticeNode latticeNodeByID = GetLatticeNodeByID(latticeByHorcruxID, nodeInfo.node_id);
			if (latticeNodeByID != null)
			{
				latticeNodeByID.PowerUpLevel = nodeInfo.node_level;
				latticeNodeByID.state = LatticeNodeState.Unlocked;
			}
		}
		for (int j = 0; j < replayInfo.link_size; j++)
		{
			UEGSS2CHorcruxLattice_Re.linkInfo linkInfo = replayInfo.link_info[j];
			LatticeLink latticeLinkByID = GetLatticeLinkByID(latticeByHorcruxID, linkInfo.link_id);
			if (latticeLinkByID == null)
			{
				continue;
			}
			if (linkInfo.edge_size == 2)
			{
				if (linkInfo.edge[0].edge_color == linkInfo.edge[1].edge_color)
				{
					latticeLinkByID.isActivated = true;
					latticeLinkByID.color = (EdgeColor)linkInfo.edge[0].edge_color;
				}
				else
				{
					latticeLinkByID.isActivated = false;
					latticeLinkByID.color = EdgeColor.Gray;
				}
			}
			for (int k = 0; k < linkInfo.edge_size; k++)
			{
				int edge_id = linkInfo.edge[k].edge_id;
				NodeEdge nodeEdgeByID = GetNodeEdgeByID(latticeByHorcruxID, edge_id);
				nodeEdgeByID.color = (EdgeColor)linkInfo.edge[k].edge_color;
			}
		}
	}

	public void HorcruxLatticeRe_unlock(UEGSS2CHorcruxLattice_Re replayInfo)
	{
		_UpdateInfo(replayInfo);
		RefreshUI();
	}

	public void HorcruxLatticeRe_powerup(UEGSS2CHorcruxLattice_Re replayInfo)
	{
		_UpdateInfo(replayInfo);
		RefreshUI();
	}

	public void HorcruxLatticeRe_washedge(UEGSS2CHorcruxLattice_Re replayInfo)
	{
		_UpdateInfo(replayInfo);
		RefreshUI();
	}

	public Lattice GetLatticeByHorcruxID(int horcID)
	{
		foreach (Lattice lattice in _latticeList)
		{
			if (lattice.HorcruxID == horcID)
			{
				return lattice;
			}
		}
		return null;
	}

	public LatticeNode GetLatticeNodeByID(Lattice lattice, int id)
	{
		if (lattice == null)
		{
			return null;
		}
		LatticeNode[] nodeList = lattice._nodeList;
		foreach (LatticeNode latticeNode in nodeList)
		{
			if (latticeNode.id == id)
			{
				return latticeNode;
			}
		}
		return null;
	}

	public LatticeLink GetLatticeLinkByID(Lattice lattice, int id)
	{
		if (lattice == null)
		{
			return null;
		}
		LatticeLink[] linkList = lattice._linkList;
		foreach (LatticeLink latticeLink in linkList)
		{
			if (latticeLink.id == id)
			{
				return latticeLink;
			}
		}
		return null;
	}

	public NodeEdge GetNodeEdgeByID(Lattice lattice, int id)
	{
		if (lattice == null)
		{
			return null;
		}
		LatticeNode[] nodeList = lattice._nodeList;
		foreach (LatticeNode latticeNode in nodeList)
		{
			NodeEdge[] edge = latticeNode.edge;
			foreach (NodeEdge nodeEdge in edge)
			{
				if (nodeEdge.id == id)
				{
					return nodeEdge;
				}
			}
		}
		return null;
	}

	public int GetTotalPowerUpLevel(Lattice lattice)
	{
		int num = 0;
		LatticeNode[] nodeList = lattice._nodeList;
		foreach (LatticeNode latticeNode in nodeList)
		{
			if (latticeNode.PowerUpLevel >= 0)
			{
				num += latticeNode.PowerUpLevel;
			}
		}
		return num;
	}

	public int GetMaxSameColorLinkNum(Lattice lattice)
	{
		int[] array = new int[6];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = 0;
		}
		LatticeLink[] linkList = lattice._linkList;
		foreach (LatticeLink latticeLink in linkList)
		{
			array[(int)latticeLink.color]++;
		}
		array[5] = 0;
		return array.Max();
	}

	public int GetLinkNumByColor(Lattice lattice, EdgeColor color)
	{
		int[] array = new int[6];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = 0;
		}
		LatticeLink[] linkList = lattice._linkList;
		foreach (LatticeLink latticeLink in linkList)
		{
			array[(int)latticeLink.color]++;
		}
		return array[(int)color];
	}

	public int GetFirstActiveLatticeNodeID(Lattice lattice)
	{
		LatticeNode[] nodeList = lattice._nodeList;
		foreach (LatticeNode latticeNode in nodeList)
		{
			if (latticeNode.state != LatticeNodeState.Inactive)
			{
				return latticeNode.id;
			}
		}
		return -1;
	}

	public bool IsLatticeNodeUnlocked(LatticeNode node)
	{
		return node.state == LatticeNodeState.Unlocked;
	}

	public LATTICE_HORCRUX_CONFIG GetLatticeHorcruxConfig(int horcID)
	{
		foreach (UIDataHorcrux horcrux in _HorcruxList)
		{
			DATA_TYPE dt;
			if (horcrux.tid == horcID)
			{
				return UEGlobal.GetDataMan().GetData(horcrux.horcrux_lattice_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as LATTICE_HORCRUX_CONFIG;
			}
		}
		return null;
	}

	public UIDataHorcrux GetHorcruxUIData(uint horcruxId)
	{
		if (_HorcruxList != null)
		{
			for (int i = 0; i < _HorcruxList.Count; i++)
			{
				if (_HorcruxList[i] != null && _HorcruxList[i].tid == horcruxId)
				{
					return _HorcruxList[i];
				}
			}
		}
		return null;
	}

	public Color GetColorByEnum(EdgeColor color)
	{
		switch (color)
		{
		case EdgeColor.Blue:
			return new Color(26f / 255f, 155f / 255f, 251f / 255f);
		case EdgeColor.Green:
			return Color.green;
		case EdgeColor.Pink:
			return new Color(243f / 255f, 122f / 255f, 240f / 255f);
		case EdgeColor.Red:
			return new Color(244f / 255f, 72f / 255f, 36f / 255f);
		case EdgeColor.Yellow:
			return Color.yellow;
		case EdgeColor.Gray:
			return Color.gray;
		default:
			return Color.white;
		}
	}

	private void RefreshUI()
	{
		UIManager uIMan = UEGlobal.GetUIMan();
		if (uIMan != null)
		{
			DlgHorcruxLattice dialog = uIMan.GetDialog<DlgHorcruxLattice>();
			if (dialog != null)
			{
				dialog.RefreshUI();
			}
		}
	}

	public bool CanUpgradeNode(int horcID, int nodeID)
	{
		LATTICE_HORCRUX_CONFIG latticeHorcruxConfig = GetLatticeHorcruxConfig(horcID);
		Lattice latticeByHorcruxID = GetLatticeByHorcruxID(horcID);
		if (latticeHorcruxConfig != null && latticeByHorcruxID != null)
		{
			LatticeNode latticeNodeByID = GetLatticeNodeByID(latticeByHorcruxID, nodeID);
			if (latticeNodeByID != null)
			{
				if (latticeNodeByID.state == LatticeNodeState.Inactive || latticeNodeByID.state == LatticeNodeState.Locked)
				{
					return false;
				}
				int powerUpLevel = latticeNodeByID.PowerUpLevel;
				if (powerUpLevel >= GetMaxPowerUpLevel(latticeHorcruxConfig))
				{
					return false;
				}
				int num = latticeHorcruxConfig.power_up_item_num[powerUpLevel];
				UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
				if (hostPackSet != null)
				{
					int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)latticeHorcruxConfig.power_up_item_id[powerUpLevel]);
					return itemNum >= num;
				}
			}
		}
		return false;
	}

	public bool CanUnlockNode(int horcID, int nodeID)
	{
		LATTICE_HORCRUX_CONFIG latticeHorcruxConfig = GetLatticeHorcruxConfig(horcID);
		Lattice latticeByHorcruxID = GetLatticeByHorcruxID(horcID);
		if (latticeHorcruxConfig != null && latticeByHorcruxID != null)
		{
			LatticeNode latticeNodeByID = GetLatticeNodeByID(latticeByHorcruxID, nodeID);
			if (latticeNodeByID != null)
			{
				int unlock_horcrux_level = latticeHorcruxConfig.attrs[nodeID - 1].unlock_horcrux_level;
				UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
				if (hostHorcruxLatticeMan == null)
				{
					return false;
				}
				if (hostHorcruxLatticeMan.GetHorcruxStage(horcID) < unlock_horcrux_level)
				{
					return false;
				}
				if (latticeNodeByID.state == LatticeNodeState.Unlocked || latticeNodeByID.state == LatticeNodeState.Inactive)
				{
					return false;
				}
				int unlock_item_num = latticeHorcruxConfig.attrs[nodeID - 1].unlock_item_num;
				UEHostPackSet hostPackSet = UEGlobal.GetHostPackSet();
				if (hostPackSet != null)
				{
					int itemNum = hostPackSet.GetItemNum((uint)latticeHorcruxConfig.attrs[nodeID - 1].unlock_item_id);
					return itemNum >= unlock_item_num;
				}
			}
		}
		return false;
	}

	public string GetPropNameFromAddOnPackage(int addOnid)
	{
		PROPERTY_ADDON propertyConfigByAddOnID = UEDataUtil.GetPropertyConfigByAddOnID((uint)addOnid);
		if (propertyConfigByAddOnID != null)
		{
			string text = UEGlobal.GetString("ADDON_TYPE_" + propertyConfigByAddOnID.addon_type);
			return (text == null) ? string.Empty : text;
		}
		return string.Empty;
	}

	public string GetPropNameFromPropConf(int propID)
	{
		PROPERTY_ADDON propertyConfigByPropID = UEDataUtil.GetPropertyConfigByPropID((uint)propID);
		if (propertyConfigByPropID != null)
		{
			string text = UEGlobal.GetString("ADDON_TYPE_" + propertyConfigByPropID.addon_type);
			return (text == null) ? string.Empty : text;
		}
		return string.Empty;
	}

	public string GetSkillValueFromAddOnConf(LATTICE_HORCRUX_CONFIG latticeHorcConf, int addOnID, int level)
	{
		PROPERTY_ADDON propertyConfigByAddOnID = UEDataUtil.GetPropertyConfigByAddOnID((uint)addOnID);
		if (propertyConfigByAddOnID != null && latticeHorcConf != null)
		{
			float num = 0f;
			if (propertyConfigByAddOnID.param_type == 0)
			{
				num = propertyConfigByAddOnID.int_value;
			}
			else if (propertyConfigByAddOnID.param_type == 1)
			{
				num = propertyConfigByAddOnID.float_value;
			}
			if (level > latticeHorcConf.power_up_value_promotion.Length || level < 0)
			{
				return "0";
			}
			if (level == 0)
			{
				if (UEGlobal.IsMasterOrResist(propertyConfigByAddOnID.addon_type))
				{
					return UEGlobal.GetMasterOrResistString(propertyConfigByAddOnID.int_value);
				}
				float num2 = 0f;
				return _CppCeiling.ceiling((1f + num2) * num).ToString();
			}
			if (UEGlobal.IsMasterOrResist(propertyConfigByAddOnID.addon_type))
			{
				float num3 = latticeHorcConf.power_up_value_promotion[level - 1];
				int val = _CppCeiling.ceiling((1f + num3) * (float)propertyConfigByAddOnID.int_value);
				return UEGlobal.GetMasterOrResistString(val);
			}
			float num4 = latticeHorcConf.power_up_value_promotion[level - 1];
			return _CppCeiling.ceiling((1f + num4) * num).ToString();
		}
		return string.Empty;
	}

	public string GetSkillValueFromPropConf(LATTICE_HORCRUX_CONFIG latticeHorcConf, int propID, int level)
	{
		PROPERTY_ADDON propertyConfigByPropID = UEDataUtil.GetPropertyConfigByPropID((uint)propID);
		if (propertyConfigByPropID != null && latticeHorcConf != null)
		{
			float num = 0f;
			if (propertyConfigByPropID.param_type == 0)
			{
				num = propertyConfigByPropID.int_value;
			}
			else if (propertyConfigByPropID.param_type == 1)
			{
				num = propertyConfigByPropID.float_value;
			}
			if (level > latticeHorcConf.power_up_value_promotion.Length || level < 0)
			{
				return "0";
			}
			if (level == 0)
			{
				if (UEGlobal.IsMasterOrResist(propertyConfigByPropID.addon_type))
				{
					return UEGlobal.GetMasterOrResistString(propertyConfigByPropID.int_value);
				}
				float num2 = 0f;
				return _CppCeiling.ceiling((1f + num2) * num).ToString();
			}
			if (UEGlobal.IsMasterOrResist(propertyConfigByPropID.addon_type))
			{
				float num3 = latticeHorcConf.power_up_value_promotion[level - 1];
				int val = _CppCeiling.ceiling((1f + num3) * (float)propertyConfigByPropID.int_value);
				return UEGlobal.GetMasterOrResistString(val);
			}
			float num4 = latticeHorcConf.power_up_value_promotion[level - 1];
			return _CppCeiling.ceiling((1f + num4) * num).ToString();
		}
		return string.Empty;
	}

	public string GetLinkValFromAddOnConf(LATTICE_HORCRUX_CONFIG latticeHorcConf, int addOnID, int level)
	{
		PROPERTY_ADDON propertyConfigByAddOnID = UEDataUtil.GetPropertyConfigByAddOnID((uint)addOnID);
		if (propertyConfigByAddOnID != null && latticeHorcConf != null)
		{
			float num = 0f;
			if (propertyConfigByAddOnID.param_type == 0)
			{
				num = propertyConfigByAddOnID.int_value;
			}
			else if (propertyConfigByAddOnID.param_type == 1)
			{
				num = propertyConfigByAddOnID.float_value;
			}
			if (level > latticeHorcConf.power_up_value_promotion.Length || level <= 0)
			{
				if (UEGlobal.IsMasterOrResist(propertyConfigByAddOnID.addon_type))
				{
					return UEGlobal.GetMasterOrResistString(propertyConfigByAddOnID.int_value);
				}
				return "0";
			}
			if (UEGlobal.IsMasterOrResist(propertyConfigByAddOnID.addon_type))
			{
				return UEGlobal.GetMasterOrResistString(propertyConfigByAddOnID.int_value * level);
			}
			return _CppCeiling.ceiling((float)level * num).ToString();
		}
		return string.Empty;
	}

	public int GetHorcruxStage(int horcID)
	{
		UEHostHorcrux hostHorcruxMan = UEGlobal.GetHostHorcruxMan();
		if (hostHorcruxMan == null)
		{
			return -1;
		}
		UnlockHorInfo unlockHorInfoById = hostHorcruxMan.GetUnlockHorInfoById((uint)horcID);
		if (unlockHorInfoById != null)
		{
			return unlockHorInfoById.HorcruxStage;
		}
		return -1;
	}

	public int GetMaxPowerUpLevel(LATTICE_HORCRUX_CONFIG conf)
	{
		if (conf == null)
		{
			return -1;
		}
		for (int i = 0; i < conf.power_up_item_id.Length; i++)
		{
			if (conf.power_up_item_id[i] <= 0)
			{
				return i;
			}
		}
		return conf.power_up_item_id.Length;
	}

	public bool AllNodesUnlock(Lattice lattice)
	{
		LatticeNode[] nodeList = lattice._nodeList;
		foreach (LatticeNode latticeNode in nodeList)
		{
			if (latticeNode.state == LatticeNodeState.Locked)
			{
				return false;
			}
		}
		return true;
	}
}
