using UnityEngine;

public class RichTextClickEvent : MonoBehaviour
{
	private RichTextProcessing processing;

	public void OnClick()
	{
		UILabel component = GetComponent<UILabel>();
		string urlAtPosition = component.GetUrlAtPosition(UICamera.lastHit.point);
		if (processing == null)
		{
			processing = base.transform.parent.GetComponent<RichTextProcessing>();
		}
		if (!(processing == null))
		{
			processing.ClickHyperLinks(urlAtPosition);
		}
	}
}
