using System;
using UEPlatform;
using UnityEngine;

namespace UEEngine
{
	public class UELog
	{
		private int mType = 1;

		private LoggerFile _LogFile;

		private string _LogTypeStr;

		private string _AllMsgs = string.Empty;

		private LOG_TYPE _SaveFileMsg;

		protected const string WARNING = "Warning: \n";

		protected const string ERROR = "Error: \n";

		protected const string MSG = "Msg: \n";

		protected const string EXPTIONG = "Exception: \n";

		protected const string STACK_TRACE = "StrackTrace: \n";

		public LOG_TYPE SaveFileMsg
		{
			get
			{
				return _SaveFileMsg;
			}
			set
			{
				_SaveFileMsg = value;
			}
		}

		public int Type
		{
			get
			{
				return mType;
			}
			set
			{
				mType = value;
			}
		}

		public string Msg
		{
			get
			{
				return _AllMsgs;
			}
			set
			{
				_AllMsgs = value;
			}
		}

		public UELog(int type, LoggerFile logfile = LoggerFile.LF_DEFAULT)
		{
			mType = type;
			_LogFile = logfile;
			SetLoggerTypeString();
		}

		public bool IsType(LoggerType type)
		{
			return (mType & (1 << (int)type)) > 0;
		}

		protected void Console(string msg, LoggerType type, string stacktrack = null)
		{
			string text = string.Format("{0} {1}\r\n", GetLogTime(), msg);
			if (_SaveFileMsg == LOG_TYPE.LOG_FILE || _SaveFileMsg == LOG_TYPE.LOG_FILE_AND_CONSOLE)
			{
				if (!string.IsNullOrEmpty(stacktrack))
				{
					UELogMan.WriteLog(text + stacktrack + "\r\n");
				}
				else
				{
					UELogMan.WriteLog(text + "\r\n");
				}
				if (_SaveFileMsg == LOG_TYPE.LOG_FILE)
				{
					return;
				}
			}
			switch (type)
			{
			case LoggerType.LT_MSG:
				Debug.Log(text);
				break;
			case LoggerType.LT_ERROR:
				Debug.LogError(text);
				break;
			case LoggerType.LT_WARNING:
				Debug.LogWarning(text);
				break;
			case LoggerType.LT_EXCEPTION:
				Debug.LogError(text);
				break;
			}
		}

		protected string GetLogTime()
		{
			DateTime now = DateTime.Now;
			return string.Format("[{0}/{1} {2}:{3}:{4}]", now.Month, now.Day, now.Hour, now.Minute, now.Second);
		}

		public virtual void LogWarning(string warning, string stacktrack = null)
		{
			if (IsType(LoggerType.LT_WARNING))
			{
				Console(_LogTypeStr + "Warning: \n" + warning, LoggerType.LT_WARNING, stacktrack);
			}
		}

		public virtual void LogError(string warning, string stacktrack = null)
		{
			if (IsType(LoggerType.LT_ERROR))
			{
				Console(_LogTypeStr + "Error: \n" + warning, LoggerType.LT_ERROR, stacktrack);
			}
		}

		public virtual void LogMsg(string warning, string stacktrack = null)
		{
			if (IsType(LoggerType.LT_MSG))
			{
				Console(_LogTypeStr + "Msg: \n" + warning, LoggerType.LT_MSG, stacktrack);
			}
		}

		public virtual void LogException(Exception ex)
		{
			if (IsType(LoggerType.LT_EXCEPTION) && ex != null)
			{
				string text = string.Concat("type: ", ex.GetType(), "\r\nmsg: ", ex.Message, "\r\nstack:\r\n", ex.StackTrace);
				if (ex.InnerException != null)
				{
					string text2 = text;
					text = string.Concat(text2, "\ninner exception:\ntype: ", ex.InnerException.GetType(), "\r\nmsg: ", ex.InnerException.Message, "\r\nstack:\r\n", ex.InnerException.StackTrace);
				}
				Console(_LogTypeStr + "Exception: \n" + text, LoggerType.LT_EXCEPTION);
			}
		}

		private void SetLoggerTypeString()
		{
			switch ((LoggerFile)Type)
			{
			case LoggerFile.LF_DEFAULT:
				_LogTypeStr = "Default--";
				break;
			case LoggerFile.LF_GUI:
				_LogTypeStr = "Gui--";
				break;
			case LoggerFile.LF_RES:
				_LogTypeStr = "Resource--";
				break;
			case LoggerFile.LF_ENTITY:
				_LogTypeStr = "Entity--";
				break;
			case LoggerFile.LF_EFFECT:
				_LogTypeStr = "Effect--";
				break;
			case LoggerFile.LF_ANIMATION:
				_LogTypeStr = "Anim--";
				break;
			default:
				_LogTypeStr = "Default--";
				break;
			}
		}
	}
}
