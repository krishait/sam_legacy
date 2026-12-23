public class DlgChatEmotionCell : DlgGridCell
{
	public UISprite EmotionSprite;

	public string EmotionName;

	public void Init(string emotionName)
	{
		EmotionName = emotionName;
		if (EmotionSprite != null)
		{
			UEUITools.SetSpriteName(EmotionSprite, emotionName);
			UEUITools.MakeDynamicSprite(EmotionSprite, 0.2f);
		}
	}
}
