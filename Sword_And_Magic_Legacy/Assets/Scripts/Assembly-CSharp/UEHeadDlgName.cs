using UnityEngine;

public class UEHeadDlgName : UEHeadDlgBase
{
	private DlgNameSpLabel dlgNamelabel;

	private string icon;

	private string tempIcon;

	public UEHeadDlgName(UEHeadDlgMan lableMan)
		: base(lableMan)
	{
		dlgNamelabel = lableMan.CreateDlgNameSpLabel();
		mDlgObj = dlgNamelabel.gameObject;
		dlgNamelabel._nameLabel.maxLineCount = 1;
		dlgNamelabel._nameLabel.multiLine = false;
	}

	public void SetText(string str)
	{
		if (!(dlgNamelabel == null))
		{
			dlgNamelabel.SetName(str);
		}
	}

	public UISprite AddHeadSP(string spName, bool isLeft = true, UIAtlas atlas = null)
	{
		if (dlgNamelabel == null)
		{
			return null;
		}
		if (isLeft)
		{
			return dlgNamelabel.AddLeftSp(spName, atlas);
		}
		return dlgNamelabel.AddRightSp(spName, atlas);
	}

	public void DeleteHeadSp(UISprite sp)
	{
		if (!(dlgNamelabel == null))
		{
			dlgNamelabel.RemoveSp(sp);
		}
	}

	public void SetMilitaryTitle(int bigLevel, int smallLevel)
	{
		bool militaryTitleShow = false;
		if (bigLevel >= 0 && smallLevel > 0)
		{
			tempIcon = UEGlobal.GetMilitaryTitleIconName(bigLevel, smallLevel);
			militaryTitleShow = !string.IsNullOrEmpty(tempIcon);
			if (icon != tempIcon)
			{
				dlgNamelabel.SetMilitaryTitle(tempIcon);
				icon = tempIcon;
			}
		}
		dlgNamelabel.SetMilitaryTitleShow(militaryTitleShow);
	}

	public override float GetHeight()
	{
		return 20f;
	}

	public override void SetColor(Color color)
	{
		if (dlgNamelabel._nameLabel != null && dlgNamelabel._nameLabel.color != color)
		{
			dlgNamelabel._nameLabel.color = color;
		}
	}

	public override void clear()
	{
		base.clear();
		dlgNamelabel.Clear();
	}
}
