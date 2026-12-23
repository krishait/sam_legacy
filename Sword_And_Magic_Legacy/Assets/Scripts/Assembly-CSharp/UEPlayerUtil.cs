using UEEngine;
using UnityEngine;

public class UEPlayerUtil
{
	public const float PITCH_ANG_WING = 0.6981317f;

	public const float PUSH_PITCH_VEL_WING = 1.3962634f;

	private const int DUNGEON_INSTANCE_ID_BEGIN = 101;

	private const int DUNGEON_INSTANCE_ID_END = 500;

	public static string GetPlayerModelPath(int gender, int prof)
	{
		string arg = ((gender != 0) ? "female" : "male");
		string arg2 = string.Empty;
		switch (prof)
		{
		case 1:
			arg2 = "Warrior";
			break;
		case 2:
			arg2 = "Demon";
			break;
		case 3:
			arg2 = "Mage";
			break;
		case 5:
			arg2 = "Archer";
			break;
		case 4:
			arg2 = "Dancer";
			break;
		case 6:
			arg2 = "Duelist";
			break;
		}
		return string.Format("Model&Player&base&{0}&body&{1}.mod", arg, arg2);
	}

	public static string GetProfessionName(int prof)
	{
		return UEGlobal.GetString(GetProfChar(prof));
	}

	public static string GetLineDesc(int line)
	{
		return string.Format(UEGlobal.GetString("ROLE_LINE"), line);
	}

	public static string GetProfChar(int prof)
	{
		string result = null;
		switch (prof)
		{
		case 0:
			result = "INVALID";
			break;
		case 1:
			result = "WARRIOR";
			break;
		case 2:
			result = "DEMON";
			break;
		case 3:
			result = "MAGE";
			break;
		case 5:
			result = "ARCHER";
			break;
		case 4:
			result = "DANCER";
			break;
		case 6:
			result = "DUELIST";
			break;
		}
		return result;
	}

	public static string GetRealBranchName(int prof, int branch)
	{
		int profRealBranch = GetProfRealBranch(prof, branch);
		string result = null;
		switch (profRealBranch)
		{
		case 0:
			result = "WATER";
			break;
		case 1:
			result = "FIRE";
			break;
		case 2:
			result = "WIND";
			break;
		case 3:
			result = "BRIGHT";
			break;
		case 4:
			result = "DARK";
			break;
		}
		return result;
	}

	public static string GetGenderName(int gender)
	{
		return UEGlobal.GetString((gender != 0) ? "GENDER_FEMALE" : "GENDER_MALE");
	}

	public static string GetGenderIconName(int gender)
	{
		return (gender != 0) ? "appearance_female_btn_down" : "appearance_male_btn_down";
	}

	public static int GetProfGenderOpenState(int prof, int gender)
	{
		UELoginRoleConf config = UEXmlConfigMan.GetInstance().GetConfig<UELoginRoleConf>(UEXmlConfigMan.ConfigType.LoginRole);
		if (config == null)
		{
			return 0;
		}
		UELoginRoleConf.CreateRoleInfo createRoleInfo = config.GetCreateRoleInfo(prof, gender);
		if (createRoleInfo == null)
		{
			return 0;
		}
		return createRoleInfo.open;
	}

	public static int GetProfRealBranch(int prof, int branch)
	{
		int result = -1;
		int result2 = -1;
		switch (prof)
		{
		case 1:
			result = 2;
			result2 = 3;
			break;
		case 2:
			result = 4;
			result2 = 1;
			break;
		case 5:
			result = 0;
			result2 = 2;
			break;
		case 3:
			result = 1;
			result2 = 0;
			break;
		case 4:
			result = 3;
			result2 = 4;
			break;
		case 6:
			result = 2;
			result2 = 1;
			break;
		}
		switch (branch)
		{
		case 1:
			return result;
		case 2:
			return result2;
		default:
			return -1;
		}
	}

	public static float GetMoveActPlaySpeed(float speed, bool fighting)
	{
		float result = 1f;
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		if (specialIDConfig == null)
		{
			return result;
		}
		result = ((!fighting) ? (speed / specialIDConfig.playerRunSpeed) : (speed / specialIDConfig.playerBattleRunSpeed));
		UEMathUtil.ClampFloor(ref result, 0.5f);
		return result;
	}

	public static bool IsSpecialMapNeedToClearPlatformInfoOnJumpTo(int instanceId)
	{
		if (IsChaosMazeMapId(instanceId))
		{
			return true;
		}
		return false;
	}

	public static bool IsHostInSpecialMapForbidShowTaskFinish()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			return IsChaosMazeMapId(UEGlobal.GetCurWorld().InstanceID);
		}
		return false;
	}

	public static bool IsDungeonInstanceId(int instanceId)
	{
		return instanceId >= 101 && instanceId <= 500;
	}

	public static bool IsHostInInstance()
	{
		if (UEGlobal.GetCurWorld() != null)
		{
			return IsDungeonInstanceId(UEGlobal.GetCurWorld().InstanceID);
		}
		return false;
	}

	public static bool IsHostInChaosMazeMap()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			return IsChaosMazeMapId(UEGlobal.GetCurWorld().InstanceID);
		}
		return false;
	}

	public static bool IsHostInChaosMazePvPMap()
	{
		if (UEGlobal.GetCurWorld() == null)
		{
			return false;
		}
		int instanceID = UEGlobal.GetCurWorld().InstanceID;
		CHAOSMAZE_CONFIG chaosMazeConfig = UEDataUtil.GetChaosMazeConfig();
		if (chaosMazeConfig != null && chaosMazeConfig.Layers != null)
		{
			for (int i = 0; i < chaosMazeConfig.Layers.Length; i++)
			{
				if (chaosMazeConfig.Layers[i] != null && chaosMazeConfig.Layers[i].type == 0 && chaosMazeConfig.Layers[i].tid == instanceID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsHostInChaosMazePvEMap()
	{
		if (UEGlobal.GetCurWorld() == null)
		{
			return false;
		}
		int instanceID = UEGlobal.GetCurWorld().InstanceID;
		CHAOSMAZE_CONFIG chaosMazeConfig = UEDataUtil.GetChaosMazeConfig();
		if (chaosMazeConfig != null && chaosMazeConfig.Layers != null)
		{
			for (int i = 0; i < chaosMazeConfig.Layers.Length; i++)
			{
				if (chaosMazeConfig.Layers[i] != null && chaosMazeConfig.Layers[i].type == 1 && chaosMazeConfig.Layers[i].tid == instanceID)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsChaosMazeMapId(int instanceId)
	{
		CHAOSMAZE_CONFIG chaosMazeConfig = UEDataUtil.GetChaosMazeConfig();
		if (chaosMazeConfig != null && chaosMazeConfig.Layers != null)
		{
			for (int i = 0; i < chaosMazeConfig.Layers.Length; i++)
			{
				if (chaosMazeConfig.Layers[i] != null && chaosMazeConfig.Layers[i].tid == instanceId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsCanOpenWorldMap(bool isShowNotify = true)
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		if (curWorld == null || insanceConf == null)
		{
			return false;
		}
		InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(curWorld.InstanceID));
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null && homelandMan.IsInHomeInstance())
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_MAP_HOME"));
			}
			return false;
		}
		if (instanceInfo == null || string.IsNullOrEmpty(instanceInfo.mapPath))
		{
			if (isShowNotify)
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("CAN_NOT_OPEN_MAP"));
			}
			return false;
		}
		return true;
	}

	public static bool IsHostInPVEInstance()
	{
		return IsHostInInstance() && !IsHostInPVPInstance();
	}

	public static bool IsHostInNewbieInstance()
	{
		return IsHostInInstance() && UEGlobal.GetDungeon() != null && UEGlobal.GetDungeon().GetDungeonType() == UEDungeon.DUNGEON_TYPE.NEWBIE;
	}

	public static bool IsHostInPVPInstance()
	{
		if (!IsHostInInstance())
		{
			return false;
		}
		UEDungeon dungeon = UEGlobal.GetDungeon();
		if (dungeon == null)
		{
			return false;
		}
		if (dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.ARENA3V3 || dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.BATTLE || dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.CHAOS_WAR || dungeon.GetDungeonType() == UEDungeon.DUNGEON_TYPE.PLAYER_TRANSFORM)
		{
			return true;
		}
		return false;
	}

	public static bool IsHostInLeagueWarRegion()
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null)
		{
			return curWorld.IsInLeagueWarRegion();
		}
		return false;
	}

	public static string GetHeadIcon(int prof, int gender)
	{
		UELoginRoleConf config = UEXmlConfigMan.GetInstance().GetConfig<UELoginRoleConf>(UEXmlConfigMan.ConfigType.LoginRole);
		if (config != null)
		{
			UELoginRoleConf.CreateRoleInfo createRoleInfo = config.GetCreateRoleInfo(prof, gender);
			if (createRoleInfo != null)
			{
				return createRoleInfo.icon;
			}
		}
		return string.Empty;
	}

	public static string GetProfWeaponEffectParentName(int prof)
	{
		if (prof == 2)
		{
			return "CC_Weapon";
		}
		return "CC_Base";
	}

	public static void HandelWeaponEnhanceData(GameObject weaponObj, int prof, Texture effectTex, Texture distortTex, UEWeaponEnhanceConf.SingleWeaponEhance settings, int LV, ref UEEffect effect, ref UEEffect effect2)
	{
		if (weaponObj == null || settings == null)
		{
			return;
		}
		UEGameObjectUtil.FixObjectShaders(weaponObj);
		MeshRenderer[] componentsInChildren = weaponObj.GetComponentsInChildren<MeshRenderer>(true);
		MeshRenderer meshRenderer = ((componentsInChildren.Length <= 0) ? null : componentsInChildren[0]);
		if (meshRenderer != null)
		{
			Material sharedMaterial = meshRenderer.sharedMaterial;
			if (sharedMaterial != null && sharedMaterial.shader != null)
			{
				bool isWingShader = sharedMaterial.shader.name.Contains("UE/Wing/Wing");
				if (!sharedMaterial.shader.name.Contains("UE/Weapon/Weapon") && !sharedMaterial.shader.name.Contains("UE/Weapon/Weapon_cull_off") && !isWingShader)
				{
					string targetShaderName = (prof == 2 || prof == 4) ? "UE/Weapon/Weapon_cull_off" : "UE/Weapon/Weapon";
					Shader targetShader = UEMacroConf.GetShader(targetShaderName) ?? Shader.Find(targetShaderName);
					if (targetShader != null)
					{
						meshRenderer.material.shader = targetShader;
					}
				}
				Material material = meshRenderer.material;
				if (material.shader != null && (material.shader.name.Contains("UE/Weapon/Weapon") || material.shader.name.Contains("UE/Weapon/Weapon_cull_off") || material.shader.name.Contains("UE/Wing/Wing")))
				{
					if (LV == 0)
					{
						ResetWeaponMaterialData(material);
					}
					else
					{
						SetWeaponMaterialEnhanceData(material, settings, effectTex, distortTex);
					}
				}
				else
				{
					UELogMan.LogError("weapon shader error! weapon name " + weaponObj.name + " shader is " + sharedMaterial.shader.name);
				}
			}
			else
			{
				UELogMan.LogError("weapon renderer is null or shader is null!");
			}
		}
		switch (prof)
		{
		case 1:
		case 2:
		case 3:
		case 4:
		case 6:
		{
			string name = "CC_Base";
			if (prof == 2 || prof == 6)
			{
				name = "CC_Weapon";
			}
			Transform gameObjectTransform3 = UEGameObjectUtil.GetGameObjectTransform(weaponObj, name);
			SetWeaponEffect(gameObjectTransform3, settings.bindEffectName, ref effect2);
			break;
		}
		case 5:
		{
			Transform gameObjectTransform = UEGameObjectUtil.GetGameObjectTransform(weaponObj, "CC_Base");
			SetWeaponEffect(gameObjectTransform, settings.bindEffectName, ref effect);
			Transform gameObjectTransform2 = UEGameObjectUtil.GetGameObjectTransform(weaponObj, "CC_Base001");
			SetWeaponEffect(gameObjectTransform2, settings.bindEffectName, ref effect2);
			break;
		}
		}
	}

	private static void SetWeaponEffect(Transform effectRoot, string effectPathName, ref UEEffect effect)
	{
		if (effectRoot != null)
		{
			if (effect != null)
			{
				effect.Destroy();
				effect = null;
			}
			if (!string.IsNullOrEmpty(effectPathName))
			{
				effect = new UEEffect();
				effect.Parent = effectRoot;
				effect.PathName = "Effect&weapon_shengji&Prefabs&" + effectPathName;
				effect.LoadType = UEENTITY_LOAD_TYPE.NO_WAITING;
				effect.Visible = true;
				effect.FollowBindPoint = true;
				effect.Scale = Vector3.one;
				effect.Load();
			}
		}
	}

	private static void ResetWeaponMaterialData(Material mat)
	{
		if (!(mat == null))
		{
			mat.SetTexture("_effectMap", null);
			mat.SetTexture("_NoiseTex", null);
		}
	}

	private static void SetWeaponMaterialEnhanceData(Material mat, UEWeaponEnhanceConf.SingleWeaponEhance setting, Texture effectTex, Texture distortTex)
	{
		if (!(mat == null) && setting != null)
		{
			mat.SetTexture("_effectMap", effectTex);
			mat.SetTextureScale("_effectMap", setting.tilling1);
			mat.SetTextureOffset("_effectMap", setting.offset1);
			mat.SetTexture("_NoiseTex", distortTex);
			mat.SetTextureScale("_NoiseTex", setting.tilling2);
			mat.SetTextureOffset("_NoiseTex", setting.offset2);
			mat.SetColor("_tintColor", setting.tintColor);
			mat.SetFloat("_HeatTime", setting.heatTime);
			mat.SetFloat("_ForceX", setting.strengthX);
			mat.SetFloat("_ForceY", setting.strengthY);
			mat.SetFloat("_ScrollX", setting.speedX);
			mat.SetFloat("_ScrollY", setting.speedY);
			mat.SetColor("_weaponTintColor", setting.weaponTintColor);
		}
	}

	public static string GetProfIcon(int prof)
	{
		string result = null;
		switch (prof)
		{
		case 0:
			result = string.Empty;
			break;
		case 1:
			result = "Common_Prof_Ico_1";
			break;
		case 2:
			result = "Common_Prof_Ico_2";
			break;
		case 3:
			result = "Common_Prof_Ico_3";
			break;
		case 5:
			result = "Common_Prof_Ico_4";
			break;
		case 4:
			result = "Common_Prof_Ico_5";
			break;
		case 6:
			result = "Common_Prof_Ico_6";
			break;
		}
		return result;
	}

	public static string GetRankSprite(int rank)
	{
		string text = null;
		switch (rank)
		{
		case 1:
			return "common_rank_first_ico";
		case 2:
			return "common_rank_second_ico";
		case 3:
			return "common_rank_third_ico";
		default:
			return "common_rank_after_ico";
		}
	}

	public static bool DoHaveDoubleWeapon(int prof)
	{
		if (prof == 2 || prof == 6)
		{
			return true;
		}
		return false;
	}

	public static float GetExp(out long curExp, out long needExp)
	{
		curExp = 0L;
		needExp = 0L;
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		PLAYER_LEVELEXP_CONFIG playerLevelExpConfig = UEDataUtil.GetPlayerLevelExpConfig();
		if (hostPlayer != null && playerLevelExpConfig != null && playerLevelExpConfig.player_levels != null && hostPlayer.Level >= 0 && hostPlayer.Level < playerLevelExpConfig.player_levels.Length)
		{
			needExp = playerLevelExpConfig.player_levels[hostPlayer.Level].need_exp;
			curExp = hostPlayer.ExtProp.exp;
			return (float)curExp / (float)needExp;
		}
		return 0f;
	}

	public static int GetFatigueLevel(int fatigue)
	{
		int i = 0;
		FATIGUE_CONFIG fatigueConfig = UEDataUtil.GetFatigueConfig();
		if (fatigueConfig == null)
		{
			return i;
		}
		for (; i < 2 && fatigue >= fatigueConfig.level_data[i].fatigue_value; i++)
		{
		}
		return i;
	}

	public static void CheckCanReceiveLeagueWarTask()
	{
		UEHostTask hostTaskMan = UEGlobal.GetHostTaskMan();
		if (hostTaskMan == null)
		{
			return;
		}
		LEAGUE_ACTIVITY_CONFIG leagueActivityConfig = UEDataUtil.GetLeagueActivityConfig();
		if (leagueActivityConfig != null && hostTaskMan.CheckCanReceiveTaskMannually((uint)leagueActivityConfig.freewar_buff_task_id))
		{
			DlgNewTaskNotify dlgNewTaskNotify = UEGlobal.GetUIMan().OpenDialog<DlgNewTaskNotify>();
			if (dlgNewTaskNotify != null)
			{
				dlgNewTaskNotify.AddNewTask((uint)leagueActivityConfig.freewar_buff_task_id);
			}
		}
	}
}
