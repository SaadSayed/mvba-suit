IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='User' and column_name='Active'
)
begin

	ALTER TABLE dbo.[User] ADD
		[Active] [bit]  DEFAULT 1 NOT NULL

	exec('update [user] set [Active] = 0 where enterpriseid in (374, 7, 416, 394, 65, 467, 431, 608, 447, 607, 16, 402, 373, 405, 747, 448, 397, 807, 380, 26, 312, 391, 547, 414, 389, 379, 37, 418, 408)')

	ALTER TABLE dbo.[Attorney] ADD
		[Active] [bit]  DEFAULT 1 NOT NULL

	exec('update [attorney] set [Active] = 0 where enterpriseid in (374, 7, 416, 394, 65, 467, 431, 608, 447, 607, 16, 402, 373, 405, 747, 448, 397, 807, 380, 26, 312, 391, 547, 414, 389, 379, 37, 418, 408)')

	exec('update [legalassistant] set [Active] = 0 where enterpriseid in (374, 7, 416, 394, 65, 467, 431, 608, 447, 607, 16, 402, 373, 405, 747, 448, 397, 807, 380, 26, 312, 391, 547, 414, 389, 379, 37, 418, 408)')
end
