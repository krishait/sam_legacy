using System.Collections.Generic;

public class DetailSetting
{
	public int EffectLevel { get; set; }

	public int ShadowLevel { get; set; }

	public int PlayerMaxShowNum { get; set; }

	public int NPCMaxShowNum { get; set; }

	public float MatterViewRadius { get; set; }

	public float GrassViewRadius { get; set; }

	public float NameShowRadius { get; set; }

	public int NpcNameMaxNum { get; set; }

	public int[] ChatMsgMaxNums { get; set; }

	public bool IsLoadUITexture { get; set; }

	public bool[] IsLoadUIModels { get; set; }

	public bool IsCacheDemoPlayer { get; set; }

	public bool[] IsLoadEffects { get; set; }

	public bool IsMusicOn { get; set; }

	public bool IsSoundOn { get; set; }

	public float HomeLandObjViewRadius { get; set; }

	public static List<string> ConstTextures { get; set; }

	public static List<string> EffectList { get; set; }
}
