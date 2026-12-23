using UEEngine;

public class UIChangeAlpha : UIChangeBase
{
	private UIWidget mWidget;

	public override void ChangeTarget(float alpha)
	{
		if (target != null)
		{
			if (mWidget == null)
			{
				mWidget = UEMonoTools.GetOrAddComponent<UIWidget>(target.gameObject);
			}
			if (mWidget == null)
			{
				UELogMan.LogWarning("no widget !!!");
			}
			else
			{
				mWidget.alpha = alpha;
			}
		}
	}
}
