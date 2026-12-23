using UnityEngine;

namespace UEEngine
{
	public class UEVector3Jason
	{
		public static string SerilizeVector3(object obj)
		{
			Vector3 vector = (Vector3)obj;
			return vector.x + "|" + vector.y + "|" + vector.z;
		}

		public static object DserializeVector3(string str)
		{
			string[] array = UEJsonUtil.StringToStringArray(str);
			Vector3 zero = Vector3.zero;
			if (array.Length == 3)
			{
				zero.x = float.Parse(array[0]);
				zero.y = float.Parse(array[1]);
				zero.z = float.Parse(array[2]);
			}
			return zero;
		}
	}
}
