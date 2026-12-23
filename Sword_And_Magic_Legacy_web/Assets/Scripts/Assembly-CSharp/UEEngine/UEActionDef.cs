using System.Collections.Generic;

namespace UEEngine
{
	public class UEActionDef
	{
		public static float MaxAnimationWeight = 1f;

		public static float MaxCorrectTime = 0.05f;

		public const string AnimationMixUpName = "_mixup";

		public const string AnimationMixDownName = "_nixdown";

		public static Dictionary<string, string> AnimationLayerType = new Dictionary<string, string>
		{
			{ "StandbyLayer", "待机层" },
			{ "RunLayer", "移动层" },
			{ "SmallHitLayer", "小受击层" },
			{ "AttackLayer", "移动攻击层" },
			{ "DownMoveLayer", "移动下半身层" },
			{ "BigHitLayer", "大受击层" },
			{ "SkillLayer", "技能层" },
			{ "ControlLayer", "无位移控制层" },
			{ "DisplaceControlLayer", "有位移控制层" },
			{ "DieLayer", "死亡层" },
			{ "FUNRITURE_ONE_LAYER", "家具1层级" },
			{ "FUNRITURE_TWO_LAYER", "家具2层级" },
			{ "FUNRITURE_THREE_LAYER", "家具3层级" }
		};

		public static Dictionary<string, string> ActionLayerType = new Dictionary<string, string>
		{
			{ "STANDBY_LAYER", "待机层级" },
			{ "MOVE_LAYER", "移动层级" },
			{ "STRIKE_LAYER", "受击层级" },
			{ "SKILL_LAYER", "技能层级" },
			{ "INSTANT_SKILL_LAYER", "瞬发技能层级" },
			{ "BUFF_LAYER", "buff层级" },
			{ "NO_DISPLACE_CONTROL_LAYER", "无位移控制层级" },
			{ "DISPLACE_CONTROL_LAYER", "有位移控制层级" },
			{ "DEATH_LAYER", "死亡层级" },
			{ "SPECIAL_ONE_LAYER", "特殊1层级" },
			{ "SPECIAL_TWO_LAYER", "特殊2层级" },
			{ "SPECIAL_THREE_LAYER", "特殊3层级" },
			{ "FUNRITURE_ONE_LAYER", "家具1层级" },
			{ "FUNRITURE_TWO_LAYER", "家具2层级" },
			{ "FUNRITURE_THREE_LAYER", "家具3层级" }
		};

		public static Dictionary<string, string> AnimationMixType = new Dictionary<string, string>
		{
			{ "None", "不融合" },
			{ "UpMix", "上半身融合" },
			{ "DownMix", "下半身融合" }
		};

		public static Dictionary<string, string> ActionBranchDic = new Dictionary<string, string>
		{
			{ "-1", "全系" },
			{ "0", "第0系" },
			{ "1", "第1系" },
			{ "2", "第2系" }
		};

		public static Dictionary<string, string> ActionPriorityDic = new Dictionary<string, string>
		{
			{ "LOW", "最低级" },
			{ "NORMAL", "普通级" },
			{ "HIGH", "高级" },
			{ "HIGHEST", "最高级" }
		};

		public static float FixCorrectTime(float time)
		{
			float num = time - MaxCorrectTime;
			return (!(num < 0f)) ? num : 0f;
		}
	}
}
