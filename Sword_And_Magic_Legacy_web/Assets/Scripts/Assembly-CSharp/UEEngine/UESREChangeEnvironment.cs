using UnityEngine;

namespace UEEngine
{
	public class UESREChangeEnvironment : UEScnRegionEvent
	{
		public float TransSecond { get; set; }

		public bool ChangeToDefault { get; set; }

		public Color FogColor { get; set; }

		public float FogStartDistance { get; set; }

		public float FogEndDistance { get; set; }

		public string SkyCapTex { get; set; }

		public string SkyFrontTex { get; set; }

		public string SkyBackTex { get; set; }

		public bool ChangeBloomParam { get; set; }

		public float BloomIntensity { get; set; }

		public float BloomThreshhold { get; set; }

		public Color BloomColor { get; set; }

		public int BloomIteration { get; set; }

		public float BloomBlurSpread { get; set; }

		public bool isRaining { get; set; }

		public bool isThundering { get; set; }

		public bool isSnowing { get; set; }

		public bool isBigSnow { get; set; }

		public UESREChangeEnvironment()
			: base(REGION_EVENT_TYPE.EVENT_CHANGE_ENVIRONMENT)
		{
			FogColor = Color.gray;
			TransSecond = 2f;
			ChangeToDefault = false;
			ChangeBloomParam = false;
			isRaining = false;
			isThundering = false;
			isSnowing = false;
			isBigSnow = false;
		}

		public override void CloneData(UEScnRegionEvent data)
		{
			base.CloneData(data);
			UESREChangeEnvironment uESREChangeEnvironment = data as UESREChangeEnvironment;
			if (uESREChangeEnvironment != null)
			{
				TransSecond = uESREChangeEnvironment.TransSecond;
				ChangeToDefault = uESREChangeEnvironment.ChangeToDefault;
				FogColor = uESREChangeEnvironment.FogColor;
				FogStartDistance = uESREChangeEnvironment.FogStartDistance;
				FogEndDistance = uESREChangeEnvironment.FogEndDistance;
				SkyCapTex = uESREChangeEnvironment.SkyCapTex;
				SkyFrontTex = uESREChangeEnvironment.SkyFrontTex;
				SkyBackTex = uESREChangeEnvironment.SkyBackTex;
				ChangeBloomParam = uESREChangeEnvironment.ChangeBloomParam;
				BloomIntensity = uESREChangeEnvironment.BloomIntensity;
				BloomThreshhold = uESREChangeEnvironment.BloomThreshhold;
				BloomColor = uESREChangeEnvironment.BloomColor;
				BloomIteration = uESREChangeEnvironment.BloomIteration;
				BloomBlurSpread = uESREChangeEnvironment.BloomBlurSpread;
				isRaining = uESREChangeEnvironment.isRaining;
				isThundering = uESREChangeEnvironment.isThundering;
				isSnowing = uESREChangeEnvironment.isSnowing;
				isBigSnow = uESREChangeEnvironment.isBigSnow;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			TransSecond = fs.Reader.ReadSingle();
			ChangeToDefault = EditSLBinary.LoadBool(fs);
			FogColor = EditSLBinary.LoadColor(fs);
			FogStartDistance = fs.Reader.ReadSingle();
			FogEndDistance = fs.Reader.ReadSingle();
			SkyCapTex = EditSLBinary.LoadString(fs);
			SkyFrontTex = EditSLBinary.LoadString(fs);
			SkyBackTex = EditSLBinary.LoadString(fs);
			ChangeBloomParam = EditSLBinary.LoadBool(fs);
			BloomIntensity = fs.Reader.ReadSingle();
			BloomThreshhold = fs.Reader.ReadSingle();
			BloomColor = EditSLBinary.LoadColor(fs);
			BloomIteration = fs.Reader.ReadInt32();
			BloomBlurSpread = fs.Reader.ReadSingle();
			if (version >= 5)
			{
				isRaining = EditSLBinary.LoadBool(fs);
				isThundering = EditSLBinary.LoadBool(fs);
			}
			if (version >= 8)
			{
				isSnowing = EditSLBinary.LoadBool(fs);
				isBigSnow = EditSLBinary.LoadBool(fs);
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write(TransSecond);
			EditSLBinary.SaveBool(fs, ChangeToDefault);
			EditSLBinary.SaveColor(fs, FogColor);
			fs.Writer.Write(FogStartDistance);
			fs.Writer.Write(FogEndDistance);
			EditSLBinary.SaveString(fs, SkyCapTex);
			EditSLBinary.SaveString(fs, SkyFrontTex);
			EditSLBinary.SaveString(fs, SkyBackTex);
			EditSLBinary.SaveBool(fs, ChangeBloomParam);
			fs.Writer.Write(BloomIntensity);
			fs.Writer.Write(BloomThreshhold);
			EditSLBinary.SaveColor(fs, BloomColor);
			fs.Writer.Write(BloomIteration);
			fs.Writer.Write(BloomBlurSpread);
			EditSLBinary.SaveBool(fs, isRaining);
			EditSLBinary.SaveBool(fs, isThundering);
			EditSLBinary.SaveBool(fs, isSnowing);
			EditSLBinary.SaveBool(fs, isBigSnow);
			return true;
		}
	}
}
