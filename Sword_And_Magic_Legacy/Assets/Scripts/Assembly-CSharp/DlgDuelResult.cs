using UnityEngine;

public class DlgDuelResult : DlgPanel
{
	public enum DUEL_RESULT
	{
		DUEL_WIN = 0,
		DUEL_LOSE = 1,
		DUEL_DRAW = 2
	}

	public GameObject WinNode;

	public GameObject LoseNode;

	public GameObject DrawNode;

	private float RESULT_SHOW_SECOND = 3f;

	public override void OnInit()
	{
		base.OnInit();
		if (WinNode != null)
		{
			WinNode.SetActive(false);
		}
		if (LoseNode != null)
		{
			LoseNode.SetActive(false);
		}
		if (DrawNode != null)
		{
			DrawNode.SetActive(false);
		}
		Invoke("Close", RESULT_SHOW_SECOND);
	}

	public void SetResult(DUEL_RESULT result)
	{
		switch (result)
		{
		case DUEL_RESULT.DUEL_WIN:
			if (WinNode != null)
			{
				WinNode.SetActive(true);
			}
			UEUITools.PlayTween(this, 1);
			break;
		case DUEL_RESULT.DUEL_LOSE:
			if (LoseNode != null)
			{
				LoseNode.SetActive(true);
			}
			UEUITools.PlayTween(this, 2);
			break;
		case DUEL_RESULT.DUEL_DRAW:
			if (DrawNode != null)
			{
				DrawNode.SetActive(true);
			}
			UEUITools.PlayTween(this, 3);
			break;
		}
	}
}
