using System;

public class UIChangeLabelNumber : UIChangeBase
{
	public float fromValue;

	public float toValue = 1f;

	public string numberFormat = "253{0}adf";

	public bool isShowInt = true;

	private const string numberFlag = "{0}";

	public override void ChangeTarget(float t)
	{
		UILabel component = target.GetComponent<UILabel>();
		float num = t * (toValue - fromValue) + fromValue;
		if (isShowInt)
		{
			num = (int)num;
		}
		component.text = numberFormat.Replace("{0}", num.ToString());
	}

	public float GetCurrentNumber()
	{
		string[] array = numberFormat.Split(new string[1] { "{0}" }, StringSplitOptions.None);
		string text = array[0];
		string text2 = array[1];
		UILabel component = target.GetComponent<UILabel>();
		string text3 = component.text;
		if (!string.IsNullOrEmpty(text))
		{
			text3 = text3.Replace(text, string.Empty);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			text3 = text3.Replace(text2, string.Empty);
		}
		float result = 0f;
		if (!float.TryParse(text3, out result))
		{
			result = 0f;
		}
		return result;
	}
}
