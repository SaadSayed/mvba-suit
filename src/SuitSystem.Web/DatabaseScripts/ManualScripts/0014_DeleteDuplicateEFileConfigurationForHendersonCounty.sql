  -- one time script to delete duplicate records in [EFileTexasConfiguration] table
     
  Delete FROM [EFileTexasConfiguration] where id = 64688662
  and FilingType = 'subsequent' and County_id = 2011 and StateCourt_id = 1033 
  and Code = 'henderson:dc' and ConfigurationType = 'court' and Name = 'Henderson County - District Clerk';

  Delete FROM [EFileTexasConfiguration] where id = 64688663
  and FilingType = 'subsequent' and County_id = 2011 and StateCourt_id = 1033 
  and Code = '40467' and ConfigurationType = 'filertype' and Name = 'Not Applicable';
  
  Delete FROM [EFileTexasConfiguration] where id = 64688664 
  and FilingType = 'subsequent' and County_id = 2011 and StateCourt_id = 1033 
  and Code = '131367' and ConfigurationType = 'casecategory' and Name = 'Civil - Tax';    
 
  Delete FROM [EFileTexasConfiguration] where id = 64688665
  and FilingType = 'subsequent' and County_id = 2011 and StateCourt_id = 1033 
  and Code = '10294' and ConfigurationType = 'suitcasetype' and Name = 'Tax Delinquency';
  
  Delete FROM [EFileTexasConfiguration] where id = 64688666
  and FilingType = 'subsequent' and County_id = 2011 and StateCourt_id = 1033 
  and Code = '10294' and ConfigurationType = 'taxwarrantcasetype' and Name = 'Tax Delinquency';