using UnityEngine;

public class UETargetArrow : MonoBehaviour
{
	private Animator animator;

	private bool isLoopState;

	private string None = "none";

	private string Enter = "enter";

	private string Loop = "loop";

	private string Loop_Red = "loop_red";

	private string Exit = "exit";

	private string SelectNone = "selectNone";

	private long targetID;

	private bool ishostAttacking;

	private void Awake()
	{
		animator = GetComponent<Animator>();
		if (animator != null)
		{
			// The arrow is hidden with SetActive(false) mid-animation (e.g. target dies during "enter",
			// which offsets ZhiXiangBiao_02). On re-enable the Animator rebinds and would capture that
			// offset pose as its defaults, leaving the bracket shifted until restart.
			animator.writeDefaultValuesOnDisable = true;
		}
		PlayNone();
	}

	private void Start()
	{
		targetID = 0L;
		ishostAttacking = false;
	}

	public void SetHostAttackingFlag(bool yesOrNo)
	{
		ishostAttacking = yesOrNo;
		if (!(animator == null))
		{
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.IsName(Loop) && ishostAttacking)
			{
				animator.Play(Loop_Red);
			}
			if (currentAnimatorStateInfo.IsName(Loop_Red) && !ishostAttacking)
			{
				animator.Play(Loop);
			}
		}
	}

	public long GetCurTargetID()
	{
		return targetID;
	}

	public void SetCurTargetID(long curTargetID)
	{
		targetID = curTargetID;
	}

	public void PlayEnter()
	{
		if (animator != null)
		{
			animator.Play(Enter);
		}
	}

	public void PlayExit()
	{
		if (animator != null)
		{
			animator.Play(Exit);
		}
	}

	public void PlaySelectNone()
	{
		if (animator != null)
		{
			animator.Play(SelectNone);
		}
	}

	public void PlayNone()
	{
		if (animator != null)
		{
			animator.Play(None);
		}
	}

	public bool IsPlaySelectNone()
	{
		if (animator != null && animator.GetCurrentAnimatorStateInfo(0).IsName(SelectNone))
		{
			return true;
		}
		return false;
	}

	private void Update()
	{
		if (animator == null)
		{
			return;
		}
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName(Loop) || currentAnimatorStateInfo.IsName(Loop_Red))
		{
			if (!isLoopState)
			{
				isLoopState = true;
				if (ishostAttacking)
				{
					animator.Play(Loop_Red);
				}
			}
		}
		else
		{
			isLoopState = false;
		}
		if (currentAnimatorStateInfo.IsName(None))
		{
			targetID = 0L;
		}
	}
}
