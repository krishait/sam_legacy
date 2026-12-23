namespace UEEngine
{
	public class UEMaterialTransparentOneMinusAlpha : UEMaterial
	{
		protected float mAlphaFactor = 1f;

		public UEMaterialTransparentOneMinusAlpha()
		{
			mShaderName = "shader&UEShader&Transparent&Skin_rgb_blend_OneMinusAlpha";
			mMaterialType = UEMaterialType.TransparentOneMinusAlpha;
		}

		public override bool Begin(MaterialParam param)
		{
			TransparentOneMinusAlphaParam transparentOneMinusAlphaParam = param as TransparentOneMinusAlphaParam;
			if (transparentOneMinusAlphaParam == null)
			{
				return false;
			}
			mAlphaFactor = transparentOneMinusAlphaParam.AlphaFactor;
			return base.Begin(param);
		}

		protected override bool CreateMaterial(string shaderName)
		{
			base.CreateMaterial(shaderName);
			if (null != mMaterial && mMaterial.HasProperty("_AlphaFactor"))
			{
				mMaterial.SetFloat("_AlphaFactor", mAlphaFactor);
			}
			return true;
		}
	}
}
