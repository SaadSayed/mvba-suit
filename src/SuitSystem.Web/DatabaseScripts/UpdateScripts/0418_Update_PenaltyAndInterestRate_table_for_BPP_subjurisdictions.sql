
declare @numRows int

select @numRows = count(*)
from PenaltyAndInterestRate
where Name = 'BP'
  
if (@numRows = 0)
begin

	insert into PenaltyAndInterestRate
	( Id, Name, EffectiveTaxYear, PenaltyMonthlyRate, PenaltyMaxRate, 
	  PenaltyRateOffset, InterestCalcType, OldInterestMonthlyRate,
	  NewInterestMonthlyRate, CalculateFees)
	select 13 Id, 'BP' Name, 1939 EffectiveTaxYear,
		   0.0000 PenaltyMonthlyRate, 0.0000 PenaltyMaxRate,
		   0.0000 PenaltyRateOffset, 'Simple' InterestCalcType,
		   0.0000 OldInterestMonthlyRate, 0.0000 NewInterestMonthlyRate,
		   0 CalculateFees


	insert into PenaltyAndInterestRate
	( Id, Name, EffectiveTaxYear, PenaltyMonthlyRate, PenaltyMaxRate,
	  PenaltyRateOffset, InterestCalcType, OldInterestMonthlyRate, 
	  NewInterestMonthlyRate, CalculateFees)
	select 14 Id, 'BP' Name, 2005 EffectiveTaxYear,
		   0.0100 PenaltyMonthlyRate, 0.1200 PenaltyMaxRate, 
		   0.0500 PenaltyRateOffset, 'Simple' InterestCalcType,
		   0.005 OldInterestMonthlyRate, 0.01 NewInterestMonthlyRate,
		   1 CalculateFees

end
