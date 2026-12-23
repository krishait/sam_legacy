using UnityEngine;

namespace UEEngine
{
	public class EditSLBinary
	{
		public static void SaveColor(UEBinaryFile fs, Color col)
		{
			if (fs != null && fs.Writer != null)
			{
				fs.Writer.Write(col.r);
				fs.Writer.Write(col.g);
				fs.Writer.Write(col.b);
				fs.Writer.Write(col.a);
			}
		}

		public static Color LoadColor(UEBinaryFile fs)
		{
			Color white = Color.white;
			if (fs == null || fs.Reader == null)
			{
				return white;
			}
			white.r = fs.Reader.ReadSingle();
			white.g = fs.Reader.ReadSingle();
			white.b = fs.Reader.ReadSingle();
			white.a = fs.Reader.ReadSingle();
			return white;
		}

		public static void SaveVector3(UEBinaryFile fs, Vector3 vec)
		{
			if (fs != null && fs.Writer != null)
			{
				fs.Writer.Write(vec.x);
				fs.Writer.Write(vec.y);
				fs.Writer.Write(vec.z);
			}
		}

		public static Vector3 LoadVector3(UEBinaryFile fs)
		{
			Vector3 zero = Vector3.zero;
			if (fs == null || fs.Reader == null)
			{
				return zero;
			}
			zero.x = fs.Reader.ReadSingle();
			zero.y = fs.Reader.ReadSingle();
			zero.z = fs.Reader.ReadSingle();
			return zero;
		}

		public static void SaveString(UEBinaryFile fs, string str)
		{
			if (fs != null && fs.Writer != null)
			{
				if (string.IsNullOrEmpty(str))
				{
					str = string.Empty;
				}
				byte[] bytes = fs.CurEncoding.GetBytes(str);
				fs.Writer.Write(bytes.Length);
				if (bytes.Length > 0)
				{
					fs.Writer.Write(bytes);
				}
			}
		}

		public static string LoadString(UEBinaryFile fs)
		{
			string result = string.Empty;
			if (fs == null || fs.Reader == null)
			{
				return result;
			}
			int num = fs.Reader.ReadInt32();
			if (num > 0)
			{
				byte[] bytes = fs.Reader.ReadBytes(num);
				result = fs.CurEncoding.GetString(bytes);
			}
			return result;
		}

		public static void SaveBool(UEBinaryFile fs, bool val)
		{
			if (fs != null && fs.Writer != null)
			{
				fs.Writer.Write(val ? 1 : 0);
			}
		}

		public static bool LoadBool(UEBinaryFile fs)
		{
			bool result = false;
			if (fs == null || fs.Reader == null)
			{
				return result;
			}
			return fs.Reader.ReadInt32() != 0;
		}

		public static void SaveAABB(UEBinaryFile fs, AABB aabb)
		{
			if (fs != null && fs.Writer != null)
			{
				fs.Writer.Write(aabb.Center.x);
				fs.Writer.Write(aabb.Center.y);
				fs.Writer.Write(aabb.Center.z);
				fs.Writer.Write(aabb.Extents.x);
				fs.Writer.Write(aabb.Extents.y);
				fs.Writer.Write(aabb.Extents.z);
			}
		}

		public static AABB LoadAABB(UEBinaryFile fs)
		{
			AABB aABB = new AABB();
			if (fs == null || fs.Reader == null)
			{
				return aABB;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			zero.x = fs.Reader.ReadSingle();
			zero.y = fs.Reader.ReadSingle();
			zero.z = fs.Reader.ReadSingle();
			zero2.x = fs.Reader.ReadSingle();
			zero2.y = fs.Reader.ReadSingle();
			zero2.z = fs.Reader.ReadSingle();
			aABB.Center = zero;
			aABB.Extents = zero2;
			aABB.CompleteMinsMaxs();
			return aABB;
		}

		public static void SaveBounds(UEBinaryFile fs, Bounds bounds)
		{
			if (fs != null && fs.Writer != null)
			{
				fs.Writer.Write(bounds.center.x);
				fs.Writer.Write(bounds.center.y);
				fs.Writer.Write(bounds.center.z);
				fs.Writer.Write(bounds.extents.x);
				fs.Writer.Write(bounds.extents.y);
				fs.Writer.Write(bounds.extents.z);
			}
		}

		public static Bounds LoadBounds(UEBinaryFile fs)
		{
			Bounds result = default(Bounds);
			if (fs == null || fs.Reader == null)
			{
				return result;
			}
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			zero.x = fs.Reader.ReadSingle();
			zero.y = fs.Reader.ReadSingle();
			zero.z = fs.Reader.ReadSingle();
			zero2.x = fs.Reader.ReadSingle();
			zero2.y = fs.Reader.ReadSingle();
			zero2.z = fs.Reader.ReadSingle();
			result.center = zero;
			result.extents = zero2;
			return result;
		}

		public static void SaveQuaternion(UEBinaryFile fs, Quaternion rot)
		{
			if (fs != null && fs.Writer != null)
			{
				fs.Writer.Write(rot.x);
				fs.Writer.Write(rot.y);
				fs.Writer.Write(rot.z);
				fs.Writer.Write(rot.w);
			}
		}

		public static Quaternion LoadQuaternion(UEBinaryFile fs)
		{
			Quaternion identity = Quaternion.identity;
			if (fs == null || fs.Reader == null)
			{
				return identity;
			}
			identity.x = fs.Reader.ReadSingle();
			identity.y = fs.Reader.ReadSingle();
			identity.z = fs.Reader.ReadSingle();
			identity.w = fs.Reader.ReadSingle();
			return identity;
		}
	}
}
