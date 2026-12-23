using UnityEngine;

internal class DlgRedPacketDisplayCell : DlgScrollCell
{
	private enum PacketState
	{
		Unreceived = 0,
		Received = 1
	}

	public UILabel SenderName_NotOpen;

	public UILabel SenderName_Open;

	public UILabel DiamondAmount_NotOpen;

	public UILabel DiamondAmount_Open;

	public UILabel DiamondReceived;

	public GameObject[] RedPacketState;

	public RedPacketInfo mInfo;

	public UILabel RedPacketUsedUp;

	public UITexture Bg_RedPacket_Open;

	public string BgPath_Open = "Interface&Atlas&Textures&Texture_BG&Rename_Bg";

	public UITexture Bg_RedPacket_UnOpen;

	public string BgPath_Unopen = "Interface&Atlas&Textures&Texture_BG&Rename_Bg";

	public void Init(RedPacketInfo info)
	{
		mInfo = info;
		if (null != Bg_RedPacket_Open && null == Bg_RedPacket_Open.mainTexture)
		{
			UEGlobal.GetUIAsset(BgPath_Open, MapTextureLoaded_Open);
		}
		if (null != Bg_RedPacket_UnOpen && null == Bg_RedPacket_UnOpen.mainTexture)
		{
			UEGlobal.GetUIAsset(BgPath_Unopen, MapTextureLoaded_UnOpen);
		}
		if (!info.HasReceived())
		{
			SenderName_NotOpen.text = info.mSenderName;
			DiamondAmount_NotOpen.text = info.mTotalAmout.ToString();
			_ShowState(PacketState.Unreceived);
			return;
		}
		SenderName_Open.text = info.mSenderName;
		DiamondAmount_Open.text = info.mTotalAmout.ToString();
		if (info.mReceivedInfo != null)
		{
			if (info.mReceivedAmount > 0)
			{
				RedPacketUsedUp.gameObject.transform.parent.gameObject.SetActive(false);
				DiamondReceived.gameObject.transform.parent.gameObject.SetActive(true);
				DiamondReceived.text = info.mReceivedAmount.ToString();
			}
			else if (info.mReceivedAmount == 0)
			{
				RedPacketUsedUp.gameObject.transform.parent.gameObject.SetActive(true);
				DiamondReceived.gameObject.transform.parent.gameObject.SetActive(false);
			}
			_ShowState(PacketState.Received);
		}
	}

	private void MapTextureLoaded_Open(string str, object obj)
	{
		if (obj != null)
		{
			Bg_RedPacket_Open.mainTexture = obj as Texture;
		}
	}

	private void MapTextureLoaded_UnOpen(string str, object obj)
	{
		if (obj != null)
		{
			Bg_RedPacket_UnOpen.mainTexture = obj as Texture;
		}
	}

	private void _ShowState(PacketState stateIndex)
	{
		for (int i = 0; i < RedPacketState.Length; i++)
		{
			if (i != (int)stateIndex)
			{
				RedPacketState[i].SetActive(false);
			}
			else
			{
				RedPacketState[i].SetActive(true);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		UEUITools.ReleaseAsset(BgPath_Open, MapTextureLoaded_Open);
		UEUITools.ReleaseAsset(BgPath_Unopen, MapTextureLoaded_UnOpen);
	}
}
