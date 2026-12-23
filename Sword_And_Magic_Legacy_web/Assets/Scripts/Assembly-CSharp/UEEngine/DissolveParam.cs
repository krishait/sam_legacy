using UnityEngine;

namespace UEEngine
{
	public class DissolveParam : MaterialParam
	{
		public const string DiffuseTexPath = "Texture&Dissolve&dissolvePatternUniform";

		public const string SpecularTexPath = "Texture&Dissolve&dissolvePatternRadial";

		public Color DissolveColor = Color.red;

		public DissolveType DissolveType;

		public string DissolveTexture;

		public bool Hide;

		public bool AntiSolvent;

		public bool isBuilding;

		public DissolveParam(UEEntity entity)
			: base(entity)
		{
		}

		public void Reset()
		{
			DissolveColor = Color.red;
			DissolveTexture = null;
			Hide = true;
			AntiSolvent = false;
			TotalTime = 0f;
			DissolveType = DissolveType.Diffuse;
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			DissolveColor = EditSLBinary.LoadColor(fs);
			DissolveType = (DissolveType)fs.Reader.ReadInt32();
			DissolveTexture = EditSLBinary.LoadString(fs);
			Hide = fs.Reader.ReadBoolean();
			AntiSolvent = fs.Reader.ReadBoolean();
			isBuilding = fs.Reader.ReadBoolean();
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			EditSLBinary.SaveColor(fs, DissolveColor);
			fs.Writer.Write((int)DissolveType);
			EditSLBinary.SaveString(fs, DissolveTexture);
			fs.Writer.Write(Hide);
			fs.Writer.Write(AntiSolvent);
			fs.Writer.Write(isBuilding);
			return true;
		}
	}
}
