
-- Identify null EnterprisePropertyAccountIds in BatchEnterprisePropertyAccount table 
-- to populate this script in Enterprise:
--   src/EnterpriseWeb/DatabaseScripts/17_03/0002_Create_update_statement_to_set_EnterprisePropertyAccountId_in_iMPACT.sql

select distinct EnterpriseId
from BatchEnterprisePropertyAccount
where EnterprisePropertyAccountId is null
