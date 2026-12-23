using UnityEngine;

namespace UEEngine
{
	public struct Matrix3x3
	{
		public float m00;

		public float m01;

		public float m02;

		public float m10;

		public float m11;

		public float m12;

		public float m20;

		public float m21;

		public float m22;

		public static readonly Matrix3x3 identity = new Matrix3x3(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f);

		public static readonly Matrix3x3 zero = new Matrix3x3(0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f);

		public float this[int index]
		{
			get
			{
				switch (index)
				{
				case 0:
					return m00;
				case 1:
					return m01;
				case 2:
					return m02;
				case 3:
					return m10;
				case 4:
					return m11;
				case 5:
					return m12;
				case 6:
					return m20;
				case 7:
					return m21;
				case 8:
					return m22;
				default:
					return 0f;
				}
			}
			set
			{
				switch (index)
				{
				case 0:
					m00 = value;
					break;
				case 1:
					m01 = value;
					break;
				case 2:
					m02 = value;
					break;
				case 3:
					m10 = value;
					break;
				case 4:
					m11 = value;
					break;
				case 5:
					m12 = value;
					break;
				case 6:
					m20 = value;
					break;
				case 7:
					m21 = value;
					break;
				case 8:
					m22 = value;
					break;
				}
			}
		}

		public float this[int row, int col]
		{
			get
			{
				return this[row * 3 + col];
			}
			set
			{
				this[row * 3 + col] = value;
			}
		}

		public Matrix3x3(Matrix3x3 mat)
		{
			m00 = mat[0, 0];
			m01 = mat[0, 1];
			m02 = mat[0, 2];
			m10 = mat[1, 0];
			m11 = mat[1, 1];
			m12 = mat[1, 2];
			m20 = mat[2, 0];
			m21 = mat[2, 1];
			m22 = mat[2, 2];
		}

		public Matrix3x3(float _m00, float _m01, float _m02, float _m10, float _m11, float _m12, float _m20, float _m21, float _m22)
		{
			m00 = _m00;
			m01 = _m01;
			m02 = _m02;
			m10 = _m10;
			m11 = _m11;
			m12 = _m12;
			m20 = _m20;
			m21 = _m21;
			m22 = _m22;
		}

		public void Clear()
		{
			for (int i = 0; i < 9; i++)
			{
				this[i] = 0f;
			}
		}

		public void Identity()
		{
			Clear();
			this[0, 0] = 1f;
			this[1, 1] = 1f;
			this[1, 1] = 1f;
		}

		public void Transpose()
		{
			float value = this[0, 1];
			this[0, 1] = this[1, 0];
			this[1, 0] = value;
			value = this[0, 2];
			this[0, 2] = this[2, 0];
			this[2, 0] = value;
			value = this[1, 2];
			this[1, 2] = this[2, 1];
			this[2, 1] = value;
		}

		public static Matrix3x3 operator *(Matrix3x3 lhs, Matrix3x3 rhs)
		{
			Matrix3x3 result = default(Matrix3x3);
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					for (int k = 0; k < 3; k++)
					{
						result[i, j] += lhs[i, k] * rhs[k, j];
					}
				}
			}
			return result;
		}

		public static Vector3 operator *(Matrix3x3 lhs, Vector3 v)
		{
			return new Vector3(v.x * lhs[0, 0] + v.y * lhs[1, 0] + v.z * lhs[2, 0], v.x * lhs[0, 1] + v.y * lhs[1, 1] + v.z * lhs[2, 1], v.x * lhs[0, 2] + v.y * lhs[1, 2] + v.z * lhs[2, 2]);
		}

		public static Vector3 operator *(Vector3 v, Matrix3x3 rhs)
		{
			return new Vector3(v.x * rhs[0, 0] + v.y * rhs[1, 2] + v.z * rhs[2, 0], v.x * rhs[0, 1] + v.y * rhs[1, 1] + v.z * rhs[2, 1], v.x * rhs[0, 2] + v.y * rhs[1, 2] + v.z * rhs[2, 2]);
		}

		public static bool operator ==(Matrix3x3 lhs, Matrix3x3 rhs)
		{
			for (int i = 0; i < 9; i++)
			{
				if (lhs[i] != rhs[i])
				{
					return false;
				}
			}
			return true;
		}

		public static bool operator !=(Matrix3x3 lhs, Matrix3x3 rhs)
		{
			return !(lhs == rhs);
		}

		public override bool Equals(object other)
		{
			return base.Equals(other);
		}

		public Vector3 GetRow(int row)
		{
			return new Vector3(this[row, 1], this[row, 2], this[row, 3]);
		}

		public Vector3 GetColumn(int col)
		{
			return new Vector3(this[0, col], this[1, col], this[2, col]);
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
