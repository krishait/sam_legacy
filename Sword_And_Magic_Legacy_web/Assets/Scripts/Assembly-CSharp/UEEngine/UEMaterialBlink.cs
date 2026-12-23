using UnityEngine;

namespace UEEngine
{
	public class UEMaterialBlink : UEMaterial
	{
		private Color blinkColor = new Color(0.5f, 0.5f, 0.5f, 1f);

		public Color BlinkColor
		{
			get
			{
				return blinkColor;
			}
			set
			{
				blinkColor = value;
				if (mMaterial != null)
				{
					mMaterial.SetColor("_BlinkColor", blinkColor);
				}
				if (mNewMatDic != null)
				{
					var enumerator = mNewMatDic.GetEnumerator();
					while (enumerator.MoveNext())
					{
						Material[] materials = enumerator.Current.Value;
						if (materials != null)
						{
							for (int i = 0; i < materials.Length; i++)
							{
								if (materials[i] != null && materials[i].HasProperty("_BlinkColor"))
								{
									materials[i].SetColor("_BlinkColor", blinkColor);
								}
							}
						}
					}
				}
			}
		}

		public UEMaterialBlink()
		{
			mShaderName = "shader&UEShader&Character_blink";
			mMaterialType = UEMaterialType.Blink;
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
				mMaterial.SetColor("_BlinkColor", blinkColor);
			}
			return flag;
		}
	}
}
