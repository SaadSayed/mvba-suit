

select JurisdictionCode, ContractSortName, TitleResearchFee,
       CollectsTitleResearchFee,
       Inactive, IsTaxCollectionJurisdiction
from Jurisdiction
where Inactive = 0
  and IsTaxCollectionJurisdiction = 1
order by TitleResearchFee, JurisdictionCode

select JurisdictionCode, ContractSortName, TitleResearchFee,
       CollectsTitleResearchFee,
       Inactive, IsTaxCollectionJurisdiction
from Jurisdiction
where Inactive = 1
  and TitleResearchFee is not null
  and IsTaxCollectionJurisdiction = 1
order by JurisdictionCode

select JurisdictionCode, ContractSortName, TitleResearchFee,
       CollectsTitleResearchFee,
       Inactive, IsTaxCollectionJurisdiction
from Jurisdiction
where Inactive = 0
  and IsTaxCollectionJurisdiction = 1
  and TitleResearchFee = 225
order by TitleResearchFee, JurisdictionCode

update Jurisdiction
set TitleResearchFee = 275
where Inactive = 0
  and IsTaxCollectionJurisdiction = 1
  and TitleResearchFee = 225


update Jurisdiction
set TitleResearchFee = null
where Inactive = 1
  and TitleResearchFee is not null
  and IsTaxCollectionJurisdiction = 1

select JurisdictionCode, ContractSortName, TitleResearchFee,
       CollectsTitleResearchFee,
       Inactive, IsTaxCollectionJurisdiction
from Jurisdiction
where Inactive = 0
  and IsTaxCollectionJurisdiction = 1
order by TitleResearchFee, JurisdictionCode

select JurisdictionCode, ContractSortName, TitleResearchFee,
       CollectsTitleResearchFee,
       Inactive, IsTaxCollectionJurisdiction
from Jurisdiction
where Inactive = 1
  and TitleResearchFee is not null
  and IsTaxCollectionJurisdiction = 1
order by JurisdictionCode
