using System.Text;
using UnityEngine;

public class DlgHostPlayer : DlgChild
{
	public UILabel _lv;

	public UILabel _hp;

	public UILabel _pvpModel;

	public DlgHPProgress _hpBar;

	public GameObject _warning;

	public DlgButton _prof;

	public UISprite _profSp;

	public float _warningHp = 0.2f;

	public GameObject[] FatigueLevel;

	public UISprite VipSprite;

	public GameObject ElementPowerObj;

	public DlgButton VipBtn;

	public DlgPlayerRage _hostRage;

	private int mLevel = -1;

	private int mHp = -1;

	private StringBuilder builder = new StringBuilder();

	public override void OnInit()
	{
		base.OnInit();
		_prof.SetOnClickCallback(OnClickHandler);
		UpdateVip();
		if (VipBtn != null)
		{
			VipBtn.SetOnClickCallback(OnVipBtnClick);
		}
		if (_hostRage != null)
		{
			_hostRage.SetPlayerId(UEGlobal.GetHostPlayerID());
		}
	}

	public void UpdateVip()
	{
		if (!(VipSprite != null))
		{
			return;
		}
		VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
		if (vipConfig == null)
		{
			return;
		}
		UEHostVip vipInfo = UEGlobal.GetVipInfo();
		if (vipInfo == null)
		{
			return;
		}
		bool flag = true;
		if (vipInfo.VipLevel < 0 || vipInfo.VipLevel >= vipConfig.level_conf.Length || vipConfig.level_conf[vipInfo.VipLevel].portrait_path == 0)
		{
			flag = false;
		}
		if (VipBtn != null)
		{
			VipBtn.Show(flag);
		}
		if (VipSprite != null)
		{
			VipSprite.gameObject.SetActive(flag);
			if (flag)
			{
				UEUITools.SetSpriteName(VipSprite, UIUtility.GetIconName((uint)vipConfig.level_conf[vipInfo.VipLevel].portrait_path));
			}
		}
	}

	private void OnClickHandler()
	{
		UEGlobal.GetUIMan().OpenDialog<DlgHostMain>();
	}

	public void UpdateFatigueLevel(int level)
	{
		if (FatigueLevel == null)
		{
			return;
		}
		for (int i = 0; i <= 2; i++)
		{
			GameObject gameObject = ((i >= FatigueLevel.Length) ? null : FatigueLevel[i]);
			if (gameObject != null)
			{
				gameObject.SetActive(i == level);
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		string empty = string.Empty;
		if (mLevel == -1 || mLevel != hostPlayer.Level)
		{
			mLevel = hostPlayer.Level;
			_lv.text = mLevel.ToString();
		}
		if (mHp == -1 || mHp != hostPlayer.CurHP)
		{
			mHp = hostPlayer.CurHP;
			_hp.text = mHp.ToString();
		}
		if (hostPlayer.IsInLeagueWarState())
		{
			empty = UEGlobal.GetString("PVPMODEL_LEAGUE_WAR");
			if (!_pvpModel.text.Equals(empty))
			{
				_pvpModel.text = empty;
			}
		}
		else
		{
			sbyte curPKMask = hostPlayer.GetCurPKMask();
			if (curPKMask == UENetDef.PVP_ATTACK_MODEL.PVPMODEL_JUSTICE)
			{
				empty = UEGlobal.GetString("PVPMODEL_PEACE");
				if (!_pvpModel.text.Equals(empty))
				{
					_pvpModel.text = empty;
				}
			}
			else if (curPKMask == UENetDef.PVP_ATTACK_MODEL.PVPMODEL_CONSORTIA)
			{
				empty = UEGlobal.GetString("PVPMODEL_KILL");
				if (!_pvpModel.text.Equals(empty))
				{
					_pvpModel.text = empty;
				}
			}
		}
		if (hostPlayer.MaxHP != 0)
		{
			_hpBar.SetValue(hostPlayer.CurHP, hostPlayer.MaxHP);
		}
		UEUITools.SetSpriteName(_profSp, UEPlayerUtil.GetProfIcon(hostPlayer.Profession));
		if (_warning != null)
		{
			if (_hpBar.GetValue() < _warningHp)
			{
				_warning.SetActive(true);
			}
			else
			{
				_warning.SetActive(false);
			}
		}
		UpdateFatigueLevel(UEPlayerUtil.GetFatigueLevel(hostPlayer.Fatigue));
		if (_hostRage != null && !_hostRage.IsShow())
		{
			_hostRage.SetPlayerId(UEGlobal.GetHostPlayerID());
		}
	}

	public void OnVipBtnClick()
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
			return;
		}
		if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
			return;
		}
		DlgChargeMain dlgChargeMain = UEGlobal.GetUIMan().OpenDialog<DlgChargeMain>();
		if (dlgChargeMain != null)
		{
			dlgChargeMain.ClickTab(DlgChargeMain.ChargeTab.VIP);
		}
	}
}
