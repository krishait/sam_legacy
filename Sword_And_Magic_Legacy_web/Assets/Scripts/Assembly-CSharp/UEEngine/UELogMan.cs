using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UEPlatform;

namespace UEEngine
{
	public class UELogMan
	{
		public const string errTag = "$PackLog";

		public static bool mbBundle = false;

		private static int mDefault = TypeInt(LoggerType.LT_WARNING) | TypeInt(LoggerType.LT_MSG) | TypeInt(LoggerType.LT_EXCEPTION) | TypeInt(LoggerType.LT_ERROR);

		private static UELog[] mLogList = new UELog[6]
		{
			new UELog(mDefault),
			new UELog(mDefault, LoggerFile.LF_GUI),
			new UELog(mDefault, LoggerFile.LF_ANIMATION),
			new UELog(mDefault, LoggerFile.LF_ENTITY),
			new UELog(mDefault, LoggerFile.LF_EFFECT),
			new UELog(mDefault, LoggerFile.LF_RES)
		};

		private static StreamWriter LogStream;

		private static StreamWriter BundleLogStream;

		public static bool ShouldBundleLogOneFile = false;

		public static int TypeInt(LoggerType type)
		{
			return 1 << (int)type;
		}

		private static UELog GetLoggerFile(LoggerFile type)
		{
			if (type < LoggerFile.LF_Count)
			{
				return mLogList[(int)type];
			}
			return null;
		}

		public static void CreateOutLog()
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return;
#else
			DateTime now = DateTime.Now;
			string text = "UELog.txt";
			string path = UEEngineRoot.PersistentDataPath + "/UELog";
			path = Path.GetFullPath(path);
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			UETextFile uETextFile = new UETextFile();
			if (!uETextFile.OpenWrite(path + "/" + text, OPEN_MODE.OPEN_WRITE_CREATE))
			{
				uETextFile.Close();
				return;
			}
			uETextFile.Writer.Write("begin log ---------------------------\r\n");
			uETextFile.Writer.Write(GetAllMsgs());
			uETextFile.Writer.Write("end log ---------------------------\r\n");
			uETextFile.Close();
#endif
		}

		public static void WriteLog(string msg)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return;
#else
			if (LogStream != null)
			{
				try
				{
					LogStream.Write(msg);
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			string text = "UELog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
			string path = UEEngineRoot.PersistentDataPath + "/UELog";
			path = Path.GetFullPath(path);
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			string path2 = path + "/" + text;
			if (!File.Exists(path2))
			{
				try
				{
					LogStream = File.CreateText(path2);
					LogStream.AutoFlush = true;
					LogStream.Write(msg);
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			try
			{
				LogStream = File.AppendText(path2);
				LogStream.AutoFlush = true;
				LogStream.Write(msg);
			}
			catch (Exception)
			{
			}
#endif
		}

		public static void WriteBundleLog(string msg)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			return;
#else
			if (!mbBundle)
			{
				return;
			}
			msg = msg.Replace("\r\n", string.Empty).Replace("\n", string.Empty);
			string text = string.Empty;
			if (Platform.LogStackTrace)
			{
				text = "\n" + GetStackTrace() + "\n";
			}
			msg += text;
			if (BundleLogStream != null)
			{
				try
				{
					BundleLogStream.WriteLine(msg);
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			string text2 = "UEBundleLog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
			string path = "BundleLog";
			if (ShouldBundleLogOneFile)
			{
				text2 = "UEBundleLog.txt";
			}
			path = Path.GetFullPath(path);
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			string path2 = path + "/" + text2;
			if (!File.Exists(path2))
			{
				try
				{
					BundleLogStream = File.CreateText(path2);
					BundleLogStream.AutoFlush = true;
					BundleLogStream.WriteLine(msg);
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			try
			{
				BundleLogStream = File.AppendText(path2);
				BundleLogStream.AutoFlush = true;
				BundleLogStream.WriteLine(msg);
			}
			catch (Exception)
			{
			}
#endif
		}

		public static void ClearMsgs()
		{
			for (int i = 0; i < 6; i++)
			{
				GetLoggerFile((LoggerFile)i).Msg = string.Empty;
			}
		}

		protected static string GetAllMsgs()
		{
			string text = string.Empty;
			for (int i = 0; i < 6; i++)
			{
				text = text + GetLoggerFile((LoggerFile)i).Msg + "\r\n";
			}
			return text;
		}

		public static void LogWarning(string warning = "", LoggerFile file = LoggerFile.LF_DEFAULT)
		{
			if (Platform.LogType != LOG_TYPE.LOG_NO)
			{
				UELog loggerFile = GetLoggerFile(file);
				loggerFile.SaveFileMsg = Platform.LogType;
				loggerFile.LogWarning(warning, (!Platform.LogStackTrace) ? null : GetStackTrace());
			}
		}

		public static void LogError(string error = "", LoggerFile file = LoggerFile.LF_DEFAULT)
		{
			if (Platform.LogType != LOG_TYPE.LOG_NO)
			{
				UELog loggerFile = GetLoggerFile(file);
				loggerFile.SaveFileMsg = Platform.LogType;
				GetLoggerFile(file).LogError(error, (!Platform.LogStackTrace) ? null : GetStackTrace());
			}
		}

		public static void LogErrorInEitorPack(string error = "", LoggerFile file = LoggerFile.LF_DEFAULT)
		{
			if (Platform.LogType != LOG_TYPE.LOG_NO)
			{
				UELog loggerFile = GetLoggerFile(file);
				loggerFile.SaveFileMsg = Platform.LogType;
				GetLoggerFile(file).LogError("$PackLog : " + error, (!Platform.LogStackTrace) ? null : GetStackTrace());
			}
		}

		public static void LogMsg(string msg = "", LoggerFile file = LoggerFile.LF_DEFAULT)
		{
			if (Platform.LogType != LOG_TYPE.LOG_NO)
			{
				UELog loggerFile = GetLoggerFile(file);
				loggerFile.SaveFileMsg = Platform.LogType;
				GetLoggerFile(file).LogMsg(msg, (!Platform.LogStackTrace) ? null : GetStackTrace());
			}
		}

		public static void LogException(Exception ex = null, LoggerFile file = LoggerFile.LF_DEFAULT)
		{
			if (Platform.LogType != LOG_TYPE.LOG_NO)
			{
				UELog loggerFile = GetLoggerFile(file);
				loggerFile.SaveFileMsg = Platform.LogType;
				GetLoggerFile(file).LogException(ex);
			}
		}

		public static void LogProgress(string msg, int cnt, int totalCnt)
		{
			LogMsg(msg + (cnt + 1) + "/" + totalCnt);
		}

		public static string GetStackTrace()
		{
			StackTrace stackTrace = new StackTrace(true);
			StackFrame[] frames = stackTrace.GetFrames();
			if (frames == null)
			{
				return null;
			}
			string text = null;
			for (int i = 0; i < frames.Length; i++)
			{
				if (i == 0 || frames[i] == null)
				{
					continue;
				}
				MethodBase method = frames[i].GetMethod();
				if (method == null)
				{
					continue;
				}
				string text2 = method.ToString();
				if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(method.Name))
				{
					int num = text2.IndexOf(method.Name);
					text2 = text2.Substring(num, text2.Length - num);
				}
				string text3 = frames[i].GetFileName();
				if (!string.IsNullOrEmpty(text3))
				{
					text3 = text3.Replace('\\', '/');
					int num2 = text3.IndexOf("Assets/");
					if (num2 >= 0)
					{
						text3 = text3.Substring(num2, text3.Length - num2);
					}
				}
				text += string.Format("{0}:{1} (at {2}:{3})", method.DeclaringType.FullName, text2, text3, frames[i].GetFileLineNumber());
				if (i != frames.Length - 1)
				{
					text += "\n";
				}
			}
			return text;
		}
	}
}
