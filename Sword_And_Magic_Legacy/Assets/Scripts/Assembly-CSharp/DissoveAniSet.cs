using UnityEngine;

public class DissoveAniSet : MonoBehaviour
{
	public bool isReverse;

	public bool isPlayBack;

	public float aniTime = 1f;

	public float delayTime = 1f;

	public float playBackTime = 1f;

	private Material material;

	private float startTime;

	private void Start()
	{
		Renderer component = GetComponent<Renderer>();
		if (component == null)
		{
			base.enabled = false;
		}
		material = component.GetComponent<Material>();
		if (material == null)
		{
			base.enabled = false;
		}
		startTime = Time.time;
	}

	private void Update()
	{
		int num = -1;
		float num2 = Time.time - startTime;
		if (num2 <= aniTime)
		{
			num = 0;
		}
		else if (num2 <= aniTime + delayTime)
		{
			if (isPlayBack)
			{
				num = 1;
			}
			else
			{
				base.enabled = false;
			}
		}
		else if (num2 <= aniTime + delayTime + playBackTime)
		{
			num = 2;
		}
		else
		{
			base.enabled = false;
		}
		switch (num)
		{
		case 0:
		{
			float num4 = num2 / aniTime;
			if (isReverse)
			{
				num4 = 1f - num4;
			}
			material.SetFloat("_dissoveFactor", num4);
			break;
		}
		case 1:
			if (isReverse)
			{
				material.SetFloat("_dissoveFactor", 0f);
			}
			else
			{
				material.SetFloat("_dissoveFactor", 1f);
			}
			break;
		case 2:
		{
			float num3 = (num2 - aniTime - delayTime) / playBackTime;
			if (!isReverse)
			{
				num3 = 1f - num3;
			}
			material.SetFloat("_dissoveFactor", num3);
			break;
		}
		}
	}
}
