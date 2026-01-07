

update [Case]
set Hash = 0
where DefendantStyling like '%Do Not Sell%' 
   or PlaintiffStyling like '%Do Not Sell%'
