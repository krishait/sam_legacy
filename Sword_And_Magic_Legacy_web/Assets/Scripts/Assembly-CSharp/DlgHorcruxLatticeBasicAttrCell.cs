internal class DlgHorcruxLatticeBasicAttrCell : DlgTabCell
{
	public UILabel attr_desc;

	public UILabel value;

	public void set_info(int propID, int proplevel, LATTICE_HORCRUX_CONFIG LatticeHorcConf)
	{
		UEHostHorcruxLattice hostHorcruxLatticeMan = UEGlobal.GetHostHorcruxLatticeMan();
		if (attr_desc != null && value != null && hostHorcruxLatticeMan != null)
		{
			attr_desc.text = hostHorcruxLatticeMan.GetPropNameFromAddOnPackage(propID);
			value.text = hostHorcruxLatticeMan.GetSkillValueFromAddOnConf(LatticeHorcConf, propID, proplevel);
		}
	}
}
