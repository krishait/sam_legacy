using System.Collections.Generic;
using UnityEngine;

public class DlgTextureEraser : MonoBehaviour
{
	public enum EraserEvent
	{
		TextureLoaded = 0,
		ClearFinish = 1,
		ClearBegin = 2
	}

	public delegate void EraserEventDelegate(EraserEvent eraserEvent);

	public UITexture texture;

	public UIWidget eventWidget;

	public int brushHalfScale = 8;

	public string texturePath;

	public string brushPath;

	public bool eraseOnTouchDown;

	public float finishPercent = 0.2f;

	public bool clearWhenFinish;

	private Texture2D mBrush;

	private Texture2D mTexAlpha;

	private bool mIsErasing;

	private EraserEventDelegate mEventCallback;

	private bool mHasInvokeFinishCallback;

	private bool mHasInvokeBeginCallback;

	private int mEventMinX;

	private int mEventMinY;

	private int mEventMaxX;

	private int mEventMaxY;

	private int mEventPixelTotalCount;

	private bool mIsEnable = true;

	private bool mIsMouseErasing;

	private Vector2 mLastMousePos = Vector2.zero;

	private Vector2 lastPixelPos = Vector2.zero;

	private List<Vector2> posList = new List<Vector2>();

	private void Start()
	{
		if (texture == null)
		{
			texture = GetComponent<UITexture>();
		}
		if (texture != null)
		{
			mTexAlpha = new Texture2D(texture.width, texture.height, TextureFormat.Alpha8, false);
			if (eventWidget == null)
			{
				eventWidget = texture;
			}
			Vector2 vector = ConvertWorldToPixel(eventWidget.worldCorners[0]);
			Vector2 vector2 = ConvertWorldToPixel(eventWidget.worldCorners[2]);
			mEventMinX = (int)vector.x;
			mEventMinY = (int)vector.y;
			mEventMaxX = (int)vector2.x;
			mEventMaxY = (int)vector2.y;
			mEventPixelTotalCount = (mEventMaxX - mEventMinX) * (mEventMaxY - mEventMinY);
			Reset();
			UEGlobal.GetUIAsset(texturePath, OnTextureLoaded);
			UEGlobal.GetUIAsset(brushPath, OnBrushTextureLoaded);
		}
		else
		{
			Debug.LogError("UIEraserTexture Error, texture is null !");
		}
	}

	public void SetEnable(bool isEnabel)
	{
		mIsEnable = isEnabel;
		if (!mIsEnable)
		{
			StopErasing();
		}
	}

	private void StopErasing()
	{
		mIsErasing = false;
		StopMouseErasing();
	}

	private void StopMouseErasing()
	{
		mIsMouseErasing = false;
		mLastMousePos = Vector2.zero;
		if (!mIsErasing)
		{
			lastPixelPos = Vector2.zero;
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		if (obj != null && texture != null && texture.material != null)
		{
			texture.mainTexture = obj as Texture;
			if (mEventCallback != null)
			{
				mEventCallback(EraserEvent.TextureLoaded);
			}
		}
	}

	private void OnBrushTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			mBrush = obj as Texture2D;
		}
	}

	private void OnEnable()
	{
		if (EasyTouch.instance != null)
		{
			EasyTouch.instance.enable2FingersGesture = false;
		}
		if (eraseOnTouchDown)
		{
			EasyTouch.On_TouchStart += On_EraseStart;
			EasyTouch.On_TouchUp += On_EraseEnd;
			EasyTouch.On_TouchDown += OnErase;
			return;
		}
		EasyTouch.On_SwipeStart += On_EraseStart;
		EasyTouch.On_SwipeEnd += On_EraseEnd;
		EasyTouch.On_Swipe += OnErase;
		EasyTouch.On_DragStart += On_EraseStart;
		EasyTouch.On_DragEnd += On_EraseEnd;
		EasyTouch.On_Drag += OnErase;
	}

	private void OnDisable()
	{
		StopErasing();
		if (EasyTouch.instance != null)
		{
			EasyTouch.instance.enable2FingersGesture = true;
		}
		if (eraseOnTouchDown)
		{
			EasyTouch.On_TouchStart -= On_EraseStart;
			EasyTouch.On_TouchUp -= On_EraseEnd;
			EasyTouch.On_TouchDown -= OnErase;
			return;
		}
		EasyTouch.On_SwipeStart -= On_EraseStart;
		EasyTouch.On_SwipeEnd -= On_EraseEnd;
		EasyTouch.On_Swipe -= OnErase;
		EasyTouch.On_DragStart -= On_EraseStart;
		EasyTouch.On_DragEnd -= On_EraseEnd;
		EasyTouch.On_Drag -= OnErase;
	}

	private void On_EraseStart(Gesture gesture)
	{
		if (mIsEnable)
		{
			mIsErasing = true;
		}
	}

	private void On_EraseEnd(Gesture gesture)
	{
		if (mIsEnable)
		{
			mIsErasing = false;
		}
		lastPixelPos = Vector2.zero;
	}

	private void OnErase(Gesture gesture)
	{
		if (mIsEnable)
		{
			DrawTouchPosition(gesture.position);
		}
	}

	private void Update()
	{
		if (mIsErasing)
		{
			DrawTouchPosition(EasyTouch.GetFingerPosition(0));
		}
		UpdateMouseErase();
	}

	private void UpdateMouseErase()
	{
		if (!mIsEnable || Input.touchCount > 0 || Cursor.lockState != CursorLockMode.None)
		{
			if (mIsMouseErasing)
			{
				StopMouseErasing();
			}
			return;
		}
		if (Input.GetMouseButtonDown(0) && !IsBlockedByTopUI())
		{
			mIsMouseErasing = true;
			lastPixelPos = Vector2.zero;
			Vector2 mousePos = Input.mousePosition;
			mLastMousePos = mousePos;
			DrawTouchPosition(mousePos);
			return;
		}
		if (mIsMouseErasing)
		{
			if (Input.GetMouseButtonUp(0) || !Input.GetMouseButton(0))
			{
				StopMouseErasing();
				return;
			}
			Vector2 mousePos = Input.mousePosition;
			if (mousePos != mLastMousePos)
			{
				mLastMousePos = mousePos;
				DrawTouchPosition(mousePos);
			}
		}
	}

	private bool IsBlockedByTopUI()
	{
		GameObject hovered = UICamera.hoveredObject;
		if (hovered == null || texture == null)
		{
			return false;
		}
		if (hovered == gameObject || (eventWidget != null && hovered == eventWidget.gameObject))
		{
			return false;
		}
		UIPanel myPanel = texture.panel;
		UIPanel hitPanel = UIPanel.Find(hovered.transform, false);
		if (hitPanel != null && myPanel != null && hitPanel != myPanel)
		{
			return hitPanel.depth > myPanel.depth;
		}
		UIWidget hitWidget = hovered.GetComponent<UIWidget>();
		if (hitWidget != null)
		{
			return hitWidget.depth > texture.depth;
		}
		return false;
	}

	private Vector2 ConvertScreenToPixel(Vector3 screenPos)
	{
		Vector3 worldPos = UEUITools.GetWorldPos(screenPos);
		return ConvertWorldToPixel(worldPos);
	}

	private Vector2 ConvertWorldToPixel(Vector3 worldPos)
	{
		if (texture != null)
		{
			Vector3 vector = texture.transform.InverseTransformPoint(worldPos);
			return vector - texture.localCorners[0];
		}
		return Vector2.zero;
	}

	private void DrawTouchPosition(Vector2 touchPos)
	{
		if (!mIsEnable || !(mTexAlpha != null))
		{
			return;
		}
		Vector2 vector = ConvertScreenToPixel(touchPos);
		if (lastPixelPos == Vector2.zero)
		{
			HandleTouchPosition(vector);
			return;
		}
		float num = Vector2.Distance(vector, lastPixelPos);
		float num2 = brushHalfScale;
		if (num > num2)
		{
			posList.Clear();
			int num3 = 0;
			float num4 = num / num2;
			int num5 = Mathf.FloorToInt(num4);
			Vector2 vector2 = (vector - lastPixelPos) / num * num2;
			if (num4 > (float)num5)
			{
				num3 = num5;
			}
			else if (num4 == (float)num5)
			{
				num3 = num5 - 1;
			}
			posList.Add(lastPixelPos);
			for (int i = 0; i < num3; i++)
			{
				posList.Add(lastPixelPos + vector2 * (i + 1));
			}
			posList.Add(vector);
			for (int j = 0; j < posList.Count; j++)
			{
				HandleTouchPosition(posList[j]);
			}
		}
		else
		{
			HandleTouchPosition(vector);
		}
	}

	private void HandleTouchPosition(Vector2 pixelPos)
	{
		bool flag = false;
		for (int i = (int)pixelPos.x - brushHalfScale; i < (int)pixelPos.x + brushHalfScale; i++)
		{
			for (int j = (int)pixelPos.y - brushHalfScale; j < (int)pixelPos.y + brushHalfScale; j++)
			{
				if (i >= 0 && i <= mTexAlpha.width && j >= 0 && j <= mTexAlpha.height)
				{
					Color pixel = mTexAlpha.GetPixel(i, j);
					pixel.a *= GetBrushAlpha(i - (int)pixelPos.x + brushHalfScale, j - (int)pixelPos.y + brushHalfScale);
					mTexAlpha.SetPixel(i, j, pixel);
					if (!flag)
					{
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			Refresh();
			TryFinishCallback();
			TryBeginCallback();
			lastPixelPos = pixelPos;
		}
		else
		{
			lastPixelPos = Vector2.zero;
		}
	}

	private float GetBrushAlpha(int x, int y)
	{
		if (mBrush != null)
		{
			int x2 = (int)((float)mBrush.width / (float)(brushHalfScale * 2) * (float)x);
			int y2 = (int)((float)mBrush.height / (float)(brushHalfScale * 2) * (float)y);
			return 1f - mBrush.GetPixel(x2, y2).a;
		}
		return 0f;
	}

	public void Reset()
	{
		if (!(mTexAlpha != null))
		{
			return;
		}
		for (int i = 0; i < mTexAlpha.width; i++)
		{
			for (int j = 0; j < mTexAlpha.height; j++)
			{
				Color pixel = mTexAlpha.GetPixel(i, j);
				pixel.a = 1f;
				mTexAlpha.SetPixel(i, j, pixel);
			}
		}
		Refresh();
		StopErasing();
		mHasInvokeFinishCallback = false;
		mHasInvokeBeginCallback = false;
	}

	public void Clear()
	{
		if (!(mTexAlpha != null))
		{
			return;
		}
		for (int i = 0; i < mTexAlpha.width; i++)
		{
			for (int j = 0; j < mTexAlpha.height; j++)
			{
				Color pixel = mTexAlpha.GetPixel(i, j);
				pixel.a = 0f;
				mTexAlpha.SetPixel(i, j, pixel);
			}
		}
		Refresh();
		TryFinishCallback();
	}

	private void Refresh()
	{
		if (mTexAlpha != null && texture != null && texture.material != null)
		{
			mTexAlpha.Apply();
			texture.material.SetTexture("_AlphaTex", mTexAlpha);
		}
	}

	public void Init(EraserEventDelegate clearCallback)
	{
		mEventCallback = clearCallback;
	}

	private void TryFinishCallback()
	{
		if (mHasInvokeFinishCallback)
		{
			return;
		}
		float clearPercent = GetClearPercent();
		if (clearPercent >= finishPercent)
		{
			if (mEventCallback != null)
			{
				mEventCallback(EraserEvent.ClearFinish);
			}
			mHasInvokeFinishCallback = true;
			if (clearWhenFinish)
			{
				Clear();
			}
		}
	}

	private void TryBeginCallback()
	{
		if (!mHasInvokeBeginCallback)
		{
			if (mEventCallback != null)
			{
				mEventCallback(EraserEvent.ClearBegin);
			}
			mHasInvokeBeginCallback = true;
		}
	}

	private float GetClearPercent()
	{
		if (mTexAlpha != null)
		{
			int num = 0;
			for (int i = 0; i < mTexAlpha.width; i++)
			{
				for (int j = 0; j < mTexAlpha.height; j++)
				{
					if (IsInEventArea(i, j) && mTexAlpha.GetPixel(i, j).a == 0f)
					{
						num++;
					}
				}
			}
			return (float)num / (float)mEventPixelTotalCount;
		}
		return 0f;
	}

	private bool IsInEventArea(int x, int y)
	{
		return x >= mEventMinX && x <= mEventMaxX && y >= mEventMinY && y <= mEventMaxY;
	}

	private void OnDestory()
	{
		if (mTexAlpha != null)
		{
			UEMonoTools.Destroy(mTexAlpha);
			mTexAlpha = null;
		}
		if (mBrush != null)
		{
			UEMonoTools.Destroy(mBrush);
			mBrush = null;
		}
		UEUITools.ReleaseAsset(texturePath, OnTextureLoaded);
		UEUITools.ReleaseAsset(brushPath, OnBrushTextureLoaded);
		posList.Clear();
		posList = null;
	}

	public bool HasInvokeFinishCallback()
	{
		return mHasInvokeFinishCallback;
	}
}
