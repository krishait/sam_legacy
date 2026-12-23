using UnityEngine;

public class DlgPlayerRage : DlgWidget
{
	public UISprite RageAmount;

	public GameObject RageEffectNode;

	public string RageEffectPath = "Effect&UI&Prefabs&UI_JingYanHuoDe";

	public Color[] ConfigColors;

	private long playerId = -1L;

	private bool preRageState;

	private bool isInited;

	private void InitRageUI()
	{
		if (!isInited)
		{
			isInited = true;
			SetRageUIOpen(false);
			Hide();
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UpdatePlayerRage();
	}

	public void HideRageUI()
	{
		SetPlayerId(-1L);
	}

	public void SetPlayerId(long id)
	{
		if (!isInited)
		{
			InitRageUI();
		}
		if ((id != playerId || id <= 0 || !IsShow()) && (id >= 0 || IsShow()))
		{
			playerId = id;
			UpdatePlayerRage();
		}
	}

	private void SetRageUIOpen(bool isOpen)
	{
		if (isOpen)
		{
			if (!IsShow())
			{
				Show(true);
			}
			return;
		}
		SetRageEffect(false);
		if (IsShow())
		{
			Show(false);
		}
	}

	private void UpdatePlayerRage()
	{
		bool flag = false;
		UEPlayer uEPlayer = null;
		if (playerId > 0)
		{
			long hostPlayerID = UEGlobal.GetHostPlayerID();
			if (hostPlayerID == playerId)
			{
				uEPlayer = UEGlobal.GetHostPlayer();
				if (uEPlayer != null)
				{
					flag = true;
				}
			}
			else if (UENetDef.IsPlayerID(playerId))
			{
				uEPlayer = UEGlobal.GetPlayer(playerId);
				if (uEPlayer != null)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			SetRageUIOpen(false);
			return;
		}
		SetRageUIOpen(true);
		float value = 0f;
		if (uEPlayer.MaxRage > 0 && uEPlayer.CurRage >= 0)
		{
			value = (float)uEPlayer.CurRage / (float)uEPlayer.MaxRage;
		}
		value = Mathf.Clamp01(value);
		SetRageFillAmount(value);
		SetRageEffect(uEPlayer.IsInRageState);
	}

	private void SetRageFillAmount(float val)
	{
		if (RageAmount != null)
		{
			RageAmount.fillAmount = val;
		}
	}

	private void SetRageEffect(bool isSet)
	{
		if (preRageState == isSet)
		{
			return;
		}
		preRageState = isSet;
		if (isSet)
		{
			if (RageAmount != null)
			{
				if (ConfigColors != null && ConfigColors.Length >= 2)
				{
					RageAmount.color = ConfigColors[1];
				}
				else
				{
					RageAmount.color = Color.red;
				}
			}
		}
		else if (RageAmount != null)
		{
			if (ConfigColors != null && ConfigColors.Length >= 2)
			{
				RageAmount.color = ConfigColors[0];
			}
			else
			{
				RageAmount.color = Color.yellow;
			}
		}
	}
}
