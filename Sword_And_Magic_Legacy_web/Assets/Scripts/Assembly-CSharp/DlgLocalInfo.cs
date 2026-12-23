using UnityEngine;

public class DlgLocalInfo : DlgChild
{
	public UILabel Time;

	public UISlider PowerStrenth;

	public UISlider PingStrenth;

	public UILabel Wifi;

	public override void OnInit()
	{
		base.OnInit();
		Setinfo(UEGlobal.GetGame()?.LocalInfo);
	}

	public void UpdateInfo()
	{
		if (UEGlobal.GetGame() != null)
		{
			UELocalInfo localInfo = UEGlobal.GetGame().LocalInfo;
			if (localInfo != null)
			{
				string localTimeStr = localInfo.GetLocalTimeStr();
				if (Time != null && Time.text != localTimeStr)
				{
					Time.text = localTimeStr;
				}
				if (localInfo.Dirty)
				{
					Setinfo(localInfo);
				}
			}
		}
	}

	private void Setinfo(UELocalInfo info)
	{
		if (info != null)
		{
			info.Dirty = false;
			if (null != Time)
			{
				Time.text = info.GetLocalTimeStr();
			}
			if (null != PingStrenth)
			{
				float ping = 0f;
				PING_STATE pingPercent = info.GetPingPercent(ref ping);
				PingStrenth.value = ping;
			}
			if (null != PowerStrenth)
			{
				float power = 1f;
				POWER_STATE powerPercent = info.GetPowerPercent(ref power);
				PowerStrenth.value = power;
				if (PowerStrenth.foregroundWidget != null)
				{
					if (powerPercent == POWER_STATE.LOW)
					{
						PowerStrenth.foregroundWidget.color = new Color(0.95f, 0.25f, 0.25f, 1f);
					}
					else if (powerPercent == POWER_STATE.MIDDLE)
					{
						PowerStrenth.foregroundWidget.color = new Color(0.95f, 0.8f, 0.2f, 1f);
					}
					else
					{
						PowerStrenth.foregroundWidget.color = Color.white;
					}
				}
			}
			if (null != Wifi)
			{
				Wifi.text = info.GetWIFIText();
			}
		}
	}
}
