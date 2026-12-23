using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class DlgEquipHoverSuit : DlgChild
{
	public GameObject SuiteCon;

	public UILabel SuiteName;

	public UILabel[] SuiteEquips;

	public UILabel[] SuiteAddonDesc;

	public GameObject SoulSuiteCon;

	public DlgGridView SoulSuite;

	public Vector2 SoulPos1;

	public Vector2 SoulPos2;

	private List<SuiteInfo> SoulSuiteLst;

	private int mSuiteSoulNum;

	public override void OnHide()
	{
		base.OnHide();
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	private void SetSuiteName(string suitename)
	{
		if (SuiteName != null)
		{
			SuiteName.text = suitename;
		}
	}

	private void SetSuiteEquips(string[] equips)
	{
		if (SuiteEquips == null || SuiteEquips.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < SuiteEquips.Length; i++)
		{
			if (!(SuiteEquips[i] == null))
			{
				if (equips != null && i < equips.Length)
				{
					SuiteEquips[i].gameObject.SetActive(true);
					SuiteEquips[i].text = equips[i];
				}
				else
				{
					SuiteEquips[i].gameObject.SetActive(false);
				}
			}
		}
	}

	private void SetAddonDescs(string[] addondescs)
	{
		if (SuiteAddonDesc == null || SuiteAddonDesc.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < SuiteAddonDesc.Length; i++)
		{
			if (!(SuiteAddonDesc[i] == null))
			{
				if (addondescs != null && i < addondescs.Length)
				{
					SuiteAddonDesc[i].gameObject.SetActive(true);
					SuiteAddonDesc[i].text = addondescs[i];
				}
				else
				{
					SuiteAddonDesc[i].gameObject.SetActive(false);
				}
			}
		}
	}

	public void SetAddonEquipDescs(string suitname, string[] suitequips, string[] suitaddondescs)
	{
		SetSuiteName(suitname);
		SetSuiteEquips(suitequips);
		SetAddonDescs(suitaddondescs);
	}

	public void SetSoulSuiteInfo(UEIvtrEquip curEquip)
	{
		SoulSuiteLst = null;
		mSuiteSoulNum = 0;
		Vector3 localPosition;
		if (curEquip.SuiteConfID != 0)
		{
			if (SuiteCon != null)
			{
				SuiteCon.SetActive(true);
			}
			localPosition = SoulPos2;
		}
		else
		{
			if (SuiteCon != null)
			{
				SuiteCon.SetActive(false);
			}
			localPosition = SoulPos1;
		}
		UEIvtrEquipSoul inlayEquipSoul = curEquip.GetInlayEquipSoul();
		if (inlayEquipSoul != null)
		{
			SoulSuiteLst = inlayEquipSoul.GetSuitProp();
		}
		if (SoulSuiteLst != null && SoulSuiteLst.Count > 0)
		{
			if (SoulSuiteCon != null)
			{
				SoulSuiteCon.SetActive(true);
				SoulSuiteCon.transform.localPosition = localPosition;
			}
		}
		else if (SoulSuiteCon != null)
		{
			SoulSuiteCon.SetActive(false);
		}
		mSuiteSoulNum = 0;
		if (inlayEquipSoul != null && inlayEquipSoul.DBEssence != null)
		{
			uint id_suit = inlayEquipSoul.DBEssence.id_suit;
			UEInventory hostPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIPMENT);
			if (hostPack != null)
			{
				for (int i = 0; i < hostPack.GetSize(); i++)
				{
					UEIvtrItem item = hostPack.GetItem(i);
					if (item == null || item.ClassID != IVTR_ITEMCLASS.ICID_EQUIP)
					{
						continue;
					}
					UEIvtrEquip uEIvtrEquip = item as UEIvtrEquip;
					if (uEIvtrEquip != null)
					{
						UEIvtrEquipSoul inlayEquipSoul2 = uEIvtrEquip.GetInlayEquipSoul();
						if (inlayEquipSoul2 != null && inlayEquipSoul2.DBEssence != null && inlayEquipSoul2.DBEssence.id_suit == id_suit)
						{
							mSuiteSoulNum++;
						}
					}
				}
			}
		}
		if (SoulSuiteLst != null && SoulSuite != null)
		{
			SoulSuite.Init(SoulSuiteLst.Count, SuiteCellCreate);
			SoulSuite.UpdateView();
		}
	}

	private void SuiteCellCreate(DlgGridCell cell, int index)
	{
		SuiteInfo suiteInfo = SoulSuiteLst[index];
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < suiteInfo.addonLst.Count; i++)
		{
			stringBuilder.Append(suiteInfo.addonLst[i].GetDesc());
			if (i < suiteInfo.addonLst.Count - 1)
			{
				stringBuilder.AppendLine();
			}
		}
		string text = string.Format(UEGlobal.GetString("EQUIP_SOUL_SUITE_PROP"), suiteInfo.SoulNum, stringBuilder.ToString());
		UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
		if (cellComponent != null)
		{
			cellComponent.text = text;
		}
		if (mSuiteSoulNum >= suiteInfo.SoulNum)
		{
			cell.SetGray(false);
		}
		else
		{
			cell.SetGray(true);
		}
	}
}
