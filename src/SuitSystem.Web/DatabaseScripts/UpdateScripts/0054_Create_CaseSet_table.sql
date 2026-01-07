IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='CaseSet'
)
begin
CREATE TABLE [dbo].[CaseSet](
	[Id] [int] NOT NULL

PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

exec('insert into CaseSet 
	select id from WorkingSet');
end
