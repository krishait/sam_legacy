using UEEngine;
using UnityEngine;

public class SetHomeLight : MonoBehaviour
{
	public GameObject Light_DiaoDeng;

	public GameObject Light_BiLu;

	public GameObject FangXiangGuang;

	private void Update()
	{
		Shader.SetGlobalVector("_LightPostion0", Light_DiaoDeng.transform.position);
		Shader.SetGlobalVector("_LightPostion1", Light_BiLu.transform.position);
		Shader.SetGlobalVector("_DirLight", FangXiangGuang.transform.forward);
		UELogMan.LogError("灯光位置参数 发给帮主: " + Light_DiaoDeng.transform.position);
		UELogMan.LogError("壁炉位置参数 发给帮主: " + Light_BiLu.transform.position);
		UELogMan.LogError("方向光方向参数 发给帮主: " + FangXiangGuang.transform.eulerAngles);
	}
}
