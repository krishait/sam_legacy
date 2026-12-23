using UnityEngine;

public class UERain : MonoBehaviour
{
	public float cachedFallingSpeed = 20f;

	public float cachedAreaHeight = 2f;

	public float rotateSpeed = 1f;

	public Transform parent;

	public GameObject rain;

	private void Start()
	{
		rain = base.transform.Find("Rain").gameObject;
	}

	private void Update()
	{
		if (!(parent == null) && !(rain == null))
		{
			base.transform.position = parent.position;
			rain.transform.position -= Vector3.up * Time.deltaTime * cachedFallingSpeed;
			rain.transform.Rotate(new Vector3(0f, Time.deltaTime * rotateSpeed, 0f));
			if (base.transform.position.y - rain.transform.position.y > cachedAreaHeight)
			{
				rain.transform.position = base.transform.position + Vector3.up * cachedAreaHeight * 2f;
			}
		}
	}
}
