IF exists (
select * 
from EFileTexasDamageAmountTypeConfiguration
where DamageAmountType='under100'
)
begin

	update EFileTexasDamageAmountTypeConfiguration
	set DamageAmountType = 'low', 
		name='Monetary relief of $250,000 or less and non-monetary relief', 
		code = '198384'
	where DamageAmountType = '100kto200k'

	update EFileTexasDamageAmountTypeConfiguration
	set DamageAmountType = 'medium', 
		name='Monetary relief over $250,000 but not more than $1,000,000', 
		code = '198385'
	where DamageAmountType = '200kto1m'

	update EFileTexasDamageAmountTypeConfiguration
	set DamageAmountType = 'high', 
		name='Monetary relief over $1,000,000', 
		code = '198386'
	where DamageAmountType = 'over1m'
	
	delete from EFileTexasDamageAmountTypeConfiguration
	where DamageAmountType = 'under100'

end