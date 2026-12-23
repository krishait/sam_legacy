using UnityEngine;

public class UIShaderFinder
{
	private const string NGUI_SHADER_PATH_FORMAT = "shader&UI&NGUIShaders&{0}";

	private const string CUSTOM_UI_SHADER_PATH_FORMAT = "shader&UI&{0}";

	public static Shader Find(string name)
	{
		Shader shader = null;
		string shaderPathByName = GetShaderPathByName(name);
		if (!string.IsNullOrEmpty(shaderPathByName))
		{
			shader = UEMacroConf.GetShader(shaderPathByName);
		}
		if (shader == null || !shader.isSupported)
		{
			shader = Shader.Find(name);
		}
		return shader;
	}

	private static string GetShaderPathByName(string name)
	{
		string result = null;
		string text = null;
		bool flag = true;
		switch (name)
		{
		case "Unlit/Premultiplied Colored":
			text = "Unlit - Premultiplied Colored";
			break;
		case "Hidden/Unlit/Premultiplied Colored (TextureClip)":
			text = "Unlit - Premultiplied Colored (TextureClip)";
			break;
		case "Hidden/Unlit/Premultiplied Colored 1":
			text = "Unlit - Premultiplied Colored 1";
			break;
		case "Hidden/Unlit/Premultiplied Colored 2":
			text = "Unlit - Premultiplied Colored 2";
			break;
		case "Hidden/Unlit/Premultiplied Colored 3":
			text = "Unlit - Premultiplied Colored 3";
			break;
		case "Unlit/Text":
			text = "Unlit - Text";
			break;
		case "Hidden/Unlit/Text (TextureClip)":
			text = "Unlit - Text (TextureClip)";
			break;
		case "Hidden/Unlit/Text 1":
			text = "Unlit - Text 1";
			break;
		case "Hidden/Unlit/Text 2":
			text = "Unlit - Text 2";
			break;
		case "Hidden/Unlit/Text 3":
			text = "Unlit - Text 3";
			break;
		case "Unlit/Transparent Colored":
			text = "Unlit - Transparent Colored";
			break;
		case "Unlit/Transparent Colored (Packed) (TextureClip)":
			text = "Unlit - Transparent Colored (Packed) (TextureClip)";
			break;
		case "Hidden/Unlit/Transparent Colored (TextureClip)":
			text = "Unlit - Transparent Colored (TextureClip)";
			break;
		case "Unlit/Transparent Colored (Top)":
			text = "Unlit - Transparent Colored (Top)";
			break;
		case "Hidden/Unlit/Transparent Colored (Top) 1":
			text = "Unlit - Transparent Colored (Top) 1";
			break;
		case "Hidden/Unlit/Transparent Colored (Top) 2":
			text = "Unlit - Transparent Colored (Top) 2";
			break;
		case "Hidden/Unlit/Transparent Colored (Top) 3":
			text = "Unlit - Transparent Colored (Top) 3";
			break;
		case "Hidden/Unlit/Transparent Colored 1":
			text = "Unlit - Transparent Colored 1";
			break;
		case "Hidden/Unlit/Transparent Colored 2":
			text = "Unlit - Transparent Colored 2";
			break;
		case "Hidden/Unlit/Transparent Colored 3":
			text = "Unlit - Transparent Colored 3";
			break;
		case "Unlit/Transparent Colored Alpha":
			text = "Unlit - Transparent Colored Alpha";
			break;
		case "Hidden/Unlit/Transparent Colored Alpha 1":
			text = "Unlit - Transparent Colored Alpha 1";
			break;
		case "Unlit/Transparent Masked":
			text = "Unlit - Transparent Masked";
			break;
		case "Hidden/Unlit/Transparent Masked 1":
			text = "Unlit - Transparent Masked 1";
			break;
		case "Hidden/Unlit/Transparent Masked 2":
			text = "Unlit - Transparent Masked 2";
			break;
		case "Hidden/Unlit/Transparent Masked 3":
			text = "Unlit - Transparent Masked 3";
			break;
		case "Unlit/Transparent Packed":
			text = "Unlit - Transparent Packed";
			break;
		case "Hidden/Unlit/Transparent Packed 1":
			text = "Unlit - Transparent Packed 1";
			break;
		case "Hidden/Unlit/Transparent Packed 2":
			text = "Unlit - Transparent Packed 2";
			break;
		case "Hidden/Unlit/Transparent Packed 3":
			text = "Unlit - Transparent Packed 3";
			break;
		case "Mobile/Particles/Additive(Top)":
			text = "Mobile-Particle-Add(Top)";
			flag = false;
			break;
		case "UE/UI/UI_mask":
			text = "UI_Mask";
			flag = false;
			break;
		case "UE/UI/UI_Portrait":
			text = "UI_Portrait";
			flag = false;
			break;
		case "Unlit/Transparent Colored 3D Texture":
			text = "Unlit - Transparent Colored 3D Texture";
			flag = false;
			break;
		case "Unlit/Transparent Colored(Top)":
			text = "Unlit - Transparent Colored(Top)";
			flag = false;
			break;
		case "Hidden/Unlit/Transparent Colored(Top) 1":
			text = "Unlit - Transparent Colored(Top) 1";
			flag = false;
			break;
		case "Hidden/Unlit/Transparent Colored(Top) 2":
			text = "Unlit - Transparent Colored(Top) 2";
			flag = false;
			break;
		case "Hidden/Unlit/Transparent Colored(Top) 3":
			text = "Unlit - Transparent Colored(Top) 3";
			flag = false;
			break;
		case "Unlit/Texture Eraser":
			text = "UI_Eraser";
			flag = false;
			break;
		case "Unlit/Text Dynamic (Top)":
			text = "Dynamic Font (Top)";
			flag = false;
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			result = string.Format((!flag) ? "shader&UI&{0}" : "shader&UI&NGUIShaders&{0}", text);
		}
		return result;
	}
}
