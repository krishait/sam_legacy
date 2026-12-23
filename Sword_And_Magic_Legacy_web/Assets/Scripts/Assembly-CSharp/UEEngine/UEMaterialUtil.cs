using UnityEngine;

namespace UEEngine
{
	public class UEMaterialUtil
	{
		public static int Property_GlobalDarkID = Shader.PropertyToID("_GlobalDark");

		public static int Property_FactorID = Shader.PropertyToID("_Factor");

		public static int Property_FlashMapID = Shader.PropertyToID("_FlashMap");

		public static int Property_FlashID = Shader.PropertyToID("_flash");

		public static int Property_DissolveRandFactorID = Shader.PropertyToID("_DissolveRandFactor");

		public static int Property_DissolveUpDownFactorID = Shader.PropertyToID("_DissolveUpDownFactor");

		public static int Property_ChannelTexID = Shader.PropertyToID("_ChannelTex");

		public static int Property_AlphaID = Shader.PropertyToID("_alpha");

		public static int Property_MainTexID = Shader.PropertyToID("_MainTex");

		public static int Property_BlinkA_AlphaID = Shader.PropertyToID("_BlinkA_Alpha");

		public static int Property_RimWidthID = Shader.PropertyToID("_WRimWidth");

		public static int Property_LerpTypeID = Shader.PropertyToID("_WExcessiveType");

		public static int Property_RimColorID = Shader.PropertyToID("_WRimColor");

		public static int Property_IlluminateID = Shader.PropertyToID("_WIlluminate");

		public static int Property_SpecIlluminateID = Shader.PropertyToID("_Specularlluminate");

		public static int Property_SpecIlluminateFactorID = Shader.PropertyToID("_SpecularlluminateFactor");

		public static int Property_ProcessID = Shader.PropertyToID("_Process");

		public static int Property_BlendTexID = Shader.PropertyToID("_BlendTex");

		public static int Property_Process = Shader.PropertyToID("_Process");

		public static int Property_TintColor = Shader.PropertyToID("_TintColor");

		public static int Property_ShadowTex = Shader.PropertyToID("_ShadowTex");

		public static int Property_ProjectorMatrix = Shader.PropertyToID("_ProjectorMatrix");

		public static int Property_ProjectorMatrix2 = Shader.PropertyToID("_ProjectorMatrix2");
	}
}
