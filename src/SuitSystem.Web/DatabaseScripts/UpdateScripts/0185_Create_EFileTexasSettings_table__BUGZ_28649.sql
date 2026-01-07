IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasSettings'
)
begin
	CREATE TABLE [dbo].[EFileTexasSettings](
		[Id] [int] NOT NULL,
		[PaymentAccountGuid] [nvarchar](255) NOT NULL,
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY];

	exec(' insert into EFileTexasSettings select 1,''4e5406ef-62fa-495f-a40e-f75ef4424fe4'' ');

end
