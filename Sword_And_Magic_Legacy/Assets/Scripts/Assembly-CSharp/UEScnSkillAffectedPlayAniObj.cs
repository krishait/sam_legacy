using UEEngine;
using UnityEngine;

public class UEScnSkillAffectedPlayAniObj : UEScnSkillAffectedObjBase
{
	private Animation _ani;

	public bool _isPlayed;

	public float _activePower = 5f;

	public override void Start()
	{
		_activePower = Mathf.Clamp(_activePower, 0f, 10f);
		_ani = base.gameObject.GetComponentInChildren<Animation>();
		_ani.playAutomatically = false;
	}

	public override void OnEvent(UEScnSkillAffectedObjParam param)
	{
		if (_ani != null)
		{
			_ani.Play();
		}
		_isPlayed = true;
	}

	public override void OnDestroy()
	{
	}
}
