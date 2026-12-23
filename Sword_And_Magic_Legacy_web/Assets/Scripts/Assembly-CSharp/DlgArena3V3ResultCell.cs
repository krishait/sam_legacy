using System;
using UnityEngine;

public class DlgArena3V3ResultCell : MonoBehaviour
{
	public UILabel IndexLabel;

	public UISprite Icon;

	public UILabel ServerNameLabel;

	public UILabel NameLabel;

	public UILabel DamageLabel;

	public UILabel PrecentLabel;

	public UISlider PrecentSlider;

	public UISprite RankIcon1;

	public UISprite RankIcon2;

	public void Init(UEGSS2CArenaResult.battle_info info, int index, long totalDamage, bool win)
	{
		if (RankIcon1 != null)
		{
			RankIcon1.gameObject.SetActive(win);
		}
		if (RankIcon2 != null)
		{
			RankIcon2.gameObject.SetActive(win);
		}
		if (win)
		{
			if (RankIcon1 != null)
			{
				UEUITools.SetSpriteName(RankIcon1, UEPlayerUtil.GetRankSprite(index + 1));
			}
			if (RankIcon2 != null)
			{
				UEUITools.SetSpriteName(RankIcon2, UEPlayerUtil.GetRankSprite(index + 1));
			}
		}
		if (IndexLabel != null)
		{
			IndexLabel.text = (index + 1).ToString();
		}
		if (Icon != null)
		{
			UEUITools.SetSpriteName(Icon, UEPlayerUtil.GetHeadIcon(info.prof, info.gender));
		}
		if (ServerNameLabel != null)
		{
			string serverNameByPlayerID = UEGlobal.GetServerNameByPlayerID(info.roleId);
			if (!string.IsNullOrEmpty(serverNameByPlayerID))
			{
				ServerNameLabel.text = serverNameByPlayerID;
			}
			else
			{
				ServerNameLabel.text = info.roleId.ToString();
			}
		}
		if (NameLabel != null)
		{
			NameLabel.text = info.name;
		}
		if (DamageLabel != null)
		{
			DamageLabel.text = info.damage.ToString();
		}
		float num = 0f;
		num = (((float)totalDamage != 0f) ? ((float)info.damage / (float)totalDamage) : 0f);
		if (PrecentLabel != null)
		{
			PrecentLabel.text = Math.Round(num * 100f, 2) + "%";
		}
		if (PrecentSlider != null)
		{
			PrecentSlider.value = num;
		}
	}
}
