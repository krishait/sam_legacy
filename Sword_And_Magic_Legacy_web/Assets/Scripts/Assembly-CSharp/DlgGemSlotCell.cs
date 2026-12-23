using UnityEngine;

public class DlgGemSlotCell : DlgGridCell
{
	public Transform EffectRoot;

	public string EffectPath;

	private int OpenGuid = 28;

	private int CloseTweenGuid = 24;

	private bool isOpen;

	public void SetSate(bool open, bool playTween)
	{
		int num = 0;
		num = ((!open) ? CloseTweenGuid : OpenGuid);
		if (playTween)
		{
			UEUITools.PlayTween(base.gameObject, num);
			if (!isOpen && open && EffectRoot != null && !string.IsNullOrEmpty(EffectPath))
			{
				UEGlobal.AddUIEffect(EffectPath, EffectRoot);
			}
		}
		else
		{
			UEUITools.ResetTween(base.gameObject, num, false, true);
		}
		isOpen = open;
	}
}
