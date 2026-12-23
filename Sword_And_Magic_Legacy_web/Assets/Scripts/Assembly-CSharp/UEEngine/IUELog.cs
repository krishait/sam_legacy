using System;

namespace UEEngine
{
	public interface IUELog
	{
		string Name { set; }

		void LogError(string msg);

		void LogException(Exception ex);

		void LogMsg(string msg);

		void LogWarning(string msg);
	}
}
