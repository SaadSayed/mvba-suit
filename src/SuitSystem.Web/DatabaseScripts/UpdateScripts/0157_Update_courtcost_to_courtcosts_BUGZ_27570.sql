update [case]
set JudgmentType = 'courtcostsjudgment'
where JudgmentType = 'courtcostjudgment';
  
update [caseevent]
set [event] = 'courtcostsjudgmenttaken'
where [event] = 'courtcostjudgmenttaken';
  
