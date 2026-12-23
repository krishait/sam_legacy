using System.Collections.Generic;
using UnityEngine;

public class DlgGemCompose : DlgPanel
{
	public enum GEM_COMPOSE_TYPE
	{
		Normal = 0,
		Cash = 1
	}

	private struct GemMaterialNode
	{
		public int needNum;

		public int haveNum;

		public int composeTime;

		public GEM_ESSENCE essence;
	}

	public DlgFoldingScrollView GemFoldingView;

	public DlgSimpleGridView MaterialGemView;

	public DlgInventoryItem GemItem;

	public UILabel MoneyLabel;

	public DlgButton ComposeBtn;

	public DlgButton CashBtn;

	public DlgButton GemHoverBtn;

	public int TweenGroup;

	public GameObject EffectNode;

	public string EffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private UEGemComposeConf mComposeConf;

	private UEGemComposeConf.GemComposeInfo mSelectGemInfo;

	private GEM_ESSENCE mMaterialEssence;

	private List<GemMaterialNode> materialNodeList = new List<GemMaterialNode>();

	private const int GEM_MATERIAL_NUM = 3;

	private int CurShowLevel;

	public override void OnInit()
	{
		base.OnInit();
		mComposeConf = UEGlobal.GetXmlConfigMan().GetConfig<UEGemComposeConf>(UEXmlConfigMan.ConfigType.GemCompose);
		if (ComposeBtn != null)
		{
			ComposeBtn.SetOnClickCallback(ComposeHandler);
		}
		if (CashBtn != null)
		{
			CashBtn.SetOnClickCallback(CashComposeHandler);
		}
		if (GemHoverBtn != null)
		{
			GemHoverBtn.SetOnClickCallback(GemHoverHandler);
		}
		if (mComposeConf != null && GemFoldingView != null)
		{
			if (CurShowLevel != UEGlobal.GetHostPlayerLevel())
			{
				CurShowLevel = UEGlobal.GetHostPlayerLevel();
			}
			GemFoldingView.Init(mComposeConf.typeList.Count, FoldCellCreate, FoldCellSelect);
			GemFoldingView.UpdateView();
			if (mComposeConf.typeList.Count > 0 && mComposeConf.typeList[0].Gems != null && mComposeConf.typeList[0].Gems.Count > 0)
			{
				SelectGemHandler(mComposeConf.typeList[0].Gems[0]);
			}
		}
	}

	private void FoldCellCreate(DlgGridCell cell, int index)
	{
		DlgGemComposeType component = cell.GetComponent<DlgGemComposeType>();
		if (component != null)
		{
			component.SetInfo(mComposeConf.typeList[index], SelectGemHandler, CurShowLevel);
		}
	}

	private void FoldCellSelect(DlgGridCell cell, int index)
	{
		DlgGemComposeType component = cell.GetComponent<DlgGemComposeType>();
		if (component != null)
		{
			component.SelectDefault();
		}
	}

	private void SelectGemHandler(UEGemComposeConf.GemComposeInfo gemInfo)
	{
		mSelectGemInfo = gemInfo;
		DATA_TYPE dt;
		mMaterialEssence = UEGlobal.GetDataMan().GetData(mSelectGemInfo.matrrialGemId, ID_SPACE.ID_SPACE_ESSENCE, out dt) as GEM_ESSENCE;
		if (MaterialGemView != null)
		{
			MaterialGemView.Init(GemCellCreate, GemCellSelect);
			MaterialGemView.UpdateView();
		}
		if (GemItem != null)
		{
			GemItem.SetItem(mSelectGemInfo.id);
		}
		RefreshSelectInfo();
	}

	private void RefreshSelectInfo()
	{
		if (mMaterialEssence != null && MoneyLabel != null)
		{
			MoneyLabel.text = mMaterialEssence.compose_need_money.ToString();
		}
		bool flag = CheckMaterial();
		if (CashBtn != null)
		{
			CashBtn.Show(!flag);
		}
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		if (!(MaterialGemView != null) || hostPack == null)
		{
			return;
		}
		for (int i = 0; i < MaterialGemView.GetCellCount(); i++)
		{
			DlgGridCell cell = MaterialGemView.GetCell(i);
			if (cell == null)
			{
				continue;
			}
			UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
			if (!(cellComponent == null) && mMaterialEssence != null)
			{
				int itemTotalNum = hostPack.GetItemTotalNum(mMaterialEssence.id);
				int num = itemTotalNum / 3;
				int num2 = itemTotalNum % 3;
				if (num2 > i)
				{
					num++;
				}
				if (num >= 1)
				{
					cellComponent.color = Color.green;
					cellComponent.text = num + "/1";
				}
				else
				{
					cellComponent.color = Color.red;
					cellComponent.text = 0 + "/1";
				}
			}
		}
	}

	private void GemCellCreate(DlgGridCell cell, int index)
	{
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component != null && mMaterialEssence != null)
		{
			component.SetItem(mMaterialEssence.id);
			UISprite cellComponent = cell.GetCellComponent<UISprite>(1);
			if (cellComponent != null && component.IvtrItem != null)
			{
				UEUITools.SetSpriteName(cellComponent, component.IvtrItem.GetIconName());
				cellComponent.gameObject.SetActive(false);
			}
		}
	}

	private void GemCellSelect(DlgGridCell cell, int index)
	{
		UIUtility.ShowIvtrItemHover(mMaterialEssence.id);
	}

	private bool CheckMaterial(bool showNotify = false)
	{
		if (mMaterialEssence != null)
		{
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
			if (hostPack != null)
			{
				int itemTotalNum = hostPack.GetItemTotalNum(mMaterialEssence.id);
				if (mMaterialEssence.compose_need_essence > itemTotalNum)
				{
					if (showNotify)
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("GEM_COMPOSE_NO_MATERIAL_GEM"));
					}
					return false;
				}
			}
		}
		return true;
	}

	private bool CheckLevel(bool showNotify = false)
	{
		if (mMaterialEssence != null)
		{
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			if (mMaterialEssence.compose_lvl_lmt > hostPlayerLevel)
			{
				if (showNotify)
				{
					UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("GEM_COMPOSE_LEVEL_LIMIT"), mMaterialEssence.compose_lvl_lmt));
				}
				return false;
			}
		}
		return true;
	}

	private void ComposeHandler()
	{
		if (CheckMaterial(true) && CheckLevel(true))
		{
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure == null || hostTreasure.CheckMoney(mMaterialEssence.compose_need_money, true))
			{
				UEC2SCmd.GemCompose(mSelectGemInfo.matrrialGemId, GEM_COMPOSE_TYPE.Normal);
			}
		}
	}

	private void CashComposeHandler()
	{
		if (CheckLevel(true))
		{
			int needMoney = 0;
			int needCash = 0;
			CheckCashCompose(mSelectGemInfo.id, ref needMoney, ref needCash);
			UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
			if (hostTreasure != null && hostTreasure.CheckMoney(needMoney, true))
			{
				string tittle = UEGlobal.GetString("GEM_COMPOSE_TITLE");
				string empty = string.Empty;
				empty = ((needCash <= 0) ? string.Format(UEGlobal.GetString("GEM_COMPOSE_TIP2"), needMoney) : string.Format(UEGlobal.GetString("GEM_COMPOSE_TIP1"), needCash, needMoney));
				UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, empty, tittle, CashComposeConfirm, mSelectGemInfo.id, mSelectGemInfo.matrrialGemId);
			}
		}
	}

	private void CashComposeConfirm(DlgMsgBox.MB_BUTTON whichBtn, object info1 = null, object info2 = null, object info3 = null)
	{
		if (whichBtn != DlgMsgBox.MB_BUTTON.OK)
		{
			return;
		}
		uint composeGemId = (uint)info1;
		uint gemTid = (uint)info2;
		int needMoney = 0;
		int needCash = 0;
		CheckCashCompose(composeGemId, ref needMoney, ref needCash);
		UEHostTreasure hostTreasure = UEGlobal.GetHostTreasure();
		if (hostTreasure != null && hostTreasure.CheckMoney(needMoney, true))
		{
			long unbindcost = 0L;
			if (hostTreasure.CheckCash(needCash, ref unbindcost, true, true))
			{
				UEC2SCmd.GemCompose(gemTid, GEM_COMPOSE_TYPE.Cash);
			}
		}
	}

	private void CheckCashCompose(uint composeGemId, ref int needMoney, ref int needCash)
	{
		materialNodeList.Clear();
		GemMaterialNode gemMaterialNode = CreateGemMaterialNode(composeGemId);
		if (gemMaterialNode.essence != null)
		{
			gemMaterialNode.needNum = gemMaterialNode.essence.compose_need_essence;
		}
		materialNodeList.Add(gemMaterialNode);
		GetGemMaterialInfo(gemMaterialNode);
		if (materialNodeList.Count == 0)
		{
			return;
		}
		int num = materialNodeList.Count - 1;
		bool flag = materialNodeList[num].needNum <= materialNodeList[num].haveNum;
		needMoney = gemMaterialNode.essence.compose_need_money;
		needCash = 0;
		int num2 = 0;
		for (int num3 = num; num3 >= 0; num3--)
		{
			GemMaterialNode gemMaterialNode2 = materialNodeList[num3];
			if (!flag)
			{
				int num4 = 0;
				int num5 = gemMaterialNode2.haveNum + num2;
				int num6 = num5 % gemMaterialNode2.essence.compose_need_essence;
				if (num6 != 0 && num3 > 0)
				{
					num4 = gemMaterialNode2.essence.compose_need_essence - num6;
				}
				if (num3 == 0)
				{
					num4 = ((num5 < gemMaterialNode2.essence.compose_need_essence) ? (gemMaterialNode2.essence.compose_need_essence - num5) : 0);
				}
				num2 = (num5 + num4) / gemMaterialNode2.essence.compose_need_essence;
				needCash += num4 * GetReplaceCash((int)gemMaterialNode2.essence.id);
			}
		}
	}

	private void GetGemMaterialInfo(GemMaterialNode node)
	{
		if (node.needNum > node.haveNum && node.essence != null)
		{
			GemMaterialNode gemMaterialNode = CreateGemMaterialNode(node.essence.id);
			if (gemMaterialNode.essence != null)
			{
				gemMaterialNode.needNum = (node.needNum - node.haveNum) * gemMaterialNode.essence.compose_need_essence;
				materialNodeList.Add(gemMaterialNode);
			}
			GetGemMaterialInfo(gemMaterialNode);
		}
	}

	private GemMaterialNode CreateGemMaterialNode(uint gemId)
	{
		GemMaterialNode result = default(GemMaterialNode);
		uint materialId = GetMaterialId(gemId);
		UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_NORMAL_PACK);
		if (hostPack != null)
		{
			result.haveNum = hostPack.GetItemTotalNum(materialId);
		}
		DATA_TYPE dt;
		GEM_ESSENCE gEM_ESSENCE = UEGlobal.GetDataMan().GetData(materialId, ID_SPACE.ID_SPACE_ESSENCE, out dt) as GEM_ESSENCE;
		if (gEM_ESSENCE != null)
		{
			result.essence = gEM_ESSENCE;
		}
		return result;
	}

	private int GetReplaceCash(int gemId)
	{
		UEItemPriceConf itemPriceConf = UEGlobal.GetItemPriceConf();
		return itemPriceConf.GetPrice(gemId);
	}

	public void ComposeResult()
	{
		if (GemFoldingView != null)
		{
			for (int i = 0; i < GemFoldingView.GetCellCount(); i++)
			{
				DlgGridCell cell = GemFoldingView.GetCell(i);
				DlgGemComposeType component = cell.GetComponent<DlgGemComposeType>();
				if (component != null)
				{
					component.RefreshInfo();
				}
			}
		}
		RefreshSelectInfo();
		if (MaterialGemView != null)
		{
			for (int j = 0; j < MaterialGemView.GetCellCount(); j++)
			{
				DlgGridCell cell2 = MaterialGemView.GetCell(j);
				if (cell2 != null)
				{
					UISprite cellComponent = cell2.GetCellComponent<UISprite>(1);
					if (cellComponent != null)
					{
						cellComponent.gameObject.SetActive(true);
					}
				}
			}
		}
		UEUITools.PlayTween(this, TweenGroup, true, "TweenOver");
	}

	private void TweenOver()
	{
		if (MaterialGemView != null)
		{
			for (int i = 0; i < MaterialGemView.GetCellCount(); i++)
			{
				DlgGridCell cell = MaterialGemView.GetCell(i);
				if (cell != null)
				{
					UISprite cellComponent = cell.GetCellComponent<UISprite>(1);
					if (cellComponent != null)
					{
						cellComponent.gameObject.SetActive(false);
					}
				}
			}
		}
		if (EffectNode != null)
		{
			UEGlobal.AddUIEffect(EffectPath, EffectNode.transform);
		}
	}

	private void GemHoverHandler()
	{
		UIUtility.ShowIvtrItemHover(mSelectGemInfo.id);
	}

	private uint GetMaterialId(uint gemId)
	{
		if (mComposeConf != null)
		{
			uint num = 0u;
			for (int i = 0; i < mComposeConf.typeList.Count; i++)
			{
				if (num != 0)
				{
					break;
				}
				if (mComposeConf.typeList[i].Gems == null)
				{
					continue;
				}
				for (int j = 0; j < mComposeConf.typeList[i].Gems.Count; j++)
				{
					if (mComposeConf.typeList[i].Gems[j].id == gemId)
					{
						num = mComposeConf.typeList[i].Gems[j].matrrialGemId;
						break;
					}
				}
			}
			return num;
		}
		return 0u;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		materialNodeList.Clear();
		materialNodeList = null;
	}
}
