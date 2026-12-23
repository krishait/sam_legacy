public class UIChangeSlider : UIChangeBase
{
	public float fromValue;

	public float toValue = 1f;

	public override void ChangeTarget(float t)
	{
		UISlider component = target.GetComponent<UISlider>();
		component.value = t * (toValue - fromValue) + fromValue;
	}
}
