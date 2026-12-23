using System;

[Serializable]
public class MaterialTextureArray
{
	public string MaterialName;

	public string TextureName;

	public string TexturePathName;

	public bool Loaded;

	public MaterialTextureArray()
	{
		Loaded = false;
	}

	public bool IsMaterial(string matname)
	{
		return MaterialName.Equals(matname);
	}
}
