using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using fastJSON;

namespace UEEngine
{
	public class UEJsonUtil
	{
		public static void InitJson()
		{
			JSON.RegisterCustomType(typeof(Vector3), UEVector3Jason.SerilizeVector3, UEVector3Jason.DserializeVector3);
			JSON.RegisterCustomType(typeof(Quaternion), QuaternionJason.SerilizeQuaternion, QuaternionJason.DserializeQuaternion);
		}

		public static PropertyInfo[] GetProperties(object obj)
		{
			Type type = obj.GetType();
			List<PropertyInfo> list = new List<PropertyInfo>();
			List<PropertyInfo> list2 = type.GetProperties().ToList();
			if (type.BaseType != null)
			{
				PropertyInfo[] properties = type.BaseType.GetProperties();
				foreach (PropertyInfo item in properties)
				{
					list.Add(item);
				}
			}
			PropertyInfo[] properties2 = type.GetProperties();
			foreach (PropertyInfo propertyInfo in properties2)
			{
				if (!IsInList(propertyInfo, list))
				{
					list.Add(propertyInfo);
				}
			}
			return list.ToArray();
		}

		private static bool IsInList(PropertyInfo rinfo, List<PropertyInfo> list)
		{
			foreach (PropertyInfo item in list)
			{
				if (rinfo.PropertyType == item.PropertyType && rinfo.Name == item.Name)
				{
					return true;
				}
			}
			return false;
		}

		public static Type GetPropertyType(object obj, string proName)
		{
			Type type = obj.GetType();
			FieldInfo[] fields = type.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.Name == proName)
				{
					return fieldInfo.FieldType;
				}
			}
			return null;
		}

		public static object ConvertData(string data, Type type)
		{
			return Convert.ChangeType(data, type);
		}

		public static string[] StringToStringArray(string s, char splitchar)
		{
			if (s.Length == 0)
			{
				return new string[0];
			}
			return s.Split(splitchar);
		}

		public static T[] StringToArray<T>(string s)
		{
			if (s.Length == 0)
			{
				return new T[0];
			}
			string[] array = s.Split('|');
			List<T> list = new List<T>();
			for (int i = 0; i < array.Length; i++)
			{
				list.Add((T)Convert.ChangeType(array[i], typeof(T)));
			}
			return list.ToArray();
		}

		public static string[] StringToStringArray(string s)
		{
			return StringToStringArray(s, '|');
		}

		public static string StringArrayToString(string[] sa)
		{
			string text = string.Empty;
			if (sa == null)
			{
				return text;
			}
			for (int i = 0; i < sa.Length; i++)
			{
				string text2 = sa[i];
				text += text2;
				if (i < sa.Length - 1)
				{
					text += "|";
				}
			}
			return text;
		}

		public static string ArrayToString(int[] sa)
		{
			string text = string.Empty;
			if (sa == null)
			{
				return text;
			}
			for (int i = 0; i < sa.Length; i++)
			{
				int num = sa[i];
				text += num;
				if (i < sa.Length - 1)
				{
					text += "|";
				}
			}
			return text;
		}

		public static string ArrayToString(float[] sa)
		{
			string text = string.Empty;
			if (sa == null)
			{
				return text;
			}
			for (int i = 0; i < sa.Length; i++)
			{
				float num = sa[i];
				text += num;
				if (i < sa.Length - 1)
				{
					text += "|";
				}
			}
			return text;
		}

		public static void SaveText(string str, string textFilePath)
		{
			FileStream fileStream = new FileStream(textFilePath, FileMode.Create);
			StreamWriter streamWriter = new StreamWriter(fileStream);
			streamWriter.Write(str);
			streamWriter.Flush();
			streamWriter.Close();
			fileStream.Close();
		}

		public static string ReadText(string textFilePath)
		{
			if (!File.Exists(textFilePath))
			{
				return string.Empty;
			}
			FileStream fileStream = new FileStream(textFilePath, FileMode.Open);
			StreamReader streamReader = new StreamReader(fileStream);
			string result = streamReader.ReadToEnd();
			streamReader.Close();
			fileStream.Close();
			return result;
		}

		public static object ReadJsonObject(string path)
		{
			string json = ReadText(path);
			return JSON.ToObject(json);
		}
	}
}
