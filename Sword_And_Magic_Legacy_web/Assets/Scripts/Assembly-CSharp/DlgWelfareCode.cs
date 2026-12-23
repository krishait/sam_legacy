using System;
using HttpProc;
using LitJson;
using UEEngine;

public class DlgWelfareCode : DlgWelfareBase
{
	public UIInput CodeInput;

	public DlgButton GetPrizeBtn;

	public override void OnInit()
	{
		base.OnInit();
		if (GetPrizeBtn != null)
		{
			GetPrizeBtn.SetOnClickCallback(PrizeBtn_New_OnClick);
		}
	}

	private void PrizeBtnOnClick()
	{
		if (!(CodeInput != null) || string.IsNullOrEmpty(CodeInput.value))
		{
			return;
		}
		char[] array = CodeInput.value.ToCharArray();
		byte[] array2 = new byte[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			if (!CommonUtility.IsLetterOrNum(array[i]))
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("WELFARE_GIFT_CARD_NUM_INVALIDE"));
				return;
			}
			array[i] = char.ToUpper(array[i]);
			array2[i] = (byte)array[i];
		}
		UEC2SCmd.UseGiftCard(array2);
	}

	protected override void Tick()
	{
		base.Tick();
		if (GetPrizeBtn != null && CodeInput != null)
		{
			GetPrizeBtn.SetEnable(!string.IsNullOrEmpty(CodeInput.value));
		}
	}

	private void PrizeBtn_New_OnClick()
	{
		if (!(CodeInput != null) || string.IsNullOrEmpty(CodeInput.value))
		{
			return;
		}
		UESession session = UEGlobal.GetSession();
		if (session == null)
		{
			UELogMan.LogError("DoPurchase session error!");
			return;
		}
		string[] value = new string[4]
		{
			session.AccountID,
			session.CharacterID.ToString(),
			session.curSever.ServerClusterId.ToString(),
			CodeInput.value
		};
		JsonData jsonData = new JsonData();
		jsonData["giftcode"] = UESysUtil.Encrypt(string.Join(",", value));
		string postData = jsonData.ToJson();
#if UNITY_WEBGL && !UNITY_EDITOR
		UEPlatform.ServerChannelManager.PostApiJsonAsync(UEPlatform.SecurityConfig.GetCodePath, postData, (int statusCode, string json) =>
		{
			HandleWelfareResponse(statusCode, json);
		});
	}

	private static void HandleWelfareResponse(int statusCode, string json)
	{
#else
		int statusCode;
		string json = UEPlatform.ServerChannelManager.PostApiJson(UEPlatform.SecurityConfig.GetCodePath, postData, out statusCode);
#endif
		uint num = 500u;
		string key = "";
		if (statusCode == 200)
		{
			JsonData jsonData2 = JsonMapper.ToObject(json);
			if (jsonData2 != null)
			{
				num = Convert.ToUInt32(jsonData2["code"].ToString());
				key = jsonData2["msg"].ToString();
			}
		}
		UEGame game = UEGlobal.GetGame();
		if (num != 0)
		{
			UEGlobal.ShowNotify(game.NetErrorMsgMap.GetString(key));
		}
		else
		{
			UEGlobal.ShowNotify(game.NetErrorMsgMap.GetString(key));
		}
	}
}
