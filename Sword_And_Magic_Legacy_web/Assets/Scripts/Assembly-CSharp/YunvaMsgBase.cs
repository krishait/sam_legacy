using YunvaIM;

public class YunvaMsgBase
{
	public static YunvaMsgBase GetMsg(uint CmdId, object Parser)
	{
		switch (CmdId)
		{
		case 69635u:
			return new ImThirdLoginResp(Parser);
		case 102402u:
			return new ImRecordStopResp(Parser);
		case 102409u:
			return new ImSpeechStopResp(Parser);
		case 102404u:
			return new ImRecordFinishPlayResp(Parser);
		case 69654u:
			return new ImNetStateNotify(Parser);
		case 102421u:
			return new ImRecordVolumeNotify(Parser);
		case 69651u:
			return new ImReconnectionNotify(Parser);
		case 102417u:
			return new ImUploadFileResp(Parser);
		case 102419u:
			return new ImDownLoadFileResp(Parser);
		case 102422u:
			return new ImPlayPercentNotify(Parser);
		case 69653u:
			return new ImGetThirdBindInfoResp(Parser);
		case 90120u:
			return new ImChannelLoginResp(Parser);
		default:
			return null;
		}
	}
}
