
-- Should return 6 results:

select *
from SchoolDistrict
where ( Number = '022-004' and Name = 'Terlingua CSD ISD' )
   or ( Number = '053-001' and Name = 'Crockett County ISD' )
   or ( Number = '066-005' and Name = 'Ramirez CSD ISD' )
   or ( Number = '086-024' and Name = 'Doss CCSD ISD' )
   or ( Number = '131-001' and Name = 'Kenedy Countywide ISD' )
   or ( Number = '135-001' and Name = 'Guthrie ISD' )

-- Should return zero results:

select *
from SchoolDistrict
where (Number = '022-004' and Name = 'Terlingua CSD')
  or (Number = '053-001' and Name = 'Crockett County CCSD')
  or (Number = '066-005' and Name = 'Ramirez CSD')
  or (Number = '086-024' and Name = 'Doss CCSD')
  or (Number = '131-001' and Name = 'Kenedy County-Wide CSD')
  or (Number = '135-001' and Name = 'Guthrie CSD')
order by Number


update SchoolDistrict
set Name = 'Terlingua CSD'
where Number = '022-004'
  and Name = 'Terlingua CSD ISD'
  
update SchoolDistrict
set Name = 'Crockett County CCSD'
from SchoolDistrict
where Number = '053-001'
  and Name = 'Crockett County ISD'

update SchoolDistrict
set Name = 'Ramirez CSD'
from SchoolDistrict
where Number = '066-005'
  and Name = 'Ramirez CSD ISD'

update SchoolDistrict
set Name = 'Doss CCSD'
from SchoolDistrict
where Number = '086-024'
  and Name = 'Doss CCSD ISD'

update SchoolDistrict
set Name = 'Kenedy County-Wide CSD'
from SchoolDistrict
where Number = '131-001'
  and Name = 'Kenedy Countywide ISD'

update SchoolDistrict
set Name = 'Guthrie CSD'
from SchoolDistrict
where Number = '135-001'
  and Name = 'Guthrie ISD'


-- Should return zero results:

select *
from SchoolDistrict
where ( Number = '022-004' and Name = 'Terlingua CSD ISD' )
   or ( Number = '053-001' and Name = 'Crockett County ISD' )
   or ( Number = '066-005' and Name = 'Ramirez CSD ISD' )
   or ( Number = '086-024' and Name = 'Doss CCSD ISD' )
   or ( Number = '131-001' and Name = 'Kenedy Countywide ISD' )
   or ( Number = '135-001' and Name = 'Guthrie ISD' )
order by Number


-- Should return 6 results:

select *
from SchoolDistrict
where (Number = '022-004' and Name = 'Terlingua CSD')
  or (Number = '053-001' and Name = 'Crockett County CCSD')
  or (Number = '066-005' and Name = 'Ramirez CSD')
  or (Number = '086-024' and Name = 'Doss CCSD')
  or (Number = '131-001' and Name = 'Kenedy County-Wide CSD')
  or (Number = '135-001' and Name = 'Guthrie CSD')
order by Number