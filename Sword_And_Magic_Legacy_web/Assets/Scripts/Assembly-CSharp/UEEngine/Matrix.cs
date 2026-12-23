using System.Collections.Generic;

namespace UEEngine
{
	public class Matrix
	{
		public int RowNum { get; set; }

		public int ColNum { get; set; }

		public List<double> LstData { get; private set; }

		public Matrix()
		{
			RowNum = 1;
			ColNum = 1;
			Init(RowNum, ColNum);
		}

		public Matrix(int row, int col)
		{
			RowNum = row;
			ColNum = col;
			Init(RowNum, ColNum);
		}

		public Matrix(int row, int col, List<double> lstData)
		{
			RowNum = row;
			ColNum = col;
			SetData(LstData);
		}

		public Matrix(Matrix other)
		{
			RowNum = other.RowNum;
			ColNum = other.ColNum;
			SetData(other.LstData);
		}

		public bool Init(int row, int col)
		{
			if (LstData != null)
			{
				LstData.Clear();
			}
			RowNum = row;
			ColNum = col;
			int num = RowNum * ColNum;
			if (num < 0)
			{
				return false;
			}
			LstData = new List<double>(num);
			for (int i = 0; i < num; i++)
			{
				LstData.Add(0.0);
			}
			return true;
		}

		public bool SetData(List<double> data)
		{
			if ((data == null || data.Count == 0) && LstData != null)
			{
				LstData.Clear();
				LstData = null;
			}
			if (LstData == null)
			{
				LstData = new List<double>(data.Count);
				for (int i = 0; i < data.Count; i++)
				{
					LstData.Add(0.0);
				}
			}
			for (int j = 0; j < data.Count; j++)
			{
				LstData[j] = data[j];
			}
			return true;
		}

		public bool MakeUnitMatrix(int size)
		{
			if (!Init(size, size))
			{
				return false;
			}
			for (int i = 0; i < size; i++)
			{
				SetElement(i, i, 1.0);
			}
			return true;
		}

		public bool SetElement(int row, int col, double value)
		{
			if (col < 0 || col >= ColNum || row < 0 || row >= RowNum)
			{
				return false;
			}
			if (LstData == null)
			{
				return false;
			}
			LstData[col + row * ColNum] = value;
			return true;
		}

		public double GetElement(int row, int col)
		{
			if (col < 0 || col >= ColNum || row < 0 || row >= RowNum)
			{
				return 0.0;
			}
			if (LstData == null)
			{
				return 0.0;
			}
			return LstData[col + row * ColNum];
		}

		public int GetRowVector(int row, List<double> lstVec)
		{
			if (lstVec == null)
			{
				return 0;
			}
			lstVec.Clear();
			for (int i = 0; i < ColNum; i++)
			{
				lstVec[i] = GetElement(row, i);
			}
			return ColNum;
		}

		public int GetColVector(int col, List<double> lstVec)
		{
			if (lstVec == null)
			{
				return 0;
			}
			lstVec.Clear();
			for (int i = 0; i < ColNum; i++)
			{
				lstVec[i] = GetElement(i, col);
			}
			return ColNum;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (!base.Equals(obj))
			{
				return false;
			}
			Matrix matrix = obj as Matrix;
			if (ColNum != matrix.ColNum || RowNum != matrix.RowNum)
			{
				return false;
			}
			for (int i = 0; i < RowNum; i++)
			{
				for (int j = 0; j < ColNum; j++)
				{
					if (GetElement(i, j) != matrix.GetElement(i, j))
					{
						return false;
					}
				}
			}
			return true;
		}

		public static Matrix operator +(Matrix lhs, Matrix rhs)
		{
			if (lhs.ColNum != rhs.ColNum || lhs.RowNum != rhs.RowNum)
			{
				return null;
			}
			Matrix matrix = new Matrix(lhs.RowNum, lhs.ColNum);
			for (int i = 0; i < matrix.RowNum; i++)
			{
				for (int j = 0; j < matrix.ColNum; j++)
				{
					matrix.SetElement(i, j, lhs.GetElement(i, j) + rhs.GetElement(i, j));
				}
			}
			return matrix;
		}

		public static Matrix operator -(Matrix lhs, Matrix rhs)
		{
			if (lhs.ColNum != rhs.ColNum || lhs.RowNum != rhs.RowNum)
			{
				return null;
			}
			Matrix matrix = new Matrix(lhs.RowNum, lhs.ColNum);
			for (int i = 0; i < matrix.RowNum; i++)
			{
				for (int j = 0; j < matrix.ColNum; j++)
				{
					matrix.SetElement(i, j, lhs.GetElement(i, j) - rhs.GetElement(i, j));
				}
			}
			return matrix;
		}

		public static Matrix operator *(Matrix lhs, double val)
		{
			Matrix matrix = new Matrix(lhs);
			for (int i = 0; i < lhs.RowNum; i++)
			{
				for (int j = 0; j < lhs.ColNum; j++)
				{
					matrix.SetElement(i, j, matrix.GetElement(i, j) * val);
				}
			}
			return matrix;
		}

		public static Matrix operator *(double val, Matrix rhs)
		{
			Matrix matrix = new Matrix(rhs);
			for (int i = 0; i < rhs.RowNum; i++)
			{
				for (int j = 0; j < rhs.ColNum; j++)
				{
					matrix.SetElement(i, j, matrix.GetElement(i, j) * val);
				}
			}
			return matrix;
		}

		public bool CMul(Matrix AR, Matrix AI, Matrix BR, Matrix BI, out Matrix CR, out Matrix CI)
		{
			if (AR.ColNum != AI.ColNum || AR.RowNum != AI.RowNum || BR.ColNum != BI.ColNum || BR.RowNum != BI.RowNum || AR.ColNum != BR.RowNum)
			{
				CR = null;
				CI = null;
				return false;
			}
			CR = new Matrix(AR.RowNum, BR.ColNum);
			CI = new Matrix(AR.RowNum, BR.ColNum);
			for (int i = 0; i < AR.RowNum; i++)
			{
				for (int j = 0; j < BR.ColNum; j++)
				{
					double num = 0.0;
					double num2 = 0.0;
					for (int k = 0; k < AR.ColNum; k++)
					{
						double num3 = AR.GetElement(i, k) * BR.GetElement(k, j);
						double num4 = AI.GetElement(i, k) * BI.GetElement(k, j);
						double num5 = (AR.GetElement(i, k) + AI.GetElement(i, k)) * (BR.GetElement(k, j) + BI.GetElement(k, j));
						num += num3 - num4;
						num2 += num5 - num3 - num4;
					}
					CR.SetElement(i, j, num);
					CI.SetElement(i, j, num2);
				}
			}
			return true;
		}

		public Matrix Transpose()
		{
			Matrix matrix = new Matrix(ColNum, RowNum);
			for (int i = 0; i < RowNum; i++)
			{
				for (int j = 0; j < ColNum; j++)
				{
					matrix.SetElement(j, i, GetElement(i, j));
				}
			}
			return matrix;
		}
	}
}
