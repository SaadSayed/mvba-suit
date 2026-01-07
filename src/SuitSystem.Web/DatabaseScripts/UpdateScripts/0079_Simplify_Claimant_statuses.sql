update claimant
set clientnoticestatus = ''
where clientnoticestatus in ('clientnoticecreated', 'clientnoticesent', 'readyforclientnotice')