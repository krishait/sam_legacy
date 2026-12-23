using System.IO;

public class ARENA_CONFIG : DATA_CONFIG
{
	public struct OpenTime
	{
		public WEEKDAY_TIME start;

		public WEEKDAY_TIME end;
	}

	public struct Award_Item
	{
		public int id;

		public int mount;
	}

	public struct Arena_Award
	{
		public Award_Item[] awards;
	}

	public struct Arean_Title_Text_Id
	{
		public int threshold;

		public int text_id;
	}

	public OpenTime[] openTimes = new OpenTime[2];

	public int award_time;

	public int award_mail_tid;

	public int top_mail_tid;

	public int cash_reset_tid;

	public int money_ticket_tid;

	public int money_ticket_price;

	public int cash_ticket_tid;

	public int cash_ticket_price;

	public Arena_Award[] moneyAwards = new Arena_Award[6];

	public Arena_Award[] cashAwards = new Arena_Award[6];

	public Arean_Title_Text_Id[] topTitleTextIds = new Arean_Title_Text_Id[30];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < openTimes.Length; i++)
		{
			openTimes[i].start = default(WEEKDAY_TIME);
			openTimes[i].start.load_data(br);
			openTimes[i].end = default(WEEKDAY_TIME);
			openTimes[i].end.load_data(br);
		}
		award_time = br.ReadInt32();
		award_mail_tid = br.ReadInt32();
		top_mail_tid = br.ReadInt32();
		cash_reset_tid = br.ReadInt32();
		money_ticket_tid = br.ReadInt32();
		money_ticket_price = br.ReadInt32();
		cash_ticket_tid = br.ReadInt32();
		cash_ticket_price = br.ReadInt32();
		for (int j = 0; j < moneyAwards.Length; j++)
		{
			moneyAwards[j].awards = new Award_Item[2];
			for (int k = 0; k < moneyAwards[j].awards.Length; k++)
			{
				moneyAwards[j].awards[k].id = br.ReadInt32();
				moneyAwards[j].awards[k].mount = br.ReadInt32();
			}
		}
		for (int l = 0; l < cashAwards.Length; l++)
		{
			cashAwards[l].awards = new Award_Item[2];
			for (int m = 0; m < cashAwards[l].awards.Length; m++)
			{
				cashAwards[l].awards[m].id = br.ReadInt32();
				cashAwards[l].awards[m].mount = br.ReadInt32();
			}
		}
		for (int n = 0; n < topTitleTextIds.Length; n++)
		{
			topTitleTextIds[n].threshold = br.ReadInt32();
			topTitleTextIds[n].text_id = br.ReadInt32();
		}
	}
}
