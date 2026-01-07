update LawOfficer
set PrecinctNumber = null
where PrecinctNumber is not null
and LawOfficerType <> 'constable'