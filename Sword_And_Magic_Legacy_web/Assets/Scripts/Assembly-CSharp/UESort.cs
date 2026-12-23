using System.Collections.Generic;

public static class UESort<T>
{
	public static void InsertSort(ref T[] list, int lo, int hi, IComparer<T> comparer)
	{
		while (hi >= lo)
		{
			int num = lo;
			for (int i = lo; i <= hi; i++)
			{
				if (comparer.Compare(list[i], list[num]) > 0)
				{
					num = i;
				}
			}
			T val = list[num];
			list[num] = list[hi];
			list[hi] = val;
			hi--;
		}
	}

	public static void InsertSort(ref T[] list, int lo, int hi)
	{
		InsertSort(ref list, lo, hi, Comparer<T>.Default);
	}

	public static void InsertSort(ref T[] list)
	{
		InsertSort(ref list, list.GetLowerBound(0), list.GetUpperBound(0));
	}

	public static void QuickSort(ref T[] list, int lo, int hi, IComparer<T> comparer)
	{
		if (hi <= lo)
		{
			return;
		}
		if (hi - lo <= 8)
		{
			InsertSort(ref list, lo, hi, comparer);
			return;
		}
		int i = lo;
		int num = hi;
		T val = list[lo + (hi - lo >> 1)];
		while (i <= num)
		{
			for (; i < hi && comparer.Compare(list[i], val) < 0; i++)
			{
			}
			while (num > lo && comparer.Compare(val, list[num]) < 0)
			{
				num--;
			}
			if (i <= num)
			{
				T val2 = list[i];
				list[i] = list[num];
				list[num] = val2;
				i++;
				num--;
			}
		}
		if (lo < num)
		{
			QuickSort(ref list, lo, num, comparer);
		}
		if (i < hi)
		{
			QuickSort(ref list, i, hi, comparer);
		}
	}

	public static void QuickSort(ref T[] list, int lo, int hi)
	{
		QuickSort(ref list, lo, hi, Comparer<T>.Default);
	}

	public static void QuickSort(ref T[] list)
	{
		QuickSort(ref list, list.GetLowerBound(0), list.GetUpperBound(0));
	}

	public static int BinarySearch(T[] list, int lo, int hi, T find, IComparer<T> comparer)
	{
		while (lo <= hi)
		{
			int num = lo + (hi - lo >> 1);
			int num2 = comparer.Compare(list[num], find);
			if (num2 == 0)
			{
				return num;
			}
			if (num2 < 0)
			{
				lo = num + 1;
			}
			else
			{
				hi = num - 1;
			}
		}
		return -1;
	}

	public static int BinarySearch(T[] list, int lo, int hi, T find)
	{
		return BinarySearch(list, lo, hi, find, Comparer<T>.Default);
	}

	public static int BinarySearch(T[] list, T find)
	{
		return BinarySearch(list, list.GetLowerBound(0), list.GetUpperBound(0), find);
	}
}
