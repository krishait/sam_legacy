using UnityEngine;

public class UETargetSelectEffect : MonoBehaviour
{
	private Animator animator;

	private string Enter = "enter_1";

	private void Awake()
	{
		animator = GetComponent<Animator>();
		if (animator != null)
		{
			animator.writeDefaultValuesOnDisable = true;
		}
		base.gameObject.SetActive(false);
	}

	public void PlayEnter()
	{
		if (animator != null)
		{
			animator.Play(Enter);
		}
	}

	public bool IsPlayingEnter()
	{
		if (animator != null && animator.gameObject.activeSelf)
		{
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
			if (!currentAnimatorStateInfo.IsName(Enter) || currentAnimatorStateInfo.normalizedTime > 1f)
			{
				return false;
			}
		}
		return true;
	}
}
