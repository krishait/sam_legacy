using UnityEngine;

public class ShaderDef
{
	public const string HOME_PROPERTIES_LIGHT_0 = "_LightPostion0";

	public const string HOME_PROPERTIES_LIGHT_1 = "_LightPostion1";

	public const string HOME_PROPERTIES_DIRLIGHT = "_DirLight";

	public static void ResetHomeShaderProperties()
	{
		Shader.SetGlobalVector("_LightPostion0", Vector4.zero);
		Shader.SetGlobalVector("_LightPostion1", Vector4.zero);
		Shader.SetGlobalVector("_DirLight", Vector3.zero);
	}
}
