using System.Collections.Generic;
using System.Xml;
using UEEngine;
using UnityEngine;

public class UEInstance : UEXmlConfigBase
{
	public Dictionary<int, InstanceInfo> _instanceContainer = new Dictionary<int, InstanceInfo>();

	public InstanceInfo GetInstanceInfo(int instanceId)
	{
		InstanceInfo value = null;
		_instanceContainer.TryGetValue(instanceId, out value);
		if (value == null)
		{
			UELogMan.LogError("couldn't get the instance info, id = " + instanceId);
		}
		return value;
	}

	protected override void ParseData(XmlDocument document)
	{
		_instanceContainer.Clear();
		XmlElement xmlElement = document["InstanceList"];
		foreach (XmlElement item in xmlElement)
		{
			InstanceInfo instanceInfo = new InstanceInfo();
			instanceInfo.InstID = UEXmlTools.GetInt(item, "id");
			string key = string.Format("INST_NAME_{0}", instanceInfo.InstID);
			instanceInfo.Name = UEXmlConfigMan.GetInstance().GetConfigText(key);
			instanceInfo.NameEn = UEXmlTools.GetStr(item, "nameEn", false);
			instanceInfo.NoSceneOpen = UEXmlTools.GetBool(item, "noSceneOpen", false);
			instanceInfo.DataSet = UEXmlTools.GetUInt(item, "dataSetID");
			instanceInfo.needLv = UEXmlTools.GetInt(item, "needlevel", false);
			instanceInfo.canswitchLine = ((UEXmlTools.GetInt(item, "canswitchline", false) > 0) ? true : false);
			instanceInfo.showpitcar = ((UEXmlTools.GetInt(item, "showpitcar", false) > 0) ? true : false);
			instanceInfo.leagueWarLine = UEXmlTools.GetInt(item, "leagueWarLine", false);
			instanceInfo.ForbidRide = ((UEXmlTools.GetInt(item, "forbidride", false) > 0) ? true : false);
			instanceInfo.isForbidSendPos = UEXmlTools.GetBool(item, "isForbidSendPos", false);
			instanceInfo.NoLoading = UEXmlTools.GetBool(item, "noLoading", false);
			instanceInfo.Path = item.SelectSingleNode("path").InnerText;
			instanceInfo.BackMusic = item.SelectSingleNode("music").InnerText;
			foreach (XmlElement item2 in item)
			{
				if (item2.Name == "bloom")
				{
					instanceInfo.bloomParam = new InstanceInfo.BloomParam();
					instanceInfo.bloomParam.bloomIntensity = UEXmlTools.GetFloat(item2, "intensity");
					instanceInfo.bloomParam.bloomThreshhold = UEXmlTools.GetFloat(item2, "threshhold");
					instanceInfo.bloomParam.bloomThreshholdColor = default(Color);
					instanceInfo.bloomParam.bloomThreshholdColor.r = (float)UEXmlTools.GetInt(item2, "r") / 255f;
					instanceInfo.bloomParam.bloomThreshholdColor.g = (float)UEXmlTools.GetInt(item2, "g") / 255f;
					instanceInfo.bloomParam.bloomThreshholdColor.b = (float)UEXmlTools.GetInt(item2, "b") / 255f;
					instanceInfo.bloomParam.bloomBlurIterations = UEXmlTools.GetInt(item2, "iteration_Int");
					instanceInfo.bloomParam.bloomBlurSpread = UEXmlTools.GetFloat(item2, "blurSpread");
				}
				else if (item2.Name == "shadow")
				{
					instanceInfo.shadowRotationX = UEXmlTools.GetFloat(item2, "rotationX", false);
					instanceInfo.shadowRotationY = UEXmlTools.GetFloat(item2, "rotationY", false);
					if (item2.HasAttribute("enable"))
					{
						instanceInfo.shadowEnable = UEXmlTools.GetInt(item2, "enable") != 0;
					}
				}
				else if (item2.Name == "transPoint")
				{
					InstanceInfo.TransPoint transPoint = new InstanceInfo.TransPoint();
					transPoint.id = UEXmlTools.GetInt(item2, "id");
					transPoint.pos = default(Vector3);
					transPoint.pos.x = UEXmlTools.GetFloat(item2, "posX");
					transPoint.pos.y = UEXmlTools.GetFloat(item2, "posY");
					transPoint.pos.z = UEXmlTools.GetFloat(item2, "posZ");
					transPoint.radius = UEXmlTools.GetFloat(item2, "radius");
					instanceInfo.transPointList.Add(transPoint);
				}
				else if (item2.Name == "leagueWarPoint")
				{
					instanceInfo.leagueWarPoint.x = UEXmlTools.GetFloat(item2, "posX", false);
					instanceInfo.leagueWarPoint.y = UEXmlTools.GetFloat(item2, "posY", false);
					instanceInfo.leagueWarPoint.z = UEXmlTools.GetFloat(item2, "posZ", false);
				}
				else if (item2.Name == "nameText")
				{
					instanceInfo.showPlayerName = UEXmlTools.GetInt(item2, "playerNameShow") > 0;
				}
				else if (item2.Name == "mapPostion")
				{
					instanceInfo.mapPath = UEXmlTools.GetStr(item2, "img");
					instanceInfo.coordinaterLD = default(Vector3);
					instanceInfo.coordinaterLD.x = UEXmlTools.GetFloat(item2, "leftDownPosX");
					instanceInfo.coordinaterLD.z = UEXmlTools.GetFloat(item2, "leftDownPosZ");
					instanceInfo.coordinaterRU = default(Vector3);
					instanceInfo.coordinaterRU.x = UEXmlTools.GetFloat(item2, "rightUpX");
					instanceInfo.coordinaterRU.z = UEXmlTools.GetFloat(item2, "rightUpZ");
					instanceInfo.coordinaterLU = default(Vector3);
					instanceInfo.coordinaterLU.x = UEXmlTools.GetFloat(item2, "leftUpX");
					instanceInfo.coordinaterLU.z = UEXmlTools.GetFloat(item2, "leftUpZ");
					instanceInfo.mapWidth = UEXmlTools.GetFloat(item2, "width");
					instanceInfo.mapHeight = UEXmlTools.GetFloat(item2, "height");
					instanceInfo.mapPos = default(Vector2);
					instanceInfo.mapPos.x = UEXmlTools.GetFloat(item2, "mapPosX");
					instanceInfo.mapPos.y = UEXmlTools.GetFloat(item2, "mapPosY");
					instanceInfo.mapScale = UEXmlTools.GetFloat(item2, "scale");
					instanceInfo.IsShowInMap = UEXmlTools.GetFloat(item2, "IsShowInWorldMap") == 1f;
				}
				else if (item2.Name == "mapPoint")
				{
					InstanceInfo.MapPoint mapPoint = new InstanceInfo.MapPoint();
					mapPoint.id = UEXmlTools.GetInt(item2, "ptid");
					string key2 = string.Format("INST_{0}_POINT_{1}", instanceInfo.InstID, mapPoint.id);
					mapPoint.name = UEXmlConfigMan.GetInstance().GetConfigText(key2);
					mapPoint.pos = default(Vector3);
					mapPoint.pos.x = UEXmlTools.GetFloat(item2, "posX");
					mapPoint.pos.y = UEXmlTools.GetFloat(item2, "posY");
					mapPoint.pos.z = UEXmlTools.GetFloat(item2, "posZ");
					mapPoint.imgPath = UEXmlTools.GetStr(item2, "img");
					mapPoint.showInList = UEXmlTools.GetInt(item2, "showInList") != 0;
					mapPoint.homeTid = UEXmlTools.GetInt(item2, "home_tid", false);
					instanceInfo.mapPointList.Add(mapPoint);
				}
				else if (item2.Name == "pathMovePoint")
				{
					InstanceInfo.PathMovePoint pathMovePoint = new InstanceInfo.PathMovePoint();
					pathMovePoint.id = UEXmlTools.GetInt(item2, "id");
					pathMovePoint.pos = default(Vector3);
					pathMovePoint.pos.x = UEXmlTools.GetFloat(item2, "posX");
					pathMovePoint.pos.y = UEXmlTools.GetFloat(item2, "posY");
					pathMovePoint.pos.z = UEXmlTools.GetFloat(item2, "posZ");
					pathMovePoint.tpos = default(Vector3);
					pathMovePoint.tpos.x = UEXmlTools.GetFloat(item2, "tposX");
					pathMovePoint.tpos.y = UEXmlTools.GetFloat(item2, "tposY");
					pathMovePoint.tpos.z = UEXmlTools.GetFloat(item2, "tposZ");
					pathMovePoint.targetId = new List<int>();
					string str = UEXmlTools.GetStr(item2, "targetId");
					string[] array = str.Split(',');
					for (int i = 0; i < array.Length; i++)
					{
						int result = 0;
						if (int.TryParse(array[i], out result))
						{
							pathMovePoint.targetId.Add(result);
						}
					}
					instanceInfo.pathMovePointDic[pathMovePoint.id] = pathMovePoint;
				}
				else if (item2.Name == "HangUp")
				{
					if (item2.HasAttribute("enable"))
					{
						instanceInfo.hangUpTickEnable = UEXmlTools.GetInt(item2, "enable") != 0;
					}
					if (item2.HasAttribute("autoClickReady"))
					{
						instanceInfo.autoClickReadyTick = UEXmlTools.GetUInt(item2, "autoClickReady", false);
					}
					if (item2.HasAttribute("clickInTick"))
					{
						instanceInfo.clickInTick = UEXmlTools.GetUInt(item2, "clickInTick", false);
					}
					if (item2.HasAttribute("autoInTick"))
					{
						instanceInfo.autoInTick = UEXmlTools.GetUInt(item2, "autoInTick", false);
					}
				}
			}
			if (!_instanceContainer.ContainsKey(instanceInfo.InstID))
			{
				_instanceContainer.Add(instanceInfo.InstID, instanceInfo);
			}
			else
			{
				UELogMan.LogError("Load UEInstance data error :\u3000instanceContainer.ContainsKey, instanceInfo.InstID == " + instanceInfo.InstID);
			}
		}
	}
}
