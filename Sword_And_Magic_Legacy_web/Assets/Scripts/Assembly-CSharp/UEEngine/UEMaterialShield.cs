using UnityEngine;

namespace UEEngine
{
	public class UEMaterialShield : UEMaterial
	{
		private Color rimColor = new Color(0f, 139f / 255f, 1f, 1f);

		private float rimPower = 1.85892f;

		private Color rimColor1 = new Color(148f / 255f, 246f / 255f, 1f, 1f);

		private float rimPower1 = 2.725f;

		public UEMaterialShield()
		{
			mShaderName = "shader&UEShader&Transparent&Skin_invincible_culloff";
			mMaterialType = UEMaterialType.Shield;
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
