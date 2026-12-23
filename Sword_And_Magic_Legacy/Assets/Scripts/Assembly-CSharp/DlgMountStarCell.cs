using UnityEngine;

public class DlgMountStarCell : DlgGridCell
{
	public UILabel AttrNum;

	public UILabel AttrAddNum;

	public UILabel UnlockLevel;

	public UILabel AttrNameLocked;

	public UILabel AttrNameUnLocked;

	public UISprite Star1;

	public UISprite Star2;

	public UISprite Star3;

	public UISprite Star4;

	public UISprite Star5;

	public UISprite Star6;

	public UISprite Star7;

	public UISprite Star8;

	public UISprite Star9;

	public UISprite Star10;

	private UISprite[] Stars;

	private MountStarCell mdata;

	private const string mEffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private int mStarNum;

	public MountStarCell Data = new MountStarCell();

	public GameObject EffectObj;

	public void Init(int index, MountStarCell data)
	{
		Data = data;
		if (AttrNum != null)
		{
			AttrNum.gameObject.SetActive(true);
		}
		if (AttrAddNum != null)
		{
			AttrAddNum.gameObject.SetActive(true);
		}
		base.Index = index;
		mdata = data;
		if (AttrNum != null)
		{
			AttrNum.text = data.value.ToString();
		}
		if (AttrAddNum != null)
		{
			AttrAddNum.text = string.Format("+{0}", data.addvalue);
		}
		Stars = new UISprite[10];
		Stars[0] = Star1;
		Stars[1] = Star2;
		Stars[2] = Star3;
		Stars[3] = Star4;
		Stars[4] = Star5;
		Stars[5] = Star6;
		Stars[6] = Star7;
		Stars[7] = Star8;
		Stars[8] = Star9;
		Stars[9] = Star10;
		for (int i = 0; i < Stars.Length; i++)
		{
			Stars[i].gameObject.SetActive(true);
		}
		SetStarLevel(data.star);
		mStarNum = data.star;
		if (data.isActive)
		{
			if (AttrNameLocked != null)
			{
				AttrNameLocked.gameObject.SetActive(false);
			}
			if (AttrNameUnLocked != null)
			{
				AttrNameUnLocked.gameObject.SetActive(true);
				AttrNameUnLocked.text = UEGlobal.GetString("MOUNT_ATTR" + (data.index + 1));
			}
			if (UnlockLevel != null)
			{
				UnlockLevel.gameObject.SetActive(false);
			}
			return;
		}
		if (AttrNameLocked != null)
		{
			AttrNameLocked.gameObject.SetActive(true);
			AttrNameLocked.text = UEGlobal.GetString("MOUNT_ATTR" + (data.index + 1));
		}
		if (AttrNameUnLocked != null)
		{
			AttrNameUnLocked.gameObject.SetActive(false);
		}
		for (int j = 0; j < Stars.Length; j++)
		{
			if (Stars[j] != null)
			{
				Stars[j].gameObject.SetActive(false);
			}
		}
		if (AttrNum != null)
		{
			AttrNum.gameObject.SetActive(false);
		}
		if (AttrAddNum != null)
		{
			AttrAddNum.gameObject.SetActive(false);
		}
		if (UnlockLevel != null)
		{
			UnlockLevel.gameObject.SetActive(true);
			UnlockLevel.text = string.Format(UEGlobal.GetString("MOUNT_OPENSTAGE"), data.star);
		}
	}

	public void SetStarLevel(int level)
	{
		for (int i = 0; i < level; i++)
		{
			if (Stars[i] != null)
			{
				Stars[i].gameObject.SetActive(true);
			}
		}
		for (int j = level; j < 10; j++)
		{
			if (Stars[j] != null)
			{
				Stars[j].gameObject.SetActive(false);
			}
		}
	}

	public void FireStarEffect()
	{
		UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang", Stars[mStarNum - 1].transform);
		EffectObj = Stars[mStarNum - 1].gameObject;
	}

	public void FreeEffect()
	{
		UEMonoTools.DestroyAllChildren(EffectObj, false);
	}
}
