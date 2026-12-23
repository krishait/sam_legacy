using UnityEngine;

public class DlgHintCover : DlgPanel
{
	public enum TexType
	{
		NO = 0,
		CUBE = 1,
		CIRCLE = 2,
		COUNT = 3
	}

	public GameObject _load;

	public GameObject[] _BoxGrid;

	public UITexture _cover;

	private const string cubeTexLoc = "Texture&TexForShader&fang";

	private const string circleTexLoc = "Texture&TexForShader&yuan";

	private const string backgroudTexLoc = "Interface&Atlas&Textures&Texture_Misc&common_blackbg";

	private static Texture cubeTexture;

	private static Texture circleTexture;

	private static Texture backgroudTexture;

	private const float delte = 1f;

	public override void OnInit()
	{
		base.OnInit();
		if (!(_cover == null) && !(_load == null) && _BoxGrid != null)
		{
			_cover.material = new Material(_cover.shader);
		}
	}

	public static void ResLoading()
	{
		UEUITools.GetAsset("Texture&TexForShader&fang", GetCubeTex);
		UEUITools.GetAsset("Texture&TexForShader&yuan", GetCircleTex);
		UEUITools.GetAsset("Interface&Atlas&Textures&Texture_Misc&common_blackbg", GetBackGroudTex);
	}

	public static void GetCubeTex(string str, object obj)
	{
		if (obj != null)
		{
			cubeTexture = (Texture)obj;
		}
	}

	public static void GetCircleTex(string str, object obj)
	{
		if (obj != null)
		{
			circleTexture = (Texture)obj;
		}
	}

	public static void GetBackGroudTex(string str, object obj)
	{
		if (obj != null)
		{
			backgroudTexture = (Texture)obj;
		}
	}

	public void ShowHintALL(int type = 999)
	{
		if (!(_cover == null) && !(_cover.material == null) && !(_load == null) && _BoxGrid != null)
		{
			Show();
			_cover.active = true;
			if (_cover.material.GetTexture("_MainTex") == null && backgroudTexture != null)
			{
				_cover.material.SetTexture("_MainTex", backgroudTexture);
			}
			if (type == 0)
			{
				_cover.active = false;
				_cover.material.SetTexture("_MainTex", null);
			}
			if (UIRoot.list != null && UIRoot.list.Count >= 1)
			{
				float pixelSizeAdjustment = UIRoot.list[0].GetPixelSizeAdjustment(Screen.height);
				int num = Mathf.RoundToInt((float)Screen.width * pixelSizeAdjustment);
				int num2 = Mathf.RoundToInt((float)Screen.height * pixelSizeAdjustment);
				_cover.SetDimensions(num, num2);
				_cover.material.SetVector("_rect", new Vector4(0f, 0f, 0f, 0f));
				Material material = _cover.material;
				_cover.material = null;
				_cover.material = material;
				_BoxGrid[3].transform.localPosition = new Vector3(num / 2, num2 / 2, 0f);
				_BoxGrid[3].transform.GetComponent<UIWidget>().width = num * 10;
				_BoxGrid[3].transform.GetComponent<UIWidget>().height = num2 * 10;
			}
		}
	}

	public bool SetHintCover(Vector3 topLeft1, Vector3 bottomRight1, Vector3 topLeft2, Vector3 bottomRight2, int type)
	{
		if (_cover == null || _cover.material == null || _load == null || _BoxGrid == null)
		{
			return false;
		}
		Show();
		_cover.active = true;
		if (_cover.material.GetTexture("_MainTex") == null && backgroudTexture != null)
		{
			_cover.material.SetTexture("_MainTex", backgroudTexture);
		}
		if (type == 0)
		{
			_cover.active = false;
			_cover.material.SetTexture("_MainTex", null);
		}
		switch (type)
		{
		case 1:
			if (cubeTexture != null)
			{
				_cover.material.SetTexture("_MaskTex", cubeTexture);
				break;
			}
			UEUITools.GetAsset("Texture&TexForShader&fang", GetCubeTex);
			return false;
		case 2:
			if (circleTexture != null)
			{
				_cover.material.SetTexture("_MaskTex", circleTexture);
				break;
			}
			UEUITools.GetAsset("Texture&TexForShader&yuan", GetCircleTex);
			return false;
		}
		if (UIRoot.list == null || UIRoot.list.Count < 1)
		{
			return false;
		}
		float pixelSizeAdjustment = UIRoot.list[0].GetPixelSizeAdjustment(Screen.height);
		Vector3 vector = new Vector3(getEven(topLeft1.x, false), getEven(topLeft1.y, true), 0f) * pixelSizeAdjustment;
		Vector3 vector2 = new Vector3(getEven(bottomRight1.x, true), getEven(bottomRight1.y, false), 0f) * pixelSizeAdjustment;
		_load.transform.position = topLeft2;
		Vector3 vector3 = new Vector3(getEven(_load.transform.localPosition.x, true), getEven(_load.transform.localPosition.y, true), 0f);
		_load.transform.position = bottomRight2;
		Vector3 vector4 = new Vector3(getEven(_load.transform.localPosition.x, false), getEven(_load.transform.localPosition.y, false), 0f);
		int num = Mathf.RoundToInt((float)Screen.width * pixelSizeAdjustment);
		int num2 = Mathf.RoundToInt((float)Screen.height * pixelSizeAdjustment);
		_BoxGrid[0].transform.localPosition = new Vector3((vector.x + vector3.x) / 2f, (vector3.y + vector4.y) / 2f, 0f);
		_BoxGrid[0].transform.GetComponent<UIWidget>().width = (int)(vector3.x - vector.x);
		_BoxGrid[0].transform.GetComponent<UIWidget>().height = (int)(vector3.y - vector4.y);
		_BoxGrid[1].transform.localPosition = new Vector3((vector.x + vector2.x) / 2f, (vector.y + vector3.y) / 2f, 0f);
		_BoxGrid[1].transform.GetComponent<UIWidget>().width = num;
		_BoxGrid[1].transform.GetComponent<UIWidget>().height = (int)(vector.y - vector3.y);
		_BoxGrid[2].transform.localPosition = new Vector3((vector2.x + vector4.x) / 2f, (vector3.y + vector4.y) / 2f, 0f);
		_BoxGrid[2].transform.GetComponent<UIWidget>().width = (int)(vector2.x - vector4.x);
		_BoxGrid[2].transform.GetComponent<UIWidget>().height = (int)(vector3.y - vector4.y);
		_BoxGrid[3].transform.localPosition = new Vector3((vector.x + vector2.x) / 2f, (vector4.y + vector2.y) / 2f, 0f);
		_BoxGrid[3].transform.GetComponent<UIWidget>().width = num;
		_BoxGrid[3].transform.GetComponent<UIWidget>().height = (int)(vector4.y - vector2.y);
		_cover.SetDimensions(num, num2);
		_cover.material.SetVector("_rect", new Vector4((vector3.x - vector.x - 1f) / (float)num, (vector4.x - vector.x + 1f) / (float)num, (vector4.y - vector2.y - 1f) / (float)num2, (vector3.y - vector2.y + 1f) / (float)num2));
		Material material = _cover.material;
		_cover.material = null;
		_cover.material = material;
		return true;
	}

	public override void Hide()
	{
		base.Hide();
		_cover.active = false;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		DlgJoystick dialog = UEGlobal.GetUIMan().GetDialog<DlgJoystick>();
		if (dialog != null)
		{
			dialog.SetEnable(false);
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		DlgJoystick dialog = UEGlobal.GetUIMan().GetDialog<DlgJoystick>();
		if (dialog != null)
		{
			dialog.SetEnable(true);
		}
	}

	private int getEven(float num, bool bigger)
	{
		int num2 = (int)num;
		if (num2 % 2 == 0)
		{
			return num2;
		}
		return (!bigger) ? (num2 - 1) : (num2 + 1);
	}
}
