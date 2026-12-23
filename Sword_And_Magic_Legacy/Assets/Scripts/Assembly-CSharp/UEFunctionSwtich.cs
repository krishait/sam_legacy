public class UEFunctionSwtich
{
	public enum FUNC_TYPE
	{
		FUNC_INVALID = -1,
		FUNC_CASHPAY_DOUBLECHECK = 0,
		FUNC_GIFT_CARD = 1,
		FUNC_BATTLE = 2,
		FUNC_OPEN_VIP = 3,
		FUNC_DISP_COMMING_PROF = 4,
		FUNC_GRAB_RANKLIST = 5,
		FUNC_SIMPLIFY_SKEME_1 = 6,
		FUNC_SIMPLIFY_SKEME_2 = 7,
		FUNC_TIME_CHECK = 8,
		FUNC_GSCMD_NO_STATE_CHECK = 9,
		FUNC_OPEN_CHARGE = 10,
		FUNC_OPEN_SDK_WINDOW = 11,
		FUNC_OPEN_3DTOUCH = 12,
		FUNC_SHOW_6YUAN_WELFARE = 13,
		FUNC_CHAOS_WAR = 14,
		FUNC_CLIENT_SERVICE = 15,
		FUNC_OPEN_SPREAD = 16,
		FUNC_COLORFUAL_CHAT = 17,
		FUNC_ACCOUNT_FRIEND = 18,
		FUN_NUM = 19
	}

	private static UEFunctionSwtich mInstance;

	private ulong mFuncMask;

	public ulong FuncMask
	{
		get
		{
			return mFuncMask;
		}
		set
		{
			mFuncMask = value;
			if (UEGlobal.IsUseChannelSDK())
			{
				SDKMan.GetInstance().CheckIfShowToolBar();
			}
		}
	}

	public static UEFunctionSwtich Get()
	{
		if (mInstance == null)
		{
			mInstance = new UEFunctionSwtich();
		}
		return mInstance;
	}

	public bool CheckFuncSwitch(FUNC_TYPE func)
	{
		if (func <= FUNC_TYPE.FUNC_INVALID || func >= FUNC_TYPE.FUN_NUM)
		{
			return false;
		}
		ulong num = 1uL;
		return ((num << (int)func) & FuncMask) != 0;
	}
}
