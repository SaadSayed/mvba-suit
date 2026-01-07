import { useEffect, useState } from 'react';
import Form from '../../../../../../../components/Form';
import { createTaxYearList } from '../../../../../WorkOrders/constants';
import { ITaxYearFormNames, TaxYearType } from './interface';



export const TaxRecord = ({ year }: { year?: string }) => {
    const [showBetween, setShowBetween] = useState(false);
    const { currentValues } = Form.useFormContext();

    useEffect(() => {
        if (currentValues?.TaxYearFilterType === TaxYearType.Between) {
            setShowBetween(true);
        } else {
            setShowBetween(false);
        }
    }, [currentValues?.TaxYearFilterType]);

 
    const list = createTaxYearList(year);
    return (
        <>
            <Form.Select<ITaxYearFormNames>
                label="Include only tax records"
                name='TaxYearFilterType'
                list={list}
                placeholder="Select..."
            />
            <div key={`${showBetween}`} style={showBetween ? { display: 'block'} : { display: 'none'}}>
                <Form.Input<ITaxYearFormNames>
                    label="Begin Year"
                    name='TaxYearBegin'
                    formWidth={'60px'}
                />
                <Form.Input<ITaxYearFormNames>
                    label="End Year"
                    name='TaxYearEnd'
                    formWidth={'60px'}
                />
            </div>
        </>
    );
};
