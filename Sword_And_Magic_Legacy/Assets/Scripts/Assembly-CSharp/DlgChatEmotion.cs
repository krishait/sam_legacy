public class DlgChatEmotion : DlgPanel
{
	public const float SPRITE_ANIM_DELTA_TIME = 0.2f;

	public bool CloseOnSelect;

	public string[] emotionNames;

	public DlgGridView EmotionView;

	public override void OnInit()
	{
		base.OnInit();
		if (emotionNames != null)
		{
			EmotionView.Init(emotionNames.Length, OnCreateCell, OnSelectCell);
			EmotionView.UpdateView();
		}
	}

	private void OnCreateCell(DlgGridCell cell, int index)
	{
		DlgChatEmotionCell dlgChatEmotionCell = cell as DlgChatEmotionCell;
		if (dlgChatEmotionCell != null)
		{
			dlgChatEmotionCell.Init(emotionNames[index]);
		}
	}

	private void OnSelectCell(DlgGridCell cell, int index)
	{
		DlgChatEmotionCell dlgChatEmotionCell = cell as DlgChatEmotionCell;
		if (dlgChatEmotionCell != null && UEGlobal.GetChatMan() != null)
		{
			int emotionCount;
			bool flag = UEGlobal.GetChatMan().AddEmotionInfo(dlgChatEmotionCell.EmotionName, out emotionCount);
			if (CloseOnSelect)
			{
				Close();
			}
			else if (emotionCount == 3 || !flag)
			{
				Close();
			}
		}
	}
}
