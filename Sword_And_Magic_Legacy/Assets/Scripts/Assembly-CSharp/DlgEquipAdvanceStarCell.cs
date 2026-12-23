using UEEngine;
using UnityEngine;

public class DlgEquipAdvanceStarCell : DlgGridCell
{
	public UILabel AttrNum;

	public UILabel AttrAddNum;

	public UILabel UnlockLevel;

	public UILabel AttrNameLocked;

	public UILabel AttrNameUnLocked;

	public UISprite[] StarsBg_Icons;

	public UISprite[] Stars_Icons;

	public string EffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	public DlgEquipAdvance.EquipStarCellInfo Data;

	private int mStarNum;

	private REFINE_ADDON_CONFIG config;

	private GameObject EffectObj;

	public void Init(int index, DlgEquipAdvance.EquipStarCellInfo data)
	{
		base.Index = index;
		if (data == null || data.isDisPlay)
		{
			if (!base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(true);
			}
			Data = data;
			mStarNum = 0;
			DATA_TYPE dt;
			REFINE_ADDON_CONFIG rEFINE_ADDON_CONFIG = ((UEGlobal.GetDataMan() != null) ? (UEGlobal.GetDataMan().GetData((uint)data.refineId, ID_SPACE.ID_SPACE_CONFIG, out dt) as REFINE_ADDON_CONFIG) : null);
			SetCellUIEmpty();
			if (rEFINE_ADDON_CONFIG == null)
			{
				return;
			}
			if (data.isActive)
			{
				if (AttrNum != null)
				{
					if (rEFINE_ADDON_CONFIG.diff == 0)
					{
						int val = UEMathUtil.FloatToInt(rEFINE_ADDON_CONFIG.high * data.baseRatio);
						if (UEGlobal.IsMasterOrResist((int)rEFINE_ADDON_CONFIG.prop_type))
						{
							AttrNum.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_BASE_FLOATVALLUE"), UEGlobal.GetMasterOrResistFloat(val).ToString("0.##"));
						}
						else
						{
							AttrNum.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_BASE_INTVALLUE"), val.ToString());
						}
					}
					else
					{
						float num = rEFINE_ADDON_CONFIG.high * data.baseRatio;
						AttrNum.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_BASE_FLOATVALLUE"), (num * 100f).ToString("0.##"));
					}
				}
				if (AttrAddNum != null)
				{
					if (rEFINE_ADDON_CONFIG.diff == 0)
					{
						int val2 = UEMathUtil.FloatToInt(rEFINE_ADDON_CONFIG.high * data.addRatio);
						if (UEGlobal.IsMasterOrResist((int)rEFINE_ADDON_CONFIG.prop_type))
						{
							AttrAddNum.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_ADD_FLOATVALUE"), UEGlobal.GetMasterOrResistFloat(val2).ToString("0.##"));
						}
						else
						{
							AttrAddNum.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_ADD_INTVALUE"), val2.ToString());
						}
					}
					else
					{
						float num2 = rEFINE_ADDON_CONFIG.high * data.addRatio;
						AttrAddNum.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_ADD_FLOATVALUE"), (num2 * 100f).ToString("0.##"));
					}
				}
				if (AttrNameLocked != null && AttrNameLocked.gameObject.activeSelf)
				{
					AttrNameLocked.gameObject.SetActive(false);
				}
				if (AttrNameUnLocked != null)
				{
					if (!AttrNameUnLocked.gameObject.activeSelf)
					{
						AttrNameUnLocked.gameObject.SetActive(true);
					}
					AttrNameUnLocked.text = UEGlobal.GetString("ADDON_TYPE_" + rEFINE_ADDON_CONFIG.prop_type);
				}
				SetStarLevel(data.star);
				SetStarBgLevel(data.starLimit);
				mStarNum = data.star;
				if (UnlockLevel != null)
				{
					UnlockLevel.text = string.Empty;
				}
				return;
			}
			if (AttrNameLocked != null)
			{
				if (!AttrNameLocked.gameObject.activeSelf)
				{
					AttrNameLocked.gameObject.SetActive(true);
				}
				AttrNameLocked.text = UEGlobal.GetString("ADDON_TYPE_" + rEFINE_ADDON_CONFIG.prop_type);
			}
			SetStarBgLevel(data.starLimit);
			if (AttrNameUnLocked != null && AttrNameUnLocked.gameObject.activeSelf)
			{
				AttrNameUnLocked.gameObject.SetActive(false);
			}
			if (UnlockLevel != null)
			{
				UnlockLevel.text = string.Format(UEGlobal.GetString("EQUIPADVANCE_OPENSTAGE"), data.openLevel);
			}
		}
		else if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(false);
		}
	}

	private void SetCellUIEmpty()
	{
		if (AttrNum != null)
		{
			AttrNum.text = string.Empty;
		}
		if (AttrAddNum != null)
		{
			AttrAddNum.text = string.Empty;
		}
		if (UnlockLevel != null)
		{
			UnlockLevel.text = string.Empty;
		}
		if (AttrNameLocked != null)
		{
			AttrNameLocked.text = string.Empty;
		}
		if (AttrNameUnLocked != null)
		{
			AttrNameUnLocked.text = string.Empty;
		}
		SetStarEmpty();
		FreeEffect();
	}

	private void SetStarEmpty()
	{
		SetStarLevel(-1);
		SetStarBgLevel(-1);
	}

	private void SetStarFull()
	{
		if (Stars_Icons != null)
		{
			SetStarLevel(Stars_Icons.Length);
		}
		if (StarsBg_Icons != null)
		{
			SetStarBgLevel(StarsBg_Icons.Length);
		}
	}

	private void SetStarLevel(int level)
	{
		if (Stars_Icons == null)
		{
			return;
		}
		if (level <= 0)
		{
			level = 0;
		}
		if (level >= Stars_Icons.Length)
		{
			level = Stars_Icons.Length;
		}
		for (int i = 0; i < level; i++)
		{
			if (i < Stars_Icons.Length && Stars_Icons[i] != null && !Stars_Icons[i].gameObject.activeSelf)
			{
				Stars_Icons[i].gameObject.SetActive(true);
			}
		}
		for (int j = level; j < Stars_Icons.Length; j++)
		{
			if (Stars_Icons[j] != null && Stars_Icons[j].gameObject.activeSelf)
			{
				Stars_Icons[j].gameObject.SetActive(false);
			}
		}
	}

	private void SetStarBgLevel(int level)
	{
		if (StarsBg_Icons == null)
		{
			return;
		}
		if (level <= 0)
		{
			level = 0;
		}
		if (level >= StarsBg_Icons.Length)
		{
			level = StarsBg_Icons.Length;
		}
		for (int i = 0; i < level; i++)
		{
			if (i < StarsBg_Icons.Length && StarsBg_Icons[i] != null && !StarsBg_Icons[i].gameObject.activeSelf)
			{
				StarsBg_Icons[i].gameObject.SetActive(true);
			}
		}
		for (int j = level; j < StarsBg_Icons.Length; j++)
		{
			if (StarsBg_Icons[j] != null && StarsBg_Icons[j].gameObject.activeSelf)
			{
				StarsBg_Icons[j].gameObject.SetActive(false);
			}
		}
	}

	public void FireStarEffect()
	{
		if (Stars_Icons != null && mStarNum > 0 && mStarNum <= Stars_Icons.Length)
		{
			UEGlobal.AddUIEffect(EffectPath, Stars_Icons[mStarNum - 1].transform);
			EffectObj = Stars_Icons[mStarNum - 1].gameObject;
		}
	}

	public void FreeEffect()
	{
		UEMonoTools.DestroyAllChildren(EffectObj, false);
	}
}
