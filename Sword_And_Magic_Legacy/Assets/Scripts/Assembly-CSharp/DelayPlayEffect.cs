using UnityEngine;

public class DelayPlayEffect : MonoBehaviour
{
	public float time;

	public GameObject[] effects;

	private float counter;

	private void Update()
	{
		if (effects == null || !(counter < time))
		{
			return;
		}
		counter += Time.deltaTime;
		if (!(counter >= time))
		{
			return;
		}
		for (int i = 0; i < effects.Length; i++)
		{
			if (effects[i] != null)
			{
				effects[i].SetActive(true);
			}
		}
	}

	private void OnEnable()
	{
		counter = 0f;
		if (effects == null)
		{
			return;
		}
		for (int i = 0; i < effects.Length; i++)
		{
			if (effects[i] != null)
			{
				effects[i].SetActive(false);
			}
		}
	}

	private void OnDisable()
	{
	}
}
