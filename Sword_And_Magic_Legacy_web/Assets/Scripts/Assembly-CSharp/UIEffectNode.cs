using UnityEngine;

public class UIEffectNode : MonoBehaviour
{
	public bool UseDepth = true;

	public int Depth;

	private UIPanel mPanel;

	private UIEffectRenderQueue mQueueSet;

	private void Start()
	{
		if (UseDepth)
		{
			ResetRenderQueue(true);
		}
	}

	[ContextMenu("Execute")]
	public bool ResetRenderQueue(bool forceReset = false)
	{
		if (!UseDepth)
		{
			return false;
		}
		if (mPanel == null)
		{
			mPanel = UEMonoTools.FindInParents<UIPanel>(base.gameObject);
		}
		if (mQueueSet == null)
		{
			mQueueSet = UEMonoTools.GetOrAddComponent<UIEffectRenderQueue>(base.gameObject);
		}
		if (mPanel != null && mQueueSet != null)
		{
			mQueueSet.ResetOnStart = false;
			mQueueSet.includeChildren = true;
			mQueueSet.queue = mPanel.startingRenderQueue + Depth;
			return mQueueSet.ResetQueue(forceReset);
		}
		return true;
	}

	private void Update()
	{
		if (UseDepth && mPanel != null && mQueueSet != null && mQueueSet.queue != mPanel.startingRenderQueue + Depth)
		{
			ResetRenderQueue();
		}
	}

	public void Show(bool isShow)
	{
		if (base.gameObject != null)
		{
			base.gameObject.SetActive(isShow);
		}
	}
}
