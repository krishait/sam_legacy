using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using HttpProc;
using LitJson;
using UnityEngine;

namespace UEEngine
{
	public static class UESysUtil
	{
		public static bool isDebug;

		private static string key { get; set; }

		public static string CreateGUID()
		{
			return Guid.NewGuid().ToString("N");
		}

		public static void DebugBreak()
		{
			if (isDebug)
			{
				Debug.Break();
			}
		}

		public static void Assert(bool val, string msg)
		{
			if (isDebug && !val)
			{
				Debug.Log("assert failed:\n" + msg);
				Debug.Break();
			}
		}

		public static int MilliSecToFps(long time)
		{
			return 1000 / (int)time;
		}

		public static long FpsToMilliSec(int fps)
		{
			return 1000 / fps;
		}

		public static long TickToMilliSec(long tick)
		{
			return tick / 10000;
		}

		public static long MilliSecToTick(long time)
		{
			return time * 10 * 1000;
		}

		public static float MilliSecToSec(long ms)
		{
			return (float)ms / 1000f;
		}

		public static long SecToMilliSec(float s)
		{
			return (long)(s * 1000f);
		}

		public static string GetAddr(string ip, int port)
		{
			return ip + ":" + port;
		}

		public static string GetMD5Str(string str)
		{
			byte[] array = new MD5CryptoServiceProvider().ComputeHash(Encoding.ASCII.GetBytes(str));
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.AppendFormat("{0:x2}", array[i]);
			}
			return stringBuilder.ToString();
		}

		public static string GetMD5Str(Stream stream)
		{
			byte[] array = new MD5CryptoServiceProvider().ComputeHash(stream);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.AppendFormat("{0:x2}", array[i]);
			}
			return stringBuilder.ToString();
		}

		public static void DrawDebugDimension(Vector3 dim, UEMathUtil.BoundOriginType origin, Vector3 pos, Color col)
		{
			if (isDebug)
			{
				Bounds bound = UEMathUtil.DimensionToBound(dim, origin);
				Matrix4x4 identity = Matrix4x4.identity;
				identity.SetTRS(pos, Quaternion.identity, Vector3.one);
				DrawDebugBounds(bound, identity, col);
			}
		}

		public static void DrawDebugBounds(Bounds bound, Matrix4x4 mtx, Color col)
		{
			if (isDebug)
			{
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				zero.x = bound.min.x;
				zero.y = bound.min.y;
				zero.z = bound.min.z;
				zero2.x = bound.max.x;
				zero2.y = bound.min.y;
				zero2.z = bound.min.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.min.x;
				zero.y = bound.min.y;
				zero.z = bound.min.z;
				zero2.x = bound.min.x;
				zero2.y = bound.min.y;
				zero2.z = bound.max.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.max.x;
				zero.y = bound.min.y;
				zero.z = bound.max.z;
				zero2.x = bound.max.x;
				zero2.y = bound.min.y;
				zero2.z = bound.min.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.max.x;
				zero.y = bound.min.y;
				zero.z = bound.max.z;
				zero2.x = bound.min.x;
				zero2.y = bound.min.y;
				zero2.z = bound.max.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.max.x;
				zero.y = bound.max.y;
				zero.z = bound.max.z;
				zero2.x = bound.max.x;
				zero2.y = bound.max.y;
				zero2.z = bound.min.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.max.x;
				zero.y = bound.max.y;
				zero.z = bound.max.z;
				zero2.x = bound.min.x;
				zero2.y = bound.max.y;
				zero2.z = bound.max.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.min.x;
				zero.y = bound.max.y;
				zero.z = bound.min.z;
				zero2.x = bound.max.x;
				zero2.y = bound.max.y;
				zero2.z = bound.min.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.min.x;
				zero.y = bound.max.y;
				zero.z = bound.min.z;
				zero2.x = bound.min.x;
				zero2.y = bound.max.y;
				zero2.z = bound.max.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.min.x;
				zero.y = bound.min.y;
				zero.z = bound.min.z;
				zero2.x = bound.min.x;
				zero2.y = bound.max.y;
				zero2.z = bound.min.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.max.x;
				zero.y = bound.min.y;
				zero.z = bound.min.z;
				zero2.x = bound.max.x;
				zero2.y = bound.max.y;
				zero2.z = bound.min.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.max.x;
				zero.y = bound.max.y;
				zero.z = bound.max.z;
				zero2.x = bound.max.x;
				zero2.y = bound.min.y;
				zero2.z = bound.max.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
				zero.x = bound.min.x;
				zero.y = bound.min.y;
				zero.z = bound.max.z;
				zero2.x = bound.min.x;
				zero2.y = bound.max.y;
				zero2.z = bound.max.z;
				zero = mtx.MultiplyPoint(zero);
				zero2 = mtx.MultiplyPoint(zero2);
				Debug.DrawLine(zero, zero2, col);
			}
		}

		public static KeyCode TransKeyToKeyCode(int key)
		{
			return (KeyCode)key;
		}

		public static int TransKeyCodeToKey(KeyCode code)
		{
			return (int)code;
		}

		public static string GetPureStr(string txt)
		{
			return txt.ToLower().Trim().Replace('\t', '_')
				.Replace(' ', '_')
				.Replace('-', '_');
		}

		public static bool StrPureEqual(string txt1, string txt2)
		{
			string pureStr = GetPureStr(txt1);
			string pureStr2 = GetPureStr(txt2);
			return pureStr == pureStr2;
		}

		public static bool DetectEnterKeyInStr(string str)
		{
			if (str != null && !(str == string.Empty))
			{
				return str[str.Length - 1] == '\n';
			}
			return false;
		}

		public static string RmEnterKeyInStr(string str)
		{
			if (str == null || str == string.Empty)
			{
				return str;
			}
			string text = str;
			while (text.Length > 0 && (text[text.Length - 1] == '\n' || text[text.Length - 1] == '\r'))
			{
				text = text.Remove(text.Length - 1);
			}
			return text;
		}

		public static bool IsEqualXZ(Vector3 v1, Vector3 v2)
		{
			if (UEMathUtil.FloatEqual(v1.x, v2.x))
			{
				return UEMathUtil.FloatEqual(v1.z, v2.z);
			}
			return false;
		}

		public static bool IsEqual(Vector3 v1, Vector3 v2)
		{
			if (UEMathUtil.FloatEqual(v1.x, v2.x) && UEMathUtil.FloatEqual(v1.y, v2.y))
			{
				return UEMathUtil.FloatEqual(v1.z, v2.z);
			}
			return false;
		}

		public static GameObject CreateEmptyGameObj(string name)
		{
			GameObject gameObject = UEGameObjectUtil.NewGameObject();
			gameObject.name = name;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			return gameObject;
		}

		public static bool RaycastPlane(Vector3 from, Vector3 dir, Plane plane, out Vector3 pos)
		{
			return RaycastPlane(new Ray(from, dir), plane, out pos);
		}

		public static bool RaycastPlane(Ray ray, Plane plane, out Vector3 pos)
		{
			pos = Vector3.zero;
			float enter;
			bool num = plane.Raycast(ray, out enter);
			if (num)
			{
				pos = ray.origin + ray.direction * enter;
			}
			return num;
		}

		public static Vector3 MakeOrientation(Vector3 target, Vector3 from)
		{
			Vector3 vector = target - from;
			vector.y = 0f;
			return vector.normalized;
		}

		static UESysUtil()
		{
			key = "A!9HHhi%XjjYY4YP2@Nob009X";
			isDebug = true;
		}

		public static string Encrypt(string text)
		{
			using (MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				using (TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider())
				{
					tripleDESCryptoServiceProvider.Key = mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(key));
					tripleDESCryptoServiceProvider.Mode = CipherMode.ECB;
					tripleDESCryptoServiceProvider.Padding = PaddingMode.PKCS7;
					using (ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider.CreateEncryptor())
					{
						byte[] bytes = Encoding.UTF8.GetBytes(text);
						byte[] array = cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length);
						return Convert.ToBase64String(array, 0, array.Length);
					}
				}
			}
		}

		public static string Decrypt(string cipher)
		{
			using (MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				using (TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider())
				{
					tripleDESCryptoServiceProvider.Key = mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(key));
					tripleDESCryptoServiceProvider.Mode = CipherMode.ECB;
					tripleDESCryptoServiceProvider.Padding = PaddingMode.PKCS7;
					using (ICryptoTransform cryptoTransform = tripleDESCryptoServiceProvider.CreateDecryptor())
					{
						byte[] array = Convert.FromBase64String(cipher);
						byte[] bytes = cryptoTransform.TransformFinalBlock(array, 0, array.Length);
						return Encoding.UTF8.GetString(bytes);
					}
				}
			}
		}

		public static bool IsAllow(string serverip)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return true;
#else
			bool result = false;
			JsonData jsonData = new JsonData();
			jsonData["LangId"] = UELanguage.Get().GetCurLanguage().ToString();
			jsonData["gameid"] = Encrypt(serverip);
			string postData = jsonData.ToJson();
			int statusCode;
			string json = UEPlatform.ServerChannelManager.PostApiJson(UEPlatform.SecurityConfig.ServerInfo297Path, postData, out statusCode);
			if (statusCode == 200)
			{
				JsonData jsonData2 = JsonMapper.ToObject(json);
				if (jsonData2 != null)
				{
					uint num = Convert.ToUInt32(jsonData2["code"].ToString());
					string[] array = jsonData2["token"].ToString().Split(',');
					result = num == 0 && Array.IndexOf(array, Encrypt(serverip)) > -1;
				}
			}
			return result;
#endif
		}
	}
}
