using System;
using System.IO;
using System.Xml;
using UEEngine;
using UnityEngine;

public abstract class UEXmlConfigBase
{
	public bool LoadData(TextAsset textAsset)
	{
		if (textAsset == null)
		{
			return false;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.IgnoreComments = true;
		XmlReader xmlReader = XmlReader.Create(new MemoryStream(textAsset.bytes), xmlReaderSettings);
		try
		{
			if (!(textAsset != null))
			{
				return false;
			}
			xmlDocument.Load(xmlReader);
		}
		catch (Exception ex)
		{
			UELogMan.LogError("Load " + textAsset.name + " error: " + ex.ToString());
			return false;
		}
		try
		{
			ParseData(xmlDocument);
		}
		catch (Exception ex2)
		{
			UELogMan.LogError("Parse Xml conf Error " + textAsset.name + " error: " + ex2.ToString());
			return false;
		}
		return true;
	}

	protected abstract void ParseData(XmlDocument document);
}
