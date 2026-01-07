

select SchoolDistrict_Id, FiscalYearEndingDate, Year, Type, Amount, MIN(Id) FirstId 
from TeaData
group by SchoolDistrict_Id, year, type, Amount, FiscalYearEndingDate
having count(*) > 1


delete
from TeaData where Id in ( select Id
							from TeaData t
							  join ( select SchoolDistrict_Id, FiscalYearEndingDate, Year, Type, Amount, MIN(Id) FirstId 
									 from TeaData
									 group by SchoolDistrict_Id, year, type, Amount, FiscalYearEndingDate
									 having count(*) > 1 ) a
							  on t.SchoolDistrict_Id = a.SchoolDistrict_Id
							  and t.FiscalYearEndingDate = a.FiscalYearEndingDate
							  and t.Year = a.Year
							  and t.Type = a.Type
							  and t.Amount = a.Amount
							where t.Id != a.FirstId
						 )

select SchoolDistrict_Id, FiscalYearEndingDate, Year, Type, Amount, MIN(Id) FirstId 
from TeaData
group by SchoolDistrict_Id, year, type, Amount, FiscalYearEndingDate
having count(*) > 1

