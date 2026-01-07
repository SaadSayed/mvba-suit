import Form from '../../../../../components/Form';
import { IBankruptcyClaimantFormNames } from '../../interfaces';
import useGlobalFormContext from '../../../../../hooks/useFormContext';
import { useEffect, useState } from 'react';
import { set } from 'date-fns';

export const CLAIM_STATUS_LIST = [
    // TODO: https://github.com/mvbalaw/mvba-suit/issues/669#issuecomment-2855933483
    {
        label: 'Default',
        value: 'default'
    },
    {
        label: 'Taxes Owed',
        value: 'taxesowed'
    },
    {
        label: 'No Taxes',
        value: 'notaxes'
    }
];

export const ClaimantForm = () => {
    const [ showComment, setShowComment ] = useState(false);
    const { currentValues, defaultValues } = useGlobalFormContext();

    useEffect(() => {
        if (currentValues.ClientNoticeStatus === defaultValues.ClientNoticeStatus) {
            setShowComment(false);
        } else {
            setShowComment(true);
        }
    }, [currentValues]);

    return (
        <>
            <Form.Span<IBankruptcyClaimantFormNames>
                name="Jurisidiction"
                label="Jurisidiction"
            />
            <Form.Checkbox<IBankruptcyClaimantFormNames>
                name="IsFullClaimant"
                label="Is Claimant"
                hideIfTrue
            />
            <Form.Select<IBankruptcyClaimantFormNames>
                name="ClientNoticeStatus"
                label="Client Notice Status"
                list={CLAIM_STATUS_LIST}
            />
            {showComment && (<>
             <Form.TextArea<IBankruptcyClaimantFormNames>
                name="Comment"
                label="Comment"
                placeholder=' Explain why the Client Notice Status changed.'
            />
           </>)}
        </>
    );
};
