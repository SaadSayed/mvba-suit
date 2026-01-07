
update [Case]
set ShouldBeDeleted = 1
where CauseNumber like '%Do not%'
  or CauseNumber like '%delete%'
  or CauseNumber like '%Duplicate%'
  or CauseNumber like '%Aeridy%'
  or CauseNumber like '%Purge%'
  or CauseNumber like '%xxxx%'
  or PlaintiffStyling like '%Do not%'
  or PlaintiffStyling like '%delete%'
  or PlaintiffStyling like '%Duplicate%'
  or PlaintiffStyling like '%Aeridy%'
  or PlaintiffStyling like '%Purge%'
  or PlaintiffStyling like '%xxxx%'
  or DefendantStyling like '%Do not%'
  or DefendantStyling like '%delete%'
  or DefendantStyling like '%Duplicate%'
  or DefendantStyling like '%Aeridy%'
  or ( DefendantStyling like '%Purge%' 
    and DefendantStyling not like '%Spurge%')
  or DefendantStyling like '%xxxx%'