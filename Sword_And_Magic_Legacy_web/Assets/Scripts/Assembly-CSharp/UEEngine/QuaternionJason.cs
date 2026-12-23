using UnityEngine;

namespace UEEngine
{
	public class QuaternionJason
	{
		public static string SerilizeQuaternion(object obj)
		{
			Quaternion quaternion = (Quaternion)obj;
			return quaternion.w + "|" + quaternion.x + "|" + quaternion.y + "|" + quaternion.z;
		}

		public static object DserializeQuaternion(string str)
		{
			string[] array = UEJsonUtil.StringToStringArray(str);
			Quaternion identity = Quaternion.identity;
			if (array.Length == 4)
			{
				identity.w = float.Parse(array[0]);
				identity.x = float.Parse(array[1]);
				identity.y = float.Parse(array[2]);
				identity.z = float.Parse(array[3]);
			}
			return identity;
		}
	}
}
