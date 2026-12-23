using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace UEPlatform
{
	/// <summary>
	/// Bridges NGUI UIInput widgets to native browser DOM inputs on touch/mobile WebGL devices
	/// so tapping any field opens the OS virtual keyboard and keeps text synced.
	/// </summary>
	public class SamWebKeyboardBridge : MonoBehaviour
	{
#if UNITY_WEBGL && !UNITY_EDITOR
		[DllImport("__Internal")]
		private static extern int SamWebKB_IsTouchDevice();

		[DllImport("__Internal")]
		private static extern void SamWebKB_SyncField(int id, float x, float y, float w, float h, string value, string placeholder, int isPassword, int maxLen, int multiline);

		[DllImport("__Internal")]
		private static extern void SamWebKB_RemoveField(int id);

		[DllImport("__Internal")]
		private static extern void SamWebKB_Open(int id, string value, string placeholder, int isPassword, int maxLen, int multiline);

		[DllImport("__Internal")]
		private static extern void SamWebKB_Close(int id);
#endif

		private struct FieldCache
		{
			public float x;
			public float y;
			public float w;
			public float h;
			public string value;
			public string placeholder;
			public bool isPassword;
			public int maxLen;
			public bool multiline;
		}

		private static SamWebKeyboardBridge sInstance;
		private static readonly Dictionary<int, UIInput> sInputs = new Dictionary<int, UIInput>();
		private static readonly Dictionary<UIInput, int> sIds = new Dictionary<UIInput, int>();
		private static readonly Dictionary<int, FieldCache> sSynced = new Dictionary<int, FieldCache>();
		private static readonly List<int> sRemoveKeys = new List<int>();
		private static readonly List<int> sIterKeys = new List<int>();
		private static int sNextId = 1;
		private static int sWebEditingId;
		private static float sNextSyncTime;
		private static bool sTouchChecked;
		private static bool sIsTouch;
		private int mLastScreenW = -1;
		private int mLastScreenH = -1;

		private static int GetOrAssignFieldId(UIInput input)
		{
			if (input == null) return 0;
			int id;
			if (!sIds.TryGetValue(input, out id))
			{
				id = sNextId++;
				sIds[input] = id;
			}
			return id;
		}

		private static int TryGetFieldId(UIInput input)
		{
			if (input == null) return 0;
			int id;
			return sIds.TryGetValue(input, out id) ? id : 0;
		}

		public static bool IsTouchDevice()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (!sTouchChecked)
			{
				sTouchChecked = true;
				try
				{
					sIsTouch = SamWebKB_IsTouchDevice() != 0 || Application.isMobilePlatform;
				}
				catch
				{
					sIsTouch = Application.isMobilePlatform;
				}
			}
			return sIsTouch;
#else
			return false;
#endif
		}

		public static bool IsWebEditing(UIInput input)
		{
			int id = TryGetFieldId(input);
			return id != 0 && sWebEditingId == id;
		}

		private static void EnsureInstance()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (sInstance != null || !Application.isPlaying)
			{
				return;
			}
			GameObject go = GameObject.Find("SamWebKeyboardBridge");
			if (go == null)
			{
				go = new GameObject("SamWebKeyboardBridge");
				DontDestroyOnLoad(go);
			}
			sInstance = go.GetComponent<SamWebKeyboardBridge>();
			if (sInstance == null)
			{
				sInstance = go.AddComponent<SamWebKeyboardBridge>();
			}
#endif
		}

		public static void Register(UIInput input)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (input == null || !IsTouchDevice())
			{
				return;
			}
			EnsureInstance();
			int id = GetOrAssignFieldId(input);
			sInputs[id] = input;
			sNextSyncTime = 0f;
#endif
		}

		public static void Unregister(UIInput input)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (input == null)
			{
				return;
			}
			int id = TryGetFieldId(input);
			if (id == 0)
			{
				return;
			}
			sInputs.Remove(id);
			if (sSynced.Remove(id))
			{
				try { SamWebKB_RemoveField(id); } catch { }
			}
			if (sWebEditingId == id)
			{
				sWebEditingId = 0;
				SetWebCaptureKeyboard(true);
				try { SamWebKB_Close(id); } catch { }
			}
#endif
		}

		public static void OpenForInput(UIInput input)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (input == null || !IsTouchDevice())
			{
				return;
			}
			EnsureInstance();
			int id = GetOrAssignFieldId(input);
			sInputs[id] = input;
			if (sWebEditingId == id)
			{
				return;
			}
			sWebEditingId = id;
			SetWebCaptureKeyboard(false);
			string val = input.value ?? string.Empty;
			string ph = input.defaultText ?? string.Empty;
			int isPwd = input.inputType == UIInput.InputType.Password ? 1 : 0;
			int multiline = (input.label != null && input.label.multiLine) ? 1 : 0;
			try
			{
				SamWebKB_Open(id, val, ph, isPwd, input.characterLimit, multiline);
			}
			catch { }
#endif
		}

		public static void NotifyDeselected(UIInput input)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			if (input == null)
			{
				return;
			}
			int id = TryGetFieldId(input);
			if (id != 0 && sWebEditingId == id)
			{
				sWebEditingId = 0;
				SetWebCaptureKeyboard(true);
				try { SamWebKB_Close(id); } catch { }
			}
#endif
		}

		private static void SetWebCaptureKeyboard(bool capture)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			try
			{
				WebGLInput.captureAllKeyboardInput = capture;
			}
			catch { }
#endif
		}

		public void OnWebFieldFocus(string idStr)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			int id;
			if (!int.TryParse(idStr, out id))
			{
				return;
			}
			sWebEditingId = id;
			SetWebCaptureKeyboard(false);
			UIInput input;
			if (sInputs.TryGetValue(id, out input) && input != null && input.enabled && input.gameObject.activeInHierarchy)
			{
				input.isSelected = true;
			}
#endif
		}

		public void OnWebFieldInput(string payload)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			int id;
			string val;
			if (!ParsePayload(payload, out id, out val))
			{
				return;
			}
			UIInput input;
			if (sInputs.TryGetValue(id, out input) && input != null)
			{
				input.Set(val, true);
			}
#endif
		}

		public void OnWebFieldSubmit(string payload)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			int id;
			string val;
			if (!ParsePayload(payload, out id, out val))
			{
				SetWebCaptureKeyboard(true);
				sWebEditingId = 0;
				return;
			}
			UIInput input;
			if (sInputs.TryGetValue(id, out input) && input != null)
			{
				input.Set(val, true);
				input.Submit();
				sWebEditingId = 0;
				input.isSelected = false;
			}
			else
			{
				sWebEditingId = 0;
			}
			SetWebCaptureKeyboard(true);
#endif
		}

		public void OnWebFieldBlur(string idStr)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			int id;
			if (int.TryParse(idStr, out id))
			{
				if (sWebEditingId == id)
				{
					sWebEditingId = 0;
				}
				UIInput input;
				if (sInputs.TryGetValue(id, out input) && input != null && input.isSelected)
				{
					input.isSelected = false;
				}
			}
			else
			{
				sWebEditingId = 0;
			}
			SetWebCaptureKeyboard(true);
#endif
		}

		private static bool ParsePayload(string payload, out int id, out string val)
		{
			id = 0;
			val = string.Empty;
			if (string.IsNullOrEmpty(payload))
			{
				return false;
			}
			int sep = payload.IndexOf('\n');
			if (sep <= 0)
			{
				return false;
			}
			if (!int.TryParse(payload.Substring(0, sep), out id))
			{
				return false;
			}
			val = sep + 1 < payload.Length ? payload.Substring(sep + 1) : string.Empty;
			return true;
		}

#if UNITY_WEBGL && !UNITY_EDITOR
		private void LateUpdate()
		{
			if (!IsTouchDevice())
			{
				return;
			}
			bool sizeChanged = Screen.width != mLastScreenW || Screen.height != mLastScreenH;
			if (sizeChanged)
			{
				mLastScreenW = Screen.width;
				mLastScreenH = Screen.height;
				sSynced.Clear();
				sNextSyncTime = 0f;
			}
			else if (Time.unscaledTime < sNextSyncTime)
			{
				return;
			}
			sNextSyncTime = Time.unscaledTime + 0.08f;

			sIterKeys.Clear();
			foreach (int k in sInputs.Keys)
			{
				sIterKeys.Add(k);
			}

			sRemoveKeys.Clear();
			for (int i = 0; i < sIterKeys.Count; i++)
			{
				int id = sIterKeys[i];
				UIInput input;
				if (!sInputs.TryGetValue(id, out input) || input == null)
				{
					sRemoveKeys.Add(id);
					continue;
				}

				float x, y, w, h;
				if (!TryGetScreenRect(input, out x, out y, out w, out h))
				{
					if (sSynced.Remove(id))
					{
						try { SamWebKB_RemoveField(id); } catch { }
					}
					continue;
				}

				string val = input.value ?? string.Empty;
				string ph = input.defaultText ?? string.Empty;
				bool isPwd = input.inputType == UIInput.InputType.Password;
				int maxLen = input.characterLimit;
				bool multiline = input.label != null && input.label.multiLine;

				FieldCache prev;
				bool same = sSynced.TryGetValue(id, out prev)
					&& Mathf.Abs(prev.x - x) < 0.002f
					&& Mathf.Abs(prev.y - y) < 0.002f
					&& Mathf.Abs(prev.w - w) < 0.002f
					&& Mathf.Abs(prev.h - h) < 0.002f
					&& prev.value == val
					&& prev.placeholder == ph
					&& prev.isPassword == isPwd
					&& prev.maxLen == maxLen
					&& prev.multiline == multiline;

				if (!same)
				{
					sSynced[id] = new FieldCache
					{
						x = x,
						y = y,
						w = w,
						h = h,
						value = val,
						placeholder = ph,
						isPassword = isPwd,
						maxLen = maxLen,
						multiline = multiline
					};
					try
					{
						SamWebKB_SyncField(id, x, y, w, h, val, ph, isPwd ? 1 : 0, maxLen, multiline ? 1 : 0);
					}
					catch { }
				}
			}

			for (int i = 0; i < sRemoveKeys.Count; i++)
			{
				int id = sRemoveKeys[i];
				sInputs.Remove(id);
				if (sSynced.Remove(id))
				{
					try { SamWebKB_RemoveField(id); } catch { }
				}
			}
		}

		private static bool TryGetScreenRect(UIInput input, out float x, out float y, out float w, out float h)
		{
			x = y = w = h = 0f;
			if (!input.enabled || !input.gameObject.activeInHierarchy || input.label == null || input.label.finalAlpha < 0.05f)
			{
				return false;
			}
			Collider col = input.GetComponent<Collider>();
			Collider2D col2d = col == null ? input.GetComponent<Collider2D>() : null;
			if ((col == null && col2d == null) || (col != null && !col.enabled) || (col2d != null && !col2d.enabled))
			{
				return false;
			}
			Camera cam = NGUITools.FindCameraForLayer(input.gameObject.layer);
			if (cam == null || Screen.width <= 0 || Screen.height <= 0)
			{
				return false;
			}

			float minX = 2f, maxX = -1f, minY = 2f, maxY = -1f;
			Vector3[] corners = input.label.worldCorners;
			for (int i = 0; i < 4; i++)
			{
				Vector3 vp = cam.WorldToViewportPoint(corners[i]);
				if (vp.x < minX) minX = vp.x;
				if (vp.x > maxX) maxX = vp.x;
				if (vp.y < minY) minY = vp.y;
				if (vp.y > maxY) maxY = vp.y;
			}
			Bounds b = col != null ? col.bounds : col2d.bounds;
			Vector3 bMin = cam.WorldToViewportPoint(b.min);
			Vector3 bMax = cam.WorldToViewportPoint(b.max);
			minX = Mathf.Min(minX, Mathf.Min(bMin.x, bMax.x));
			maxX = Mathf.Max(maxX, Mathf.Max(bMin.x, bMax.x));
			minY = Mathf.Min(minY, Mathf.Min(bMin.y, bMax.y));
			maxY = Mathf.Max(maxY, Mathf.Max(bMin.y, bMax.y));

			float cx = Mathf.Clamp01((minX + maxX) * 0.5f);
			float cy = Mathf.Clamp01((minY + maxY) * 0.5f);
			minX = Mathf.Clamp01(minX);
			maxX = Mathf.Clamp01(maxX);
			minY = Mathf.Clamp01(minY);
			maxY = Mathf.Clamp01(maxY);

			x = minX;
			y = 1f - maxY;
			w = maxX - minX;
			h = maxY - minY;
			if (w < 0.01f || h < 0.01f)
			{
				return false;
			}

			// Skip fields occluded by popups/panels (like notice or confirm dialogs).
			RaycastHit prevHit = UICamera.lastHit;
			Vector3 screenPt = new Vector3(cx * Screen.width, cy * Screen.height, 0f);
			bool hit = UICamera.Raycast(screenPt);
			Collider hitCol = hit ? UICamera.lastHit.collider : null;
			UICamera.lastHit = prevHit;
			if (hitCol == null)
			{
				return false;
			}
			GameObject hitGo = hitCol.gameObject;
			return hitGo == input.gameObject || hitCol.transform.IsChildOf(input.transform) || input.transform.IsChildOf(hitCol.transform);
		}
#endif
	}
}
