
update PenaltyAndInterestRate
set CalculateFees = 0
where name in ('10', '12', 'NC');

update PenaltyAndInterestRate
set CalculateFees = 1 
where name in ('78', 'BW', 'LB', 'R', 'SI', 'WX');