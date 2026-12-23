using System.Collections.Generic;
using System.Xml;
using UEEngine;
using UnityEngine;

public class UEWeaponEnhanceConf : UEXmlConfigBase
{
	public class SingleWeaponEhance
	{
		public string uiShowName;

		public int lv;

		public string effectTex;

		public Color weaponTintColor;

		public Vector2 tilling1;

		public Vector2 offset1;

		public string distortTex;

		public Vector2 tilling2;

		public Vector2 offset2;

		public Color tintColor;

		public float heatTime;

		public float strengthX;

		public float strengthY;

		public float speedX;

		public float speedY;

		public string bindEffectName;
	}

	public class WeaponEnhanceSetting
	{
		public int lv;

		public SingleWeaponEhance LeftWeapon;

		public SingleWeaponEhance RightWeapon;
	}

	public Dictionary<int, Dictionary<int, WeaponEnhanceSetting>> data = new Dictionary<int, Dictionary<int, WeaponEnhanceSetting>>();

	protected override void ParseData(XmlDocument document)
	{
		data.Clear();
		XmlElement xmlElement = document["root"];
		foreach (XmlElement item in xmlElement)
		{
			int key = UEXmlTools.GetInt(item, "id");
			Dictionary<int, WeaponEnhanceSetting> dictionary = new Dictionary<int, WeaponEnhanceSetting>();
			foreach (XmlElement item2 in item)
			{
				WeaponEnhanceSetting weaponEnhanceSetting = new WeaponEnhanceSetting();
				weaponEnhanceSetting.lv = UEXmlTools.GetInt(item2, "lv");
				foreach (XmlElement item3 in item2)
				{
					if (item3.Name == "leftweapon")
					{
						weaponEnhanceSetting.LeftWeapon = GetEhance(item3, weaponEnhanceSetting.lv);
					}
					else if (item3.Name == "rightweapon")
					{
						weaponEnhanceSetting.RightWeapon = GetEhance(item3, weaponEnhanceSetting.lv);
					}
				}
				dictionary.Add(weaponEnhanceSetting.lv, weaponEnhanceSetting);
			}
			data.Add(key, dictionary);
		}
	}

	private SingleWeaponEhance GetEhance(XmlElement element, int lv)
	{
		SingleWeaponEhance singleWeaponEhance = new SingleWeaponEhance();
		singleWeaponEhance.lv = lv;
		string key = string.Format("ENHANCE_LEVEL_{0}", singleWeaponEhance.lv);
		singleWeaponEhance.uiShowName = UEXmlConfigMan.GetInstance().GetConfigText(key);
		singleWeaponEhance.effectTex = UEXmlTools.GetStr(element, "effectTex", false);
		if (element.HasAttribute("weaponTintColor"))
		{
			string str = UEXmlTools.GetStr(element, "weaponTintColor", false);
			string[] array = str.Split(',');
			if (array.Length != 3)
			{
				UELogMan.LogError("weapon enhance xml, weaponTinColor error!");
				singleWeaponEhance.weaponTintColor = Color.black;
			}
				float r = 0f, g = 0f, b = 0f;
				float.TryParse(array[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out r);
				float.TryParse(array[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out g);
				float.TryParse(array[2], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out b);
				singleWeaponEhance.weaponTintColor = new Color(r, g, b, 1f);
		}
		else
		{
			singleWeaponEhance.weaponTintColor = Color.black;
		}
		singleWeaponEhance.tilling1 = new Vector2(UEXmlTools.GetInt(element, "tillingX1", false), UEXmlTools.GetInt(element, "tillingY1", false));
		singleWeaponEhance.offset1 = new Vector2(UEXmlTools.GetFloat(element, "offsetX1", false), UEXmlTools.GetFloat(element, "offsetY1", false));
		singleWeaponEhance.distortTex = UEXmlTools.GetStr(element, "distortTexture", false);
		singleWeaponEhance.tilling2 = new Vector2(UEXmlTools.GetInt(element, "tillingX2", false), UEXmlTools.GetInt(element, "tillingY2", false));
		singleWeaponEhance.offset2 = new Vector2(UEXmlTools.GetFloat(element, "offsetX2", false), UEXmlTools.GetFloat(element, "offsetY2", false));
		singleWeaponEhance.tintColor = new Color(UEXmlTools.GetFloat(element, "tintColorR", false), UEXmlTools.GetFloat(element, "tintColorG", false), UEXmlTools.GetFloat(element, "tintColorB", false), UEXmlTools.GetFloat(element, "tintColorA", false));
		singleWeaponEhance.heatTime = UEXmlTools.GetFloat(element, "heatTime", false);
		singleWeaponEhance.strengthX = UEXmlTools.GetFloat(element, "strengthX", false);
		singleWeaponEhance.strengthY = UEXmlTools.GetFloat(element, "strengthY", false);
		singleWeaponEhance.speedX = UEXmlTools.GetFloat(element, "scrollSpeedX", false);
		singleWeaponEhance.speedY = UEXmlTools.GetFloat(element, "scrollSpeedY", false);
		singleWeaponEhance.bindEffectName = UEXmlTools.GetStr(element, "bindEffectName", false);
		return singleWeaponEhance;
	}

	public WeaponEnhanceSetting GetSettingByProfAndLv(int prof, int lv)
	{
		Dictionary<int, WeaponEnhanceSetting> value = null;
		if (data.TryGetValue(prof, out value))
		{
			WeaponEnhanceSetting value2 = null;
			if (value.TryGetValue(lv, out value2))
			{
				return value2;
			}
		}
		return null;
	}

	public List<WeaponEnhanceSetting> GetProfEnhanceSettings(int prof)
	{
		Dictionary<int, WeaponEnhanceSetting> value = null;
		data.TryGetValue(prof, out value);
		if (value == null)
		{
			return null;
		}
		return new List<WeaponEnhanceSetting>(value.Values);
	}
}
