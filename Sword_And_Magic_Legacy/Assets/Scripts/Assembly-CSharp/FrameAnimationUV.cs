using UnityEngine;

public class FrameAnimationUV : FrameAnimationBase
{
	public int countX = 4;

	public int countY = 2;

	private Vector2[] offsetArray;

	private Renderer mRenderer;

	private void Start()
	{
		mRenderer = GetComponent<Renderer>();
		if (mRenderer != null)
		{
			mRenderer.material.mainTextureScale = new Vector2(1f / (float)countX, 1f / (float)countY);
			offsetArray = new Vector2[countX * countY];
			for (int i = 0; i < offsetArray.Length; i++)
			{
				float x = (float)i / (float)countX;
				float y = (float)(-(i - i % countX)) / (float)(countY * countX);
				offsetArray[i] = new Vector2(x, y);
			}
			Init(offsetArray.Length);
		}
	}

	public override void UpdateFrame(int ainmIndex)
	{
		if (mRenderer != null)
		{
			mRenderer.material.SetTextureOffset("_MainTex", offsetArray[ainmIndex]);
		}
	}
}
