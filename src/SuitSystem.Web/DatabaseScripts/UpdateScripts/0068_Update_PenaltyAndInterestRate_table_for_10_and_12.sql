
declare @numRows int

select @numRows = count(*)
from PenaltyAndInterestRate
where Name in ('10', '12')
  
if (@numRows = 0)
begin

	insert into PenaltyAndInterestRate
	( Id, Name, EffectiveTaxYear, PenaltyMonthlyRate, PenaltyMaxRate, 
	  PenaltyRateOffset, InterestCalcType, OldInterestMonthlyRate,
	  NewInterestMonthlyRate)
	select 9 Id, '10' Name, 1939 EffectiveTaxYear,
		   0.0000 PenaltyMonthlyRate, 0.0000 PenaltyMaxRate,
		   0.0000 PenaltyRateOffset, 'Simple' InterestCalcType,
		   0.00833 OldInterestMonthlyRate, 0.00833 NewInterestMonthlyRate


	insert into PenaltyAndInterestRate
	( Id, Name, EffectiveTaxYear, PenaltyMonthlyRate, PenaltyMaxRate,
	  PenaltyRateOffset, InterestCalcType, OldInterestMonthlyRate, 
	  NewInterestMonthlyRate)
	select 10 Id, '12' Name, 1939 EffectiveTaxYear,
		   0.0000 PenaltyMonthlyRate, 0.0000 PenaltyMaxRate, 
		   0.0000 PenaltyRateOffset, 'Simple' InterestCalcType,
		   0.005 OldInterestMonthlyRate, 0.01 NewInterestMonthlyRate       

	ALTER TABLE Defendant ALTER COLUMN Name nvarchar(500)
	ALTER TABLE Statistic ALTER COLUMN DefendantName nvarchar(500)

end
