using UnityEngine;

public class UIEffectSetting : MonoBehaviour
{
	public bool AutoDestroy;

	public float Time = 1f;

	public bool UseDepth = true;

	public int Depth = 5;

	private string mResName;

	private UIPanel mPanel;

	private UIEffectRenderQueue mQueueSet;

	private UIEffectNode mEffectNode;

	private void Start()
	{
		if (AutoDestroy)
		{
			Object.Destroy(base.gameObject, Time);
		}
	}

	private void OnDestroy()
	{
		if (!string.IsNullOrEmpty(mResName))
		{
			UIManager.Instance.ReleaseEffect(mResName);
		}
	}

	public void Init(string resName)
	{
		mResName = resName;
		if (UseDepth)
		{
			ResetRenderQueue(true);
		}
		else if (base.transform.parent != null)
		{
			if (mEffectNode == null)
			{
				mEffectNode = base.transform.parent.GetComponent<UIEffectNode>();
			}
			if (mEffectNode != null)
			{
				mEffectNode.ResetRenderQueue(true);
			}
		}
	}

	[ContextMenu("Execute")]
	private void ResetRenderQueue(bool forceReset = false)
	{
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
			mQueueSet.ResetQueue(forceReset);
		}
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
