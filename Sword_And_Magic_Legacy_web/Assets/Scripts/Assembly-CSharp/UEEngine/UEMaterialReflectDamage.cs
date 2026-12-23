using UnityEngine;

namespace UEEngine
{
	public class UEMaterialReflectDamage : UEMaterial
	{
		private Color rimColor = new Color(171f / 255f, 31f / 255f, 25f / 255f, 1f);

		private float rimPower = 1.68571f;

		private Color rimColor1 = new Color(171f / 255f, 31f / 255f, 25f / 255f, 1f);

		private float rimPower1 = 3.07142f;

		public UEMaterialReflectDamage()
		{
			mShaderName = "shader&UEShader&Transparent&Skin_invincible_culloff";
			mMaterialType = UEMaterialType.ReflectDamage;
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
