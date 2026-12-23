public class TweenFinishSound : UITweener
{
	public string soundName = "dlg_show_default";

	protected override void OnUpdate(float factor, bool isFinished)
	{
		if (isFinished)
		{
			UIManager.Instance.PlaySound(soundName);
		}
	}
}
