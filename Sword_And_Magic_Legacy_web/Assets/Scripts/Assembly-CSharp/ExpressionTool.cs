using System;
using UEEngine;
using UniLua;

public class ExpressionTool
{
	public class ExprResult
	{
		public bool isNum;

		public double num;

		public string str;
	}

	public const bool SHOW_LOG = false;

	private static SkillKeywordPairMan msKeywordPair = new SkillKeywordPairMan();

	private static ILuaState mLua = null;

	public static ExprResult Parse(string exp, out bool isSimpleValue)
	{
		if (string.IsNullOrEmpty(exp))
		{
			isSimpleValue = false;
			return null;
		}
		double result;
		ExprResult exprResult;
		string result2;
		if (double.TryParse(exp, out result))
		{
			exprResult = new ExprResult();
			exprResult.isNum = true;
			exprResult.num = result;
			isSimpleValue = true;
		}
		else if (TryParseString(exp, out result2))
		{
			exprResult = new ExprResult();
			exprResult.isNum = false;
			exprResult.str = result2;
			isSimpleValue = true;
		}
		else
		{
			exp = msKeywordPair.ReplaceKeyword(exp);
			exprResult = Compute(exp);
			isSimpleValue = false;
		}
		return exprResult;
	}

	private static bool TryParseString(string exp, out string result)
	{
		if (exp.Contains("\""))
		{
			string[] array = exp.Split('"');
			if (array.Length == 3 && array[0] == string.Empty && array[2] == string.Empty)
			{
				result = array[1];
				return true;
			}
		}
		else if (!CommonUtility.ContainsAnyChar(exp, "()+-*/?:"))
		{
			result = exp;
			return true;
		}
		result = null;
		return false;
	}

	public static ExprResult Compute(string exp)
	{
		if (mLua == null)
		{
			mLua = LuaAPI.NewState();
			mLua.L_OpenLibs();
		}
		ExprResult exprResult = new ExprResult();
		string text = exp;
		text = text.Replace("?", " and ");
		text = text.Replace(":", " or ");
		try
		{
			ThreadStatus threadStatus = mLua.L_DoString("expResult = " + text);
		}
		catch (Exception)
		{
			UELogMan.LogError("cannot parse exp : " + exp);
		}
		if (text.Contains("\""))
		{
			exprResult.isNum = false;
			try
			{
				mLua.GetGlobal("expResult");
				exprResult.str = mLua.ToString(-1);
			}
			catch (Exception)
			{
				UELogMan.LogError("exp cannot return a string value : " + exp);
			}
		}
		else
		{
			exprResult.isNum = true;
			try
			{
				mLua.GetGlobal("expResult");
				exprResult.num = mLua.ToNumber(-1);
			}
			catch (Exception)
			{
				UELogMan.LogError("exp cannot return a num value : " + exp);
			}
		}
		return exprResult;
	}
}
