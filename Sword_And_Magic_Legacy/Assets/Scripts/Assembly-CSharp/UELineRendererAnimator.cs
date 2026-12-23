using UnityEngine;

public class UELineRendererAnimator : MonoBehaviour
{
	public TRANSFORM positionAni;

	public TRANSFORM rotationAni;

	public TRANSFORM scaleAni;

	private float posXval;

	private float posYval;

	private float posZval;

	private float rotXval;

	private float rotYval;

	private float rotZval;

	private float scaleXval;

	private float scaleYval;

	private float scaleZval;

	private void Start()
	{
		Transform component = GetComponent<Transform>();
		if (positionAni.x.animate | positionAni.y.animate | positionAni.z.animate)
		{
			posXval = component.localPosition.x;
			posYval = component.localPosition.y;
			posZval = component.localPosition.z;
		}
		if (rotationAni.x.animate | rotationAni.y.animate | rotationAni.z.animate)
		{
			rotXval = component.eulerAngles.x;
			rotYval = component.eulerAngles.y;
			rotZval = component.eulerAngles.z;
		}
		if (scaleAni.x.animate | scaleAni.y.animate | scaleAni.z.animate)
		{
			scaleXval = component.localScale.x;
			scaleYval = component.localScale.y;
			scaleZval = component.localScale.z;
		}
	}

	private void Update()
	{
		Transform component = GetComponent<Transform>();
		if (positionAni.x.animate)
		{
			if (positionAni.x.playMode == aPlayMode.PingPong)
			{
				posXval = (Mathf.Sin(Time.time * positionAni.x.speed) + 1f) * (positionAni.x.valMax - positionAni.x.valMin) / 2f + positionAni.x.valMin;
			}
			else
			{
				posXval += Time.deltaTime * positionAni.x.speed;
			}
		}
		if (positionAni.y.animate)
		{
			if (positionAni.y.playMode == aPlayMode.PingPong)
			{
				posYval = (Mathf.Sin(Time.time * positionAni.y.speed) + 1f) * (positionAni.y.valMax - positionAni.y.valMin) / 2f + positionAni.y.valMin;
			}
			else
			{
				posYval += Time.deltaTime * positionAni.y.speed;
			}
		}
		if (positionAni.z.animate)
		{
			if (positionAni.z.playMode == aPlayMode.PingPong)
			{
				posZval = (Mathf.Sin(Time.time * positionAni.z.speed) + 1f) * (positionAni.z.valMax - positionAni.z.valMin) / 2f + positionAni.z.valMin;
			}
			else
			{
				posZval += Time.deltaTime * positionAni.z.speed;
			}
		}
		if (positionAni.x.animate | positionAni.y.animate | positionAni.z.animate)
		{
			component.localPosition = new Vector3(posXval, posYval, posZval);
		}
		if (rotationAni.x.animate)
		{
			if (rotationAni.x.playMode == aPlayMode.PingPong)
			{
				rotXval = (Mathf.Sin(Time.time * rotationAni.x.speed) + 1f) * (rotationAni.x.valMax - rotationAni.x.valMin) / 2f + rotationAni.x.valMin;
			}
			else
			{
				rotXval += Time.deltaTime * rotationAni.x.speed * 50f % 360f;
			}
		}
		if (rotationAni.y.animate)
		{
			if (rotationAni.y.playMode == aPlayMode.PingPong)
			{
				rotYval = (Mathf.Sin(Time.time * rotationAni.y.speed) + 1f) * (rotationAni.y.valMax - rotationAni.y.valMin) / 2f + rotationAni.y.valMin;
			}
			else
			{
				rotYval += Time.deltaTime * rotationAni.y.speed * 50f % 360f;
			}
		}
		if (rotationAni.z.animate)
		{
			if (rotationAni.z.playMode == aPlayMode.PingPong)
			{
				rotZval = (Mathf.Sin(Time.time * rotationAni.z.speed) + 1f) * (rotationAni.z.valMax - rotationAni.z.valMin) / 2f + rotationAni.z.valMin;
			}
			else
			{
				rotZval += Time.deltaTime * rotationAni.z.speed * 50f % 360f;
			}
		}
		if (rotationAni.x.animate | rotationAni.y.animate | rotationAni.z.animate)
		{
			component.eulerAngles = new Vector3(rotXval, rotYval, rotZval);
		}
		if (scaleAni.x.animate)
		{
			if (scaleAni.x.playMode == aPlayMode.PingPong)
			{
				scaleXval = (Mathf.Sin(Time.time * scaleAni.x.speed) + 1f) * (scaleAni.x.valMax - scaleAni.x.valMin) / 2f + scaleAni.x.valMin;
			}
			else
			{
				scaleXval += Time.deltaTime * scaleAni.x.speed;
			}
		}
		if (scaleAni.y.animate)
		{
			if (scaleAni.y.playMode == aPlayMode.PingPong)
			{
				scaleYval = (Mathf.Sin(Time.time * scaleAni.y.speed) + 1f) * (scaleAni.y.valMax - scaleAni.y.valMin) / 2f + scaleAni.y.valMin;
			}
			else
			{
				scaleYval += Time.deltaTime * scaleAni.y.speed;
			}
		}
		if (scaleAni.z.animate)
		{
			if (scaleAni.z.playMode == aPlayMode.PingPong)
			{
				scaleZval = (Mathf.Sin(Time.time * scaleAni.z.speed) + 1f) * (scaleAni.z.valMax - scaleAni.z.valMin) / 2f + scaleAni.z.valMin;
			}
			else
			{
				scaleZval += Time.deltaTime * scaleAni.z.speed;
			}
		}
		if (scaleAni.x.animate | scaleAni.y.animate | scaleAni.z.animate)
		{
			component.localScale = new Vector3(scaleXval, scaleYval, scaleZval);
		}
	}
}
