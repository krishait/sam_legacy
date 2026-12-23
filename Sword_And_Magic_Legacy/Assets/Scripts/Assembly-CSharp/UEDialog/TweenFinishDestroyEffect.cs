namespace UEDialog
{
	public class TweenFinishDestroyEffect : UITweener
	{
		public string effectPath = string.Empty;

		protected override void OnUpdate(float factor, bool isFinished)
		{
			if (isFinished)
			{
				UIEffectSetting componentInChildren = UEMonoTools.GetComponentInChildren<UIEffectSetting>(base.gameObject, true);
				if (componentInChildren != null)
				{
					UEMonoTools.Destroy(componentInChildren);
				}
				UEMonoTools.DestroyAllChildren(base.gameObject, false);
			}
		}
	}
}
