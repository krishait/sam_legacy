using System.Collections;
using System.Xml;
using UEEngine;
using UnityEngine;

public class UEXmlTools
{
	public static int GetInt(XmlElement element, string key, bool showErrorLog = true)
	{
		XmlAttribute attributeNode = element.GetAttributeNode(key);
		if (attributeNode == null)
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : cannot find key " + key);
			}
			return 0;
		}
		string value = attributeNode.Value;
		if (string.IsNullOrEmpty(value))
		{
			if (showErrorLog)
			{
				UELogMan.LogWarning("Xml error : value is null or empty " + key);
			}
			return 0;
		}
		int result = 0;
		int.TryParse(value, out result);
		return result;
	}

	public static uint GetUInt(XmlElement element, string key, bool showErrorLog = true)
	{
		XmlAttribute attributeNode = element.GetAttributeNode(key);
		if (attributeNode == null)
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : cannot find key " + key);
			}
			return 0u;
		}
		string value = attributeNode.Value;
		if (string.IsNullOrEmpty(value))
		{
			if (showErrorLog)
			{
				UELogMan.LogWarning("Xml error : value is null or empty " + key);
			}
			return 0u;
		}
		uint result = 0u;
		uint.TryParse(value, out result);
		return result;
	}

	public static string GetStr(XmlElement element, string key, bool showErrorLog = true)
	{
		XmlAttribute attributeNode = element.GetAttributeNode(key);
		if (attributeNode == null)
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : cannot find key " + key);
			}
			return null;
		}
		string value = attributeNode.Value;
		if (string.IsNullOrEmpty(value))
		{
			if (showErrorLog)
			{
				UELogMan.LogWarning("Xml error : value is null or empty " + key);
			}
			return value;
		}
		return value;
	}

	public static bool GetBool(XmlElement element, string key, bool showErrorLog = true)
	{
		string str = GetStr(element, key, showErrorLog);
		if (string.IsNullOrEmpty(str))
		{
			if (showErrorLog)
			{
				UELogMan.LogWarning("Xml error : value is null or empty " + key);
			}
			return false;
		}
		if (!str.Equals("true") && !str.Equals("false"))
		{
			UELogMan.LogError("Xml error : load bool value(" + key + ") error : " + str + " is not true/false");
		}
		return str.Equals("true");
	}

	public static float GetFloat(XmlElement element, string key, bool showErrorLog = true)
	{
		XmlAttribute attributeNode = element.GetAttributeNode(key);
		if (attributeNode == null)
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : cannot find key " + key);
			}
			return 0f;
		}
		string value = attributeNode.Value;
		if (string.IsNullOrEmpty(value))
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : value is null or empty " + key);
			}
			return 0f;
		}
		float result = 0f;
		float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out result);
		return result;
	}

	public static int[] GetIntArray(XmlElement element, string key, bool showErrorLog = true)
	{
		XmlAttribute attributeNode = element.GetAttributeNode(key);
		if (attributeNode == null)
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : cannot find key " + key);
			}
			return null;
		}
		string value = attributeNode.Value;
		if (string.IsNullOrEmpty(value))
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : value is null or empty " + key);
			}
			return null;
		}
		string[] array = value.Split(',');
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			int result = 0;
			int.TryParse(array[i], out result);
			array2[i] = result;
		}
		return array2;
	}

	public static float[] GetFloatArray(XmlElement element, string key, bool showErrorLog = true)
	{
		XmlAttribute attributeNode = element.GetAttributeNode(key);
		if (attributeNode == null)
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : cannot find key " + key);
			}
			return null;
		}
		string value = attributeNode.Value;
		if (string.IsNullOrEmpty(value))
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : value is null or empty " + key);
			}
			return null;
		}
		string[] array = value.Split(',');
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float result = 0f;
			float.TryParse(array[i], out result);
			array2[i] = result;
		}
		return array2;
	}

	public static Vector3 GetVector3(XmlElement element, string key, bool showErrorLog = true)
	{
		XmlAttribute attributeNode = element.GetAttributeNode(key);
		if (attributeNode == null)
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : cannot find key " + key);
			}
			return Vector3.zero;
		}
		string value = attributeNode.Value;
		if (string.IsNullOrEmpty(value))
		{
			if (showErrorLog)
			{
				UELogMan.LogError("Xml error : value is null or empty " + key);
			}
			return Vector3.zero;
		}
		value = value.Trim();
		if (value.StartsWith("(") && value.EndsWith(")"))
		{
			value = value.Substring(1, value.Length - 2);
		}
		string[] array = value.Split(',');
		if (array != null)
		{
			float result = 0f;
			float result2 = 0f;
			float result3 = 0f;
			if (array.Length == 2 || array.Length == 3)
			{
				if (!float.TryParse(array[0].Trim(), out result) && showErrorLog)
				{
					UELogMan.LogError("Xml error : x Parse error " + array[0]);
				}
				if (!float.TryParse(array[1].Trim(), out result2) && showErrorLog)
				{
					UELogMan.LogError("Xml error : y Parse error " + array[1]);
				}
				if (array.Length == 3 && !float.TryParse(array[2].Trim(), out result3) && showErrorLog)
				{
					UELogMan.LogError("Xml error : z Parse error " + array[2]);
				}
				return new Vector3(result, result2, result3);
			}
		}
		if (showErrorLog)
		{
			UELogMan.LogError("Xml error : format error " + value);
		}
		return Vector3.zero;
	}

	public static void AddElement(XmlTextWriter writer, string key, string val)
	{
		writer.WriteStartAttribute(key, null);
		writer.WriteString(val);
		writer.WriteEndAttribute();
	}

	public static void AddArray(XmlTextWriter writer, string key, IList valList)
	{
		string text = string.Empty;
		for (int i = 0; i < valList.Count; i++)
		{
			text += valList[i].ToString();
			if (i < valList.Count - 1)
			{
				text += ",";
			}
		}
		AddElement(writer, key, text);
	}

	public static void AddTagElement(XmlTextWriter writer, string key, string val)
	{
		writer.WriteStartElement(key);
		writer.WriteValue(val);
		writer.WriteEndElement();
	}

	public static void AddTagArray(XmlTextWriter writer, string key, IList valList)
	{
		string text = string.Empty;
		for (int i = 0; i < valList.Count; i++)
		{
			text += valList[i].ToString();
			if (i < valList.Count - 1)
			{
				text += ",";
			}
		}
		AddTagElement(writer, key, text);
	}

	public static int TagGetInt(XmlElement element, string key)
	{
		XmlNode xmlNode = element.SelectSingleNode(key);
		if (xmlNode == null)
		{
			UELogMan.LogError("Xml error : cannot find key " + key);
			return 0;
		}
		string innerText = xmlNode.InnerText;
		if (string.IsNullOrEmpty(innerText))
		{
			return 0;
		}
		int result = 0;
		int.TryParse(innerText, out result);
		return result;
	}

	public static string TagGetStr(XmlElement element, string key)
	{
		XmlNode xmlNode = element.SelectSingleNode(key);
		if (xmlNode == null)
		{
			UELogMan.LogError("Xml error : cannot find key " + key);
			return null;
		}
		return xmlNode.InnerText;
	}

	public static float TagGetFloat(XmlElement element, string key)
	{
		XmlNode xmlNode = element.SelectSingleNode(key);
		if (xmlNode == null)
		{
			UELogMan.LogError("Xml error : cannot find key " + key);
			return 0f;
		}
		string innerText = xmlNode.InnerText;
		if (string.IsNullOrEmpty(innerText))
		{
			return 0f;
		}
		float result = 0f;
		float.TryParse(innerText, out result);
		return result;
	}

	public static int[] TagGetIntArray(XmlElement element, string key)
	{
		XmlNode xmlNode = element.SelectSingleNode(key);
		if (xmlNode == null)
		{
			UELogMan.LogError("Xml error : cannot find key " + key);
			return new int[0];
		}
		string innerText = xmlNode.InnerText;
		if (string.IsNullOrEmpty(innerText))
		{
			return new int[0];
		}
		string[] array = innerText.Split(',');
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			int result = 0;
			int.TryParse(array[i], out result);
			array2[i] = result;
		}
		return array2;
	}

	public static float[] TagGetFloatArray(XmlElement element, string key)
	{
		XmlNode xmlNode = element.SelectSingleNode(key);
		if (xmlNode == null)
		{
			UELogMan.LogError("Xml error : cannot find key " + key);
			return new float[0];
		}
		string innerText = xmlNode.InnerText;
		if (string.IsNullOrEmpty(innerText))
		{
			return new float[0];
		}
		string[] array = innerText.Split(',');
		float[] array2 = new float[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			float result = 0f;
			float.TryParse(array[i], out result);
			array2[i] = result;
		}
		return array2;
	}

	public static Vector2[] TagGetPosArray(XmlElement element, string key)
	{
		XmlNode xmlNode = element.SelectSingleNode(key);
		if (xmlNode == null)
		{
			UELogMan.LogError("Xml error : cannot find key " + key);
			return new Vector2[0];
		}
		string innerText = xmlNode.InnerText;
		if (string.IsNullOrEmpty(innerText))
		{
			return new Vector2[0];
		}
		string[] array = innerText.Split(';');
		Vector2[] array2 = new Vector2[array.Length];
		int num = 0;
		string[] array3 = array;
		foreach (string text in array3)
		{
			string[] array4 = text.Split(',');
			if (array4.Length >= 2)
			{
				int result = 0;
				int.TryParse(array4[0], out result);
				int result2 = 0;
				int.TryParse(array4[1], out result2);
				array2[num] = new Vector2(result, result2);
			}
			num++;
		}
		return array2;
	}
}
