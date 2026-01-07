
import InputTable, { IInputTableItem } from './InputTable';
import { CONSTRAINTS_FORM_NAMES } from './constants';

const Constraints = () => {
    const rows: IInputTableItem[] = [
        {
            propertyType: 'Real',
            before: CONSTRAINTS_FORM_NAMES.RealTaxBefore,
            after: CONSTRAINTS_FORM_NAMES.RealTaxAfter
        },
        {
            propertyType: 'Personal',
            before: CONSTRAINTS_FORM_NAMES.PersonalTaxBefore,
            after: CONSTRAINTS_FORM_NAMES.PersonalTaxAfter
        },
        {
            propertyType: 'Oil',
            before: CONSTRAINTS_FORM_NAMES.OilTaxBefore,
            after: CONSTRAINTS_FORM_NAMES.OilTaxAfter
        },
        {
            propertyType: 'Mobile Home',
            before: CONSTRAINTS_FORM_NAMES.MobileHomeTaxBefore,
            after: CONSTRAINTS_FORM_NAMES.MobileHomeTaxAfter
        },
        {
            propertyType: 'Other',
            before: CONSTRAINTS_FORM_NAMES.OtherTaxBefore,
            after: CONSTRAINTS_FORM_NAMES.OtherTaxAfter
        },
        {
            propertyType: 'Unknown',
            before: CONSTRAINTS_FORM_NAMES.UnknownTaxBefore,
            after: CONSTRAINTS_FORM_NAMES.UnknownTaxAfter
        }
    ];
    return (
        <>
            <InputTable rows={rows} />
        </>
    );
};
export default Constraints;
