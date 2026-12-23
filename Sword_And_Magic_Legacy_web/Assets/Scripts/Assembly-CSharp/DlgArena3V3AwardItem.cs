using UnityEngine;

public class DlgArena3V3AwardItem : DlgChild
{
	public UILabel WinNumLabel;

	public UISprite AwardIcon1;

	public UILabel AwardNumLabel1;

	public UISprite AwardIcon2;

	public UILabel AwardNumLabel2;

	public GameObject Bg1;

	public GameObject Bg2;

	public void SetInfo(ARENA_CONFIG.Arena_Award info, int winNum)
	{
		UEArenaMan arenaMan = UEGlobal.GetArenaMan();
		if (arenaMan == null)
		{
			return;
		}
		if (WinNumLabel != null)
		{
			WinNumLabel.text = string.Format(UEGlobal.GetString("ARENA_WIN"), winNum);
		}
		if (info.awards.Length >= 1 && info.awards[0].id != 0)
		{
			if (AwardIcon1 != null)
			{
				AwardIcon1.gameObject.SetActive(true);
				UEUITools.SetSpriteName(AwardIcon1, arenaMan.GetAwardIconSpName(info.awards[0].id));
			}
			if (AwardNumLabel1 != null)
			{
				AwardNumLabel1.gameObject.SetActive(true);
				AwardNumLabel1.text = info.awards[0].mount.ToString();
			}
		}
		else
		{
			if (AwardIcon1 != null)
			{
				AwardIcon1.gameObject.SetActive(false);
			}
			if (AwardNumLabel1 != null)
			{
				AwardNumLabel1.gameObject.SetActive(false);
			}
		}
		if (info.awards.Length >= 2 && info.awards[1].id != 0)
		{
			if (AwardIcon2 != null)
			{
				AwardIcon2.gameObject.SetActive(true);
				UEUITools.SetSpriteName(AwardIcon2, arenaMan.GetAwardIconSpName(info.awards[1].id));
			}
			if (AwardNumLabel2 != null)
			{
				AwardNumLabel2.gameObject.SetActive(true);
				AwardNumLabel2.text = info.awards[1].mount.ToString();
			}
		}
		else
		{
			if (AwardIcon2 != null)
			{
				AwardIcon2.gameObject.SetActive(false);
			}
			if (AwardNumLabel2 != null)
			{
				AwardNumLabel2.gameObject.SetActive(false);
			}
		}
	}
}
