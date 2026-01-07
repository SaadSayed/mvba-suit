IF EXISTS (
	select * from Statistic
	where JurisdictionCode is null
)

begin
	update s
	set s.JurisdictionCode = j.JurisdictionCode
	from Statistic s
	  left join Subjurisdiction su
		on s.Subjurisdiction_id = su.Id
	  left join Jurisdiction j
		on su.Jurisdiction_id = j.Id
	where s.JurisdictionCode is null
end
