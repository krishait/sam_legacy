using UnityEngine;

internal class DlgRedPacketSend : DlgPanel
{
	public UILabel CostLabel;

	public DlgSimpleTabView TabRedPacketType;

	public DlgButton SendButton;

	public DlgCheckBox CheckUseRedPacketSubstitution;

	public DlgButton AddCountBtn;

	public DlgButton ReduceCountBtn;

	public UIInput CountInput;

	public DlgButton AddAwardSumBtn;

	public DlgButton ReduceAwardSumBtn;

	public UIInput AwardSumInput;

	public UILabel SubstituteItemInfo;

	public UILabel UseSubstituteDesc;

	public UISprite SubPropSprite;

	public DlgButton SubPropButton;

	public UITexture Bg;

	public string BgPath = "Interface&Atlas&Textures&Texture_BG&Rename_Bg";

	private int CountMin = 5;

	private int CountMax = 20;

	private int AwardMin = 100;

	private int AwardMax = 1000;

	private bool _UseSubstitution;

	private bool _CostCash;

	private RedPacketType _SelectedType = RedPacketType.World;

	private int _PacketCount;

	private int _PacketAwardSum;

	private RED_PACKET_CONFIG _RedPacketConfig;

	public override void OnInit()
	{
		base.OnInit();
		_RedPacketConfig = UEDataUtil.GetRedPacketConfig();
		if (_RedPacketConfig != null)
		{
			CountMin = _RedPacketConfig.min_split_num;
			CountMax = _RedPacketConfig.max_split_num;
			AwardMin = _RedPacketConfig.min_total_amout;
			AwardMax = _RedPacketConfig.max_total_amout;
		}
		_PacketCount = CountMin;
		_PacketAwardSum = AwardMin;
		if (TabRedPacketType != null)
		{
			TabRedPacketType.Init(_RedPacketTypeSelect);
			TabRedPacketType.SelectCell(0);
		}
		if (CheckUseRedPacketSubstitution != null)
		{
			CheckUseRedPacketSubstitution.SetOnClickCallback(_ToggleSubstitution);
		}
		if (AddCountBtn != null)
		{
			AddCountBtn.SetOnClickCallback(_AddCount);
			AddCountBtn.SetKeepPressTickCallback(_AddCount);
		}
		if (ReduceCountBtn != null)
		{
			ReduceCountBtn.SetOnClickCallback(_ReduceCount);
			ReduceCountBtn.SetKeepPressTickCallback(_ReduceCount);
		}
		if (AddAwardSumBtn != null)
		{
			AddAwardSumBtn.SetOnClickCallback(_AddAward);
			AddAwardSumBtn.SetKeepPressTickCallback(_AddAward);
		}
		if (ReduceAwardSumBtn != null)
		{
			ReduceAwardSumBtn.SetOnClickCallback(_ReduceAward);
			ReduceAwardSumBtn.SetKeepPressTickCallback(_ReduceAward);
		}
		if (SendButton != null)
		{
			SendButton.SetOnClickCallback(_SendRedPacket);
		}
		if (null != Bg && null == Bg.mainTexture)
		{
			UEGlobal.GetUIAsset(BgPath, MapTextureLoaded);
		}
	}

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			Bg.mainTexture = obj as Texture;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		CountInput.value = _PacketCount.ToString();
		AwardSumInput.value = _PacketAwardSum.ToString();
		CostLabel.text = _CalCashCost().ToString();
		if (UseSubstituteDesc != null)
		{
			if (_SelectedType == RedPacketType.World)
			{
				UseSubstituteDesc.text = UEGlobal.GetString("REDPACKET_USE_WORLD_PROP");
			}
			else if (_SelectedType == RedPacketType.League)
			{
				UseSubstituteDesc.text = UEGlobal.GetString("REDPACKET_USE_LEAGUE_PROP");
			}
		}
		if (!(SubstituteItemInfo != null))
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (_SelectedType == RedPacketType.World)
		{
			if (UEGlobal.GetHostPackSet() == null || _RedPacketConfig == null)
			{
				return;
			}
			num = UEGlobal.GetHostPackSet().GetItemNum((uint)_RedPacketConfig.world_packet_config.prop_id);
			num3 = _PacketAwardSum / _RedPacketConfig.world_packet_config.prop_value;
			num2 = num * _RedPacketConfig.world_packet_config.prop_value;
			if (SubPropSprite != null && SubPropButton != null)
			{
				UEIvtrItem ivrtInfo = UEDataUtil.GetIvrtInfo((uint)_RedPacketConfig.world_packet_config.prop_id);
				if (ivrtInfo != null)
				{
					UEUITools.SetSpriteName(SubPropSprite, ivrtInfo.GetIconName());
				}
				SubPropButton.SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover((uint)_RedPacketConfig.world_packet_config.prop_id);
				});
			}
		}
		else if (_SelectedType == RedPacketType.League)
		{
			num = UEGlobal.GetHostPackSet().GetItemNum((uint)_RedPacketConfig.league_packet_config.prop_id);
			num3 = _PacketAwardSum / _RedPacketConfig.league_packet_config.prop_value;
			num2 = num * _RedPacketConfig.league_packet_config.prop_value;
			if (SubPropSprite != null && SubPropButton != null)
			{
				UEIvtrItem ivrtInfo2 = UEDataUtil.GetIvrtInfo((uint)_RedPacketConfig.league_packet_config.prop_id);
				if (ivrtInfo2 != null)
				{
					UEUITools.SetSpriteName(SubPropSprite, ivrtInfo2.GetIconName());
				}
				SubPropButton.SetOnClickCallback(() =>
				{
					UIUtility.ShowIvtrItemHover((uint)_RedPacketConfig.league_packet_config.prop_id);
				});
			}
		}
		if (_UseSubstitution)
		{
			if (num3 <= num)
			{
				SubstituteItemInfo.text = "(" + num3 + "/" + num + ")";
				CostLabel.text = "0";
				_CostCash = false;
			}
			else
			{
				SubstituteItemInfo.text = "(" + num + "/" + num + ")";
				CostLabel.text = (_PacketAwardSum - num2).ToString();
				_CostCash = true;
			}
		}
		else if (!_UseSubstitution)
		{
			CostLabel.text = _PacketAwardSum.ToString();
			SubstituteItemInfo.text = "(0/" + num + ")";
			_CostCash = true;
		}
	}

	private void _ToggleSubstitution()
	{
		_UseSubstitution = !_UseSubstitution;
	}

	private void _RedPacketTypeSelect(DlgGridCell cell, int index)
	{
		if (index == 0)
		{
			_SelectedType = RedPacketType.World;
		}
		else
		{
			_SelectedType = RedPacketType.League;
		}
	}

	private void _AddCount()
	{
		if (_PacketCount < CountMax)
		{
			_PacketCount++;
		}
	}

	private void _ReduceCount()
	{
		if (_PacketCount > CountMin)
		{
			_PacketCount--;
		}
	}

	private void _AddAward()
	{
		if (_PacketAwardSum < AwardMax)
		{
			_PacketAwardSum += 100;
		}
	}

	private void _ReduceAward()
	{
		if (_PacketAwardSum > AwardMin)
		{
			_PacketAwardSum -= 100;
		}
	}

	private void _SendRedPacket()
	{
		if (_RedPacketConfig == null)
		{
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer == null)
		{
			return;
		}
		string arg = ((_SelectedType != RedPacketType.World) ? UEGlobal.GetString("REDPACKET_LEAGUE_PACKET_SEND_HINT") : UEGlobal.GetString("REDPACKET_WORLD_PACKET_SEND_HINT"));
		if (_CostCash)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK_CANCEL, string.Format(UEGlobal.GetString("REDPACKET_SEND_HINT"), _CalCashCost(), arg), string.Empty, (DlgMsgBox.MB_BUTTON btn, object info1, object info2, object info3) =>
			{
				if (btn == DlgMsgBox.MB_BUTTON.OK)
				{
					UEC2SCmd.SendRedPacket(_PacketCount, _PacketAwardSum, (byte)_SelectedType, _UseSubstitution);
				}
			});
		}
		else
		{
			UEC2SCmd.SendRedPacket(_PacketCount, _PacketAwardSum, (byte)_SelectedType, _UseSubstitution);
		}
	}

	private int _CalCashCost()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (_SelectedType == RedPacketType.World)
		{
			if (UEGlobal.GetHostPackSet() == null || _RedPacketConfig == null)
			{
				return -1;
			}
			num = UEGlobal.GetHostPackSet().GetItemNum((uint)_RedPacketConfig.world_packet_config.prop_id);
			num3 = _PacketAwardSum / _RedPacketConfig.world_packet_config.prop_value;
			num2 = num * _RedPacketConfig.world_packet_config.prop_value;
		}
		else if (_SelectedType == RedPacketType.League)
		{
			num = UEGlobal.GetHostPackSet().GetItemNum((uint)_RedPacketConfig.league_packet_config.prop_id);
			num3 = _PacketAwardSum / _RedPacketConfig.league_packet_config.prop_value;
			num2 = num * _RedPacketConfig.league_packet_config.prop_value;
		}
		if (_UseSubstitution)
		{
			if (num3 <= num)
			{
				return 0;
			}
			return _PacketAwardSum - num2;
		}
		if (!_UseSubstitution)
		{
			return _PacketAwardSum;
		}
		return -1;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		UEUITools.ReleaseAsset(BgPath, MapTextureLoaded);
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int index = int.Parse(str);
		TabRedPacketType.SelectCell(index);
	}
}
