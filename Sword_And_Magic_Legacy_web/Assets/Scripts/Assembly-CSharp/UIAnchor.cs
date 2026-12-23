using System;
using UEPlatform;
using UnityEngine;

[AddComponentMenu("NGUI/UI/Anchor")]
[ExecuteInEditMode]
public class UIAnchor : MonoBehaviour
{
	public enum Side
	{
		BottomLeft = 0,
		Left = 1,
		TopLeft = 2,
		Top = 3,
		TopRight = 4,
		Right = 5,
		BottomRight = 6,
		Bottom = 7,
		Center = 8
	}

	public enum AdaptType
	{
		Screen = 0,
		SafeArea = 1,
		Flexible = 2
	}

	public Camera uiCamera;

	public GameObject container;

	public Side side = Side.Center;

	public bool runOnlyOnce = true;

	public Vector2 relativeOffset = Vector2.zero;

	public Vector2 pixelOffset = Vector2.zero;

	public AdaptType Adapt_Type = AdaptType.Flexible;

	[SerializeField]
	[HideInInspector]
	private UIWidget widgetContainer;

	private Transform mTrans;

	private Animation mAnim;

	private Rect mRect = default(Rect);

	private UIRoot mRoot;

	private bool mStarted;

	private Action mOnAnchorUpdated;

	private bool mIsUpdateAnchor = true;

	private bool mPendingResize;

	private void Awake()
	{
		mTrans = base.transform;
		mAnim = GetComponent<Animation>();
		UICamera.onScreenResize = (UICamera.OnScreenResize)Delegate.Combine(UICamera.onScreenResize, new UICamera.OnScreenResize(ScreenSizeChanged));
	}

	private void OnEnable()
	{
		if (mTrans == null)
		{
			mTrans = base.transform;
		}
		if (mAnim == null)
		{
			mAnim = GetComponent<Animation>();
		}
		if (mPendingResize && mStarted)
		{
			ForceUpdate();
		}
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		UICamera.onScreenResize = (UICamera.OnScreenResize)Delegate.Remove(UICamera.onScreenResize, new UICamera.OnScreenResize(ScreenSizeChanged));
		mOnAnchorUpdated = null;
	}

	private void ScreenSizeChanged()
	{
		if (mStarted && runOnlyOnce)
		{
			ForceUpdate();
		}
	}

	public void ForceUpdate()
	{
		if (!mStarted)
		{
			return;
		}
		if (!base.gameObject.activeInHierarchy)
		{
			mPendingResize = true;
			return;
		}
		mPendingResize = false;
		if (mTrans == null)
		{
			mTrans = base.transform;
		}
		if (mRoot == null)
		{
			mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
		}
		if (uiCamera == null)
		{
			uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		if (mIsUpdateAnchor)
		{
			Update();
		}
		else
		{
			mPendingResize = true;
		}
	}

	private void Start()
	{
		mStarted = true;
		if (container == null && widgetContainer != null)
		{
			container = widgetContainer.gameObject;
			widgetContainer = null;
		}
		mRoot = NGUITools.FindInParents<UIRoot>(base.gameObject);
		if (uiCamera == null)
		{
			uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		Update();
	}

	public void Update()
	{
		if (!mStarted || !mIsUpdateAnchor || (mAnim != null && mAnim.enabled && mAnim.isPlaying) || mTrans == null)
		{
			return;
		}
		bool flag = IsUseSafeArea();
		bool flag2 = false;
		UIWidget uIWidget = ((!(container == null)) ? container.GetComponent<UIWidget>() : null);
		UIPanel uIPanel = ((!(container == null) || !(uIWidget == null)) ? container.GetComponent<UIPanel>() : null);
		if (flag && uIWidget != null)
		{
			Bounds bounds = uIWidget.CalculateBounds(container.transform.parent);
			mRect.x = bounds.min.x;
			mRect.y = bounds.min.y;
			mRect.width = bounds.size.x;
			mRect.height = bounds.size.y;
		}
		else if (flag && uIPanel != null)
		{
			if (uIPanel.clipping == UIDrawCall.Clipping.None)
			{
				float num = ((!(mRoot != null)) ? 0.5f : ((float)mRoot.activeHeight / (float)Screen.height * 0.5f));
				mRect.xMin = (float)(-Screen.width) * num;
				mRect.yMin = (float)(-Screen.height) * num;
				mRect.xMax = 0f - mRect.xMin;
				mRect.yMax = 0f - mRect.yMin;
			}
			else
			{
				Vector4 finalClipRegion = uIPanel.finalClipRegion;
				mRect.x = finalClipRegion.x - finalClipRegion.z * 0.5f;
				mRect.y = finalClipRegion.y - finalClipRegion.w * 0.5f;
				mRect.width = finalClipRegion.z;
				mRect.height = finalClipRegion.w;
			}
		}
		else if (flag && container != null)
		{
			Transform parent = container.transform.parent;
			Bounds bounds2 = ((!(parent != null)) ? NGUIMath.CalculateRelativeWidgetBounds(container.transform) : NGUIMath.CalculateRelativeWidgetBounds(parent, container.transform));
			mRect.x = bounds2.min.x;
			mRect.y = bounds2.min.y;
			mRect.width = bounds2.size.x;
			mRect.height = bounds2.size.y;
		}
		else
		{
			if (!(uiCamera != null))
			{
				return;
			}
			flag2 = true;
			mRect = uiCamera.pixelRect;
		}
		float x = (mRect.xMin + mRect.xMax) * 0.5f;
		float y = (mRect.yMin + mRect.yMax) * 0.5f;
		Vector3 vector = new Vector3(x, y, 0f);
		if (side != Side.Center)
		{
			if (side == Side.Right || side == Side.TopRight || side == Side.BottomRight)
			{
				vector.x = mRect.xMax;
			}
			else if (side == Side.Top || side == Side.Center || side == Side.Bottom)
			{
				vector.x = x;
			}
			else
			{
				vector.x = mRect.xMin;
			}
			if (side == Side.Top || side == Side.TopRight || side == Side.TopLeft)
			{
				vector.y = mRect.yMax;
			}
			else if (side == Side.Left || side == Side.Center || side == Side.Right)
			{
				vector.y = y;
			}
			else
			{
				vector.y = mRect.yMin;
			}
		}
		float width = mRect.width;
		float height = mRect.height;
		vector.x += pixelOffset.x + relativeOffset.x * width;
		vector.y += pixelOffset.y + relativeOffset.y * height;
		if (flag2)
		{
			if (uiCamera.orthographic)
			{
				vector.x = Mathf.Round(vector.x);
				vector.y = Mathf.Round(vector.y);
			}
			vector.z = uiCamera.WorldToScreenPoint(mTrans.position).z;
			vector = uiCamera.ScreenToWorldPoint(vector);
		}
		else
		{
			vector.x = Mathf.Round(vector.x);
			vector.y = Mathf.Round(vector.y);
			if (uIPanel != null)
			{
				vector = uIPanel.cachedTransform.TransformPoint(vector);
			}
			else if (container != null)
			{
				Transform parent2 = container.transform.parent;
				if (parent2 != null)
				{
					vector = parent2.TransformPoint(vector);
				}
			}
			vector.z = mTrans.position.z;
		}
		if (flag2 && uiCamera.orthographic && mTrans.parent != null)
		{
			vector = mTrans.parent.InverseTransformPoint(vector);
			vector.x = Mathf.RoundToInt(vector.x);
			vector.y = Mathf.RoundToInt(vector.y);
			if (mTrans.localPosition != vector)
			{
				mTrans.localPosition = vector;
			}
		}
		else if (mTrans.position != vector)
		{
			mTrans.position = vector;
		}
		if (runOnlyOnce && Application.isPlaying)
		{
			base.enabled = false;
		}
		if (mOnAnchorUpdated != null)
		{
			mOnAnchorUpdated();
		}
	}

	private bool IsUseSafeArea()
	{
		if (Adapt_Type == AdaptType.Screen)
		{
			return false;
		}
		if (Adapt_Type == AdaptType.SafeArea)
		{
			return true;
		}
		if (Adapt_Type == AdaptType.Flexible)
		{
			// Notch offset "both sides": left and right anchored elements are both kept out of the cutout area.
			if (SamClientSettings.NotchMode == SamClientSettings.NOTCH_BOTH)
			{
				return side == Side.Left || side == Side.BottomLeft || side == Side.TopLeft || side == Side.Right || side == Side.BottomRight || side == Side.TopRight;
			}
			if (UEPlatformUtil.GetDeviceOrientation())
			{
				return side == Side.Left || side == Side.BottomLeft || side == Side.TopLeft;
			}
			return side == Side.Right || side == Side.BottomRight || side == Side.TopRight;
		}
		return false;
	}

	public void SetOnUpdatedCallback(Action onAnchorUpdated)
	{
		mOnAnchorUpdated = onAnchorUpdated;
	}

	public void SetUpdateAnchor(bool isUpdate)
	{
		mIsUpdateAnchor = isUpdate;
		if (isUpdate && mPendingResize && mStarted && base.gameObject.activeInHierarchy)
		{
			ForceUpdate();
		}
	}

	private void OnDestory()
	{
		mOnAnchorUpdated = null;
	}
}
