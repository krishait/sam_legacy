using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using UnityEngine;

public class UELoginRoleConf : UEXmlConfigBase
{
	public class SelectRoleInfo
	{
		public Vector3 pos;

		public Vector3 dir;

		public Vector3 camPos;

		public Vector3 camDir;
	}

	public class ROLE_OPEN
	{
		public const int INVALID = 0;

		public const int COMMING = 1;

		public const int OPEN = 2;
	}

	public class CreateRoleInfo
	{
		public int prof;

		public int gender;

		public int open;

		public Vector3 pos;

		public Vector3 dir;

		public uint skin;

		public uint weapon;

		public Vector3 camPos;

		public Vector3 camDir;

		public string camAnimPath;

		public string icon;
	}

	// <SkyActor model="Model&amp;NPC&amp;..." action="BenPao" center="(0, 20, 0)" radius="40" speed="10" .../>:
	// a model flying in circles above the login scene (LoginSkyActor).
	public class SkyActorInfo
	{
		public string model;

		public string action;

		public Vector3 center;

		public float radius = 40f;

		public float speed = 10f;

		public float scale = 1f;

		public float startAngle;

		public bool clockwise;

		public float bob;

		public float bobSpeed = 1f;

		public float yawOffset;

		public float animSpeed = 1f;
	}

	private List<CreateRoleInfo> mCreateRoleInfos = new List<CreateRoleInfo>();

	private List<SkyActorInfo> mSkyActors = new List<SkyActorInfo>();

	private SelectRoleInfo mSelectRoleInfo;

	protected override void ParseData(XmlDocument document)
	{
		XmlElement xmlElement = document["LoginRoleConf"];
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("SelectRoleConf");
		Vector3 zero = Vector3.zero;
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			mSelectRoleInfo = new SelectRoleInfo();
			XmlElement xmlElement2 = elementsByTagName[0] as XmlElement;
			if (xmlElement2 != null)
			{
				mSelectRoleInfo.pos = UEXmlTools.GetVector3(xmlElement2, "pos");
				zero = UEXmlTools.GetVector3(xmlElement2, "rotate");
				mSelectRoleInfo.dir = Quaternion.Euler(zero) * Vector3.forward;
				mSelectRoleInfo.camPos = UEXmlTools.GetVector3(xmlElement2, "campos");
				zero = UEXmlTools.GetVector3(xmlElement2, "camrotate");
				mSelectRoleInfo.camDir = Quaternion.Euler(zero) * Vector3.forward;
			}
		}
		ParseSkyActors(xmlElement);
		mCreateRoleInfos.Clear();
		elementsByTagName = xmlElement.GetElementsByTagName("CreateRoleList");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		XmlNode xmlNode = elementsByTagName[0];
		if (xmlNode == null)
		{
			return;
		}
		foreach (XmlElement item in xmlNode)
		{
			XmlNodeList elementsByTagName2 = item.GetElementsByTagName("Player");
			foreach (XmlElement item2 in elementsByTagName2)
			{
				CreateRoleInfo createRoleInfo = new CreateRoleInfo();
				createRoleInfo.prof = UEXmlTools.GetInt(item, "id");
				createRoleInfo.gender = UEXmlTools.GetInt(item2, "gender");
				createRoleInfo.open = UEXmlTools.GetInt(item2, "open");
				createRoleInfo.pos = UEXmlTools.GetVector3(item2, "pos");
				zero = UEXmlTools.GetVector3(item2, "rotate");
				createRoleInfo.dir = Quaternion.Euler(zero) * Vector3.forward;
				createRoleInfo.skin = UEXmlTools.GetUInt(item2, "skin");
				createRoleInfo.weapon = UEXmlTools.GetUInt(item2, "weapon");
				createRoleInfo.icon = UEXmlTools.GetStr(item2, "icon");
				XmlElement xmlElement5 = item2.SelectSingleNode("Camera") as XmlElement;
				if (xmlElement5 != null)
				{
					createRoleInfo.camPos = UEXmlTools.GetVector3(xmlElement5, "initpos");
					zero = UEXmlTools.GetVector3(xmlElement5, "initrotate");
					createRoleInfo.camDir = Quaternion.Euler(zero) * Vector3.forward;
				}
				XmlElement xmlElement6 = item2.SelectSingleNode("Animation") as XmlElement;
				if (xmlElement6 != null)
				{
					createRoleInfo.camAnimPath = xmlElement6.InnerText;
				}
				mCreateRoleInfos.Add(createRoleInfo);
			}
		}
	}

	public CreateRoleInfo GetCreateRoleInfo(int prof, int gender)
	{
		if (mCreateRoleInfos != null)
		{
			for (int i = 0; i < mCreateRoleInfos.Count; i++)
			{
				if (mCreateRoleInfos[i].prof == prof && mCreateRoleInfos[i].gender == gender)
				{
					return mCreateRoleInfos[i];
				}
			}
		}
		return null;
	}

	private void ParseSkyActors(XmlElement root)
	{
		mSkyActors.Clear();
		XmlNodeList list = root.GetElementsByTagName("SkyActor");
		if (list == null)
		{
			return;
		}
		foreach (XmlElement e in list)
		{
			if (e.GetAttribute("enable") == "0")
			{
				continue;
			}
			SkyActorInfo info = new SkyActorInfo();
			info.model = e.GetAttribute("model").Trim();
			info.action = e.GetAttribute("action").Trim();
			if (e.HasAttribute("center"))
			{
				info.center = UEXmlTools.GetVector3(e, "center");
			}
			info.radius = GetFloat(e, "radius", info.radius);
			info.speed = GetFloat(e, "speed", info.speed);
			info.scale = GetFloat(e, "scale", info.scale);
			info.startAngle = GetFloat(e, "startAngle", info.startAngle);
			info.clockwise = e.GetAttribute("clockwise") == "1";
			info.bob = GetFloat(e, "bob", info.bob);
			info.bobSpeed = GetFloat(e, "bobSpeed", info.bobSpeed);
			info.yawOffset = GetFloat(e, "yawOffset", info.yawOffset);
			info.animSpeed = GetFloat(e, "animSpeed", info.animSpeed);
			if (info.model != string.Empty)
			{
				mSkyActors.Add(info);
			}
		}
	}

	private static float GetFloat(XmlElement e, string name, float def)
	{
		float value;
		if (e.HasAttribute(name) && float.TryParse(e.GetAttribute(name).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
		{
			return value;
		}
		return def;
	}

	public List<SkyActorInfo> GetSkyActors()
	{
		return mSkyActors;
	}

	public SelectRoleInfo GetSelectRoleInfo()
	{
		return mSelectRoleInfo;
	}
}
