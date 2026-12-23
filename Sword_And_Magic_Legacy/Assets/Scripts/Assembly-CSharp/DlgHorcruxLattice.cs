using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgHorcruxLattice : DlgPanel
{
	[Serializable]
	public class Node
	{
		public UISprite edge_0_sprite;

		public UISprite edge_0_inactive;

		public UISprite edge_1_sprite;

		public UISprite edge_1_inactive;

		public UISprite edge_2_sprite;

		public UISprite edge_2_inactive;

		public UISprite edge_3_sprite;

		public UISprite edge_3_inactive;

		public UISprite locked_sprite;

		public UISprite unlocked_sprite;

		public UISprite inactive_sprite;

		public UISprite bg_sprite;

		public GameObject select_obj;

		public UILabel power_up_level_label;

		public DlgButton response_button;
	}

	private enum TabType
	{
		Tab_Lattice_Attr = 0,
		Tab_Lattice_forge = 1,
		Tab_Count = 2
	}

	public DlgScrollView HorScrollView;

	public DlgTabView LinkAttrView;

	public DlgTabView BasicAttrView;

	public DlgTabView BeforeUnlockAttrView;

	public DlgTabView AttrTabView;

	public GameObject HorcruxAttrObj;

	public GameObject HorcruxBeforeUnlockObj;

	public GameObject HorcruxForgeObj;

	public DlgButton WashEdgeBtn;

	public DlgButton PowerUpBtn;

	public DlgButton UnlockBtn;

	public UISprite LockEdgeItemSprite;

	public UILabel LockEdgeItemNum;

	public UISprite WashEdgeItemSprite;

	public UILabel WashEdgeItemNum;

	public UISprite PowerUpItemSprite;

	public UILabel PowerUpItemNum;

	public UILabel PowerUpSuccessRatio;

	public UILabel PowerUpCurrentLevel;

	public UILabel PowerUpNextLevel;

	public UILabel PowerUpCurrentAttr;

	public UILabel PowerUpNextAttr;

	public UILabel PowerUpAttrDesc;

	public DlgInventoryItem UnlockItem;

	public UILabel UnlockItemNum;

	public UILabel UnlockConditionDesc;

	public UILabel UnlockConditionNum;

	public UISprite ForgeEdge_Attr_icon;

	public DlgCheckBox Edge_0_lock;

	public UISprite ForgeEdge_0;

	public UISprite AdjacentEdge_0;

	public DlgCheckBox Edge_1_lock;

	public UISprite ForgeEdge_1;

	public UISprite AdjacentEdge_1;

	public DlgCheckBox Edge_2_lock;

	public UISprite ForgeEdge_2;

	public UISprite AdjacentEdge_2;

	public DlgCheckBox Edge_3_lock;

	public UISprite ForgeEdge_3;

	public UISprite AdjacentEdge_3;

	public UISprite[] Edges;

	public UISprite[] InactiveEdges;

	public Node[] Nodes;

	public DlgButton MaxSameColorHintBtn;

	public GameObject MaxSameColorHintObj;

	public DlgButton TotalPowerUpHintBtn;

	public GameObject TotalPowerUpHintObj;

	public UILabel MaxSameColorSkillDesc;

	public UILabel MaxSameColorNum;

	public UILabel TotalPowerUpSkillDesc;

	public UILabel TotalPowerUpNum;

	public UILabel ExpandCurrentMaxSameColorNum;

	public UILabel ExpandCurrentMaxSameColorSkillDesc;

	public UILabel ExpandNextMaxSameColorNum;

	public UILabel ExpandNextMaxSameColorSkillDesc;

	public UILabel ExpandCurrentPowerUpNum;

	public UILabel ExpandCurrentPowerUpSkillDesc;

	public UILabel ExpandNextPowerUpNum;

	public UILabel ExpandNextPowerUpSkillDesc;

	public GameObject BeforeUpgradeMax;

	public GameObject AfterUpgradeMax;

	public GameObject BackGroundObj;

	private List<UIDataHorcrux> _HorcruxUIData;

	private uint _CurSelectedHorcID;

	private int _CurSelectedLatticeNodeID;

	private UEHostHorcruxLattice.Lattice _CurLattice;

	private LATTICE_HORCRUX_CONFIG _CurLatticeHorcConfig;

	private LATTICE_GENERAL_CONFIG _GeneralConfig;

	private LATTICE_COLOR_CONFIG _ColorConfig;

	private int _curTabIndex;

	private int _NodeIndex = -1;

	private HorcruxUIType cachedDisPlayType = HorcruxUIType.All;

	public override void OnPostInit()
	{
		base.OnPostInit();
		_GeneralConfig = UEDataUtil.GetLatticeGeneralConfig();
		_ColorConfig = UEDataUtil.GetLatticeColorConfig();
		if (Edge_0_lock != null)
		{
			Edge_0_lock.SetOnCheckCallback((bool isChecked) =>
			{
				RefreshWashEdgeUI();
			});
		}
		if (Edge_1_lock != null)
		{
			Edge_1_lock.SetOnCheckCallback((bool isChecked) =>
			{
				RefreshWashEdgeUI();
			});
		}
		if (Edge_2_lock != null)
		{
			Edge_2_lock.SetOnCheckCallback((bool isChecked) =>
			{
				RefreshWashEdgeUI();
			});
		}
		if (Edge_3_lock != null)
		{
			Edge_3_lock.SetOnCheckCallback((bool isChecked) =>
			{
				RefreshWashEdgeUI();
			});
		}
		if (MaxSameColorHintBtn != null)
		{
			MaxSameColorHintBtn.SetOnPressDownCallback(() =>
			{
				if (MaxSameColorHintObj != null && !MaxSameColorHintObj.gameObject.activeSelf)
				{
					MaxSameColorHintObj.gameObject.SetActive(true);
				}
			});
			MaxSameColorHintBtn.SetOnPressUpCallback(() =>
			{
				if (MaxSameColorHintObj != null && MaxSameColorHintObj.gameObject.activeSelf)
				{
					MaxSameColorHintObj.gameObject.SetActive(false);
				}
			});
		}
		if (!(TotalPowerUpHintBtn != null))
		{
			return;
		}
		TotalPowerUpHintBtn.SetOnPressDownCallback(() =>
		{
			if (TotalPowerUpHintObj != null && !TotalPowerUpHintObj.gameObject.activeSelf)
			{
				TotalPowerUpHintObj.gameObject.SetActive(true);
			}
		});
		TotalPowerUpHintBtn.SetOnPressUpCallback(() =>
		{
			if (TotalPowerUpHintObj != null && TotalPowerUpHintObj.gameObject.activeSelf)
			{
				TotalPowerUpHintObj.gameObject.SetActive(false);
			}
		});
	}

	public void InitDisPlayDataAndPanel(HorcruxUIType type = HorcruxUIType.All)
	{
		List<UIDataHorcrux> lstHorcrux = UIDataUtil.GetLstHorcrux();
		if (lstHorcrux == null)
		{
			return;
		}
		cachedDisPlayType = type;
		if (type == HorcruxUIType.All)
		{
			_HorcruxUIData = lstHorcrux;
		}
		else
		{
			_HorcruxUIData = new List<UIDataHorcrux>();
			for (int i = 0; i < lstHorcrux.Count; i++)
			{
				if (lstHorcrux[i] != null && lstHorcrux[i].displayType == (int)type)
				{
					_HorcruxUIData.Add(lstHorcrux[i]);
				}
			}
		}
		_curTabIndex = 0;
		_CurSelectedHorcID = 0u;
		_CurSelectedLatticeNodeID = -1;
		_CurLatticeHorcConfig = null;
		_NodeIndex = -1;
		_CurLattice = null;
		if (HorScrollView != null && _HorcruxUIData != null)
		{
			HorScrollView.Init(_HorcruxUIData.Count, (DlgGridCell cell, int index) =>
			{
				DlgHorcruxLatticeCell dlgHorcruxLatticeCell = cell as DlgHorcruxLatticeCell;
				if (dlgHorcruxLatticeCell != null)
				{
					dlgHorcruxLatticeCell.Init(_HorcruxUIData[index]);
				}
			}, (DlgGridCell cell, int index) =>
			{
				DlgHorcruxLatticeCell dlgHorcruxLatticeCell = cell as DlgHorcruxLatticeCell;
				UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
				if (dlgHorcruxLatticeCell != null && hostHorcruxLatticeMan != null)
				{
					UIManager uIMan2 = UEGlobal.GetUIMan();
					if (uIMan2 != null)
					{
						DlgHorcruxMain dialog2 = uIMan2.GetDialog<DlgHorcruxMain>();
						if (dialog2 != null)
						{
							dialog2.curHorcIndex = index;
						}
					}
					_CurSelectedHorcID = dlgHorcruxLatticeCell.GetHorId();
					_CurLattice = hostHorcruxLatticeMan.GetLatticeByHorcruxID((int)_CurSelectedHorcID);
					_CurLatticeHorcConfig = hostHorcruxLatticeMan.GetLatticeHorcruxConfig((int)_CurSelectedHorcID);
					_CurSelectedLatticeNodeID = -1;
					_NodeIndex = -1;
					RefreshUI();
				}
			});
			if (_HorcruxUIData.Count > 0)
			{
				UIManager uIMan = UEGlobal.GetUIMan();
				if (uIMan != null)
				{
					DlgHorcruxMain dialog = uIMan.GetDialog<DlgHorcruxMain>();
					if (dialog != null)
					{
						int curHorcIndex = dialog.curHorcIndex;
						if (curHorcIndex < 0 || curHorcIndex >= _HorcruxUIData.Count)
						{
							curHorcIndex = 0;
						}
						HorScrollView.UpdateView(dialog.curHorcIndex);
						HorScrollView.ScrollToCell(dialog.curHorcIndex);
					}
					else
					{
						HorScrollView.UpdateView(0);
						HorScrollView.ScrollToCell(0);
					}
				}
			}
		}
		string[] array = new string[2];
		for (int num = 0; num < array.Length; num++)
		{
			array[num] = UEGlobal.GetString("HorcruxLattice_Tab" + (num + 1));
		}
		if (AttrTabView != null)
		{
			AttrTabView.Init(array, (DlgGridCell item, int index) =>
			{
				switch (index)
				{
				case 0:
					_curTabIndex = 0;
					HorcruxAttrObj.SetActive(true);
					HorcruxBeforeUnlockObj.SetActive(false);
					HorcruxForgeObj.SetActive(false);
					if (_CurSelectedLatticeNodeID > 0)
					{
						Nodes[_CurSelectedLatticeNodeID - 1].select_obj.gameObject.SetActive(false);
					}
					_CurSelectedLatticeNodeID = -1;
					break;
				case 1:
				{
					_curTabIndex = 1;
					HorcruxAttrObj.SetActive(false);
					UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
					if (_CurSelectedLatticeNodeID < 0 && hostHorcruxLatticeMan != null && _CurLattice != null)
					{
						if (_NodeIndex > 0 && hostHorcruxLatticeMan.GetFirstActiveLatticeNodeID(_CurLattice) <= _NodeIndex)
						{
							_CurSelectedLatticeNodeID = _NodeIndex;
						}
						else
						{
							_CurSelectedLatticeNodeID = hostHorcruxLatticeMan.GetFirstActiveLatticeNodeID(_CurLattice);
							_NodeIndex = _CurSelectedLatticeNodeID;
						}
						OnNodeSelectChange(_CurSelectedLatticeNodeID);
					}
					UEHostHorcruxLattice.LatticeNode latticeNodeByID = hostHorcruxLatticeMan.GetLatticeNodeByID(_CurLattice, _CurSelectedLatticeNodeID);
					if (latticeNodeByID != null)
					{
						HorcruxForgeObj.SetActive(hostHorcruxLatticeMan.IsLatticeNodeUnlocked(latticeNodeByID));
						HorcruxBeforeUnlockObj.SetActive(!hostHorcruxLatticeMan.IsLatticeNodeUnlocked(latticeNodeByID));
					}
					break;
				}
				}
			});
			AttrTabView.NotSelectIfIndexSame = false;
			AttrTabView.UpdateView(0);
		}
		for (int num2 = 0; num2 < Nodes.Length; num2++)
		{
			if (Nodes[num2] == null)
			{
				continue;
			}
			int node_id = num2 + 1;
			Nodes[num2].response_button.SetOnClickCallback(() =>
			{
				if (_CurLatticeHorcConfig.attrs[node_id - 1].attr_isOpen)
				{
					OnNodeSelectChange(node_id);
				}
			});
		}
		RefreshUI();
	}

	public void RefreshUI()
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan == null || _CurLatticeHorcConfig == null)
		{
			return;
		}
		if (BackGroundObj != null && _CurLattice != null)
		{
			BackGroundObj.SetActive(hostHorcruxLatticeMan.AllNodesUnlock(_CurLattice));
			if (BackGroundObj.activeSelf)
			{
				UEUITools.PlayTween(BackGroundObj, 5);
			}
		}
		if (AttrTabView != null)
		{
			if (_curTabIndex == 0)
			{
				AttrTabView.SelectCell(0);
				_CurSelectedLatticeNodeID = -1;
			}
			else if (_curTabIndex == 1)
			{
				AttrTabView.SelectCell(1);
				if (_CurSelectedLatticeNodeID < 0)
				{
					_CurSelectedLatticeNodeID = hostHorcruxLatticeMan.GetFirstActiveLatticeNodeID(_CurLattice);
				}
				_NodeIndex = _CurSelectedLatticeNodeID;
			}
		}
		if (MaxSameColorNum != null && MaxSameColorSkillDesc != null)
		{
			int maxSameColorLinkNum = hostHorcruxLatticeMan.GetMaxSameColorLinkNum(_CurLattice);
			MaxSameColorNum.text = maxSameColorLinkNum.ToString();
			int sameColorNumLevel = GetSameColorNumLevel(maxSameColorLinkNum, _CurLatticeHorcConfig);
			string useDesc;
			string compDesc;
			string text;
			string attackType;
			string actionName;
			string postion;
			bool useDetail;
			string descDetail;
			UESkill.GetDesc(_CurLatticeHorcConfig.max_same_color_link_skill_id, sameColorNumLevel, out useDesc, out compDesc, out text, out attackType, out actionName, out postion, out useDetail, out descDetail, true);
			MaxSameColorSkillDesc.text = useDesc;
		}
		if (TotalPowerUpNum != null && TotalPowerUpSkillDesc != null)
		{
			int totalPowerUpLevel = hostHorcruxLatticeMan.GetTotalPowerUpLevel(_CurLattice);
			TotalPowerUpNum.text = totalPowerUpLevel.ToString();
			int totalPowerUpLevel2 = GetTotalPowerUpLevel(totalPowerUpLevel, _CurLatticeHorcConfig);
			string useDesc2;
			string compDesc2;
			string text2;
			string attackType2;
			string actionName2;
			string postion2;
			bool useDetail2;
			string descDetail2;
			UESkill.GetDesc(_CurLatticeHorcConfig.power_up_skill_id, totalPowerUpLevel2, out useDesc2, out compDesc2, out text2, out attackType2, out actionName2, out postion2, out useDetail2, out descDetail2, true);
			TotalPowerUpSkillDesc.text = useDesc2;
		}
		if (ExpandCurrentMaxSameColorNum != null && ExpandCurrentMaxSameColorSkillDesc != null && ExpandNextMaxSameColorNum != null && ExpandNextMaxSameColorSkillDesc != null)
		{
			int maxSameColorLinkNum2 = hostHorcruxLatticeMan.GetMaxSameColorLinkNum(_CurLattice);
			int sameColorNumLevel2 = GetSameColorNumLevel(maxSameColorLinkNum2, _CurLatticeHorcConfig);
			ExpandCurrentMaxSameColorNum.text = maxSameColorLinkNum2.ToString();
			ExpandNextMaxSameColorNum.text = ((_CurLatticeHorcConfig.max_same_color_link_level.Length <= sameColorNumLevel2) ? string.Empty : _CurLatticeHorcConfig.max_same_color_link_level[sameColorNumLevel2].ToString());
			string useDesc3;
			string compDesc3;
			string text3;
			string attackType3;
			string actionName3;
			string postion3;
			bool useDetail3;
			string descDetail3;
			UESkill.GetDesc(_CurLatticeHorcConfig.max_same_color_link_skill_id, sameColorNumLevel2, out useDesc3, out compDesc3, out text3, out attackType3, out actionName3, out postion3, out useDetail3, out descDetail3, true);
			ExpandCurrentMaxSameColorSkillDesc.text = useDesc3;
			UESkill.GetDesc(_CurLatticeHorcConfig.max_same_color_link_skill_id, sameColorNumLevel2 + 1, out useDesc3, out compDesc3, out text3, out attackType3, out actionName3, out postion3, out useDetail3, out descDetail3, true);
			ExpandNextMaxSameColorSkillDesc.text = useDesc3;
		}
		if (ExpandCurrentPowerUpNum != null && ExpandCurrentPowerUpSkillDesc != null && ExpandNextPowerUpNum != null && ExpandNextPowerUpSkillDesc != null)
		{
			int totalPowerUpLevel3 = hostHorcruxLatticeMan.GetTotalPowerUpLevel(_CurLattice);
			int totalPowerUpLevel4 = GetTotalPowerUpLevel(totalPowerUpLevel3, _CurLatticeHorcConfig);
			ExpandCurrentPowerUpNum.text = totalPowerUpLevel3.ToString();
			ExpandNextPowerUpNum.text = ((totalPowerUpLevel4 >= _CurLatticeHorcConfig.power_up_level.Length) ? string.Empty : _CurLatticeHorcConfig.power_up_level[totalPowerUpLevel4].ToString());
			string useDesc4;
			string compDesc4;
			string text4;
			string attackType4;
			string actionName4;
			string postion4;
			bool useDetail4;
			string descDetail4;
			UESkill.GetDesc(_CurLatticeHorcConfig.power_up_skill_id, totalPowerUpLevel4, out useDesc4, out compDesc4, out text4, out attackType4, out actionName4, out postion4, out useDetail4, out descDetail4, true);
			ExpandCurrentPowerUpSkillDesc.text = useDesc4;
			UESkill.GetDesc(_CurLatticeHorcConfig.power_up_skill_id, totalPowerUpLevel4 + 1, out useDesc4, out compDesc4, out text4, out attackType4, out actionName4, out postion4, out useDetail4, out descDetail4, true);
			ExpandNextPowerUpSkillDesc.text = useDesc4;
		}
		if (LinkAttrView != null)
		{
			LinkAttrView.Init(5, (DlgGridCell cell, int index) =>
			{
				DlgHorcruxLatticeLinkAttrCell dlgHorcruxLatticeLinkAttrCell = cell as DlgHorcruxLatticeLinkAttrCell;
				UEHostHorcruxLattice hostHorcruxLatticeMan2 = UEGlobal.GetHostHorcruxLatticeMan();
				if (hostHorcruxLatticeMan2 != null && dlgHorcruxLatticeLinkAttrCell != null)
				{
					dlgHorcruxLatticeLinkAttrCell.set_info(index, hostHorcruxLatticeMan2.GetLinkNumByColor(_CurLattice, (UEHostHorcruxLattice.EdgeColor)index), _CurLatticeHorcConfig);
				}
			});
			LinkAttrView.UpdateView(0);
		}
		if (BasicAttrView != null)
		{
			List<KeyValuePair<int, int>> propList = new List<KeyValuePair<int, int>>();
			for (int num = 0; num < 8; num++)
			{
				UEHostHorcruxLattice.LatticeNode latticeNodeByID = hostHorcruxLatticeMan.GetLatticeNodeByID(_CurLattice, num + 1);
				if (latticeNodeByID != null && latticeNodeByID.PowerUpLevel >= 0)
				{
					propList.Add(new KeyValuePair<int, int>(latticeNodeByID.PowerUpAttrID, latticeNodeByID.PowerUpLevel));
				}
			}
			BasicAttrView.Init(propList.Count, (DlgGridCell cell, int index) =>
			{
				DlgHorcruxLatticeBasicAttrCell dlgHorcruxLatticeBasicAttrCell = cell as DlgHorcruxLatticeBasicAttrCell;
				if (dlgHorcruxLatticeBasicAttrCell != null)
				{
					dlgHorcruxLatticeBasicAttrCell.set_info(propList[index].Key, propList[index].Value, _CurLatticeHorcConfig);
				}
			});
			BasicAttrView.UpdateView(0);
		}
		RefreshWashEdgeUI();
		RefreshPowerUpUI();
		RefreshUnlockUI();
		RefreshLatticeUI();
	}

	private void OnNodeSelectChange(int node_id)
	{
		Edge_0_lock.SetChecked(false, false);
		Edge_1_lock.SetChecked(false, false);
		Edge_2_lock.SetChecked(false, false);
		Edge_3_lock.SetChecked(false, false);
		_CurSelectedLatticeNodeID = node_id;
		_NodeIndex = _CurSelectedLatticeNodeID;
		AttrTabView.SelectCell(1);
		RefreshWashEdgeUI();
		RefreshPowerUpUI();
		RefreshUnlockUI();
		RefreshLatticeUI();
	}

	private void RefreshWashEdgeUI()
	{
		UEHostHorcruxLattice latticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (latticeMan == null || _CurLatticeHorcConfig == null)
		{
			return;
		}
		UEHostHorcruxLattice.LatticeNode CurrentNode = latticeMan.GetLatticeNodeByID(_CurLattice, _CurSelectedLatticeNodeID);
		if (CurrentNode == null || ForgeEdge_0 == null || ForgeEdge_1 == null || ForgeEdge_2 == null || ForgeEdge_3 == null || AdjacentEdge_0 == null || AdjacentEdge_1 == null || AdjacentEdge_2 == null || AdjacentEdge_3 == null)
		{
			return;
		}
		ForgeEdge_0.gameObject.SetActive(CurrentNode.edge[0].shown);
		AdjacentEdge_0.gameObject.SetActive(CurrentNode.edge[0].shown);
		ForgeEdge_1.gameObject.SetActive(CurrentNode.edge[1].shown);
		AdjacentEdge_1.gameObject.SetActive(CurrentNode.edge[1].shown);
		ForgeEdge_2.gameObject.SetActive(CurrentNode.edge[2].shown);
		AdjacentEdge_2.gameObject.SetActive(CurrentNode.edge[2].shown);
		ForgeEdge_3.gameObject.SetActive(CurrentNode.edge[3].shown);
		AdjacentEdge_3.gameObject.SetActive(CurrentNode.edge[3].shown);
		int num = Convert.ToInt32(CurrentNode.edge[0].shown) + Convert.ToInt32(CurrentNode.edge[1].shown) + Convert.ToInt32(CurrentNode.edge[2].shown) + Convert.ToInt32(CurrentNode.edge[3].shown);
		int num2 = Convert.ToInt32(Edge_0_lock.IsChecked()) + Convert.ToInt32(Edge_1_lock.IsChecked()) + Convert.ToInt32(Edge_2_lock.IsChecked()) + Convert.ToInt32(Edge_3_lock.IsChecked());
		int num3 = num - num2;
		if (num3 <= 2)
		{
			Edge_0_lock.gameObject.SetActive(Edge_0_lock.IsChecked() && CurrentNode.edge[0].shown);
			Edge_1_lock.gameObject.SetActive(Edge_1_lock.IsChecked() && CurrentNode.edge[1].shown);
			Edge_2_lock.gameObject.SetActive(Edge_2_lock.IsChecked() && CurrentNode.edge[2].shown);
			Edge_3_lock.gameObject.SetActive(Edge_3_lock.IsChecked() && CurrentNode.edge[3].shown);
		}
		else
		{
			Edge_0_lock.gameObject.SetActive(CurrentNode.edge[0].shown);
			Edge_1_lock.gameObject.SetActive(CurrentNode.edge[1].shown);
			Edge_2_lock.gameObject.SetActive(CurrentNode.edge[2].shown);
			Edge_3_lock.gameObject.SetActive(CurrentNode.edge[3].shown);
		}
		ForgeEdge_0.color = latticeMan.GetColorByEnum(CurrentNode.edge[0].color);
		ForgeEdge_1.color = latticeMan.GetColorByEnum(CurrentNode.edge[1].color);
		ForgeEdge_2.color = latticeMan.GetColorByEnum(CurrentNode.edge[2].color);
		ForgeEdge_3.color = latticeMan.GetColorByEnum(CurrentNode.edge[3].color);
		UEHostHorcruxLattice.NodeEdge nodeEdgeByID = latticeMan.GetNodeEdgeByID(_CurLattice, CurrentNode.edge[0].associate_edge_id);
		if (nodeEdgeByID != null)
		{
			AdjacentEdge_0.color = latticeMan.GetColorByEnum(nodeEdgeByID.color);
		}
		UEHostHorcruxLattice.NodeEdge nodeEdgeByID2 = latticeMan.GetNodeEdgeByID(_CurLattice, CurrentNode.edge[1].associate_edge_id);
		if (nodeEdgeByID2 != null)
		{
			AdjacentEdge_1.color = latticeMan.GetColorByEnum(nodeEdgeByID2.color);
		}
		UEHostHorcruxLattice.NodeEdge nodeEdgeByID3 = latticeMan.GetNodeEdgeByID(_CurLattice, CurrentNode.edge[2].associate_edge_id);
		if (nodeEdgeByID3 != null)
		{
			AdjacentEdge_2.color = latticeMan.GetColorByEnum(nodeEdgeByID3.color);
		}
		UEHostHorcruxLattice.NodeEdge nodeEdgeByID4 = latticeMan.GetNodeEdgeByID(_CurLattice, CurrentNode.edge[3].associate_edge_id);
		if (nodeEdgeByID4 != null)
		{
			AdjacentEdge_3.color = latticeMan.GetColorByEnum(nodeEdgeByID4.color);
		}
		bool itemMeet = true;
		bool lockMeet = true;
		if (LockEdgeItemNum != null)
		{
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)_CurLatticeHorcConfig.lock_edge_item_id);
			int num4 = ((num2 >= 2) ? _CurLatticeHorcConfig.lock_two_edge_cost_num : ((num2 == 1) ? _CurLatticeHorcConfig.lock_one_edge_cost_num : 0));
			LockEdgeItemNum.text = itemNum + "/" + num4;
			LockEdgeItemNum.color = ((itemNum < num4) ? Color.red : Color.green);
			bool flag = false;
			if (!LockEdgeItemNum.gameObject.transform.parent.gameObject.activeSelf && num4 > 0)
			{
				flag = true;
			}
			LockEdgeItemNum.gameObject.transform.parent.gameObject.SetActive(num4 > 0);
			if (flag)
			{
				UEUITools.PlayTween(LockEdgeItemNum.gameObject.transform.parent.gameObject, 10);
			}
			if (itemNum < num4)
			{
				lockMeet = false;
			}
		}
		if (WashEdgeItemNum != null)
		{
			int itemNum2 = UEGlobal.GetHostPackSet().GetItemNum((uint)_CurLatticeHorcConfig.wash_edge_item_id);
			int wash_edge_cost_num = _CurLatticeHorcConfig.wash_edge_cost_num;
			WashEdgeItemNum.text = itemNum2 + "/" + wash_edge_cost_num;
			WashEdgeItemNum.color = ((itemNum2 < wash_edge_cost_num) ? Color.red : Color.green);
			if (itemNum2 < wash_edge_cost_num)
			{
				itemMeet = false;
			}
		}
		if (LockEdgeItemSprite != null)
		{
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)_CurLatticeHorcConfig.lock_edge_item_id);
			if (ivrtInfo != null)
			{
				UEUITools.SetSpriteName(LockEdgeItemSprite, ivrtInfo.GetIconName());
			}
			if (LockEdgeItemSprite.gameObject.GetComponent<DlgButton>() != null)
			{
				uint ItemId = (uint)_CurLatticeHorcConfig.lock_edge_item_id;
				LockEdgeItemSprite.gameObject.GetComponent<DlgButton>().SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover(ItemId);
				});
			}
		}
		if (ForgeEdge_Attr_icon != null)
		{
			int attr_id = _CurLatticeHorcConfig.attrs[_CurSelectedLatticeNodeID - 1].attr_id;
			PROPERTY_ADDON propertyConfigByAddOnID = UEDataUtil.GetPropertyConfigByAddOnID((uint)attr_id);
			if (propertyConfigByAddOnID != null)
			{
				string spriteName = latticeMan.GetSpriteName(propertyConfigByAddOnID.addon_type);
				UEUITools.SetSpriteName(ForgeEdge_Attr_icon, spriteName);
			}
		}
		if (WashEdgeItemSprite != null)
		{
			UEIvtrItem ivrtInfo2 = UEDataUtil.GetIvrtInfo((uint)_CurLatticeHorcConfig.wash_edge_item_id);
			if (ivrtInfo2 != null)
			{
				UEUITools.SetSpriteName(WashEdgeItemSprite, ivrtInfo2.GetIconName());
			}
			if (WashEdgeItemSprite.gameObject.GetComponent<DlgButton>() != null)
			{
				uint ItemId2 = (uint)_CurLatticeHorcConfig.wash_edge_item_id;
				WashEdgeItemSprite.gameObject.GetComponent<DlgButton>().SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover(ItemId2);
				});
			}
		}
		if (!(WashEdgeBtn != null))
		{
			return;
		}
		WashEdgeBtn.SetOnClickCallback(() =>
		{
			if (itemMeet & lockMeet)
			{
				List<int> lockedEdge = GetLockedEdge();
				int lockEdge_1_color = -1;
				int lockEdge_2_color = -1;
				int num5 = -1;
				int num6 = -1;
				UEHostHorcruxLattice.NodeEdge nodeEdgeByID5 = latticeMan.GetNodeEdgeByID(_CurLattice, _CurSelectedLatticeNodeID);
				if (nodeEdgeByID5 != null)
				{
					if (lockedEdge[0] >= 0)
					{
						num5 = (nodeEdgeByID5.id - 1) * 4 + lockedEdge[0] + 1;
						UEHostHorcruxLattice.NodeEdge nodeEdgeByID6 = latticeMan.GetNodeEdgeByID(_CurLattice, num5);
						lockEdge_1_color = (int)nodeEdgeByID6.color;
					}
					if (lockedEdge[1] >= 0)
					{
						num6 = (nodeEdgeByID5.id - 1) * 4 + lockedEdge[1] + 1;
						UEHostHorcruxLattice.NodeEdge nodeEdgeByID7 = latticeMan.GetNodeEdgeByID(_CurLattice, num6);
						lockEdge_2_color = (int)nodeEdgeByID7.color;
					}
					UEC2SCmd.HorcruxLatticeWashEdge((int)_CurSelectedHorcID, CurrentNode.id, num5, lockEdge_1_color, num6, lockEdge_2_color);
				}
			}
			else if (!lockMeet)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_LATTICE_LOCK_ITEM_NOT_MEET"));
			}
			else if (!itemMeet)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_LATTICE_WASHEDGE_ITEM_NOT_MEET"));
			}
		});
	}

	private void RefreshPowerUpUI()
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan == null)
		{
			return;
		}
		UEHostHorcruxLattice.LatticeNode CurrentNode = hostHorcruxLatticeMan.GetLatticeNodeByID(_CurLattice, _CurSelectedLatticeNodeID);
		if (CurrentNode == null || _CurLatticeHorcConfig == null)
		{
			return;
		}
		if (PowerUpAttrDesc != null)
		{
			PowerUpAttrDesc.text = hostHorcruxLatticeMan.GetPropNameFromAddOnPackage(CurrentNode.PowerUpAttrID);
		}
		int powerUpLevel = CurrentNode.PowerUpLevel;
		if (powerUpLevel >= hostHorcruxLatticeMan.GetMaxPowerUpLevel(_CurLatticeHorcConfig))
		{
			AfterUpgradeMax.SetActive(true);
			BeforeUpgradeMax.SetActive(false);
		}
		else
		{
			AfterUpgradeMax.SetActive(false);
			BeforeUpgradeMax.SetActive(true);
		}
		if (PowerUpCurrentAttr != null && PowerUpNextAttr != null && PowerUpCurrentLevel != null && PowerUpNextLevel != null)
		{
			PROPERTY_ADDON propertyConfigByAddOnID = UEDataUtil.GetPropertyConfigByAddOnID((uint)CurrentNode.PowerUpAttrID);
			if (propertyConfigByAddOnID != null)
			{
				PowerUpCurrentAttr.text = hostHorcruxLatticeMan.GetSkillValueFromAddOnConf(_CurLatticeHorcConfig, CurrentNode.PowerUpAttrID, powerUpLevel);
				PowerUpCurrentLevel.text = powerUpLevel.ToString();
				PowerUpNextAttr.text = hostHorcruxLatticeMan.GetSkillValueFromAddOnConf(_CurLatticeHorcConfig, CurrentNode.PowerUpAttrID, powerUpLevel + 1);
				PowerUpNextLevel.text = (powerUpLevel + 1).ToString();
			}
		}
		bool itemMeet = true;
		if (PowerUpSuccessRatio != null && PowerUpItemNum != null)
		{
			if (powerUpLevel < 0 || powerUpLevel >= _CurLatticeHorcConfig.power_up_success_rate.Length)
			{
				return;
			}
			int num = (int)(_CurLatticeHorcConfig.power_up_success_rate[powerUpLevel] * 100f);
			PowerUpSuccessRatio.text = string.Format(UEGlobal.GetString("HORCRUX_LATTICE_UPGRADE_RATIO"), num);
			if (powerUpLevel <= _CurLatticeHorcConfig.power_up_item_num.Length)
			{
				int num2 = _CurLatticeHorcConfig.power_up_item_num[powerUpLevel];
				int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)_CurLatticeHorcConfig.power_up_item_id[powerUpLevel]);
				PowerUpItemNum.text = itemNum + "/" + num2;
				PowerUpItemNum.color = ((itemNum < num2) ? Color.red : Color.green);
				if (itemNum < num2)
				{
					itemMeet = false;
				}
			}
		}
		if (PowerUpItemSprite != null)
		{
			if (powerUpLevel < 0 || powerUpLevel >= _CurLatticeHorcConfig.power_up_success_rate.Length)
			{
				return;
			}
			UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)_CurLatticeHorcConfig.power_up_item_id[powerUpLevel]);
			if (ivrtInfo != null)
			{
				UEUITools.SetSpriteName(PowerUpItemSprite, ivrtInfo.GetIconName());
			}
			if (PowerUpItemSprite.gameObject.GetComponent<DlgButton>() != null)
			{
				uint ItemId = (uint)_CurLatticeHorcConfig.power_up_item_id[powerUpLevel];
				PowerUpItemSprite.gameObject.GetComponent<DlgButton>().SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover(ItemId);
				});
			}
		}
		if (!(PowerUpBtn != null))
		{
			return;
		}
		PowerUpBtn.SetOnClickCallback(() =>
		{
			if (!itemMeet)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_LATTICE_UPGRADE_ITEM_NOT_MEET"));
			}
			else
			{
				UEC2SCmd.HorcruxLatticeUpgradeNode((int)_CurSelectedHorcID, CurrentNode.id);
			}
		});
	}

	private void RefreshUnlockUI()
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan == null)
		{
			return;
		}
		UEHostHorcruxLattice.LatticeNode CurrentNode = hostHorcruxLatticeMan.GetLatticeNodeByID(_CurLattice, _CurSelectedLatticeNodeID);
		if (CurrentNode == null || _CurLatticeHorcConfig == null)
		{
			return;
		}
		bool levelMeet = true;
		bool itemMeet = true;
		if (UnlockConditionNum != null && UnlockConditionDesc != null)
		{
			int unlock_horcrux_id = _CurLatticeHorcConfig.attrs[_CurSelectedLatticeNodeID - 1].unlock_horcrux_id;
			int unlock_horcrux_level = _CurLatticeHorcConfig.attrs[_CurSelectedLatticeNodeID - 1].unlock_horcrux_level;
			string format = UEGlobal.GetString("HORCRUX_LATTICE_UNLOCK_CONDITION");
			UnlockConditionDesc.text = string.Format(format, GetHorcruxName(unlock_horcrux_id), unlock_horcrux_level);
			UnlockConditionNum.text = ((hostHorcruxLatticeMan.GetHorcruxStage(unlock_horcrux_id) < unlock_horcrux_level) ? "0/1" : "1/1");
			UnlockConditionNum.color = ((hostHorcruxLatticeMan.GetHorcruxStage(unlock_horcrux_id) < unlock_horcrux_level) ? Color.red : Color.green);
			if (hostHorcruxLatticeMan.GetHorcruxStage(unlock_horcrux_id) < unlock_horcrux_level)
			{
				levelMeet = false;
			}
		}
		if (UnlockItemNum != null)
		{
			int unlock_item_num = _CurLatticeHorcConfig.attrs[_CurSelectedLatticeNodeID - 1].unlock_item_num;
			int itemNum = UEGlobal.GetHostPackSet().GetItemNum((uint)_CurLatticeHorcConfig.attrs[_CurSelectedLatticeNodeID - 1].unlock_item_id);
			UnlockItemNum.text = unlock_item_num.ToString();
			UnlockItemNum.color = ((itemNum < unlock_item_num) ? Color.red : Color.green);
			if (itemNum < unlock_item_num)
			{
				itemMeet = false;
			}
		}
		if (UnlockItem != null)
		{
			UnlockItem.SetItem((uint)_CurLatticeHorcConfig.attrs[_CurSelectedLatticeNodeID - 1].unlock_item_id);
			if (UnlockItem.gameObject.GetComponent<DlgButton>() != null)
			{
				uint ItemId = (uint)_CurLatticeHorcConfig.attrs[_CurSelectedLatticeNodeID - 1].unlock_item_id;
				UnlockItem.gameObject.GetComponent<DlgButton>().SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover(ItemId);
				});
			}
		}
		if (UnlockBtn != null)
		{
			UnlockBtn.SetOnClickCallback(() =>
			{
				if (levelMeet && itemMeet)
				{
					UEC2SCmd.HorcruxLatticeUnlockNode((int)_CurSelectedHorcID, CurrentNode.id);
				}
				else if (!levelMeet)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_LATTICE_UNLOCK_LEVEL_NOT_MEET"));
				}
				else if (!itemMeet)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("HORCRUX_LATTICE_UNLOCK_ITEM_NOT_MEET"));
				}
			});
		}
		if (!(BeforeUnlockAttrView != null))
		{
			return;
		}
		BeforeUnlockAttrView.Init(1, (DlgGridCell cell, int index) =>
		{
			DlgHorcruxLatticeBasicAttrCell dlgHorcruxLatticeBasicAttrCell = cell as DlgHorcruxLatticeBasicAttrCell;
			if (_CurSelectedLatticeNodeID > 0 && !(dlgHorcruxLatticeBasicAttrCell == null))
			{
				UEHostHorcruxLattice hostHorcruxLatticeMan2 = UEGlobal.GetHostHorcruxLatticeMan();
				if (hostHorcruxLatticeMan2 != null)
				{
					UEHostHorcruxLattice.LatticeNode latticeNodeByID = hostHorcruxLatticeMan2.GetLatticeNodeByID(_CurLattice, _CurSelectedLatticeNodeID);
					if (latticeNodeByID != null)
					{
						dlgHorcruxLatticeBasicAttrCell.set_info(latticeNodeByID.PowerUpAttrID, 0, _CurLatticeHorcConfig);
					}
				}
			}
		});
		BeforeUnlockAttrView.UpdateView(0);
	}

	private void RefreshLatticeUI()
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan == null || _CurLattice == null)
		{
			return;
		}
		for (int i = 0; i < Edges.Length; i++)
		{
			if (_CurLattice._linkList[i].isHidden)
			{
				InactiveEdges[i].gameObject.SetActive(false);
				Edges[i].gameObject.SetActive(false);
				continue;
			}
			Edges[i].color = hostHorcruxLatticeMan.GetColorByEnum(_CurLattice._linkList[i].color);
			if (_CurLattice._linkList[i].color == UEHostHorcruxLattice.EdgeColor.Gray)
			{
				InactiveEdges[i].gameObject.SetActive(true);
				InactiveEdges[i].color = Color.gray;
				Edges[i].gameObject.SetActive(false);
			}
			else
			{
				InactiveEdges[i].gameObject.SetActive(false);
				Edges[i].gameObject.SetActive(true);
				play_link_lighten_tween(i + 1);
			}
		}
		for (int j = 0; j < Nodes.Length; j++)
		{
			if (Nodes[j] != null)
			{
				Nodes[j].edge_1_sprite.gameObject.SetActive(_CurLattice._nodeList[j].edge[1].shown);
				Nodes[j].edge_2_sprite.gameObject.SetActive(_CurLattice._nodeList[j].edge[2].shown);
				Nodes[j].edge_3_sprite.gameObject.SetActive(_CurLattice._nodeList[j].edge[3].shown);
				Nodes[j].edge_0_sprite.gameObject.SetActive(_CurLattice._nodeList[j].edge[0].shown);
				Nodes[j].edge_0_inactive.gameObject.SetActive(false);
				Nodes[j].edge_1_inactive.gameObject.SetActive(false);
				Nodes[j].edge_2_inactive.gameObject.SetActive(false);
				Nodes[j].edge_3_inactive.gameObject.SetActive(false);
				Nodes[j].locked_sprite.gameObject.SetActive(_CurLattice._nodeList[j].state == UEHostHorcruxLattice.LatticeNodeState.Locked);
				Nodes[j].inactive_sprite.gameObject.SetActive(_CurLattice._nodeList[j].state == UEHostHorcruxLattice.LatticeNodeState.Inactive);
				Nodes[j].bg_sprite.gameObject.SetActive(_CurLattice._nodeList[j].state != UEHostHorcruxLattice.LatticeNodeState.Inactive);
				Nodes[j].unlocked_sprite.gameObject.SetActive(_CurLattice._nodeList[j].state == UEHostHorcruxLattice.LatticeNodeState.Unlocked);
				Nodes[j].select_obj.gameObject.SetActive(_CurSelectedLatticeNodeID == j + 1);
				if (Nodes[j].select_obj.gameObject.activeSelf)
				{
					play_select_node_tween(j + 1);
				}
				Nodes[j].power_up_level_label.gameObject.SetActive(_CurLattice._nodeList[j].PowerUpLevel > 0);
				int attr_id = _CurLatticeHorcConfig.attrs[j].attr_id;
				PROPERTY_ADDON propertyConfigByAddOnID = UEDataUtil.GetPropertyConfigByAddOnID((uint)attr_id);
				if (propertyConfigByAddOnID != null)
				{
					string spriteName = hostHorcruxLatticeMan.GetSpriteName(propertyConfigByAddOnID.addon_type);
					UEUITools.SetSpriteName(Nodes[j].unlocked_sprite, spriteName);
				}
				if (_CurLattice._nodeList[j].edge[0].color == UEHostHorcruxLattice.EdgeColor.Gray && _CurLattice._nodeList[j].edge[0].shown)
				{
					Nodes[j].edge_0_inactive.gameObject.SetActive(true);
					Nodes[j].edge_0_inactive.color = Color.gray;
					Nodes[j].edge_0_sprite.gameObject.SetActive(false);
				}
				if (_CurLattice._nodeList[j].edge[1].color == UEHostHorcruxLattice.EdgeColor.Gray && _CurLattice._nodeList[j].edge[1].shown)
				{
					Nodes[j].edge_1_inactive.gameObject.SetActive(true);
					Nodes[j].edge_1_inactive.color = Color.gray;
					Nodes[j].edge_1_sprite.gameObject.SetActive(false);
				}
				if (_CurLattice._nodeList[j].edge[2].color == UEHostHorcruxLattice.EdgeColor.Gray && _CurLattice._nodeList[j].edge[2].shown)
				{
					Nodes[j].edge_2_inactive.gameObject.SetActive(true);
					Nodes[j].edge_2_inactive.color = Color.gray;
					Nodes[j].edge_2_sprite.gameObject.SetActive(false);
				}
				if (_CurLattice._nodeList[j].edge[3].color == UEHostHorcruxLattice.EdgeColor.Gray && _CurLattice._nodeList[j].edge[3].shown)
				{
					Nodes[j].edge_3_inactive.gameObject.SetActive(true);
					Nodes[j].edge_3_inactive.color = Color.gray;
					Nodes[j].edge_3_sprite.gameObject.SetActive(false);
				}
				Nodes[j].edge_1_sprite.color = hostHorcruxLatticeMan.GetColorByEnum(_CurLattice._nodeList[j].edge[1].color);
				Nodes[j].edge_2_sprite.color = hostHorcruxLatticeMan.GetColorByEnum(_CurLattice._nodeList[j].edge[2].color);
				Nodes[j].edge_3_sprite.color = hostHorcruxLatticeMan.GetColorByEnum(_CurLattice._nodeList[j].edge[3].color);
				Nodes[j].edge_0_sprite.color = hostHorcruxLatticeMan.GetColorByEnum(_CurLattice._nodeList[j].edge[0].color);
				Nodes[j].power_up_level_label.text = "+" + _CurLattice._nodeList[j].PowerUpLevel;
			}
		}
	}

	private string GetHorcruxName(int horcID)
	{
		foreach (UIDataHorcrux horcruxUIDatum in _HorcruxUIData)
		{
			if (horcruxUIDatum.tid == horcID)
			{
				return horcruxUIDatum.name;
			}
		}
		return string.Empty;
	}

	private int GetSameColorNumLevel(int sameColorNum, LATTICE_HORCRUX_CONFIG latticeHorcConfig)
	{
		if (latticeHorcConfig != null)
		{
			for (int i = 0; i < latticeHorcConfig.max_same_color_link_level.Length; i++)
			{
				if (latticeHorcConfig.max_same_color_link_level[i] > sameColorNum)
				{
					return i;
				}
			}
			return latticeHorcConfig.max_same_color_link_level.Length;
		}
		return 0;
	}

	private int GetTotalPowerUpLevel(int totalPowerUp, LATTICE_HORCRUX_CONFIG latticeHorcConfig)
	{
		if (latticeHorcConfig != null)
		{
			for (int i = 0; i < latticeHorcConfig.power_up_level.Length; i++)
			{
				if (latticeHorcConfig.power_up_level[i] > totalPowerUp)
				{
					return i;
				}
			}
			return latticeHorcConfig.power_up_level.Length;
		}
		return 0;
	}

	private List<int> GetLockedEdge()
	{
		List<int> list = new List<int>();
		if (Edge_0_lock != null && Edge_0_lock.IsChecked())
		{
			list.Add(0);
		}
		if (Edge_1_lock != null && Edge_1_lock.IsChecked())
		{
			list.Add(1);
		}
		if (Edge_2_lock != null && Edge_2_lock.IsChecked())
		{
			list.Add(2);
		}
		if (Edge_3_lock != null && Edge_3_lock.IsChecked())
		{
			list.Add(3);
		}
		if (list.Count >= 2)
		{
			return list;
		}
		while (list.Count < 2)
		{
			list.Add(-1);
		}
		return list;
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int index = int.Parse(str);
		if (AttrTabView != null)
		{
			AttrTabView.SelectCell(index);
		}
	}

	public void play_node_unlock_tween(int nodeID)
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan != null)
		{
			UEHostHorcruxLattice.LatticeNode latticeNodeByID = hostHorcruxLatticeMan.GetLatticeNodeByID(_CurLattice, _CurSelectedLatticeNodeID);
			if (latticeNodeByID != null && _CurLatticeHorcConfig != null && !((nodeID <= 0) | (nodeID >= 9)))
			{
				UEUITools.PlayTween(Nodes[nodeID - 1].locked_sprite.gameObject.transform.parent.gameObject, 1);
			}
		}
	}

	public void play_node_upgrade_tween(int nodeID)
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan != null)
		{
			UEHostHorcruxLattice.LatticeNode latticeNodeByID = hostHorcruxLatticeMan.GetLatticeNodeByID(_CurLattice, _CurSelectedLatticeNodeID);
			if (latticeNodeByID != null && _CurLatticeHorcConfig != null && !((nodeID <= 0) | (nodeID >= 9)))
			{
				UEUITools.PlayTween(Nodes[nodeID - 1].locked_sprite.gameObject.transform.parent.gameObject, 2);
			}
		}
	}

	public void play_wash_edge_tween(int nodeID)
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan != null)
		{
			UEHostHorcruxLattice.LatticeNode latticeNodeByID = hostHorcruxLatticeMan.GetLatticeNodeByID(_CurLattice, _CurSelectedLatticeNodeID);
			if (latticeNodeByID != null && _CurLatticeHorcConfig != null && !((nodeID <= 0) | (nodeID >= 9)))
			{
				UEUITools.PlayTween(Nodes[nodeID - 1].locked_sprite.gameObject.transform.parent.gameObject, 3);
			}
		}
	}

	public void play_select_node_tween(int nodeID)
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan != null)
		{
			UEHostHorcruxLattice.LatticeNode latticeNodeByID = hostHorcruxLatticeMan.GetLatticeNodeByID(_CurLattice, _CurSelectedLatticeNodeID);
			if (latticeNodeByID != null && _CurLatticeHorcConfig != null && !((nodeID <= 0) | (nodeID >= 9)))
			{
				UEUITools.PlayTween(Nodes[nodeID - 1].select_obj, 10);
			}
		}
	}

	public void play_link_lighten_tween(int linkID)
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (hostHorcruxLatticeMan != null)
		{
			UEHostHorcruxLattice.LatticeNode latticeNodeByID = hostHorcruxLatticeMan.GetLatticeNodeByID(_CurLattice, _CurSelectedLatticeNodeID);
			if (latticeNodeByID != null && _CurLatticeHorcConfig != null && !((linkID <= 0) | (linkID >= 16)))
			{
				UEUITools.PlayTween(Edges[linkID - 1].gameObject, 4);
			}
		}
	}

	public void set_back_ground_tween_state()
	{
	}
}
