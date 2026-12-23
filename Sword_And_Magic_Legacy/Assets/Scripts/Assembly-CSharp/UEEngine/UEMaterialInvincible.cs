using UnityEngine;

namespace UEEngine
{
	public class UEMaterialInvincible : UEMaterial
	{
		private Color rimColor = new Color(1f, 121f / 255f, 0f, 1f);

		private float rimPower = 2.03214f;

		private Color rimColor1 = new Color(1f, 200f / 255f, 60f / 255f, 1f);

		private float rimPower1 = 2.55178f;

		public UEMaterialInvincible()
		{
			mShaderName = "shader&UEShader&Transparent&Skin_invincible_culloff";
			mMaterialType = UEMaterialType.Invincible;
		}

		public override void Update()
		{
			base.Update();
			if (!base.Enable && null != mMaterial)
			{
				OnDisabled();
			}
		}

		protected override bool CreateMaterial(string shaderName)
		{
			bool flag = base.CreateMaterial(shaderName);
			if (flag && mMaterial != null)
			{
				mMaterial.SetColor("_RimColor", rimColor);
				mMaterial.SetFloat("_RimPower", rimPower);
				mMaterial.SetColor("_RimColor1", rimColor1);
				mMaterial.SetFloat("_RimPower1", rimPower1);
			}
			return flag;
		}
	}
}
