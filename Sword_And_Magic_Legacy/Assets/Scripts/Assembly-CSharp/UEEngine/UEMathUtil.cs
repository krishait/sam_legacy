using System;
using UnityEngine;

namespace UEEngine
{
	public static class UEMathUtil
	{
		public enum BoundOriginType
		{
			BOT_CENTER = 0,
			BOT_BOTTOM_CENTER = 1,
			BOT_LEFT_BOTTOM = 2
		}

		public const float FLOAT_EPSILON = 2E-05f;

		public const float GRAVITY = 9.81f;

		public const int MASK_PIXEL_ARR_LEN_DEFAULT = 1024;

		public static Color[] maskPixels = new Color[1024];

		private const float _invInter = 128f / (float)Math.PI;

		private static readonly float[] _cos = new float[256]
		{
			1f, 0.999699f, 0.998795f, 0.99729f, 0.995185f, 0.99248f, 0.989177f, 0.985278f, 0.980785f, 0.975702f,
			0.970031f, 0.963776f, 0.95694f, 0.949528f, 0.941544f, 0.932993f, 0.92388f, 0.91421f, 0.903989f, 0.893224f,
			0.881921f, 0.870087f, 0.857729f, 0.844854f, 0.83147f, 0.817585f, 0.803208f, 0.788346f, 0.77301f, 0.757209f,
			0.740951f, 0.724247f, 0.707107f, 0.689541f, 0.671559f, 0.653173f, 0.634393f, 0.615232f, 0.595699f, 0.575808f,
			0.55557f, 0.534998f, 0.514103f, 0.492898f, 0.471397f, 0.449611f, 0.427555f, 0.405241f, 0.382683f, 0.359895f,
			0.33689f, 0.313682f, 0.290285f, 0.266713f, 0.24298f, 0.219101f, 0.19509f, 0.170962f, 0.14673f, 0.122411f,
			0.098017f, 0.073564f, 0.049068f, 0.024541f, -0f, -0.024541f, -0.049068f, -0.073565f, -0.098017f, -0.122411f,
			-0.146731f, -0.170962f, -0.19509f, -0.219101f, -0.24298f, -0.266713f, -0.290285f, -0.313682f, -0.33689f, -0.359895f,
			-0.382684f, -0.405241f, -0.427555f, -0.449611f, -0.471397f, -0.492898f, -0.514103f, -0.534998f, -0.55557f, -0.575808f,
			-0.595699f, -0.615232f, -0.634393f, -0.653173f, -0.671559f, -0.689541f, -0.707107f, -0.724247f, -0.740951f, -0.757209f,
			-0.77301f, -0.788346f, -0.803208f, -0.817585f, -0.83147f, -0.844854f, -0.857729f, -0.870087f, -0.881921f, -0.893224f,
			-0.903989f, -0.91421f, -0.92388f, -0.932993f, -0.941544f, -0.949528f, -0.95694f, -0.963776f, -0.970031f, -0.975702f,
			-0.980785f, -0.985278f, -0.989177f, -0.99248f, -0.995185f, -0.99729f, -0.998795f, -0.999699f, -1f, -0.999699f,
			-0.998795f, -0.99729f, -0.995185f, -0.99248f, -0.989177f, -0.985278f, -0.980785f, -0.975702f, -0.970031f, -0.963776f,
			-0.95694f, -0.949528f, -0.941544f, -0.932993f, -0.92388f, -0.91421f, -0.903989f, -0.893224f, -0.881921f, -0.870087f,
			-0.857729f, -0.844854f, -0.83147f, -0.817585f, -0.803208f, -0.788346f, -0.77301f, -0.757209f, -0.740951f, -0.724247f,
			-0.707107f, -0.689541f, -0.671559f, -0.653173f, -0.634393f, -0.615232f, -0.595699f, -0.575808f, -0.55557f, -0.534997f,
			-0.514103f, -0.492898f, -0.471397f, -0.449611f, -0.427555f, -0.405241f, -0.382683f, -0.359895f, -0.33689f, -0.313682f,
			-0.290285f, -0.266713f, -0.24298f, -0.219101f, -0.19509f, -0.170962f, -0.14673f, -0.122411f, -0.098017f, -0.073564f,
			-0.049067f, -0.024541f, 0f, 0.024541f, 0.049068f, 0.073565f, 0.098017f, 0.122411f, 0.14673f, 0.170962f,
			0.19509f, 0.219101f, 0.24298f, 0.266713f, 0.290285f, 0.313682f, 0.33689f, 0.359895f, 0.382684f, 0.405242f,
			0.427555f, 0.449612f, 0.471397f, 0.492898f, 0.514103f, 0.534998f, 0.55557f, 0.575808f, 0.595699f, 0.615232f,
			0.634393f, 0.653173f, 0.671559f, 0.689541f, 0.707107f, 0.724247f, 0.740951f, 0.757209f, 0.773011f, 0.788347f,
			0.803208f, 0.817585f, 0.83147f, 0.844854f, 0.857729f, 0.870087f, 0.881921f, 0.893224f, 0.903989f, 0.91421f,
			0.92388f, 0.932993f, 0.941544f, 0.949528f, 0.95694f, 0.963776f, 0.970031f, 0.975702f, 0.980785f, 0.985278f,
			0.989177f, 0.99248f, 0.995185f, 0.99729f, 0.998795f, 0.999699f
		};

		private static readonly float[] _sin = new float[256]
		{
			0f, 0.024541f, 0.049068f, 0.073565f, 0.098017f, 0.122411f, 0.14673f, 0.170962f, 0.19509f, 0.219101f,
			0.24298f, 0.266713f, 0.290285f, 0.313682f, 0.33689f, 0.359895f, 0.382683f, 0.405241f, 0.427555f, 0.449611f,
			0.471397f, 0.492898f, 0.514103f, 0.534998f, 0.55557f, 0.575808f, 0.595699f, 0.615232f, 0.634393f, 0.653173f,
			0.671559f, 0.689541f, 0.707107f, 0.724247f, 0.740951f, 0.757209f, 0.77301f, 0.788346f, 0.803208f, 0.817585f,
			0.83147f, 0.844854f, 0.857729f, 0.870087f, 0.881921f, 0.893224f, 0.903989f, 0.91421f, 0.92388f, 0.932993f,
			0.941544f, 0.949528f, 0.95694f, 0.963776f, 0.970031f, 0.975702f, 0.980785f, 0.985278f, 0.989177f, 0.99248f,
			0.995185f, 0.99729f, 0.998795f, 0.999699f, 1f, 0.999699f, 0.998795f, 0.99729f, 0.995185f, 0.99248f,
			0.989176f, 0.985278f, 0.980785f, 0.975702f, 0.970031f, 0.963776f, 0.95694f, 0.949528f, 0.941544f, 0.932993f,
			0.92388f, 0.91421f, 0.903989f, 0.893224f, 0.881921f, 0.870087f, 0.857729f, 0.844854f, 0.83147f, 0.817585f,
			0.803207f, 0.788346f, 0.77301f, 0.757209f, 0.740951f, 0.724247f, 0.707107f, 0.68954f, 0.671559f, 0.653173f,
			0.634393f, 0.615231f, 0.595699f, 0.575808f, 0.55557f, 0.534997f, 0.514103f, 0.492898f, 0.471397f, 0.449611f,
			0.427555f, 0.405241f, 0.382683f, 0.359895f, 0.33689f, 0.313682f, 0.290285f, 0.266713f, 0.24298f, 0.219101f,
			0.19509f, 0.170962f, 0.14673f, 0.122411f, 0.098017f, 0.073564f, 0.049067f, 0.024541f, -0f, -0.024541f,
			-0.049068f, -0.073565f, -0.098017f, -0.122411f, -0.146731f, -0.170962f, -0.19509f, -0.219101f, -0.24298f, -0.266713f,
			-0.290285f, -0.313682f, -0.33689f, -0.359895f, -0.382683f, -0.405241f, -0.427555f, -0.449612f, -0.471397f, -0.492898f,
			-0.514103f, -0.534998f, -0.55557f, -0.575808f, -0.595699f, -0.615232f, -0.634393f, -0.653173f, -0.671559f, -0.689541f,
			-0.707107f, -0.724247f, -0.740951f, -0.757209f, -0.77301f, -0.788346f, -0.803208f, -0.817585f, -0.83147f, -0.844854f,
			-0.857729f, -0.870087f, -0.881921f, -0.893224f, -0.903989f, -0.91421f, -0.92388f, -0.932993f, -0.941544f, -0.949528f,
			-0.95694f, -0.963776f, -0.970031f, -0.975702f, -0.980785f, -0.985278f, -0.989177f, -0.99248f, -0.995185f, -0.99729f,
			-0.998795f, -0.999699f, -1f, -0.999699f, -0.998795f, -0.99729f, -0.995185f, -0.992479f, -0.989177f, -0.985278f,
			-0.980785f, -0.975702f, -0.970031f, -0.963776f, -0.95694f, -0.949528f, -0.941544f, -0.932993f, -0.923879f, -0.91421f,
			-0.903989f, -0.893224f, -0.881921f, -0.870087f, -0.857729f, -0.844853f, -0.831469f, -0.817585f, -0.803208f, -0.788346f,
			-0.77301f, -0.757209f, -0.740951f, -0.724247f, -0.707107f, -0.689541f, -0.671559f, -0.653173f, -0.634393f, -0.615231f,
			-0.595699f, -0.575808f, -0.55557f, -0.534998f, -0.514103f, -0.492898f, -0.471397f, -0.449611f, -0.427555f, -0.405241f,
			-0.382683f, -0.359895f, -0.33689f, -0.313682f, -0.290284f, -0.266712f, -0.24298f, -0.219101f, -0.19509f, -0.170962f,
			-0.14673f, -0.12241f, -0.098017f, -0.073565f, -0.049068f, -0.024541f
		};

		public static void CalMaskTex(Texture2D tex, Color colMask, Color colNoMask, float angle)
		{
			if (tex.width * tex.height > maskPixels.Length)
			{
				maskPixels = new Color[tex.width * tex.height];
			}
			Array.Clear(maskPixels, 0, maskPixels.Length);
			int width = tex.width;
			int height = tex.height;
			int num = tex.width / 2;
			int num2 = tex.height / 2;
			angle = Mathf.Clamp(angle, 0f, 360f);
			if (FloatEqual(angle, 0f))
			{
				for (int i = 0; i < width * height; i++)
				{
					maskPixels[i] = colNoMask;
				}
			}
			else if (FloatEqual(angle, 360f))
			{
				for (int j = 0; j < width * height; j++)
				{
					maskPixels[j] = colMask;
				}
			}
			else
			{
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				Color color = Color.black;
				Color color2 = Color.black;
				Color color3 = Color.black;
				Color color4 = Color.black;
				float num7 = 0f;
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				if (angle < 90f)
				{
					num3 = num;
					num4 = 0;
					num5 = width;
					num6 = num2;
					num7 = Mathf.Cos(DegreeToRadian(angle));
					zero.y = -num2;
					zero.Normalize();
					color2 = colNoMask;
					color3 = colNoMask;
					color4 = colNoMask;
				}
				else if (angle < 180f)
				{
					num3 = num;
					num4 = num2;
					num5 = width;
					num6 = height;
					num7 = Mathf.Cos(DegreeToRadian(angle - 90f));
					zero.x = width - num;
					zero.Normalize();
					color = colMask;
					color3 = colNoMask;
					color4 = colNoMask;
				}
				else if (angle < 270f)
				{
					num3 = 0;
					num4 = num2;
					num5 = num;
					num6 = height;
					num7 = Mathf.Cos(DegreeToRadian(angle - 180f));
					zero.y = height - num2;
					zero.Normalize();
					color = colMask;
					color2 = colMask;
					color4 = colNoMask;
				}
				else if (angle < 360f)
				{
					num3 = 0;
					num4 = 0;
					num5 = num;
					num6 = num2;
					num7 = Mathf.Cos(DegreeToRadian(angle - 270f));
					zero.x = -num;
					zero.Normalize();
					color = colMask;
					color2 = colMask;
					color3 = colMask;
				}
				for (int k = 0; k < num2; k++)
				{
					for (int l = num; l < width; l++)
					{
						maskPixels[k * width + l] = color;
					}
					for (int m = 0; m < num; m++)
					{
						maskPixels[k * width + m] = color4;
					}
				}
				for (int n = num2; n < height; n++)
				{
					for (int num8 = num; num8 < width; num8++)
					{
						maskPixels[n * width + num8] = color2;
					}
					for (int num9 = 0; num9 < num; num9++)
					{
						maskPixels[n * width + num9] = color3;
					}
				}
				for (int num10 = num4; num10 < num6; num10++)
				{
					for (int num11 = num3; num11 < num5; num11++)
					{
						zero2.y = num10 - num2;
						zero2.x = num11 - num;
						zero2.Normalize();
						if (Vector3.Dot(zero2, zero) > num7)
						{
							maskPixels[num10 * width + num11] = colMask;
						}
						else
						{
							maskPixels[num10 * width + num11] = colNoMask;
						}
					}
				}
				for (int num12 = 0; num12 < num2; num12++)
				{
					for (int num13 = 0; num13 < width; num13++)
					{
						Color color5 = maskPixels[num12 * width + num13];
						maskPixels[num12 * width + num13] = maskPixels[(height - 1 - num12) * width + num13];
						maskPixels[(height - 1 - num12) * width + num13] = color5;
					}
				}
			}
			tex.SetPixels(maskPixels);
			tex.Apply();
		}

		public static int ConvertToInt32(float num)
		{
			return (int)num * 10000;
		}

		public static float ConvertToFloat(int num)
		{
			return (float)num * 0.0001f;
		}

		public static Vector3 ToVector3(string str)
		{
			return ToVector3(str, ',');
		}

		public static Vector3 ToVector3(string str, char separator)
		{
			UESysUtil.Assert(str != null, "null str to vector3");
			string[] array = str.Split(separator);
			UESysUtil.Assert(array.Length == 3, "bad format str \"" + str + "\" to vector3");
			Vector3 result = default(Vector3);
			result.x = Convert.ToSingle(array[0]);
			result.y = Convert.ToSingle(array[1]);
			result.z = Convert.ToSingle(array[2]);
			return result;
		}

		public static string Vector3ToString(Vector3 vec)
		{
			return string.Format("{0},{1},{2}", vec.x, vec.y, vec.z);
		}

		public static Vector2 ToVector2(string str)
		{
			return ToVector2(str, ',');
		}

		public static Vector2 ToVector2(string str, char separator)
		{
			UESysUtil.Assert(str != null, "null str to vector2");
			string[] array = str.Split(separator);
			UESysUtil.Assert(array.Length == 2, "bad format str \"" + str + "\" to vector2");
			Vector2 result = default(Vector2);
			result.x = Convert.ToSingle(array[0]);
			result.y = Convert.ToSingle(array[1]);
			return result;
		}

		public static string Vector2ToString(Vector2 vec)
		{
			return string.Format("{0},{1}", vec.x, vec.y);
		}

		public static Quaternion ToQuaternion(string str)
		{
			UESysUtil.Assert(str != null, "null str to quaternion");
			string[] array = str.Split(',');
			UESysUtil.Assert(array.Length == 4, "bad format str \"" + str + "\" to quaternion");
			Quaternion result = default(Quaternion);
			result.x = Convert.ToSingle(array[0]);
			result.y = Convert.ToSingle(array[1]);
			result.z = Convert.ToSingle(array[2]);
			result.z = Convert.ToSingle(array[3]);
			return result;
		}

		public static string QuatToString(Quaternion quat)
		{
			return string.Format("{0},{1},{2},{3}", quat.x, quat.y, quat.z, quat.w);
		}

		public static bool FloatEqual(float f0, float f1)
		{
			return (double)Mathf.Abs(f0 - f1) <= 0.01;
		}

		public static bool FloatEqual(float f0, float f1, float epsilon)
		{
			return Mathf.Abs(f0 - f1) < Mathf.Abs(epsilon);
		}

		public static float DegreeToRadian(float degree)
		{
			return degree * ((float)Math.PI / 180f);
		}

		public static float RadianToDegree(float radian)
		{
			return radian * 57.29578f;
		}

		public static int FloatToFix16(float x)
		{
			return (int)(x * 65536f + 0.5f);
		}

		public static float Fix16ToFloat(int x)
		{
			float num = x;
			return num / 65536f;
		}

		public static short FloatToFix8(float x)
		{
			return (short)(x * 256f + 0.5f);
		}

		public static float Fix8ToFloat(short x)
		{
			float num = x;
			return num / 256f;
		}

		public static void ClampFloor<T>(ref T val, T min) where T : IComparable<T>
		{
			if (val.CompareTo(min) < 0)
			{
				val = min;
			}
		}

		public static void ClampRoof<T>(ref T val, T max) where T : IComparable<T>
		{
			if (val.CompareTo(max) > 0)
			{
				val = max;
			}
		}

		public static void Clamp<T>(ref T val, T min, T max) where T : IComparable
		{
			if (val.CompareTo(min) < 0)
			{
				val = min;
			}
			else if (val.CompareTo(max) > 0)
			{
				val = max;
			}
		}

		public static void Clamp(ref float val, float min, float max)
		{
			if (val < min)
			{
				val = min;
			}
			else if (val > max)
			{
				val = max;
			}
		}

		public static byte CompressDirH(float x, float z)
		{
			if (Mathf.Abs(x) < 2E-05f)
			{
				return (byte)((!(z > 0f)) ? 192 : 64);
			}
			float num = Mathf.Atan2(z, x) * (128f / (float)Math.PI);
			if (num < 0f)
			{
				num += 256f;
			}
			return (byte)num;
		}

		public static Vector3 DecompressDirH(byte byDir)
		{
			return new Vector3(_cos[byDir], 0f, _sin[byDir]);
		}

		public static float Vector3ToDir(Vector3 dir)
		{
			float num = Mathf.Atan2(dir.z, dir.x);
			return num * 57.29578f;
		}

		public static Vector3 DirToVector3(float angle)
		{
			Vector3 zero = Vector3.zero;
			double value = Mathf.Cos(angle * ((float)Math.PI / 180f));
			zero.x = (float)Math.Round(value, 6);
			double value2 = Mathf.Sin(angle * ((float)Math.PI / 180f));
			zero.z = (float)Math.Round(value2, 6);
			return zero;
		}

		public static ushort CompressDir(Vector3 dir)
		{
			byte b;
			byte b2;
			if (1f - Mathf.Abs(dir.y) < 2E-05f)
			{
				b = 0;
				b2 = (byte)((dir.y < 0f) ? 128 : 0);
				return (ushort)((b2 << 8) | b);
			}
			new Vector3(dir.x, 0f, dir.z).Normalize();
			if (Mathf.Abs(dir.x) < 2E-05f)
			{
				b = (byte)((!(dir.z > 0f)) ? 192 : 64);
			}
			else
			{
				float num = Mathf.Atan2(dir.z, dir.x) * (128f / (float)Math.PI);
				if (num < 0f)
				{
					num += 256f;
				}
				b = (byte)(num * (128f / (float)Math.PI));
			}
			float num2 = Mathf.Acos(dir.y) * (128f / (float)Math.PI);
			if (num2 < 0f)
			{
				num2 += 256f;
			}
			b2 = (byte)(num2 * (128f / (float)Math.PI));
			return (ushort)((b2 << 8) | b);
		}

		public static Vector3 DecompressDir(ushort sdir)
		{
			byte b = (byte)(sdir & 0xFF);
			byte b2 = (byte)(sdir >> 8);
			return new Vector3(_cos[b] * _sin[b2], _cos[b2], _sin[b] * _sin[b2]);
		}

		public static float Magnitude(Vector3 vec)
		{
			return vec.magnitude;
		}

		public static float MagnitudeH(Vector3 vec)
		{
			return Mathf.Sqrt(vec.x * vec.x + vec.z * vec.z);
		}

		public static float SqrMagnitude(Vector3 vec)
		{
			return vec.sqrMagnitude;
		}

		public static float SqrMagnitudeH(Vector3 vec)
		{
			return vec.x * vec.x + vec.z * vec.z;
		}

		public static float Normalize(ref Vector3 vec)
		{
			float magnitude = vec.magnitude;
			if (magnitude > 0f)
			{
				vec.x /= magnitude;
				vec.y /= magnitude;
				vec.z /= magnitude;
			}
			return magnitude;
		}

		public static void Snap(ref Vector3 vec)
		{
			for (int i = 0; i < 3; i++)
			{
				if (vec[i] > 0.99999f)
				{
					vec = Vector3.zero;
					vec[i] = 1f;
					break;
				}
				if (vec[i] < -0.99999f)
				{
					vec = Vector3.zero;
					vec[i] = -1f;
					break;
				}
			}
		}

		public static float MaxMumber(Vector3 vec)
		{
			if (vec.x > vec.y)
			{
				return (!(vec.x > vec.z)) ? vec.z : vec.x;
			}
			return (!(vec.y > vec.z)) ? vec.z : vec.y;
		}

		public static float MinMumber(Vector3 vec)
		{
			if (vec.x < vec.y)
			{
				return (!(vec.x < vec.z)) ? vec.z : vec.x;
			}
			return (!(vec.y < vec.z)) ? vec.z : vec.y;
		}

		public static Vector3 MousePosToGUIPos(Vector3 pos)
		{
			Vector3 result = pos;
			result.y = (float)Screen.height - pos.y;
			return result;
		}

		public static Bounds DimensionToBound(Vector3 dim, BoundOriginType type)
		{
			Vector3 center = Vector3.zero;
			switch (type)
			{
			case BoundOriginType.BOT_CENTER:
				center = Vector3.zero;
				break;
			case BoundOriginType.BOT_BOTTOM_CENTER:
				center = Vector3.zero;
				center.y = dim.y / 2f;
				break;
			case BoundOriginType.BOT_LEFT_BOTTOM:
				center = dim / 2f;
				break;
			}
			return new Bounds(center, dim);
		}

		public static bool RaycastBound(Ray ray, Bounds bound)
		{
			return bound.IntersectRay(ray);
		}

		public static bool RaycastBound(Ray ray, Bounds bound, out float distance)
		{
			return bound.IntersectRay(ray, out distance);
		}

		public static bool BoundIntersect(Bounds bound0, Bounds bound1)
		{
			if (bound0.min.x > bound1.max.x)
			{
				return false;
			}
			if (bound0.min.y > bound1.max.y)
			{
				return false;
			}
			if (bound0.min.z > bound1.max.z)
			{
				return false;
			}
			if (bound0.max.x < bound1.min.x)
			{
				return false;
			}
			if (bound0.max.y < bound1.min.y)
			{
				return false;
			}
			if (bound0.max.z < bound1.min.z)
			{
				return false;
			}
			return true;
		}

		public static bool BoundIntersect(Bounds bound0, Bounds bound1, ref Bounds intersectBounds)
		{
			Vector3 zero = Vector3.zero;
			zero.x = Math.Max(bound0.min.x, bound1.min.x);
			zero.y = Math.Max(bound0.min.y, bound1.min.y);
			zero.z = Math.Max(bound0.min.z, bound1.min.z);
			Vector3 zero2 = Vector3.zero;
			zero2.x = Math.Min(bound0.max.x, bound1.max.x);
			zero2.y = Math.Min(bound0.max.y, bound1.max.y);
			zero2.z = Math.Min(bound0.max.z, bound1.max.z);
			if (zero2.x <= zero.x)
			{
				return false;
			}
			if (zero2.y <= zero.y)
			{
				return false;
			}
			if (zero2.z <= zero.z)
			{
				return false;
			}
			Vector3 zero3 = Vector3.zero;
			zero3.x = (zero.x + zero2.x) / 2f;
			zero3.y = (zero.y + zero2.y) / 2f;
			zero3.z = (zero.z + zero2.z) / 2f;
			Vector3 zero4 = Vector3.zero;
			zero4.x = zero2.x - zero.x;
			zero4.y = zero2.y - zero.y;
			zero4.z = zero2.z - zero.z;
			intersectBounds = new Bounds(zero3, zero4);
			return true;
		}

		public static bool BoundContainsPoint(Bounds bound, Vector3 pos)
		{
			return bound.Contains(pos);
		}

		public static bool Bound0ContainsBound1(Bounds bound0, Bounds bound1)
		{
			if (bound1.min.x >= bound0.min.x && bound1.max.x <= bound0.max.x && bound1.min.y >= bound0.min.y && bound1.max.y <= bound0.max.y && bound1.min.z >= bound0.min.z && bound1.max.z <= bound0.max.z)
			{
				return true;
			}
			return false;
		}

		public static Bounds TransformBounds(Transform tm, Bounds bd)
		{
			if (tm == null)
			{
				return bd;
			}
			Vector3[] array = new Vector3[8];
			Vector3 min = bd.min;
			array[0] = tm.TransformPoint(min);
			min.z = bd.max.z;
			array[1] = tm.TransformPoint(min);
			min.y = bd.max.y;
			array[2] = tm.TransformPoint(min);
			min.z = bd.min.z;
			array[3] = tm.TransformPoint(min);
			min.x = bd.max.x;
			array[4] = tm.TransformPoint(min);
			min.z = bd.max.z;
			array[5] = tm.TransformPoint(min);
			min.y = bd.min.y;
			array[6] = tm.TransformPoint(min);
			min.z = bd.min.z;
			array[7] = tm.TransformPoint(min);
			Vector3 min2 = array[0];
			Vector3 max = array[0];
			for (int i = 1; i < 8; i++)
			{
				Vector3 vector = array[i];
				if (min2.x > vector.x)
				{
					min2.x = vector.x;
				}
				if (min2.y > vector.y)
				{
					min2.y = vector.y;
				}
				if (min2.z > vector.z)
				{
					min2.z = vector.z;
				}
				if (max.x < vector.x)
				{
					max.x = vector.x;
				}
				if (max.y < vector.y)
				{
					max.y = vector.y;
				}
				if (max.z < vector.z)
				{
					max.z = vector.z;
				}
			}
			Bounds result = new Bounds(Vector3.zero, Vector3.zero);
			result.min = min2;
			result.max = max;
			return result;
		}

		public static Bounds InverseTransformBounds(Transform tm, Bounds bd)
		{
			if (tm == null)
			{
				return bd;
			}
			Vector3[] array = new Vector3[8];
			Vector3 min = bd.min;
			array[0] = tm.InverseTransformPoint(min);
			min.z = bd.max.z;
			array[1] = tm.InverseTransformPoint(min);
			min.y = bd.max.y;
			array[2] = tm.InverseTransformPoint(min);
			min.z = bd.min.z;
			array[3] = tm.InverseTransformPoint(min);
			min.x = bd.max.x;
			array[4] = tm.InverseTransformPoint(min);
			min.z = bd.max.z;
			array[5] = tm.InverseTransformPoint(min);
			min.y = bd.min.y;
			array[6] = tm.InverseTransformPoint(min);
			min.z = bd.min.z;
			array[7] = tm.InverseTransformPoint(min);
			Vector3 min2 = array[0];
			Vector3 max = array[0];
			for (int i = 1; i < 8; i++)
			{
				Vector3 vector = array[i];
				if (min2.x > vector.x)
				{
					min2.x = vector.x;
				}
				if (min2.y > vector.y)
				{
					min2.y = vector.y;
				}
				if (min2.z > vector.z)
				{
					min2.z = vector.z;
				}
				if (max.x < vector.x)
				{
					max.x = vector.x;
				}
				if (max.y < vector.y)
				{
					max.y = vector.y;
				}
				if (max.z < vector.z)
				{
					max.z = vector.z;
				}
			}
			Bounds result = new Bounds(Vector3.zero, Vector3.zero);
			result.min = min2;
			result.max = max;
			return result;
		}

		public static Bounds TransformBounds(Matrix4x4 tm, Bounds bd)
		{
			Vector3[] array = new Vector3[8];
			Vector3 min = bd.min;
			array[0] = tm.MultiplyPoint3x4(min);
			min.z = bd.max.z;
			array[1] = tm.MultiplyPoint3x4(min);
			min.y = bd.max.y;
			array[2] = tm.MultiplyPoint3x4(min);
			min.z = bd.min.z;
			array[3] = tm.MultiplyPoint3x4(min);
			min.x = bd.max.x;
			array[4] = tm.MultiplyPoint3x4(min);
			min.z = bd.max.z;
			array[5] = tm.MultiplyPoint3x4(min);
			min.y = bd.min.y;
			array[6] = tm.MultiplyPoint3x4(min);
			min.z = bd.min.z;
			array[7] = tm.MultiplyPoint3x4(min);
			Vector3 min2 = array[0];
			Vector3 max = array[0];
			for (int i = 1; i < 8; i++)
			{
				Vector3 vector = array[i];
				if (min2.x > vector.x)
				{
					min2.x = vector.x;
				}
				if (min2.y > vector.y)
				{
					min2.y = vector.y;
				}
				if (min2.z > vector.z)
				{
					min2.z = vector.z;
				}
				if (max.x < vector.x)
				{
					max.x = vector.x;
				}
				if (max.y < vector.y)
				{
					max.y = vector.y;
				}
				if (max.z < vector.z)
				{
					max.z = vector.z;
				}
			}
			Bounds result = new Bounds(Vector3.zero, Vector3.zero);
			result.min = min2;
			result.max = max;
			return result;
		}

		public static bool IsAABBInvalide(AABB aabb)
		{
			return FloatEqual(aabb.Extents.x, 0f) || FloatEqual(aabb.Extents.y, 0f) || FloatEqual(aabb.Extents.z, 0f);
		}

		public static bool IsBoundsInvalide(Bounds bd)
		{
			return FloatEqual(bd.size.x, 0f) || FloatEqual(bd.size.y, 0f) || FloatEqual(bd.size.z, 0f);
		}

		public static int HexChar2Int(char c)
		{
			if (c >= '0' && c <= '9')
			{
				return c - 48;
			}
			if (c >= 'a' && c <= 'f')
			{
				return c - 97 + 10;
			}
			if (c >= 'A' && c <= 'F')
			{
				return c - 65 + 10;
			}
			return 0;
		}

		public static Vector2 ScreenPosToGUI(Vector2 pos)
		{
			Vector2 result = pos;
			result.y = (float)Screen.height - pos.y;
			return result;
		}

		public static Vector2 GUIPosToScreen(Vector2 pos)
		{
			Vector2 result = pos;
			result.y = (float)Screen.height - pos.y;
			return result;
		}

		public static Color StringToColor(string value)
		{
			string text = value.Substring(1, value.Length - 2);
			string[] array = text.Split(',');
			float r = float.Parse(array[0]);
			float g = float.Parse(array[1]);
			float b = float.Parse(array[2]);
			float a = float.Parse(array[3]);
			return new Color(r, g, b, a);
		}

		public static string ColorToString(Color col)
		{
			return "(" + col.r + "," + col.g + "," + col.b + "," + col.a + ")";
		}

		public static long DateToMillisecond(int date)
		{
			return date * 86400000;
		}

		public static int MillisecondToHour(long millisecond)
		{
			return (int)(millisecond / 3600000);
		}

		public static string LimitStringByByte(string src, int MaxBytes)
		{
			if (src == " " || src == string.Empty || src == string.Empty || src == null)
			{
				return string.Empty;
			}
			string text = string.Empty;
			int num = 0;
			char[] array = src.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] >= '一' && array[i] <= '龥')
				{
					text += array[i];
					num += 2;
				}
				else
				{
					text += array[i];
					num++;
				}
				if (num >= MaxBytes)
				{
					break;
				}
			}
			return text;
		}

		public static string LimitNumberString(string src, int MinNum, int MaxNum)
		{
			if (src == " " || src == string.Empty || src == string.Empty || src == null)
			{
				return string.Empty;
			}
			string text = string.Empty;
			char[] array = src.ToCharArray();
			for (int i = 0; i < array.Length && array[i] >= '0' && array[i] <= '9'; i++)
			{
				text += array[i];
			}
			if (int.Parse(text) < MinNum)
			{
				text = MinNum.ToString();
			}
			if (int.Parse(text) > MaxNum)
			{
				text = MaxNum.ToString();
			}
			return text;
		}

		public static bool GetNearestCrossPoint(Vector2 src, Vector2 dst, Vector2 min, Vector2 max, out Vector2 cross)
		{
			cross = Vector2.zero;
			if (src.x < min.x && dst.x < min.x)
			{
				return false;
			}
			if (src.x > max.x && dst.x > max.x)
			{
				return false;
			}
			if (src.y < min.y && dst.y < min.y)
			{
				return false;
			}
			if (src.y > max.y && dst.y > max.y)
			{
				return false;
			}
			if (src.x > min.x && src.x < max.x && src.y > min.y && src.y < max.y && dst.x > min.x && dst.x < max.x && dst.y > min.y && dst.y < max.y)
			{
				return false;
			}
			Vector2 r = default(Vector2);
			r.x = min.x;
			r.y = min.y;
			Vector2 r2 = default(Vector2);
			r2.x = max.x;
			r2.y = min.y;
			Vector2 r3 = default(Vector2);
			r3.x = max.x;
			r3.y = max.y;
			Vector2 r4 = default(Vector2);
			r4.x = min.x;
			r4.y = max.y;
			Vector2 p = default(Vector2);
			p.x = src.x;
			p.y = src.y;
			Vector2 p2 = default(Vector2);
			p2.x = dst.x;
			p2.y = dst.y;
			Vector2 pos = Vector2.zero;
			bool nearestCrossPoint = GetNearestCrossPoint(p, p2, r, r2, r3, r4, out pos);
			cross = pos;
			return nearestCrossPoint;
		}

		public static bool GetNearestCrossPoint(Vector2 p0, Vector2 p1, Vector2 r0, Vector2 r1, Vector2 r2, Vector2 r3, out Vector2 pos)
		{
			pos = Vector2.zero;
			Vector2 c = Vector2.zero;
			bool flag = CrossPoint(p0, p1, r0, r1, out c);
			Vector2 c2 = Vector2.zero;
			bool flag2 = CrossPoint(p0, p1, r1, r2, out c2);
			Vector2 c3 = Vector2.zero;
			bool flag3 = CrossPoint(p0, p1, r2, r3, out c3);
			Vector2 c4 = Vector2.zero;
			bool flag4 = CrossPoint(p0, p1, r3, r0, out c4);
			if (!flag && !flag2 && !flag3 && !flag4)
			{
				return false;
			}
			float sqrMagnitude = (c - p0).sqrMagnitude;
			float sqrMagnitude2 = (c2 - p0).sqrMagnitude;
			float sqrMagnitude3 = (c3 - p0).sqrMagnitude;
			float sqrMagnitude4 = (c4 - p0).sqrMagnitude;
			Vector2 vector = Vector3.zero;
			float num = 0f;
			bool flag5 = false;
			if (flag)
			{
				flag5 = true;
				num = sqrMagnitude;
				vector = c;
			}
			if (flag2)
			{
				if (!flag5)
				{
					flag5 = true;
					num = sqrMagnitude2;
					vector = c2;
				}
				else if (sqrMagnitude2 < num)
				{
					num = sqrMagnitude2;
					vector = c2;
				}
			}
			if (flag3)
			{
				if (!flag5)
				{
					flag5 = true;
					num = sqrMagnitude3;
					vector = c3;
				}
				else if (sqrMagnitude3 < num)
				{
					num = sqrMagnitude3;
					vector = c3;
				}
			}
			if (flag4)
			{
				if (!flag5)
				{
					flag5 = true;
					num = sqrMagnitude4;
					vector = c4;
				}
				else if (sqrMagnitude4 < num)
				{
					num = sqrMagnitude4;
					vector = c4;
				}
			}
			if (!flag5)
			{
				return false;
			}
			pos = vector;
			return true;
		}

		public static bool CrossPoint(Vector2 p0, Vector2 p1, Vector2 q0, Vector2 q1, out Vector2 c)
		{
			Vector2 vector = (c = Vector2.zero);
			Vector2 vector2 = p1 - p0;
			Vector2 vector3 = q1 - q0;
			if (FloatEqual(vector2.sqrMagnitude, 0f) || FloatEqual(vector3.sqrMagnitude, 0f))
			{
				return false;
			}
			if (FloatEqual(vector2.x, 0f) && FloatEqual(vector3.x, 0f))
			{
				return false;
			}
			if (FloatEqual(vector2.y, 0f) && FloatEqual(vector3.y, 0f))
			{
				return false;
			}
			if (!FloatEqual(vector2.x, 0f) && !FloatEqual(vector3.x, 0f) && (FloatEqual(vector2.y / vector2.x, vector3.y / vector3.x) || FloatEqual(vector2.y / vector2.x, (0f - vector3.y) / vector3.x)))
			{
				return false;
			}
			if (!FloatEqual(vector2.y, 0f) && !FloatEqual(vector3.y, 0f) && (FloatEqual(vector2.x / vector2.y, vector3.x / vector3.y) || FloatEqual(vector2.x / vector2.y, (0f - vector3.x) / vector3.y)))
			{
				return false;
			}
			float num = p0.y * vector3.x;
			float num2 = vector2.y * vector3.x;
			float num3 = q0.y * vector3.x;
			float num4 = vector3.y * p0.x;
			float num5 = vector3.y * q0.x;
			float num6 = vector3.y * vector2.x;
			float num7 = num - num3 - num4 + num5;
			float num8 = num6 - num2;
			if (FloatEqual(num8, 0f))
			{
				return false;
			}
			float num9 = num7 / num8;
			float num10 = -1f;
			if (!FloatEqual(vector3.x, 0f))
			{
				num10 = (p0.x + vector2.x * num9 - q0.x) / vector3.x;
			}
			else if (!FloatEqual(vector3.y, 0f))
			{
				num10 = (p0.y + vector2.y * num9 - q0.y) / vector3.y;
			}
			if (num9 > -2E-05f && num9 < 1.00002f && num10 > -2E-05f && num10 < 1.00002f)
			{
				vector.x = p0.x + num9 * vector2.x;
				vector.y = p0.y + num9 * vector2.y;
				c = vector;
				return true;
			}
			return false;
		}

		public static float SymmetricRandom()
		{
			float num = (((uint)UnityEngine.Random.Range(0f, 4.2949673E+09f) & 0x7FFF) << 8) | 0x40000000;
			return num - 3f;
		}

		public static int UE_2DIntersectSS(ref float Px, ref float Py, float P1x, float P1y, float P2x, float P2y, float P3x, float P3y, float P4x, float P4y)
		{
			float num = 0.01f;
			float num2 = P2x - P1x;
			float num3 = P4x - P3x;
			float num4 = P2y - P1y;
			float num5 = P4y - P3y;
			float num6 = num2 * num5 - num3 * num4;
			if (Mathf.Abs(num6) <= num)
			{
				return -1;
			}
			Py = (num4 * num5 * (P3x - P1x) + num2 * num5 * P1y - num3 * num4 * P3y) / num6;
			if (Mathf.Abs(num4) <= num)
			{
				Px = P3x + num3 * (Py - P3y) / num5;
			}
			else
			{
				Px = P1x + num2 * (Py - P1y) / num4;
			}
			bool flag = false;
			bool flag2 = false;
			num2 = ((!(Mathf.Abs(Px - P1x) < num)) ? (Px - P1x) : 0f);
			num3 = ((!(Mathf.Abs(Px - P2x) < num)) ? (Px - P2x) : 0f);
			num4 = ((!(Mathf.Abs(Py - P1y) < num)) ? (Py - P1y) : 0f);
			num5 = ((!(Mathf.Abs(Py - P2y) < num)) ? (Py - P2y) : 0f);
			if (num2 * num3 < 0f && num4 * num5 < 0f)
			{
				flag = true;
			}
			num2 = ((!(Mathf.Abs(Px - P3x) < num)) ? (Px - P3x) : 0f);
			num3 = ((!(Mathf.Abs(Px - P4x) < num)) ? (Px - P4x) : 0f);
			num4 = ((!(Mathf.Abs(Py - P3y) < num)) ? (Py - P3y) : 0f);
			num5 = ((!(Mathf.Abs(Py - P4y) < num)) ? (Py - P4y) : 0f);
			if (num2 * num3 < 0f && num4 * num5 < 0f)
			{
				flag2 = true;
			}
			if (flag && flag2)
			{
				return 1;
			}
			return 0;
		}

		public static int Ceil(float f)
		{
			if (IsIntegerValue(f))
			{
				return (int)f;
			}
			return (int)Mathf.Ceil(f);
		}

		public static int Floor(float f)
		{
			if (IsIntegerValue(f))
			{
				return (int)f;
			}
			return (int)Mathf.Floor(f);
		}

		public static bool IsIntegerValue(float f)
		{
			return (double)Mathf.Abs(f - (float)(int)f) < 0.001;
		}

		public static int RoundToInt(float input)
		{
			return (int)(input + 0.5f + 2E-05f);
		}

		public static int FloatToInt(float f, float epsilon = 0f)
		{
			if (IsIntegerValue(f))
			{
				return (int)f;
			}
			f = ((epsilon == 0f) ? (f + 2E-05f) : (f + epsilon));
			return (int)f;
		}

		public static uint FloatToUInt(float f)
		{
			if (IsIntegerValue(f))
			{
				return (uint)f;
			}
			f += 2E-05f;
			return (uint)f;
		}
	}
}
