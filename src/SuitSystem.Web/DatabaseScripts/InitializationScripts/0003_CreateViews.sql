/****** Object:  View [dbo].[StatsView]    Script Date: 07/19/2011 16:22:33 ******/
create view [dbo].[StatsView]
as  
select j.ContractSortName [JurisdictionName],
    sub.ContractSortName [SubjurisdictionName],
    s.StatisticType, s.DocumentType, 
    s.LetterType, 
    s.CaseEventType, s.CreateDate, s.EventDate,
       c.ControlNumber, c.CauseNumber,
       a.Name [Attorney],
       la.Name [Legal Assistant], 
       u.LastName + ', ' + u.FirstName [Operator],
       d.Name [Defendant], tpa.AccountNumber,
       s.BaseTax, s.TotalDue,
      s.Subjurisdiction_id
from Statistic s
  left join Subjurisdiction sub 
    on s.Subjurisdiction_id = sub.Id
  left join Jurisdiction j
    on sub.Jurisdiction_id = j.Id
  left join [Case] c
    on s.Case_id = c.Id
  left join Attorney a
    on s.CaseAttorney_id = a.Id
  left join LegalAssistant la
    on s.CaseLegalAssistant_id = la.Id
  left join [User] u
    on s.Operator_id = u.Id
  left join Defendant d
    on s.Defendant_id = d.Id
  left join TractPropertyAccount tpa 
    on s.PropertyAccount_id = tpa.Id