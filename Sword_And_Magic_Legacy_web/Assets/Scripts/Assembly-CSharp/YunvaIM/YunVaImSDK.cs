using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

namespace YunvaIM
{
	public class YunVaImSDK : MonoSingleton<YunVaImSDK>
	{
		public Action ActionReLoginSuccess;

		private Action<ImThirdLoginResp> ActionLoginResponse;

		public Action<bool> RecordingCallBack;

		private Action<ImRecordStopResp> ActionRecordStopResponse;

		private Dictionary<string, Action<ImRecordFinishPlayResp>> RecordFinishPlayRespMapping = new Dictionary<string, Action<ImRecordFinishPlayResp>>();

		private Action<ImSpeechStopResp> ActionRecognizeResp;

		private Action<ImUploadFileResp> ActionUploadFileResp;

		private Action<ImDownLoadFileResp> ActionDownLoadFileResp;

		public override void Init()
		{
			UnityEngine.Object.DontDestroyOnLoad(this);
			EventListenerManager.AddListener(ProtocolEnum.IM_THIRD_LOGIN_RESP, CPLoginResponse);
			EventListenerManager.AddListener(ProtocolEnum.IM_RECORD_STOP_RESP, RecordStopRespInfo);
			EventListenerManager.AddListener(ProtocolEnum.IM_RECORD_FINISHPLAY_RESP, RecordFinishPlayRespInfo);
			EventListenerManager.AddListener(ProtocolEnum.IM_SPEECH_STOP_RESP, RecordRecognizeRespInfo);
			EventListenerManager.AddListener(ProtocolEnum.IM_UPLOAD_FILE_RESP, UploadFileRespInfo);
			EventListenerManager.AddListener(ProtocolEnum.IM_DOWNLOAD_FILE_RESP, DownLoadFileRespInfo);
		}

		public int YunVa_Init(uint context, uint appid, string path, bool isTest, bool oversea = false)
		{
			YunvaLogPrint.YvDebugLog("YunVa_Init", string.Format("context:{0},appid:{1},path:{2},isTest:{3},oversea:{4}", context, appid, path, isTest, oversea));
			return MonoSingleton<YunVaImInterface>.instance.InitSDK(context, appid, path, isTest, oversea);
		}

		public void YunVaOnLogin(string tt, string gameServerID, string[] wildCard, int readStatus, Action<ImThirdLoginResp> Response)
		{
			YunvaLogPrint.YvDebugLog("YunVaOnLogin", string.Format("tt:{0},gameServerID:{1},readStatus:{2},1", tt, gameServerID, readStatus));
			ActionLoginResponse = Response;
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 1, tt);
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 2, gameServerID);
			for (int i = 0; i < wildCard.Length; i++)
			{
				YunvaLogPrint.YvDebugLog("YunVaOnLogin", string.Format("wildCard-{0}:{1}", i, wildCard[i]));
				MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 3, wildCard[i]);
			}
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_uint8(parser, 4, readStatus);
			MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_LOGIN, 69634u, parser);
		}

		public void YunVaLogOut()
		{
			YunvaLogPrint.YvDebugLog("YunVaLogOut", "YunVaLogOut...");
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_LOGIN, 69636u, parser);
		}

		private void CPLoginResponse(object data)
		{
			if (data is ImThirdLoginResp)
			{
				ImThirdLoginResp imThirdLoginResp = new ImThirdLoginResp();
				if (ActionLoginResponse != null)
				{
					ActionLoginResponse((ImThirdLoginResp)data);
					ActionLoginResponse = null;
				}
			}
		}

		private void ReLoginNotify(object data)
		{
			if (ActionReLoginSuccess != null)
			{
				ActionReLoginSuccess();
			}
		}

		public int RecordStartRequest(string filePath, int speech = 0, string ext = "")
		{
			YunvaLogPrint.YvDebugLog("RecordStartRequest", string.Format("filePath:{0},speech:{1},ext:{2}", filePath, speech, ext));
			if (RecordingCallBack != null)
			{
				RecordingCallBack(true);
			}
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 1, filePath);
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 2, ext);
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_integer(parser, 3, speech);
			int num = MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_TOOLS, 102400u, parser);
			Debug.Log("RecordStartRequest ret=" + num);
			return num;
		}

		public void RecordStopRequest(Action<ImRecordStopResp> StopResponse, Action<ImUploadFileResp> UploadResp = null, Action<ImSpeechStopResp> SpeechResp = null)
		{
			YunvaLogPrint.YvDebugLog("RecordStopRequest", "RecordStopRequest...");
			if (RecordingCallBack != null)
			{
				RecordingCallBack(false);
			}
			ActionRecordStopResponse = StopResponse;
			ActionUploadFileResp = UploadResp;
			ActionRecognizeResp = SpeechResp;
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_TOOLS, 102401u, parser);
		}

		private void RecordStopRespInfo(object data)
		{
			if (data is ImRecordStopResp && ActionRecordStopResponse != null)
			{
				ActionRecordStopResponse((ImRecordStopResp)data);
				ActionRecordStopResponse = null;
			}
		}

		public int RecordStartPlayRequest(string filePath, string url, string ext, Action<ImRecordFinishPlayResp> Response)
		{
			UESpecialLogMan.LogError("RecordStartPlayRequest" + string.Format("filePath:{0},url:{1},ext:{2}", filePath, url, ext));
			YunvaLogPrint.YvDebugLog("RecordStartPlayRequest", string.Format("filePath:{0},url:{1},ext:{2}", filePath, url, ext));
			if (!RecordFinishPlayRespMapping.ContainsKey(ext))
			{
				RecordFinishPlayRespMapping.Add(ext, Response);
			}
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			if (!string.IsNullOrEmpty(url))
			{
				MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 1, url);
			}
			if (!string.IsNullOrEmpty(filePath))
			{
				MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 2, filePath);
			}
			else
			{
				Debug.Log(string.Format("{0}: is url voice", url));
				MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 2, string.Empty);
			}
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 3, ext);
			return MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_TOOLS, 102403u, parser);
		}

		private void RecordFinishPlayRespInfo(object data)
		{
			if (!(data is ImRecordFinishPlayResp))
			{
				return;
			}
			ImRecordFinishPlayResp imRecordFinishPlayResp = (ImRecordFinishPlayResp)data;
			string ext = imRecordFinishPlayResp.ext;
			Action<ImRecordFinishPlayResp> value;
			if (RecordFinishPlayRespMapping.TryGetValue(ext, out value))
			{
				if (value != null)
				{
					value(imRecordFinishPlayResp);
				}
				RecordFinishPlayRespMapping.Remove(ext);
			}
			else
			{
				Debug.LogError(ext + ": callback not found");
			}
		}

		public void RecordStopPlayRequest()
		{
			YunvaLogPrint.YvDebugLog("RecordStopPlayRequest", "RecordStopPlayRequest...");
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_TOOLS, 102405u, parser);
		}

		public void SpeechStartRequest(string filePath, string ext, Action<ImSpeechStopResp> Response, int type = 0, string url = "")
		{
			YunvaLogPrint.YvDebugLog("SpeechStartRequest", string.Format("filePath:{0},ext:{1},type:{2},url:{3}", filePath, ext, type, url));
			ActionRecognizeResp = Response;
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 1, filePath);
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 2, ext);
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_integer(parser, 3, type);
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 4, url);
			MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_TOOLS, 102406u, parser);
		}

		private void RecordRecognizeRespInfo(object data)
		{
			if (data is ImSpeechStopResp && ActionRecognizeResp != null)
			{
				ActionRecognizeResp((ImSpeechStopResp)data);
				ActionRecognizeResp = null;
			}
		}

		public void SpeechSetLanguage(Yvimspeech_language langueage = Yvimspeech_language.im_speech_zn, yvimspeech_outlanguage outlanguage = yvimspeech_outlanguage.im_speechout_simplified)
		{
			YunvaLogPrint.YvDebugLog("SpeechSetLanguage", string.Format("langueage:{0},outlanguage:{1}", langueage, outlanguage));
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_integer(parser, 1, (int)langueage);
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_integer(parser, 2, (int)outlanguage);
			MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_TOOLS, 102408u, parser);
		}

		public void UploadFileRequest(string filePath, string fileId, Action<ImUploadFileResp> Response)
		{
			YunvaLogPrint.YvDebugLog("UploadFileRequest", string.Format("filePath:{0},fileId:{1}", filePath, fileId));
			ActionUploadFileResp = Response;
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 1, filePath);
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 2, fileId);
			MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_TOOLS, 102416u, parser);
		}

		private void UploadFileRespInfo(object data)
		{
			if (data is ImUploadFileResp && ActionUploadFileResp != null)
			{
				ActionUploadFileResp((ImUploadFileResp)data);
				ActionUploadFileResp = null;
			}
		}

		public void DownLoadFileRequest(string url, string filePath, string fileid, Action<ImDownLoadFileResp> Response)
		{
			UESpecialLogMan.LogError("DownLoadFileRequest" + string.Format("url:{0},filePath:{1},fileid:{2}", url, filePath, fileid));
			YunvaLogPrint.YvDebugLog("DownLoadFileRequest", string.Format("url:{0},filePath:{1},fileid:{2}", url, filePath, fileid));
			ActionDownLoadFileResp = Response;
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 1, url);
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 2, filePath);
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 3, fileid);
			MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_TOOLS, 102418u, parser);
		}

		private void DownLoadFileRespInfo(object data)
		{
			if (data is ImDownLoadFileResp && ActionDownLoadFileResp != null)
			{
				ActionDownLoadFileResp((ImDownLoadFileResp)data);
				ActionDownLoadFileResp = null;
			}
		}

		public void RecordSetInfoReq(bool isVolume = false)
		{
			YunvaLogPrint.YvDebugLog("RecordSetInfoReq", string.Format("isVolume:{0}", isVolume));
			RecordSetInfoReq(isVolume, 60);
		}

		public void RecordSetInfoReq(bool isVolume, int length)
		{
			YunvaLogPrint.YvDebugLog("RecordSetInfoReq", string.Format("isVolume:{0},length:{1}", isVolume, length));
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			if (isVolume)
			{
				MonoSingleton<YunVaImInterface>.instance.YVparser_set_integer(parser, 1, length);
				MonoSingleton<YunVaImInterface>.instance.YVparser_set_integer(parser, 2, 1);
			}
			else
			{
				MonoSingleton<YunVaImInterface>.instance.YVparser_set_integer(parser, 1, length);
				MonoSingleton<YunVaImInterface>.instance.YVparser_set_integer(parser, 2, 0);
			}
			MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_TOOLS, 102420u, parser);
		}

		public bool CheckCacheFile(string url)
		{
			YunvaLogPrint.YvDebugLog("CheckCacheFile", string.Format("url:{0}", url));
			uint parser = MonoSingleton<YunVaImInterface>.instance.YVpacket_get_parser();
			MonoSingleton<YunVaImInterface>.instance.YVparser_set_string(parser, 1, url);
			int num = MonoSingleton<YunVaImInterface>.instance.YV_SendCmd(CmdChannel.IM_TOOLS, 102423u, parser);
			return num == 0;
		}

		public void YvLog_setLogLevel(int logLevel = 1)
		{
			YunvaLogPrint.YvLog_setLogLevel(logLevel);
		}
	}
}
