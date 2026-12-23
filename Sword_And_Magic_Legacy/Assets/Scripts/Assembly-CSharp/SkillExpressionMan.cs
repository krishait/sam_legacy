using System.Collections.Generic;
using UEEngine;

public class SkillExpressionMan
{
	public const string DATA_PATH = "Data&skill_expression";

	private static readonly string[] PRE_REF_EXPS = new string[8] { "t0", "t1", "t2", "t3", "t4", "t5", "t6", "t7" };

	private static SkillExpressionMan msInstance;

	private IDStringMap mIDStringMap;

	private Dictionary<uint, ExpressionTool.ExprResult> mExprResultCache;

	public static SkillExpressionMan Instance
	{
		get
		{
			if (msInstance == null)
			{
				msInstance = new SkillExpressionMan();
				msInstance.LoadData("Data&skill_expression");
			}
			return msInstance;
		}
	}

	private SkillExpressionMan()
	{
		mIDStringMap = new IDStringMap();
		mExprResultCache = new Dictionary<uint, ExpressionTool.ExprResult>();
	}

	public static void InitData()
	{
		if (msInstance == null)
		{
			msInstance = new SkillExpressionMan();
			msInstance.LoadData("Data&skill_expression");
		}
	}

	public string GetExpression(uint id)
	{
		return mIDStringMap.GetStringByID(id);
	}

	public string ReplacePreRefParams(string exp, float[] preRefParams, out bool containsPreRefParam)
	{
		if (CommonUtility.ContainsAnyString(exp, PRE_REF_EXPS))
		{
			if (preRefParams == null)
			{
				preRefParams = new float[PRE_REF_EXPS.Length];
				UELogMan.LogWarning("preRefParams == null, exp == " + exp);
			}
			if (preRefParams.Length == PRE_REF_EXPS.Length)
			{
				for (int i = 0; i < PRE_REF_EXPS.Length; i++)
				{
					exp = exp.Replace(PRE_REF_EXPS[i], preRefParams[i].ToString());
				}
				containsPreRefParam = true;
				return exp;
			}
			UELogMan.LogError("preRefParams.Length != strs.Length, exp == " + exp);
		}
		containsPreRefParam = false;
		return exp;
	}

	public bool LoadData(string path)
	{
		return mIDStringMap.LoadData(path);
	}

	public ExpressionTool.ExprResult GetResultByID(uint expID, float[] preRefParams = null)
	{
		ExpressionTool.ExprResult value;
		if (!mExprResultCache.TryGetValue(expID, out value))
		{
			string expression = GetExpression(expID);
			bool containsPreRefParam;
			expression = ReplacePreRefParams(expression, preRefParams, out containsPreRefParam);
			bool isSimpleValue;
			value = ExpressionTool.Parse(expression, out isSimpleValue);
			if (!containsPreRefParam && isSimpleValue)
			{
				mExprResultCache.Add(expID, value);
			}
		}
		return value;
	}

	public double GetNumByID(uint id, float[] preRefParams = null)
	{
		ExpressionTool.ExprResult resultByID = GetResultByID(id, preRefParams);
		if (resultByID == null)
		{
			return 0.0;
		}
		if (!resultByID.isNum)
		{
			UELogMan.LogError("GetNumByID Error ,expResult.is string : " + resultByID.str + ", id == " + id);
		}
		return resultByID.num;
	}

	public string GetStringByID(uint id, float[] preRefParams = null)
	{
		ExpressionTool.ExprResult resultByID = GetResultByID(id, preRefParams);
		if (resultByID == null)
		{
			return string.Empty;
		}
		if (resultByID.isNum)
		{
			UELogMan.LogError("GetStringByID Error ,expResult.isNum : " + resultByID.num + ", id == " + id);
		}
		return resultByID.str;
	}
}
