using UnityEngine;

public class LinkLabelClick : MonoBehaviour
{
	public delegate void LinkLabelClickDelegate(string url);

	public GameObject Target;

	private LinkLabelClickDelegate mCallback;

	public void Init(LinkLabelClickDelegate callback)
	{
		mCallback = callback;
	}

	private void OnClick()
	{
		UILabel[] componentsInChildren = Target.GetComponentsInChildren<UILabel>();
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].enabled)
				{
					string urlAtPosition = componentsInChildren[i].GetUrlAtPosition(UICamera.lastWorldPosition);
					if (!string.IsNullOrEmpty(urlAtPosition) && mCallback != null)
					{
						mCallback(urlAtPosition);
						return;
					}
				}
			}
		}
		if (mCallback != null)
		{
			mCallback(null);
		}
	}
}
