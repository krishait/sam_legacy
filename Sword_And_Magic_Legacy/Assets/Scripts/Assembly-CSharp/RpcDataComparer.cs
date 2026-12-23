using System.Collections;
using GNET.Rpcdata;

public class RpcDataComparer : IComparer
{
	int IComparer.Compare(object i, object j)
	{
		return (((LeagueApplyInfo)i).apply_time <= ((LeagueApplyInfo)j).apply_time) ? 1 : (-1);
	}
}
