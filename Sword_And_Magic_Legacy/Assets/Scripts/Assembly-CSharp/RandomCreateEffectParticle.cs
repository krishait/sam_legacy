using System.Collections.Generic;
using UnityEngine;

public class RandomCreateEffectParticle : MonoBehaviour
{
	public class OnShowEffect
	{
		public Transform pos;

		public GameObject effect;

		public float counter;

		public float timeLength;

		public float randomScale;
	}

	public GameObject effect;

	public int maxCount;

	public float randomStartTime = 1f;

	private float particleScaleMin = 1f;

	private float particleScaleMax = 1f;

	public float effectShowTime = 1f;

	private List<GameObject> cachedObjList = new List<GameObject>();

	private List<Transform> randomPosArray = new List<Transform>();

	private List<OnShowEffect> currentEffects = new List<OnShowEffect>();

	private void Start()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			randomPosArray.Add(base.transform.GetChild(i));
		}
		maxCount = Mathf.Min(randomPosArray.Count, maxCount);
	}

	private void Update()
	{
		if (effect == null)
		{
			return;
		}
		if (currentEffects.Count < maxCount)
		{
			int num = maxCount - currentEffects.Count;
			for (int i = 0; i < num; i++)
			{
				CreateEffect(i);
			}
		}
		List<OnShowEffect> list = new List<OnShowEffect>();
		for (int j = 0; j < currentEffects.Count; j++)
		{
			OnShowEffect onShowEffect = currentEffects[j];
			if (!(onShowEffect.counter < onShowEffect.timeLength))
			{
				continue;
			}
			onShowEffect.counter += Time.deltaTime;
			if (onShowEffect.counter >= onShowEffect.timeLength)
			{
				if (onShowEffect.effect == null)
				{
					onShowEffect.effect = GetEffectInstance();
					onShowEffect.effect.SetActive(true);
					onShowEffect.effect.transform.position = onShowEffect.pos.position;
					onShowEffect.counter = 0f;
					onShowEffect.timeLength = effectShowTime;
				}
				else
				{
					list.Add(onShowEffect);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			currentEffects.Remove(list[k]);
			randomPosArray.Add(list[k].pos);
			list[k].effect.SetActive(false);
			cachedObjList.Add(list[k].effect);
			list[k].effect = null;
			list[k] = null;
		}
		list.Clear();
		list = null;
	}

	private GameObject GetEffectInstance()
	{
		GameObject gameObject;
		if (cachedObjList.Count > 0)
		{
			gameObject = cachedObjList[0];
			cachedObjList.RemoveAt(0);
		}
		else
		{
			gameObject = UEMonoTools.Instantiate(effect) as GameObject;
			gameObject.transform.parent = base.transform;
		}
		return gameObject;
	}

	private void CreateEffect(int idx)
	{
		if (!(effect == null))
		{
			OnShowEffect onShowEffect = new OnShowEffect();
			int index = Random.Range(0, randomPosArray.Count);
			onShowEffect.counter = 0f;
			onShowEffect.timeLength = Random.Range(idx, randomStartTime + (float)idx);
			onShowEffect.pos = randomPosArray[index];
			randomPosArray.RemoveAt(index);
			currentEffects.Add(onShowEffect);
		}
	}
}
