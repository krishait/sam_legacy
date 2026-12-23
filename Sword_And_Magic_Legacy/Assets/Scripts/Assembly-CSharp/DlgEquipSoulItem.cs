using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgEquipSoulItem : DlgInventoryItem
{
	[Serializable]
	public class StarPostion
	{
		public List<Vector3> pos;
	}

	public List<StarPostion> StarPos;

	public DlgGridView StarView;

	public UILabel StarLabel;

	public UILabel ScoreLabel;

	public UISprite PartSprite;

	public GameObject EquipedNode;

	private UEIvtrEquipSoul mSoulItem;

	protected override void SetItemContent()
	{
		base.SetItemContent();
		if (IvtrItem != null && IvtrItem.ClassID == IVTR_ITEMCLASS.ICID_EQUIPSOUL)
		{
			mSoulItem = IvtrItem as UEIvtrEquipSoul;
			if (mSoulItem == null)
			{
				return;
			}
			if (StarView != null)
			{
				StarView.Show(true);
				StarView.Init((int)mSoulItem.Star, StarCreate);
				StarView.UpdateView();
				SetStarPostion();
			}
			if (StarLabel != null)
			{
				StarLabel.text = mSoulItem.Star.ToString();
			}
			int reinforceLv = mSoulItem.GetReinforceLv();
			if (reinforceLv == 0)
			{
				if (_reinforce != null)
				{
					_reinforce.text = string.Empty;
				}
				if (ReinforceBg != null)
				{
					ReinforceBg.gameObject.SetActive(false);
				}
			}
			else
			{
				if (_reinforce != null)
				{
					_reinforce.text = reinforceLv.ToString();
				}
				if (ReinforceBg != null)
				{
					ReinforceBg.gameObject.SetActive(true);
					ReinforceBg.color = UEUtility.GetQualityColor32(mSoulItem.Quality);
				}
			}
			if (mSoulItem.DynaData == null)
			{
				if (PartSprite != null)
				{
					PartSprite.gameObject.SetActive(false);
				}
				if (ScoreLabel != null)
				{
					ScoreLabel.text = string.Empty;
				}
			}
			else
			{
				if (ScoreLabel != null)
				{
					ScoreLabel.text = string.Format(UEGlobal.GetString("EQUIP_SOUL_SCORE"), mSoulItem.GetScore());
				}
				if (PartSprite != null)
				{
					PartSprite.gameObject.SetActive(true);
					UEUITools.SetSpriteName(PartSprite, UIUtility.GetEquipDefaultIcon(mSoulItem.GetInlayMask()));
				}
			}
		}
		else
		{
			if (PartSprite != null)
			{
				PartSprite.gameObject.SetActive(false);
			}
			if (StarView != null)
			{
				StarView.Show(false);
			}
			if (ScoreLabel != null)
			{
				ScoreLabel.text = string.Empty;
			}
			if (StarLabel != null)
			{
				StarLabel.text = string.Empty;
			}
		}
		if (EquipedNode != null)
		{
			EquipedNode.SetActive(false);
		}
	}

	private void StarCreate(DlgGridCell cell, int index)
	{
	}

	private void SetStarPostion()
	{
		if (StarView == null)
		{
			return;
		}
		int cellCount = StarView.GetCellCount();
		if (cellCount > StarPos.Count || cellCount <= 0)
		{
			return;
		}
		StarPostion starPostion = StarPos[cellCount - 1];
		if (starPostion == null || starPostion.pos == null)
		{
			return;
		}
		for (int i = 0; i < cellCount; i++)
		{
			DlgGridCell cell = StarView.GetCell(i);
			if (cell != null && i < starPostion.pos.Count)
			{
				Vector3 vector = starPostion.pos[i];
				cell.transform.localPosition = new Vector3(vector.x, vector.y, vector.z);
			}
		}
	}

	public void SetIsEquiped(bool equip)
	{
		if (EquipedNode != null)
		{
			EquipedNode.SetActive(equip);
		}
	}
}
