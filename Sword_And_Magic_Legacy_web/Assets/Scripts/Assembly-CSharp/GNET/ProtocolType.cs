namespace GNET
{
	internal class ProtocolType
	{
		public const int PROTOCOL_TEAMAPPLYRQST = 605;

		public const int PROTOCOL_TEAMINVITERQST = 606;

		public const int PROTOCOL_TEAMINVITENOTIFY = 607;

		public const int PROTOCOL_GETENGAGEDNOTIFY = 872;

		public const int PROTOCOL_GETMARRIEDNOTIFY = 884;

		public const int PROTOCOL_RESPONSE = 2;

		public const int PROTOCOL_COMMONRESPONSE = 37;

		public const int PROTOCOL_KEYREESTABLISH = 756;

		public const int PROTOCOL_ROLELIST = 6;

		public const int PROTOCOL_CREATEROLE = 25;

		public const int PROTOCOL_DELETEROLE = 27;

		public const int PROTOCOL_SELECTROLE = 8;

		public const int PROTOCOL_UNDODELETEROLE = 29;

		public const int PROTOCOL_ENTERWORLD = 18;

		public const int PROTOCOL_LINELIST_RE = 13;

		public const int PROTOCOL_GETMAILLIST = 402;

		public const int PROTOCOL_GETMAIL = 404;

		public const int PROTOCOL_GETMAILATTACH = 406;

		public const int PROTOCOL_DELETEMAIL = 408;

		public const int PROTOCOL_PRESERVEMAIL = 410;

		public const int PROTOCOL_BLOCKPLAYERMAIL = 429;

		public const int PROTOCOL_PLAYERSENDMAIL = 412;

		public const int PROTOCOL_GETALLMAILATTACH = 424;

		public const int PROTOCOL_WEDDINGINVITATION = 890;

		public const int PROTOCOL_ERRORINFO = 95;

		public const int PROTOCOL_CHALLENGE = 1;

		public const int PROTOCOL_KEYEXCHANGE = 3;

		public const int PROTOCOL_ONLINEANNOUNCE = 4;

		public const int PROTOCOL_ANNOUNCEFORBIDINFO = 152;

		public const int PROTOCOL_LINELIST = 12;

		public const int PROTOCOL_FUNCTIONSWITCHNOTIFY = 34;

		public const int PROTOCOL_PINGCOUNTER = 116;

		public const int PROTOCOL_QUEUEINFO = 2002;

		public const int PROTOCOL_ROLELIST_RE = 7;

		public const int PROTOCOL_CREATEROLE_RE = 26;

		public const int PROTOCOL_DELETEROLE_RE = 28;

		public const int PROTOCOL_SELECTROLE_RE = 9;

		public const int PROTOCOL_UNDODELETEROLE_RE = 30;

		public const int PROTOCOL_LINEDATA = 100;

		public const int PROTOCOL_CHANGECS_RE = 755;

		public const int PROTOCOL_ENTERRETURNSERVER_RE = 3052;

		public const int PROTOCOL_PLAYERLOGOUT = 23;

		public const int PROTOCOL_GETPLAYERBASEINFO_RE = 130;

		public const int PROTOCOL_GETPLAYERBASEINFOCRC_RE = 132;

		public const int PROTOCOL_GETPLAYERBRIEFINFO_RE = 134;

		public const int PROTOCOL_GETPLAYERIDBYNAME_RE = 137;

		public const int PROTOCOL_SETGAMECONFIG_RE = 87;

		public const int PROTOCOL_GETGAMECONFIG_RE = 89;

		public const int PROTOCOL_CHATMESSAGE = 113;

		public const int PROTOCOL_WORLDCHAT = 112;

		public const int PROTOCOL_PRIVATECHAT = 111;

		public const int PROTOCOL_PUBLICCHAT_RE = 117;

		public const int PROTOCOL_WORLDCHATREPORT_RE = 119;

		public const int PROTOCOL_TEAMLISTNOTIFY = 609;

		public const int PROTOCOL_TEAMLEAVE_RE = 612;

		public const int PROTOCOL_TEAMAPPLY_RE = 602;

		public const int PROTOCOL_TEAMINVITE_RE = 604;

		public const int PROTOCOL_TEAMABDICATE_RE = 620;

		public const int PROTOCOL_TEAMINSTANCERESET_RE = 614;

		public const int PROTOCOL_TEAMJOINMEMBER = 610;

		public const int PROTOCOL_TEAMMEMBERINFONOTIFY = 622;

		public const int PROTOCOL_TEAMMEMBERNOTIFY = 623;

		public const int PROTOCOL_TEAMLINENOTIFY = 608;

		public const int PROTOCOL_TEAMPICKUP = 624;

		public const int PROTOCOL_TEAMMESSAGENOTIFY = 626;

		public const int PROTOCOL_TEAMINSTANCENOTIFY = 660;

		public const int PROTOCOL_TEAMNOTIFYADDVITAL = 629;

		public const int PROTOCOL_TEAMNOTIFYRESETINSTANCETIMES = 630;

		public const int PROTOCOL_ANNOUNCENEWMAIL = 401;

		public const int PROTOCOL_GETMAILLIST_RE = 403;

		public const int PROTOCOL_GETMAIL_RE = 405;

		public const int PROTOCOL_GETMAILATTACH_RE = 407;

		public const int PROTOCOL_DELETEMAIL_RE = 409;

		public const int PROTOCOL_PRESERVEMAIL_RE = 411;

		public const int PROTOCOL_BLOCKPLAYERMAIL_RE = 430;

		public const int PROTOCOL_PLAYERSENDMAIL_RE = 413;

		public const int PROTOCOL_GETALLMAILATTACH_RE = 425;

		public const int PROTOCOL_PLATFORMREGISTER_RE = 702;

		public const int PROTOCOL_PLATFORMCANCEL_RE = 706;

		public const int PROTOCOL_PLATFORMREGISTERINFO_RE = 708;

		public const int PROTOCOL_PLATFORMTEAMINVITE = 709;

		public const int PROTOCOL_PLATFORMTEAMINVITESTATUSNOTIFY = 711;

		public const int PROTOCOL_PLATFORMTEAMINVITEREJECTNOTIFY = 712;

		public const int PROTOCOL_PLAYERCHANGELINE_RE = 141;

		public const int PROTOCOL_ADDFRIEND_RE = 802;

		public const int PROTOCOL_GETFRIENDS_RE = 808;

		public const int PROTOCOL_DELFRIEND_RE = 806;

		public const int PROTOCOL_ADDTOBLACKLIST_RE = 815;

		public const int PROTOCOL_DELFROMBLACKLIST_RE = 818;

		public const int PROTOCOL_FRIENDSTATUS = 813;

		public const int PROTOCOL_DELENEMY_RE = 821;

		public const int PROTOCOL_DELTEMPFRIEND_RE = 824;

		public const int PROTOCOL_GETEXTRAINFO_RE = 826;

		public const int PROTOCOL_GETBLACKLIST_RE = 829;

		public const int PROTOCOL_GETENEMYLIST_RE = 831;

		public const int PROTOCOL_GETTEMPFRIENDS_RE = 809;

		public const int PROTOCOL_GETMAILANDFRIEND_RE = 434;

		public const int PROTOCOL_GETMESSAGE_RE = 436;

		public const int PROTOCOL_GETNEWMESSAGE_RE = 438;

		public const int PROTOCOL_NOTIFYNEWMESSAGE = 439;

		public const int PROTOCOL_QUERYNEWNOTIFY_RE = 441;

		public const int PROTOCOL_GETINTIMETOP_RE = 853;

		public const int PROTOCOL_GETPVPTOPSPEC_RE = 859;

		public const int PROTOCOL_PVPLADDEREVENTNOTIFY = 861;

		public const int PROTOCOL_GETPVPLADDERRECORD_RE = 862;

		public const int PROTOCOL_GETARENAINFO_RE = 665;

		public const int PROTOCOL_RENAMEROLE_RE = 148;

		public const int PROTOCOL_NOTIFYCACHEDEQUIPINFO = 2001;

		public const int PROTOCOL_SENDFLOWERS_RE = 155;

		public const int PROTOCOL_CREATELEAGUE_RE = 901;

		public const int PROTOCOL_DISMISSLEAGUE_RE = 909;

		public const int PROTOCOL_LEAGUEINVITE_RE = 911;

		public const int PROTOCOL_APPLYJOINLEAGUE_RE = 913;

		public const int PROTOCOL_LEAGUEAUDITAPPLY_RE = 915;

		public const int PROTOCOL_WITHDRAWLEAGUE_RE = 917;

		public const int PROTOCOL_LEAGUERESIGN_RE = 919;

		public const int PROTOCOL_LEAGUEDEMISE_RE = 921;

		public const int PROTOCOL_LEAGUECOMMISSION_RE = 923;

		public const int PROTOCOL_LEAGUEMODIFYRIGHTS_RE = 925;

		public const int PROTOCOL_LEAGUEMODIFYCASTENAME_RE = 927;

		public const int PROTOCOL_LEAGUEEXPEL_RE = 929;

		public const int PROTOCOL_LEAGUEUPGRADE_RE = 936;

		public const int PROTOCOL_GETLEAGUEBASICINFOLIST_RE = 938;

		public const int PROTOCOL_GETLEAGUEAPPLYLIST_RE = 940;

		public const int PROTOCOL_UNDODISMISSLEAGUE_RE = 934;

		public const int PROTOCOL_AGREEJOINLEAGUE_RE = 944;

		public const int PROTOCOL_GETLEAGUEMEMBERINFO_RE = 947;

		public const int PROTOCOL_LEAGUEGET_RE = 949;

		public const int PROTOCOL_NEWAPPLYJOINLEAGUE = 951;

		public const int PROTOCOL_JOINLEAGUERESULT = 952;

		public const int PROTOCOL_NOTIFYLEAGUEINVITE = 954;

		public const int PROTOCOL_LEAGUEADDMEMBER = 955;

		public const int PROTOCOL_LEAGUESYNCMEMBER = 956;

		public const int PROTOCOL_GETLEAGUEBRIEFINFO_RE = 958;

		public const int PROTOCOL_LEAGUEBROADCAST = 932;

		public const int PROTOCOL_NOTIFYLEAGUEKICKOUT = 959;

		public const int PROTOCOL_MODIFYLEAGUEANNOUNCE_RE = 961;

		public const int PROTOCOL_LEAGUEREPUTATIONNOTIFY = 966;

		public const int PROTOCOL_LEAGUETASKCOUNTERNOTIFY = 969;

		public const int PROTOCOL_LEAGUERENAME_RE = 971;

		public const int PROTOCOL_SYNCLEAGUENAME = 973;

		public const int PROTOCOL_SETAUTOJOINLEAGUECFG_RE = 975;

		public const int PROTOCOL_LEAGUEREFUSEALLAPPLY_RE = 977;

		public const int PROTOCOL_SETLEAGUEACTIVITY_RE = 979;

		public const int PROTOCOL_GETLEAGUEACTIVITY_RE = 981;

		public const int PROTOCOL_GETALLMAPOWNERLEAGUE_RE = 983;

		public const int PROTOCOL_GETLEAGUEACTIVITYCFG_RE = 985;

		public const int PROTOCOL_GETLEAGUEWARMAPLIST_RE = 987;

		public const int PROTOCOL_HELPSACRIFICE_RE = 990;

		public const int PROTOCOL_LEAGUEIMPEACHAPPLY_RE = 1152;

		public const int PROTOCOL_AUCTIONOPEN_RE = 1001;

		public const int PROTOCOL_AUCTIONCLOSE_RE = 1019;

		public const int PROTOCOL_AUCTIONGETITEM_RE = 1003;

		public const int PROTOCOL_AUCTIONBID_RE = 1007;

		public const int PROTOCOL_AUCTIONGET_RE = 1005;

		public const int PROTOCOL_AUCTIONLIST_RE = 1022;

		public const int PROTOCOL_AUCTIONLISTWITHFILTERS_RE = 1014;

		public const int PROTOCOL_AUCTIONOPENSELFSHOP_RE = 1026;

		public const int PROTOCOL_GETAUCTIONMAILATTACH_RE = 1035;

		public const int PROTOCOL_AUCTIONREOPEN_RE = 1038;

		public const int PROTOCOL_AUCTIONNOTIFY = 1039;

		public const int PROTOCOL_UNLOCKAUCTIONBAR_RE = 1046;

		public const int PROTOCOL_GMSHUTDOWNSERVER = 1053;

		public const int PROTOCOL_CHARGEAWARDNOTIFY = 225;

		public const int PROTOCOL_GETSPREADINFO_RE = 2007;

		public const int PROTOCOL_GETENGAGEDRESPONSE = 873;

		public const int PROTOCOL_REMOVEENGAGEMENT_RE = 878;

		public const int PROTOCOL_SYNCCOUPLEINFOTOCLIENT = 882;

		public const int PROTOCOL_GETMARRIEDRESPONSE = 887;

		public const int PROTOCOL_DIVORCE_RE = 889;

		public const int PROTOCOL_GETCAMPINFO_RE = 1101;

		public const int PROTOCOL_JOINCAMP_RE = 1104;

		public const int PROTOCOL_GETALLCAMPINFO_RE = 1108;

		public const int PROTOCOL_GETCAMPROLERANK_RE = 1116;

		public const int PROTOCOL_PLAYERENTERCAMP_RE = 1130;

		public const int PROTOCOL_GETCLUSTERROLELIST_RE = 834;

		public const int PROTOCOL_INVITEACCOUNTFRIEND_RE = 1705;

		public const int PROTOCOL_GETACCOUNTINVITEINFO_RE = 1707;

		public const int PROTOCOL_GETLINESHOPORDERID_RE = 509;

		public const int PROTOCOL_NORMALHOUSELISTGET_RE = 1532;

		public const int PROTOCOL_HOMEANNOUNCEMENTUPDATE_RE = 1534;

		public const int PROTOCOL_HOMEANNOUNCEMENTQUERY_RE = 1536;

		public const int PROTOCOL_HOMEACCESSUPDATE_RE = 1540;

		public const int PROTOCOL_HOMEMAINTAINQUERY_RE = 1538;

		public const int PROTOCOL_HOMEOPENWORLDLISTGET_RE = 1544;

		public const int PROTOCOL_HOMEWORLDOPENCOUNTDOWN_RE = 1556;

		public const int PROTOCOL_HOMEGETVISITORMESSAGE_RE = 1560;

		public const int PROTOCOL_GETRANDOMROLENAME_RE = 1569;

		public const int PROTOCOL_QUERYREDPACKETBRIEF_RE = 3008;

		public const int PROTOCOL_QUERYREDPACKETDETAIL_RE = 3010;

		public const int PROTOCOL_REFRESHREDPACKET = 3011;

		public const int PROTOCOL_PLAYERBINDPARTNER_RE = 3056;

		public const int PROTOCOL_GETROLEBINDINFO_RE = 3068;

		public const int PROTOCOL_UDPNOTIFYANDQUERYORDER = 513;

		public const int PROTOCOL_KEEPALIVE = 97;

		public const int PROTOCOL_CLIENTLOGREPORT = 996;

		public const int PROTOCOL_TOKENREFRESH = 899;

		public const int PROTOCOL_RELOGIN = 31;

		public const int PROTOCOL_GETLINELIST = 33;

		public const int PROTOCOL_GETPLAYERBASEINFO = 129;

		public const int PROTOCOL_GETPLAYERBASEINFOCRC = 131;

		public const int PROTOCOL_GETPLAYERIDBYNAME = 136;

		public const int PROTOCOL_GETPLAYERBRIEFINFO = 133;

		public const int PROTOCOL_SETGAMECONFIG = 86;

		public const int PROTOCOL_GETGAMECONFIG = 88;

		public const int PROTOCOL_PUBLICCHAT = 114;

		public const int PROTOCOL_WORLDCHATREPORT = 118;

		public const int PROTOCOL_CHECKNEWMAIL = 400;

		public const int PROTOCOL_TEAMAPPLY = 601;

		public const int PROTOCOL_TEAMINVITE = 603;

		public const int PROTOCOL_TEAMLEAVE = 611;

		public const int PROTOCOL_TEAMABDICATE = 619;

		public const int PROTOCOL_TEAMINSTANCERESET = 613;

		public const int PROTOCOL_PLATFORMREGISTER = 701;

		public const int PROTOCOL_PLATFORMCANCEL = 705;

		public const int PROTOCOL_PLATFORMREGISTERINFO = 707;

		public const int PROTOCOL_PLATFORMTEAMINVITE_RE = 710;

		public const int PROTOCOL_INITCENTRALCAMPINFO = 1132;

		public const int PROTOCOL_PLAYERENTERCAMP = 1129;

		public const int PROTOCOL_JOINCAMPTOCENTRAL = 1125;

		public const int PROTOCOL_ADDFRIEND = 801;

		public const int PROTOCOL_ADDFRIENDRESPONSE = 803;

		public const int PROTOCOL_DELFRIEND = 805;

		public const int PROTOCOL_GETFRIENDS = 807;

		public const int PROTOCOL_ADDTOBLACKLIST = 814;

		public const int PROTOCOL_DELFROMBLACKLIST = 817;

		public const int PROTOCOL_DELENEMY = 820;

		public const int PROTOCOL_DELTEMPFRIEND = 823;

		public const int PROTOCOL_GETEXTRAINFO = 825;

		public const int PROTOCOL_GETBLACKLIST = 828;

		public const int PROTOCOL_GETENEMYLIST = 830;

		public const int PROTOCOL_GETTEMPFRIENDS = 804;

		public const int PROTOCOL_GETMAILANDFRIEND = 433;

		public const int PROTOCOL_GETMESSAGE = 435;

		public const int PROTOCOL_GETNEWMESSAGE = 437;

		public const int PROTOCOL_QUERYNEWNOTIFY = 440;

		public const int PROTOCOL_CREATELEAGUE = 900;

		public const int PROTOCOL_DISMISSLEAGUE = 908;

		public const int PROTOCOL_LEAGUEINVITE = 910;

		public const int PROTOCOL_APPLYJOINLEAGUE = 912;

		public const int PROTOCOL_LEAGUEAUDITAPPLY = 914;

		public const int PROTOCOL_WITHDRAWLEAGUE = 916;

		public const int PROTOCOL_LEAGUERESIGN = 918;

		public const int PROTOCOL_LEAGUEDEMISE = 920;

		public const int PROTOCOL_LEAGUECOMMISSION = 922;

		public const int PROTOCOL_LEAGUEMODIFYRIGHTS = 924;

		public const int PROTOCOL_LEAGUEMODIFYCASTENAME = 926;

		public const int PROTOCOL_LEAGUEEXPEL = 928;

		public const int PROTOCOL_LEAGUEUPGRADE = 935;

		public const int PROTOCOL_GETLEAGUEBASICINFOLIST = 937;

		public const int PROTOCOL_GETLEAGUEAPPLYLIST = 939;

		public const int PROTOCOL_UNDODISMISSLEAGUE = 933;

		public const int PROTOCOL_AGREEJOINLEAGUE = 943;

		public const int PROTOCOL_GETLEAGUEMEMBERINFO = 946;

		public const int PROTOCOL_LEAGUEGET = 948;

		public const int PROTOCOL_GETLEAGUEBRIEFINFO = 957;

		public const int PROTOCOL_MODIFYLEAGUEANNOUNCE = 960;

		public const int PROTOCOL_LEAGUERENAME = 970;

		public const int PROTOCOL_SETAUTOJOINLEAGUECFG = 974;

		public const int PROTOCOL_LEAGUEREFUSEALLAPPLY = 976;

		public const int PROTOCOL_SETLEAGUEACTIVITY = 978;

		public const int PROTOCOL_GETLEAGUEACTIVITY = 980;

		public const int PROTOCOL_GETALLMAPOWNERLEAGUE = 982;

		public const int PROTOCOL_GETLEAGUEACTIVITYCFG = 984;

		public const int PROTOCOL_GETLEAGUEWARMAPLIST = 986;

		public const int PROTOCOL_HELPSACRIFICE = 989;

		public const int PROTOCOL_LEAGUEIMPEACHAPPLY = 1151;

		public const int PROTOCOL_AUCTIONOPEN = 1000;

		public const int PROTOCOL_AUCTIONBID = 1006;

		public const int PROTOCOL_AUCTIONGET = 1004;

		public const int PROTOCOL_AUCTIONGETITEM = 1002;

		public const int PROTOCOL_AUCTIONLIST = 1021;

		public const int PROTOCOL_AUCTIONCLOSE = 1018;

		public const int PROTOCOL_AUCTIONLISTWITHFILTERS = 1013;

		public const int PROTOCOL_AUCTIONOPENSELFSHOP = 1025;

		public const int PROTOCOL_AUCTIONREOPEN = 1031;

		public const int PROTOCOL_GETAUCTIONMAILATTACH = 1034;

		public const int PROTOCOL_UNLOCKAUCTIONBAR = 1044;

		public const int PROTOCOL_GETINTIMETOP = 852;

		public const int PROTOCOL_GETPVPLADDERRECORD = 865;

		public const int PROTOCOL_GETARENAINFO = 664;

		public const int PROTOCOL_GETCHARGEAWARDINFO = 226;

		public const int PROTOCOL_GETSPREADINFO = 2006;

		public const int PROTOCOL_REMOVEENGAGEMENT = 877;

		public const int PROTOCOL_DIVORCE = 888;

		public const int PROTOCOL_JOINCAMP = 1103;

		public const int PROTOCOL_GETALLCAMPINFO = 1107;

		public const int PROTOCOL_GETCAMPROLERANK = 1115;

		public const int PROTOCOL_GETCLUSTERROLELIST = 833;

		public const int PROTOCOL_INVITEACCOUNTFRIEND = 1704;

		public const int PROTOCOL_GETACCOUNTINVITEINFO = 1706;

		public const int PROTOCOL_GETLINESHOPORDERID = 508;

		public const int PROTOCOL_NORMALHOUSELISTGET = 1531;

		public const int PROTOCOL_HOMEANNOUNCEMENTUPDATE = 1533;

		public const int PROTOCOL_HOMEANNOUNCEMENTQUERY = 1535;

		public const int PROTOCOL_HOMEACCESSUPDATE = 1539;

		public const int PROTOCOL_HOMEMAINTAINQUERY = 1537;

		public const int PROTOCOL_HOMEACCESSQUERY = 1541;

		public const int PROTOCOL_HOMEWORLDOPENCOUNTDOWN = 1555;

		public const int PROTOCOL_HOMEGETVISITORMESSAGE = 1559;

		public const int PROTOCOL_HOMESETVISITORMESSAGE = 1561;

		public const int PROTOCOL_GETRANDOMROLENAME = 1568;

		public const int PROTOCOL_QUERYREDPACKETBRIEF = 3007;

		public const int PROTOCOL_QUERYREDPACKETDETAIL = 3009;

		public const int PROTOCOL_GETROLEBINDINFO = 3067;

		public const int PROTOCOL_UDPQUERYORDER = 512;
	}
}
