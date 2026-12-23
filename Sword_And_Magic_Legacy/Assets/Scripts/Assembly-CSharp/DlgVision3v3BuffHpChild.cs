using UnityEngine;

public class DlgVision3v3BuffHpChild : DlgChild
{
	public UILabel _hp;

	public DlgHPProgress _hpBar;

	private int mHp = -1;

	public GameObject _warning;

	public float _warningHp = 0.2f;

	protected override void Tick()
	{
		base.Tick();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		if (hostPlayer.MaxHP != 0)
		{
			_hpBar.SetValue(hostPlayer.CurHP, hostPlayer.MaxHP);
		}
		if (mHp == -1 || mHp != hostPlayer.CurHP)
		{
			mHp = hostPlayer.CurHP;
			if (_hp != null)
			{
				_hp.text = mHp.ToString();
			}
		}
		if (_hpBar.GetValue() < _warningHp)
		{
			_warning.SetActive(true);
		}
		else
		{
			_warning.SetActive(false);
		}
	}
}
