using UnityEngine;

public class DlgLeagueChangeName : DlgPanel
{
	public UIInput NameInput;

	public UILabel MoneyLabel;

	public DlgButton SureBtn;

	public UITexture ImgTexture;

	public string mTexturePath = "Interface&Atlas&Textures&Texture_Activity&Activity_01";

	public override void OnInit()
	{
		base.OnInit();
		if (MoneyLabel != null)
		{
			MoneyLabel.text = UEDataUtil.GetSpecialIDConfig().rename_league_cash.ToString();
		}
		if (SureBtn != null)
		{
			SureBtn.SetOnClickCallback(OnClickChangeName);
		}
		if (ImgTexture != null)
		{
			UEGlobal.GetUIAsset(mTexturePath, ImgTextureLoaded);
		}
	}

	private void OnClickChangeName()
	{
		if (UEGlobal.GetHostLeague() == null || NameInput == null)
		{
			return;
		}
		string text = UEUITools.RemoveNewLine(NameInput.value);
		if (string.IsNullOrEmpty(text))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_RENAME_NAME_EMPTY"));
			return;
		}
		if (UEGlobal.GetHostLeague().GetName() == text)
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_RENAME_SAME_NAME"));
			return;
		}
		UEHostTreasure treasure = UEGlobal.GetHostTreasure();
		if (treasure == null)
		{
			return;
		}
		int rename_league_cash = UEDataUtil.GetSpecialIDConfig().rename_league_cash;
		long unbindcost = 0L;
		if (!treasure.CheckCash(rename_league_cash, ref unbindcost, true, true))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_RENAME_CASH_LACK"));
		}
		else if (!UEGlobal.CheckNameBadWords(text.ToString()))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("INVALID_NAME"));
		}
		else if (UEGlobal.GetLeagueMan() != null && !UEGlobal.GetLeagueMan().CheckNameNum(NameInput.value))
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("INVALID_NAME"));
		}
		else if (UEFunctionSwtich.Get().CheckFuncSwitch(UEFunctionSwtich.FUNC_TYPE.FUNC_CASHPAY_DOUBLECHECK))
		{
			string text2 = string.Format(UEGlobal.GetString("CASH_PAY_CONFIRM_LEAGUERENAME"), rename_league_cash);
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, text2, string.Empty, (DlgMsgBox.MB_BUTTON witchbth, object info1, object info2, object info3) =>
			{
				if (witchbth == DlgMsgBox.MB_BUTTON.OK)
				{
					if (!treasure.CheckCash((int)info1, ref unbindcost, true, true))
					{
						UEGlobal.ShowNotify(UEGlobal.GetString("LEAGUE_RENAME_CASH_LACK"));
					}
					else
					{
						UEC2SCmd.LeagueRename((string)info2);
						Close();
					}
				}
			}, rename_league_cash, text);
		}
		else
		{
			UEC2SCmd.LeagueRename(text);
			Close();
		}
	}

	private void ImgTextureLoaded(string str, object obj)
	{
		if (obj != null && ImgTexture != null)
		{
			ImgTexture.mainTexture = obj as Texture;
		}
	}
}
