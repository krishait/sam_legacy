using UnityEngine;

internal class DlgInstanceDPSRankCell : DlgScrollCell
{
	public UILabel rankLabel;

	public UISprite prop;

	public UILabel playerName;

	public UISlider harmProgress;

	public GameObject TeamDPS;

	public GameObject PlayerDPS;

	public UILabel SingleDPSLabel;

	public UILabel TeamDPSLabel;

	public UILabel TeamDPSPercentLabel;

	public void Init(UEDungeon.BattleInfo info, int index, int count)
	{
		if (TeamDPS == null || PlayerDPS == null || UEGlobal.GetDungeon() == null)
		{
			return;
		}
		long damage = UEGlobal.GetDungeon().battleInfos[0].damage;
		long allDamage = UEGlobal.GetDungeon().allDamage;
		switch (count)
		{
		case 0:
			return;
		case 1:
		{
			TeamDPS.SetActive(false);
			PlayerDPS.SetActive(true);
			int used_time_Battle = UEGlobal.GetDungeon().used_time_Battle;
			if (used_time_Battle > 0 && SingleDPSLabel != null)
			{
				SingleDPSLabel.text = string.Format(UEGlobal.GetString("SPEED_UNIT"), info.damage / used_time_Battle);
			}
			break;
		}
		default:
			TeamDPS.SetActive(true);
			PlayerDPS.SetActive(false);
			if (TeamDPSLabel != null)
			{
				TeamDPSLabel.text = info.damage.ToString();
			}
			if (TeamDPSPercentLabel != null)
			{
				TeamDPSPercentLabel.text = "(" + ((float)info.damage * 100f / (float)allDamage).ToString("0.0") + "%)";
			}
			break;
		}
		string text = UEGlobal.GetPlayerName(info.roleid, false);
		int prof = info.prof;
		int gender = info.gender;
		if (playerName != null)
		{
			playerName.text = text;
		}
		if (rankLabel != null)
		{
			rankLabel.text = (index + 1).ToString();
		}
		if (prop != null)
		{
			UEUITools.SetSpriteName(prop, UEPlayerUtil.GetHeadIcon(prof, gender));
		}
		if (harmProgress != null)
		{
			harmProgress.value = (float)info.damage / (float)damage;
		}
	}
}
