using UnityEngine;

public class DlgWingQuenchingPoint : DlgButton
{
	private DlgWingRefinement parent;

	private int index;

	public GameObject Lock_Node;

	public GameObject UnLock_Node;

	public UISprite[] Point_Icons;

	public string[] Effects;

	public GameObject Effect_Node;

	public GameObject TweenNode;

	public void Init(DlgWingRefinement dlgwingrefine, int pointindex)
	{
		index = pointindex;
		parent = dlgwingrefine;
		SetOnClickCallback(OnBtnClick);
		if (TweenNode != null)
		{
			TweenNode.SetActive(false);
		}
	}

	private void OnBtnClick()
	{
		if (parent != null)
		{
			parent.OnQuenchingPointClick(index);
		}
	}

	public void SetPointLock(bool isLock)
	{
		UEMonoTools.DestroyAllChildren(Effect_Node, false);
		if (Lock_Node != null)
		{
			Lock_Node.SetActive(isLock);
		}
		if (UnLock_Node != null)
		{
			UnLock_Node.SetActive(!isLock);
		}
		if (isLock || Point_Icons == null)
		{
			return;
		}
		for (int i = 0; i < Point_Icons.Length; i++)
		{
			if (Point_Icons[i] != null)
			{
				Point_Icons[i].color = Color.white;
			}
		}
	}

	public void SetPointEffect(QuenchingPointAttr attr)
	{
		if (attr == QuenchingPointAttr.None || !(parent != null))
		{
			return;
		}
		SetPointLock(false);
		Color branchEffect = parent.GetBranchEffect(attr);
		if (Point_Icons != null)
		{
			for (int i = 0; i < Point_Icons.Length; i++)
			{
				if (Point_Icons[i] != null)
				{
					Point_Icons[i].color = branchEffect;
				}
			}
		}
		if (Effects.Length > (int)attr)
		{
			UEMonoTools.DestroyAllChildren(Effect_Node, false);
			UEGlobal.AddUIEffect(Effects[(int)attr], Effect_Node.transform);
		}
	}

	public void RemoveEffect()
	{
		UEMonoTools.DestroyAllChildren(Effect_Node, false);
	}

	public void PlayTween()
	{
		if (TweenNode != null)
		{
			TweenNode.SetActive(true);
		}
		UEUITools.ResetTween(TweenNode, 10, true);
		UEUITools.PlayTween(TweenNode.gameObject, 10);
	}

	public void StopTween()
	{
		if (TweenNode != null)
		{
			TweenNode.SetActive(false);
		}
		UEUITools.ResetTween(TweenNode, 10, true);
		UEUITools.StopTween(TweenNode.gameObject, 10);
	}
}
