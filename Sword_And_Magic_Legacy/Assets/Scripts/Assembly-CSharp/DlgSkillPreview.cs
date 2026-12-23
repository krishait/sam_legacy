using System.Collections.Generic;
using UEEngine;
using UEPlayerDef;
using UnityEngine;

public class DlgSkillPreview : Dlg3DViewPort
{
	public Transform playerModel;

	public Transform targetModel;

	public Transform camPos;

	private UEDemoPlayer avatar;

	private UENPC target;

	private int skillIndex;

	private int processIndex;

	private List<UESkill> playData = new List<UESkill>();

	private string aniName = string.Empty;

	private bool isResReady;

	private int lastBranch;

	private int lastBtnIndex;

	private int lastRune;

	private string innerActionName = string.Empty;

	private UECounter cnt = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		cnt.period = 2000u;
		cnt.Reset();
		if (UEGlobal.GetDemoPlayerMan() != null)
		{
			avatar = UEGlobal.GetDemoPlayerMan().GetDemoPlayer(25L);
			if ((avatar == null || !avatar.IsResComplete()) && playerModel != null)
			{
				UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
				UELoginRoleConf config = UEXmlConfigMan.GetInstance().GetConfig<UELoginRoleConf>(UEXmlConfigMan.ConfigType.LoginRole);
				if (config != null && hostPlayer != null)
				{
					UELoginRoleConf.CreateRoleInfo createRoleInfo = config.GetCreateRoleInfo(hostPlayer.Profession, hostPlayer.Gender);
					if (createRoleInfo != null)
					{
						DemoPlayerInfo demoPlayerInfo = new DemoPlayerInfo();
						demoPlayerInfo.pid = 25L;
						demoPlayerInfo.profession = createRoleInfo.prof;
						demoPlayerInfo.gender = createRoleInfo.gender;
						demoPlayerInfo.weaponId = createRoleInfo.weapon;
						demoPlayerInfo.skinId = (ushort)createRoleInfo.skin;
						if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.PLAYER_SKILL_PREVIEW))
						{
							avatar = UEGlobal.GetDemoPlayerMan().CreateDemoPlayer(demoPlayerInfo);
						}
					}
				}
			}
		}
		if (avatar != null)
		{
			avatar.SetPos(playerModel.position);
			avatar.SetDir(playerModel.forward);
		}
		if (targetModel != null)
		{
			target = new UENPC(null);
			if (target != null)
			{
				if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.NPC_SKILL_TARGET))
				{
					target.LoadNPCModel("Model&NPC&monster&XunLianJiaRen&XunLianJiaRen.mod");
				}
				target.SetPos(targetModel.position);
				target.SetDir(targetModel.forward);
			}
		}
		isResReady = false;
	}

	private void AfterResReady()
	{
		if (avatar != null && avatar.PlayerEntity != null && target != null)
		{
			avatar.Visible = true;
			UEActorEntity activeEntity = target.GetActiveEntity();
			if (activeEntity != null)
			{
				activeEntity.Visible = false;
			}
			if (avatar.PlayerEntity != null)
			{
				avatar.PlayerEntity.StopChannelAction(UEACTIONLAYER.SKILL_LAYER);
			}
			avatar.PlayAction(PLAYER_ACTION.ACT_FIGHT_STAND);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (avatar == null || target == null)
		{
			return;
		}
		if (!isResReady)
		{
			if (avatar.IsResReady(UEMODEL_TYPE.ENTITY) && target.IsResReady(UEMODEL_TYPE.ENTITY))
			{
				AfterResReady();
				isResReady = true;
				PlayAction(skillIndex, processIndex);
				PlayInnerAction();
			}
		}
		else if (playData.Count <= 0)
		{
			PlayInnerAction();
		}
		else
		{
			if (avatar.PlayerEntity == null || avatar.PlayerEntity.IsActionPlaying(aniName))
			{
				return;
			}
			if (processIndex >= playData[skillIndex].GetEssence().process_num)
			{
				if (skillIndex + 1 >= playData.Count)
				{
					if (!cnt.IsFull())
					{
						cnt.IncCounter((uint)(Time.deltaTime * 1000f));
					}
					else
					{
						skillIndex = 0;
						processIndex = 0;
						cnt.Reset();
					}
				}
				else
				{
					skillIndex++;
					processIndex = 0;
				}
			}
			else
			{
				processIndex++;
			}
			if (skillIndex >= 0 && skillIndex < playData.Count)
			{
				PlayAction(skillIndex, processIndex);
			}
		}
	}

	private void PlayInnerAction()
	{
		if (!string.IsNullOrEmpty(innerActionName) && avatar != null && avatar.PlayerEntity != null && !avatar.PlayerEntity.IsActionPlaying(innerActionName))
		{
			if (!cnt.IsFull())
			{
				cnt.IncCounter((uint)(Time.deltaTime * 1000f));
				return;
			}
			SkillATTParam att = new SkillATTParam(target.GetActiveEntity(), target.GetPos());
			avatar.PlayPreviewSkillAction(innerActionName, true, 0, att);
			cnt.Reset();
		}
	}

	private void PlayAction(int skillIndex, int processIndex)
	{
		if (!isResReady || playData.Count <= 0)
		{
			return;
		}
		UESkill uESkill = playData[skillIndex];
		SkillExpTypes.SKILL_PROCESS processByIndex = uESkill.GetProcessByIndex(processIndex);
		if (uESkill != null && processByIndex != null)
		{
			string actName = uESkill.GetActName(processIndex);
			if (!string.IsNullOrEmpty(actName) && avatar != null)
			{
				aniName = actName;
				SkillATTParam att = new SkillATTParam(target.GetActiveEntity(), target.GetPos());
				avatar.PlayPreviewSkillAction(aniName, true, 0, att);
				cnt.Reset();
			}
		}
	}

	public void PlaySkillPreview(int branch, int btnIndex, int rune)
	{
		if (lastBranch != branch || lastBtnIndex != btnIndex || lastRune != rune)
		{
			innerActionName = string.Empty;
			lastBranch = branch;
			lastBtnIndex = btnIndex;
			lastRune = rune;
			GetBtnSkills(UEGlobal.GetHostPlayer().Profession, lastBranch, lastBtnIndex, lastRune);
			skillIndex = 0;
			processIndex = 0;
			PlayAction(skillIndex, processIndex);
		}
	}

	public void PlayActionName(string actionName)
	{
		if (actionName != null && !innerActionName.Equals(actionName))
		{
			lastBranch = 0;
			lastBtnIndex = 0;
			lastRune = 0;
			playData.Clear();
			innerActionName = actionName;
			PlayInnerAction();
		}
	}

	private void GetBtnSkills(int profession, int branch, int btnIndex, int rune)
	{
		playData.Clear();
		UESkillShortcutConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UESkillShortcutConfig>(UEXmlConfigMan.ConfigType.SkillShortcut);
		if (config == null)
		{
			return;
		}
		SkillShortcutSet skillShortcutByProfessionAndBranch = config.GetSkillShortcutByProfessionAndBranch(profession, branch);
		if (skillShortcutByProfessionAndBranch == null)
		{
			return;
		}
		SkillMacro value = null;
		if (!skillShortcutByProfessionAndBranch.skillMacroDic.TryGetValue(btnIndex, out value))
		{
			return;
		}
		RuneSkill value2 = null;
		if (!value.runeSkillDic.TryGetValue(rune, out value2))
		{
			return;
		}
		for (int i = 0; i < value2.skillCellList.Count; i++)
		{
			UESkill uESkill = UESkill.CreateSkill(value2.skillCellList[i].skillId);
			if (uESkill != null)
			{
				playData.Add(uESkill);
			}
		}
	}

	public override void Close()
	{
		base.Close();
		DlgRoot.Instance.Reset3DViewCam();
		if (avatar != null && avatar.PlayerEntity != null)
		{
			avatar.PlayerEntity.StopChannelAction(UEACTIONLAYER.SKILL_LAYER);
		}
		if (target != null)
		{
			target.Release();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		InitViewPort();
		if (avatar != null)
		{
			avatar.Visible = true;
		}
		DlgRoot.Instance.Camera3DViewport.transform.localPosition = camPos.localPosition;
		DlgRoot.Instance.Camera3DViewport.transform.localRotation = camPos.localRotation;
		DlgRoot.Instance.Camera3DViewport.gameObject.SetActive(true);
	}

	public override void OnHide()
	{
		base.OnHide();
		if (avatar != null)
		{
			avatar.Visible = false;
		}
		if (target != null)
		{
			target.Visible = false;
		}
		DlgRoot.Instance.Reset3DViewCam();
		DlgRoot.Instance.Camera3DViewport.gameObject.SetActive(false);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		playData = null;
	}
}
