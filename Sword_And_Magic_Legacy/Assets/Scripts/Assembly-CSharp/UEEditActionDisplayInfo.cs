using UEEngine;
using UnityEngine;

public class UEEditActionDisplayInfo : MonoBehaviour
{
	public bool Show;

	public UELogicActionBar Action;

	public virtual void Update()
	{
	}

	public virtual void OnGUI()
	{
		if (Action != null)
		{
			string text = "当前动作播放时间:" + Action.GetActionLocalTime();
			GUI.color = new Color(1f, 1f, 0f);
			GUI.Label(new Rect(0f, 5f, 300f, 50f), text);
		}
	}
}
