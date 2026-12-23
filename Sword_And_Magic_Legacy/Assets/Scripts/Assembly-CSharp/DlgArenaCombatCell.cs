using GNET.Rpcdata;
using UnityEngine;

public class DlgArenaCombatCell : DlgScrollCell
{
	public GameObject _bg1;

	public GameObject _bg2;

	public GameObject _winLabel;

	public GameObject _loseLabel;

	public GameObject _attackerLabel;

	public GameObject _defenderLabel;

	public GameObject _upSprite;

	public GameObject _downSprite;

	public UILabel _rankChange;

	public UISprite _profSp;

	public UILabel _enemyName;

	public UILabel _enemyLv;

	public UILabel _enemyFightPower;

	public UILabel _combatTime;

	public void Init(PlayerPvpLadderEvent data, int index)
	{
		base.Index = index;
		ResetUI();
		if (data == null)
		{
			return;
		}
		if (index % 2 == 0)
		{
			if (_bg1 != null)
			{
				_bg1.SetActive(true);
			}
		}
		else if (_bg2 != null)
		{
			_bg2.SetActive(true);
		}
		if (data.iswin > 0)
		{
			if (_winLabel != null)
			{
				_winLabel.SetActive(true);
			}
		}
		else if (_loseLabel != null)
		{
			_loseLabel.SetActive(true);
		}
		if (data.isattacker > 0)
		{
			if (_attackerLabel != null)
			{
				_attackerLabel.SetActive(true);
			}
		}
		else if (_defenderLabel != null)
		{
			_defenderLabel.SetActive(true);
		}
		int num = data.oldrank - data.newrank;
		if (num < 0)
		{
			if (_downSprite != null)
			{
				_downSprite.SetActive(true);
			}
			if (_rankChange != null)
			{
				_rankChange.text = (-num).ToString();
			}
		}
		else
		{
			if (_upSprite != null)
			{
				_upSprite.SetActive(true);
			}
			if (_rankChange != null)
			{
				_rankChange.text = num.ToString();
			}
		}
		if (UENetDef.IsNPCID(data.target_id))
		{
			DATA_TYPE dt;
			MONSTER_CONFIG mONSTER_CONFIG = UEGlobal.GetDataMan().GetData((uint)data.target_id, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
			if (mONSTER_CONFIG != null)
			{
				_enemyName.text = mONSTER_CONFIG.name;
			}
		}
		else if (_enemyName != null)
		{
			_enemyName.text = UEDataUtil.UnmarshalString(data.target_name);
		}
		if (_profSp != null)
		{
			UEUITools.SetSpriteName(_profSp, UEPlayerUtil.GetProfIcon(data.prof));
			_profSp.alpha = 1f;
		}
		if (_enemyLv != null)
		{
			_enemyLv.text = data.level.ToString();
		}
		if (_enemyFightPower != null)
		{
			_enemyFightPower.text = data.fight_value.ToString();
		}
		if (_combatTime != null)
		{
			_combatTime.text = GetTimeStr(UEGlobal.GetGame().GetServGMTTime() - (int)data.timestamp);
		}
	}

	private string GetTimeStr(int diffTime)
	{
		int num = diffTime / 86400;
		if (num > 0)
		{
			return string.Format(UEGlobal.GetString("ARENA_OFFLINE_COMBAT_LOG_TIME_DAY"), num.ToString());
		}
		int num2 = diffTime / 3600;
		if (num2 > 0)
		{
			return string.Format(UEGlobal.GetString("ARENA_OFFLINE_COMBAT_LOG_TIME_HOUR"), num2.ToString());
		}
		int num3 = diffTime / 60;
		if (num3 > 0)
		{
			return string.Format(UEGlobal.GetString("ARENA_OFFLINE_COMBAT_LOG_TIME_MINUTE"), num3.ToString());
		}
		return UEGlobal.GetString("ARENA_OFFLINE_COMBAT_LOG_TIME_LESS_MINUTE");
	}

	private void ResetUI()
	{
		if (_bg1 != null)
		{
			_bg1.SetActive(false);
		}
		if (_bg2 != null)
		{
			_bg2.SetActive(false);
		}
		if (_winLabel != null)
		{
			_winLabel.SetActive(false);
		}
		if (_loseLabel != null)
		{
			_loseLabel.SetActive(false);
		}
		if (_attackerLabel != null)
		{
			_attackerLabel.SetActive(false);
		}
		if (_defenderLabel != null)
		{
			_defenderLabel.SetActive(false);
		}
		if (_upSprite != null)
		{
			_upSprite.SetActive(false);
		}
		if (_downSprite != null)
		{
			_downSprite.SetActive(false);
		}
		if (_rankChange != null)
		{
			_rankChange.text = string.Empty;
		}
		if (_profSp != null)
		{
			_profSp.alpha = 0f;
		}
		if (_enemyName != null)
		{
			_enemyName.text = string.Empty;
		}
		if (_enemyLv != null)
		{
			_enemyLv.text = string.Empty;
		}
		if (_enemyFightPower != null)
		{
			_enemyFightPower.text = string.Empty;
		}
		if (_combatTime != null)
		{
			_combatTime.text = string.Empty;
		}
	}
}
