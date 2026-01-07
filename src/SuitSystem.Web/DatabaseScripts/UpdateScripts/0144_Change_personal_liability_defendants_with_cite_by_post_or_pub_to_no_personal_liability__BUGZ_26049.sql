update Defendant
set Capacity = 'nopersonalliablity'
where Capacity = 'personalliablity'
and (ServiceType = 'citationByPosting' or ServiceType = 'citationByPublication')
