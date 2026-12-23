namespace UEDialog
{
	public class TweenFinishEffect : UITweener
	{
		public string effectPath = string.Empty;

		protected override void OnUpdate(float factor, bool isFinished)
		{
			if (factor == 0f)
			{
				ClearEffect();
			}
			if (isFinished && !string.IsNullOrEmpty(effectPath))
			{
				UIManager.Instance.AddEffect(effectPath, base.gameObject.transform);
			}
		}

		private void ClearEffect()
		{
			UEMonoTools.DestroyAllChildren(base.gameObject, false);
		}
	}
}
