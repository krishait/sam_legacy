internal class DlgHorcruxLatticeLinkAttrCell : DlgTabCell
{
	public UISprite color_sprite;

	public UILabel link_num;

	public UILabel skill_desc;

	public void set_info(int index, int linkNum, LATTICE_HORCRUX_CONFIG latticeHorcConf)
	{
		LATTICE_COLOR_CONFIG latticeColorConfig = UEDataUtil.GetLatticeColorConfig();
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (latticeColorConfig != null && hostHorcruxLatticeMan != null)
		{
			LATTICE_COLOR_CONFIG.color_conf color_conf = latticeColorConfig.color_info[index];
			string propNameFromAddOnPackage = hostHorcruxLatticeMan.GetPropNameFromAddOnPackage(color_conf.addon_package_id);
			string linkValFromAddOnConf = hostHorcruxLatticeMan.GetLinkValFromAddOnConf(latticeHorcConf, color_conf.addon_package_id, linkNum);
			skill_desc.text = string.Format(UEGlobal.GetString("HORCRUX_LATTICE_PROP_DESC"), propNameFromAddOnPackage, linkValFromAddOnConf);
			link_num.text = linkNum.ToString();
			color_sprite.color = hostHorcruxLatticeMan.GetColorByEnum((UEHostHorcruxLattice.EdgeColor)index);
			link_num.SetGray(linkNum <= 0);
			skill_desc.SetGray(linkNum <= 0);
		}
	}
}
