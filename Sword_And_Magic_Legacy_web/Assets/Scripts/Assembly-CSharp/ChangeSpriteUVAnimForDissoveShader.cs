using UnityEngine;

public class ChangeSpriteUVAnimForDissoveShader : SpriteFrameAnimationBase
{
	public int countX = 4;

	public int countY = 2;

	private Vector2[] offsetArray;

	private Renderer mRender;

	private void Start()
	{
		mRender = GetComponent<Renderer>();
		mRender.sharedMaterial.SetTextureScale("_dissoveTex", new Vector2(1f / (float)countX, 1f / (float)countY));
		offsetArray = new Vector2[countX * countY];
		for (int i = 0; i < offsetArray.Length; i++)
		{
			float x = (float)i % (float)countX * 1f / (float)countX;
			float y = 1f - (float)(i / countX + 1) / (float)countY;
			offsetArray[i] = new Vector2(x, y);
		}
		Init(offsetArray.Length);
	}

	public override void UpdateFrame(int ainmIndex)
	{
		mRender.sharedMaterial.SetTextureOffset("_dissoveTex", offsetArray[ainmIndex]);
	}
}
