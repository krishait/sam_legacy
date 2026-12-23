using System;

namespace detour
{
	public static class Extensions
	{
		public static T[] Slice<T>(this T[] source, int start, int count)
		{
			T[] array = new T[count];
			Array.Copy(source, start, array, 0, count);
			return array;
		}
	}
}
