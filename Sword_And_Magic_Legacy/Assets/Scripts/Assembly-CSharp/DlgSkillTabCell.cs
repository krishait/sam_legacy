using UnityEngine;

public class DlgSkillTabCell : DlgTabCell
{
	public int _branch;

	public GameObject _nameAndBg;

	public void Init(int branch)
	{
		_branch = branch;
		string str = UEPlayerUtil.GetProfChar(UEGlobal.GetHostPlayer().Profession) + "_" + UEPlayerUtil.GetRealBranchName(UEGlobal.GetHostPlayer().Profession, branch);
		_name.text = UEGlobal.GetString(str);
	}
}
