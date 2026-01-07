import Form from '../../../../../../../components/Form';
import { ITaxYearFormNames } from './interface';
import SpecificYear from './SpecificYear';
import { TaxRecord } from './TaxRecord';

const TaxYears = ({ year }: {year?: string}) => {
    

    return (
        <>
            <TaxRecord year={year} />
            <SpecificYear year={year} />
            <Form.Input<ITaxYearFormNames>
                label="Can't have taxes before"
                name="CannotHaveTaxesBefore"
                formWidth={'60px'}
            />
            <Form.Input<ITaxYearFormNames>
                label="Can't have taxes after"
                name="CannotHaveTaxesAfter"
                formWidth={'60px'}
            />
            <Form.Input<ITaxYearFormNames>
                label={"Most recent taxes must be after"}
                name="MostRecentTaxesAfter"
                formWidth={'60px'}
            />
        </>
    );
};
export default TaxYears;
