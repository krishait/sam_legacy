using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgSwitchProf : DlgPanel
{
	[Serializable]
	public class BranchEffect
	{
		public Color color;

		public string effetPathSmall;
	}

	public UILabel _leftBranchDes;

	public UILabel _leftBranchName;

	public DlgButton _leftBranchBtn;

	public Camera _leftCam;

	public Transform _leftCamTL;

	public Transform _leftCamBR;

	public Transform _leftModelRoot;

	public UEDemoPlayer _leftModel;

	public UILabel _rightBranchDes;

	public UILabel _rightBranchName;

	public DlgButton _rightBranchBtn;

	public Camera _rightCam;

	public Transform _rightCamTL;

	public Transform _rightCamBR;

	public Transform _rightModelRoot;

	public UEDemoPlayer _rightModel;

	public UISprite[] _professionIcon;

	public UIWidget[] BranchColorWidgets1;

	public UIWidget[] BranchColorWidgets2;

	public BranchEffect[] BranchEffects;

	public GameObject[] _effectNode;

	public UILabel Tip;

	private UIDataSwitchProf _data;

	public override void OnInit()
	{
		base.OnInit();
		SetBranch();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		List<UIDataSwitchProf> lstSwitchProf = UIDataUtil.GetLstSwitchProf();
		if (lstSwitchProf == null || lstSwitchProf.Count < 1)
		{
			return;
		}
		for (int i = 0; i < lstSwitchProf.Count; i++)
		{
			if (lstSwitchProf[i].prof == hostPlayer.Profession)
			{
				_data = lstSwitchProf[i];
				break;
			}
		}
		ResetData();
		if (_data != null)
		{
			RefreshData();
		}
		Tip.active = false;
	}

	private void ResetData()
	{
		if (_leftBranchName != null)
		{
			_leftBranchName.text = string.Empty;
		}
		if (_leftBranchDes != null)
		{
			_leftBranchDes.text = string.Empty;
		}
		if (_rightBranchName != null)
		{
			_rightBranchName.text = string.Empty;
		}
		if (_rightBranchDes != null)
		{
			_rightBranchDes.text = string.Empty;
		}
	}

	private void RefreshData()
	{
		if (_data == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (_leftBranchName != null)
		{
			_leftBranchName.text = _data.branchNameLeft;
		}
		if (_leftBranchDes != null)
		{
			_leftBranchDes.text = _data.branchDesLeft;
		}
		if (_rightBranchName != null)
		{
			_rightBranchName.text = _data.branchNameRight;
		}
		if (_rightBranchDes != null)
		{
			_rightBranchDes.text = _data.branchDesRight;
		}
		if (_leftBranchBtn != null)
		{
			_leftBranchBtn.SetOnClickCallback(OnClickLeftBranch);
		}
		if (_rightBranchBtn != null)
		{
			_rightBranchBtn.SetOnClickCallback(OnClickRightBranch);
		}
		if (_leftCam != null && _leftCamBR != null && _leftCamTL != null)
		{
			_leftCam.clearFlags = CameraClearFlags.Depth;
			_leftCam.cullingMask = (1 << LayerMask.NameToLayer("Default")) | 0x200;
			UIViewport orAddComponent = UEMonoTools.GetOrAddComponent<UIViewport>(_leftCam.gameObject);
			if (orAddComponent != null)
			{
				orAddComponent.sourceCamera = DlgRoot.Instance.Camera2D;
				orAddComponent.topLeft = _leftCamTL;
				orAddComponent.bottomRight = _leftCamBR;
			}
		}
		if (_rightCam != null && _rightCamBR != null && _rightCamTL != null)
		{
			_rightCam.clearFlags = CameraClearFlags.Depth;
			_rightCam.cullingMask = (1 << LayerMask.NameToLayer("Default")) | 0x200;
			UIViewport orAddComponent2 = UEMonoTools.GetOrAddComponent<UIViewport>(_rightCam.gameObject);
			if (orAddComponent2 != null)
			{
				orAddComponent2.sourceCamera = DlgRoot.Instance.Camera2D;
				orAddComponent2.topLeft = _rightCamTL;
				orAddComponent2.bottomRight = _rightCamBR;
			}
		}
		UEDemoPlayerMan demoPlayerMan = UEGlobal.GetDemoPlayerMan();
		if (demoPlayerMan != null)
		{
			DemoPlayerInfo demoPlayerInfo = new DemoPlayerInfo();
			demoPlayerInfo.pid = 27L;
			demoPlayerInfo.gender = hostPlayer.Gender;
			demoPlayerInfo.profession = hostPlayer.Profession;
			demoPlayerInfo.skinId = (uint)_data.skinLeft;
			demoPlayerInfo.weaponId = (uint)_data.weaponLeft;
			demoPlayerInfo.horcruxId = hostPlayer.HorcruxId;
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.PLAYER_SWITCH_PROF))
			{
				_leftModel = demoPlayerMan.CreateDemoPlayer(demoPlayerInfo);
			}
			if (_leftModel != null && _leftModelRoot != null)
			{
				_leftModel.ObjTransform.parent = _leftModelRoot;
				_leftModel.ObjTransform.localPosition = Vector3.zero;
				_leftModel.ObjTransform.localRotation = Quaternion.identity;
			}
			DemoPlayerInfo demoPlayerInfo2 = new DemoPlayerInfo();
			demoPlayerInfo2.pid = 28L;
			demoPlayerInfo2.gender = hostPlayer.Gender;
			demoPlayerInfo2.profession = hostPlayer.Profession;
			demoPlayerInfo2.horcruxId = hostPlayer.HorcruxId;
			demoPlayerInfo2.skinId = (uint)_data.skinRight;
			demoPlayerInfo2.weaponId = (uint)_data.weaponRight;
			if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.PLAYER_SWITCH_PROF))
			{
				_rightModel = demoPlayerMan.CreateDemoPlayer(demoPlayerInfo2);
			}
			if (_rightModel != null && _rightModelRoot != null)
			{
				_rightModel.ObjTransform.parent = _rightModelRoot;
				_rightModel.ObjTransform.localPosition = Vector3.zero;
				_rightModel.ObjTransform.localRotation = Quaternion.identity;
			}
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (_leftModel != null)
		{
			_leftModel.Visible = false;
		}
		if (_rightModel != null)
		{
			_rightModel.Visible = false;
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (_leftModel != null)
		{
			_leftModel.Visible = false;
		}
		if (_rightModel != null)
		{
			_rightModel.Visible = false;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (_leftModel != null)
		{
			_leftModel.Release();
			_leftModel = null;
		}
		if (_rightModel != null)
		{
			_rightModel.Release();
			_rightModel = null;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (_data == null)
		{
			return;
		}
		if (_leftModel != null && _leftModel.IsResComplete())
		{
			if (!_leftModel.Visible)
			{
				_leftModel.Visible = true;
			}
			if (_leftModel.PlayerEntity != null)
			{
				_leftModel.PlayerEntity.Update();
				if (!_leftModel.PlayerEntity.IsActionPlaying(_data.animationLeft))
				{
					_leftModel.PlaySkillAction(_data.animationLeft);
				}
			}
		}
		if (_rightModel == null || !_rightModel.IsResComplete())
		{
			return;
		}
		if (!_rightModel.Visible)
		{
			_rightModel.Visible = true;
		}
		if (_rightModel.PlayerEntity != null)
		{
			_rightModel.PlayerEntity.Update();
			if (!_rightModel.PlayerEntity.IsActionPlaying(_data.animationRight))
			{
				_rightModel.PlaySkillAction(_data.animationRight);
			}
		}
	}

	private void OnClickLeftBranch()
	{
		if (_data != null)
		{
			UEC2SCmd.CmdSwitchBranch(_data.branchLeft);
			Close();
		}
	}

	private void OnClickRightBranch()
	{
		if (_data != null)
		{
			UEC2SCmd.CmdSwitchBranch(_data.branchRight);
			Close();
		}
	}

	private bool CheckCoolTime(bool isShowNotify = true)
	{
		UEHostCoolTime coolTimeMan = UEGlobal.GetCoolTimeMan();
		if (coolTimeMan != null)
		{
			UEHostCoolTime.CoolTime localCoolTime = coolTimeMan.GetLocalCoolTime(0);
			if (localCoolTime == null)
			{
				return true;
			}
			if (localCoolTime.CurTime > 0)
			{
				if (isShowNotify)
				{
					UEGlobal.ShowNotify(UEGlobal.GetString("LOCAL_COOLTIME_SWITCHBRANCH"));
				}
				return false;
			}
		}
		return true;
	}

	public void SetBranch()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			switch (hostPlayer.Profession)
			{
			case 1:
				_professionIcon[0].spriteName = "skill_wind_ico";
				_professionIcon[1].spriteName = "skill_light_ico";
				break;
			case 2:
				_professionIcon[0].spriteName = "skill_dark_ico";
				_professionIcon[1].spriteName = "skill_fire_ico";
				break;
			case 3:
				_professionIcon[0].spriteName = "skill_fire_ico";
				_professionIcon[1].spriteName = "skill_ice_ico";
				break;
			case 4:
				_professionIcon[0].spriteName = "skill_light_ico";
				_professionIcon[1].spriteName = "skill_dark_ico";
				break;
			case 5:
				_professionIcon[0].spriteName = "skill_ice_ico";
				_professionIcon[1].spriteName = "skill_wind_ico";
				break;
			case 6:
				_professionIcon[0].spriteName = "skill_wind_ico";
				_professionIcon[1].spriteName = "skill_fire_ico";
				break;
			}
			UEGlobal.AddUIEffect(GetBranchEffect(1).effetPathSmall, _effectNode[0].transform);
			UEGlobal.AddUIEffect(GetBranchEffect(2).effetPathSmall, _effectNode[1].transform);
			SetBranchColor(1);
			SetBranchColor(2);
		}
	}

	private void SetBranchColor(int branch)
	{
		BranchEffect branchEffect = GetBranchEffect(branch);
		if (branchEffect == null)
		{
			return;
		}
		switch (branch)
		{
		case 1:
		{
			for (int j = 0; j < BranchColorWidgets1.Length; j++)
			{
				if (BranchColorWidgets1[j] != null)
				{
					BranchColorWidgets1[j].color = branchEffect.color;
				}
			}
			break;
		}
		case 2:
		{
			for (int i = 0; i < BranchColorWidgets2.Length; i++)
			{
				if (BranchColorWidgets2[i] != null)
				{
					BranchColorWidgets2[i].color = branchEffect.color;
				}
			}
			break;
		}
		}
	}

	public BranchEffect GetBranchEffect(int branch)
	{
		int profRealBranch = UEPlayerUtil.GetProfRealBranch(UEGlobal.GetHostPlayer().Profession, branch);
		if (BranchEffects != null && profRealBranch >= 0 && profRealBranch < BranchEffects.Length)
		{
			return BranchEffects[profRealBranch];
		}
		return null;
	}

	public void ShowTip()
	{
		Tip.active = true;
	}
}
