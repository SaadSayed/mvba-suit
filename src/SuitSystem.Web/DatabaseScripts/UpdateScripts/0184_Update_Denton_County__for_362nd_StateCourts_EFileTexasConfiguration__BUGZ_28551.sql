declare @numRows int

select @numRows = count(*) from EFileTexasConfiguration where StateCourt_id = 1090 and County_id is null
  
if (@numRows > 0)
begin  
  Update EFileTexasConfiguration set County_id = 2215 where StateCourt_id = 1090;
  Update EFileTexasFilingCodeConfiguration set County_id = 2215 where StateCourt_id = 1090;
  Update EFileTexasPartyTypeConfiguration set County_id = 2215 where StateCourt_id = 1090;
end
