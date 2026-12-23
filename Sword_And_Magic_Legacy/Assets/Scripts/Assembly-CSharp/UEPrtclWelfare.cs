using System.Collections.Generic;
using GNET;
using GNET.Rpcdata;

public class UEPrtclWelfare
{
	public static int On_Protocol_PlayerBindPartner_Re(Protocol protocol)
	{
		PlayerBindPartner_Re playerBindPartner_Re = (PlayerBindPartner_Re)protocol;
		if (playerBindPartner_Re.retcode == 0)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("BIND_OK_DESC"), UEGlobal.GetString("BIND_OK_TITLE"));
		}
		else if (playerBindPartner_Re.retcode == 1255)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("BIND_TIME_LIMIT_DESC"), UEGlobal.GetString("BIND_TIME_LIMIT_TITLE"));
		}
		else if (playerBindPartner_Re.retcode == 1257)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("BOUND_TIME_LIMIT_DESC"), UEGlobal.GetString("BIND_TIME_LIMIT_TITLE"));
		}
		else if (playerBindPartner_Re.retcode == 1252)
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetString("BIND_ERR_SELF"), UEGlobal.GetString("BIND_FAIL_TITLE"));
		}
		else
		{
			UEGlobal.PopupMsgBox(DlgMsgBox.MB_STYLE.OK, UEGlobal.GetNetErrorMsg((NET_ERROR)playerBindPartner_Re.retcode), UEGlobal.GetString("BIND_FAIL_TITLE"));
		}
		return 0;
	}

	public static int On_Protocol_GetRoleBindRe(Protocol protocol)
	{
		GetRoleBindInfo_Re getRoleBindInfo_Re = (GetRoleBindInfo_Re)protocol;
		UEWelfareMan welfareMan = UEGlobal.GetWelfareMan();
		if (welfareMan != null)
		{
			if (welfareMan.RoleBoundInfo == null)
			{
				welfareMan.RoleBoundInfo = new List<RoleBindDetail>();
			}
			else
			{
				welfareMan.RoleBoundInfo.Clear();
			}
			if (getRoleBindInfo_Re.bound_list != null)
			{
				for (int i = 0; i < getRoleBindInfo_Re.bound_list.Count; i++)
				{
					welfareMan.RoleBoundInfo.Add(getRoleBindInfo_Re.bound_list[i] as RoleBindDetail);
				}
			}
			if (welfareMan.RoleBindInfo == null)
			{
				welfareMan.RoleBindInfo = new List<RoleBindDetail>();
			}
			else
			{
				welfareMan.RoleBindInfo.Clear();
			}
			if (getRoleBindInfo_Re.bind_list != null)
			{
				for (int j = 0; j < getRoleBindInfo_Re.bind_list.Count; j++)
				{
					welfareMan.RoleBindInfo.Add(getRoleBindInfo_Re.bind_list[j] as RoleBindDetail);
				}
			}
			DlgWelfareReturnBind dialog = UEGlobal.GetUIMan().GetDialog<DlgWelfareReturnBind>();
			if (dialog != null)
			{
				dialog.RefreshBindInfo();
			}
			DlgWelfareReturnBound dialog2 = UEGlobal.GetUIMan().GetDialog<DlgWelfareReturnBound>();
			if (dialog2 != null)
			{
				dialog2.RefreshBoundInfo();
			}
		}
		return 0;
	}

	public static void RegisterPrtclWelfare(ProtocolHandler handler)
	{
		if (handler != null)
		{
			handler.RegisterHandler(3056, new HandlerStub(On_Protocol_PlayerBindPartner_Re, 2));
			handler.RegisterHandler(3068, new HandlerStub(On_Protocol_GetRoleBindRe, 2));
		}
	}
}
