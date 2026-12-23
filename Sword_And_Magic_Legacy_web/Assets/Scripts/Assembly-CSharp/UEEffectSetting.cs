using System;
using UEEngine;
using UnityEngine;

public class UEEffectSetting : MonoBehaviour
{
	public GameObject[] lowLevel;

	public GameObject[] MatchGroundObj;

	public bool AutoDestory = true;

	public float LifeTime = 2f;

	private float curTime;

	public Action OnDestroyHandler;

	private EffectLV level;

	private Animator[] animators;

	private void Awake()
	{
		animators = GetComponentsInChildren<Animator>(true);
	}

	private void OnEnable()
	{
	}

	public void Init(EffectLV level)
	{
		base.enabled = true;
		curTime = 0f;
		this.level = level;
		if (AutoDestory && LifeTime <= 0f)
		{
			AutoDestory = false;
		}
		if (this.level == EffectLV.LESS)
		{
			SetLowLevelEffectObjActivity(false);
		}
		else
		{
			SetLowLevelEffectObjActivity(true);
		}
	}

	private void SetLowLevelEffectObjActivity(bool trueOrFalse)
	{
		for (int i = 0; i < lowLevel.Length; i++)
		{
			if (!(lowLevel[i] == null) && lowLevel[i].activeSelf != trueOrFalse)
			{
				lowLevel[i].SetActive(trueOrFalse);
			}
		}
	}

	private void Update()
	{
		if (null == base.gameObject || !AutoDestory || !Application.isPlaying)
		{
			return;
		}
		curTime += Time.deltaTime;
		if (curTime >= LifeTime)
		{
			base.enabled = false;
			if (OnDestroyHandler != null)
			{
				OnDestroyHandler();
			}
		}
	}
}
