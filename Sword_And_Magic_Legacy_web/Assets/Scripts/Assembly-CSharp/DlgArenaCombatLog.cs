using GNET;
using GNET.Rpcdata;

public class DlgArenaCombatLog : DlgPanel
{
	public DlgScrollView _scrollView;

	public UILabel _comboCount;

	public UILabel TipLabel;

	private GetPvpladderRecord_Re _data;

	public override void OnInit()
	{
		base.OnInit();
		_scrollView.Init(0, OnCreateScrollCell);
		_scrollView.UpdateView();
		UEC2SDlv.RequestCombatLog(UEGlobal.GetHostPlayerID());
		_comboCount.text = string.Empty;
	}

	public void RefreshUI(GetPvpladderRecord_Re data)
	{
		if (data == null)
		{
			return;
		}
		_data = data;
		_comboCount.text = data.combo.ToString();
		for (int i = 0; i < _data.events.Count - 1; i++)
		{
			for (int j = 0; j < _data.events.Count - 1 - i; j++)
			{
				if ((_data.events[j] as PlayerPvpLadderEvent).timestamp < (_data.events[j + 1] as PlayerPvpLadderEvent).timestamp)
				{
					object value = _data.events[j];
					_data.events[j] = _data.events[j + 1];
					_data.events[j + 1] = value;
				}
			}
		}
		if (_scrollView != null)
		{
			_scrollView.Init(_data.events.Count, OnCreateScrollCell);
			_scrollView.UpdateView();
		}
		if (_data.events.Count == 0 && TipLabel != null)
		{
			TipLabel.gameObject.SetActive(true);
		}
		else if (TipLabel != null)
		{
			TipLabel.gameObject.SetActive(false);
		}
	}

	public void OnCreateScrollCell(DlgGridCell item, int index)
	{
		if (_data != null)
		{
			DlgArenaCombatCell component = item.GetComponent<DlgArenaCombatCell>();
			if (component != null)
			{
				component.Init(_data.events[index] as PlayerPvpLadderEvent, index);
			}
		}
	}
}
