IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='Judgment' and column_name='JudgmentDate' or column_name='JudgmentTime'
)
begin
	EXECUTE sp_rename 'dbo.Judgment.JudgmentDate', 'SettingDate', 'COLUMN' 
	EXECUTE sp_rename 'dbo.Judgment.JudgmentTime', 'SettingTime', 'COLUMN' 	
	EXECUTE sp_rename 'FK_JudgmentCountyId', 'FK_SettingCountyId', 'OBJECT' 
	EXECUTE sp_rename 'FK_JudgmentCourtId', 'FK_SettingCourtId', 'OBJECT' 
	EXECUTE sp_rename 'dbo.Judgment', 'Setting'
end

IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='JudgmentCase' and column_name='Judgment_id'
)
begin
	EXECUTE sp_rename 'dbo.JudgmentCase.Judgment_id', 'Setting_id', 'COLUMN' 
	EXECUTE sp_rename 'FK_JudgmentCaseCaseId', 'FK_SettingCaseCaseId', 'OBJECT' 
	EXECUTE sp_rename 'FK_JudgmentCaseJudgmentId', 'FK_SettingCaseSettingId', 'OBJECT' 
	EXECUTE sp_rename 'dbo.JudgmentCase', 'SettingCase'
end

IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='JudgmentEvent' and column_name='Judgment_id'
)
begin
	EXECUTE sp_rename 'dbo.JudgmentEvent.Judgment_id', 'Setting_id', 'COLUMN' 
	EXECUTE sp_rename 'FK_JudgmentEventCreatedById', 'FK_SettingEventCreatedById', 'OBJECT' 
	EXECUTE sp_rename 'FK_JudgmentEventJudgmentId', 'FK_SettingEventSettingId', 'OBJECT' 
	EXECUTE sp_rename 'dbo.JudgmentEvent', 'SettingEvent'
end