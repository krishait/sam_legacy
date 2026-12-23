using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using UEPlatform;

namespace UEEngine
{
	public class UESpecialLogMan
	{
		private static StreamWriter LogStream;

		public static void WriteLog(string msg)
		{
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
			string text = "UESpecailLog_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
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
		}

		public static void LogError(string error = "", LoggerFile file = LoggerFile.LF_DEFAULT)
		{
			UEClientSpecialConf clientSpecialConf = UEGlobal.GetClientSpecialConf();
			if (clientSpecialConf == null || clientSpecialConf.OpenAosSpecialLog)
			{
				string text = error;
				if (Platform.LogStackTrace)
				{
					text = text + "\r\n" + GetStackTrace();
				}
				text += "\r\n";
				WriteLog(text);
			}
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
