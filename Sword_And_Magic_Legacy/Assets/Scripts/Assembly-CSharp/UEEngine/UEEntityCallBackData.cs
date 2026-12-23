using System;

namespace UEEngine
{
	public class UEEntityCallBackData
	{
		public Action<UEEntityMessageParam> CallBack;

		public UEEntityMessageParam Param;

		public void BoardCast()
		{
			if (CallBack != null)
			{
				CallBack(Param);
				CallBack = null;
			}
		}
	}
}
