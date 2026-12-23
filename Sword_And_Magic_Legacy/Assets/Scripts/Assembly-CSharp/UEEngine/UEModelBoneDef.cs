using System.Collections.Generic;

namespace UEEngine
{
	public class UEModelBoneDef
	{
		public const string LeftHandHanger = "LeftHand";

		public const string RightHandHanger = "RightHand";

		public const string RideHanger = "Rider";

		public const string StandHanger = "Stander";

		public const string HugHanger = "Hug";

		public const string WingHanger = "Wing";

		public const string LookPoint = "LOOK";

		public const string NAME = "NAME";

		public const string CENTROID = "Bip001";

		public const string HEAD = "Bip001 Head";

		public const string FOOT = "Bip001 Footsteps";

		public const string PrefixHH = "HH_";

		public const string PrefixCC = "CC_";

		public const string PrefixBJ = "BJ_";

		public const string RangeBJ = "RangeBJ";

		public const string HHLeftHandWeapon = "HH_LeftHandWeapon";

		public const string HHRightHandWeapon = "HH_RightHandWeapon";

		public const string HHLeftBackWeapon = "HH_LeftBack";

		public const string HHRightBackWeapon = "HH_RightBack";

		public const string HHBackDunPai = "HH_Back_DunPai";

		public const string HHHead = "HH_tou";

		public const string HHRide = "HH_Ride";

		public const string HHStand = "HH_Stand";

		public const string HHShenti = "HH_shenti";

		public const string HHBind = "HH_Bind";

		public const string HHFuKong = "HH_FuKong004";

		public const string CCWeapon = "CC_Weapon";

		public const string CCWeaponEffect = "HH_Tip";

		public const string CCWeaponBase = "CC_Base";

		public const string CCWeaponBase1 = "CC_Base001";

		public const string CCDunPai = "HH_Base_DunPai";

		public const string CCRide = "CC_Ride";

		public const string CCStand = "CC_Stand";

		public const string CCBind = "CC_Bind";

		public const string CCSpine = "CC_Spine";

		public const string AnimJJExt = "_JJ";

		public const string AnimFZExt = "_FZ";

		public const string AnimSJQExt = "_SJQ";

		public const string AnimSJExt = "_SJ";

		public const string AnimGJExt = "_GJ";

		public const string AnimTYExt = "_TY";

		public const string HHBrideRide = "HH_BrideRide";

		public const string HHGroomRide = "HH_GroomRide";

		public const string AnimJiaYuanPre = "JiaYuan_";

		public static readonly string[] MulitiRideHanger = new string[5] { "Rider", "Rider_1", "Rider_2", "Rider_3", "Rider_4" };

		public static readonly string[] HHMulitiRide = new string[5] { "HH_MultiRide_0", "HH_MultiRide_1", "HH_MultiRide_2", "HH_MultiRide_3", "HH_MultiRide_4" };

		public static readonly string[] HomeFurnitureHanger = new string[3] { "Furniture_1", "Furniture_2", "Furniture_3" };

		public static readonly string[] HHHomeFurniture = new string[3] { "HH_INTERACT_1", "HH_INTERACT_2", "HH_INTERACT_3" };

		public static Dictionary<string, string> AttachHangerDic = new Dictionary<string, string>
		{
			{ "LeftHand", "左手武器" },
			{ "RightHand", "右手武器" }
		};
	}
}
