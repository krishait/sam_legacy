using System;
using System.Collections.Generic;

namespace UEEngine
{
	internal class LEquations
	{
		public Matrix MtxCoef { get; set; }

		public Matrix MtxConst { get; set; }

		public LEquations()
		{
		}

		public LEquations(Matrix mtxCoef, Matrix mtxConst)
		{
			Init(mtxCoef, mtxConst);
		}

		public bool Init(Matrix mtxCoef, Matrix mtxConst)
		{
			if (mtxCoef.RowNum != mtxConst.RowNum)
			{
				return false;
			}
			MtxCoef = mtxCoef;
			MtxConst = mtxConst;
			return true;
		}

		public int GetNumEquations()
		{
			return (MtxCoef != null) ? MtxCoef.RowNum : 0;
		}

		public int GetNumUnknowns()
		{
			return (MtxCoef != null) ? MtxCoef.ColNum : 0;
		}

		public bool GetRootsetGauss(out Matrix result)
		{
			int num = 0;
			result = new Matrix(MtxConst);
			List<double> lstData = MtxCoef.LstData;
			List<double> lstData2 = result.LstData;
			int numUnknowns = GetNumUnknowns();
			List<int> list = new List<int>(numUnknowns);
			for (int i = 0; i < numUnknowns; i++)
			{
				list.Add(0);
			}
			int num2 = 1;
			double num3;
			for (int j = 0; j <= numUnknowns - 2; j++)
			{
				num3 = 0.0;
				for (int k = j; k <= numUnknowns - 1; k++)
				{
					for (int l = j; l <= numUnknowns - 1; l++)
					{
						double num4 = Math.Abs(lstData[k * numUnknowns + l]);
						if (num4 > num3)
						{
							num3 = num4;
							list[j] = l;
							num = k;
						}
					}
				}
				if (num3 == 0.0)
				{
					num2 = 0;
				}
				else
				{
					if (list[j] != j)
					{
						for (int k = 0; k <= numUnknowns - 1; k++)
						{
							int index = k * numUnknowns + j;
							int index2 = k * numUnknowns + list[j];
							double num4 = lstData[index];
							lstData[index] = lstData[index2];
							lstData[index2] = num4;
						}
					}
					if (num != j)
					{
						double num4;
						for (int l = j; l <= numUnknowns - 1; l++)
						{
							int index = j * numUnknowns + l;
							int index2 = num * numUnknowns + l;
							num4 = lstData[index];
							lstData[index] = lstData[index2];
							lstData[index2] = num4;
						}
						num4 = lstData2[j];
						lstData2[j] = lstData2[num];
						lstData2[num] = num4;
					}
				}
				if (num2 == 0)
				{
					list.Clear();
					return false;
				}
				num3 = lstData[j * numUnknowns + j];
				for (int l = j + 1; l <= numUnknowns - 1; l++)
				{
					lstData[j * numUnknowns + l] /= num3;
				}
				lstData2[j] /= num3;
				for (int k = j + 1; k <= numUnknowns - 1; k++)
				{
					for (int l = j + 1; l <= numUnknowns - 1; l++)
					{
						lstData[k * numUnknowns + l] -= lstData[k * numUnknowns + j] * lstData[j * numUnknowns + l];
					}
					lstData2[k] -= lstData[k * numUnknowns + j] * lstData2[j];
				}
			}
			num3 = lstData[(numUnknowns - 1) * numUnknowns + numUnknowns - 1];
			if (num3 == 0.0)
			{
				list.Clear();
				return false;
			}
			lstData2[numUnknowns - 1] /= num3;
			for (int k = numUnknowns - 2; k >= 0; k--)
			{
				double num4 = 0.0;
				for (int l = k + 1; l <= numUnknowns - 1; l++)
				{
					num4 += lstData[k * numUnknowns + l] * lstData2[l];
				}
				lstData2[k] -= num4;
			}
			list[numUnknowns - 1] = numUnknowns - 1;
			for (int j = numUnknowns - 1; j >= 0; j--)
			{
				if (list[j] != j)
				{
					double num4 = lstData2[j];
					lstData2[j] = lstData2[list[j]];
					lstData2[list[j]] = num4;
				}
			}
			list.Clear();
			return true;
		}
	}
}
