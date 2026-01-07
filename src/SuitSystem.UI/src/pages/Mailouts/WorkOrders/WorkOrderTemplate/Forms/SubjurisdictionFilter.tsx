import { useEffect, useState } from 'react';
import Form from '../../../../../components/Form';
import { IListOption } from '../../../../../app/interfaces/IListOption';

const SubjurisdictionFilter = ({
    subjurisdictionList = [],
    errorList = []
}: {
    subjurisdictionList: IListOption[];
    errorList: IListOption[];
}) => {
    const [showBetween, setShowBetween] = useState(false);
    const { currentValues } = Form.useFormContext();

    useEffect(() => {
        if (currentValues?.FilterBySubjurisdiction === 'require' || currentValues?.FilterBySubjurisdiction === 'exclude') {
            setShowBetween(true);
        } else {
            setShowBetween(false);
        }

    }, [currentValues?.FilterBySubjurisdiction]);

    return (
        <>
            <Form.RadioGroup
                name="FilterBySubjurisdiction"
                label="Filter By Subjurisdiction"
                layout={'horizontal'}
                list={[
                    {
                        value: 'none',
                        label: 'None'
                    },
                    {
                        value: 'require',
                        label: 'Require'
                    },
                    {
                        value: 'exclude',
                        label: 'Exclude'
                    }
                ]}
            />
            <div key={`${showBetween}`} style={showBetween ? { display: 'block'} : { display: 'none'}}>
                <Form.ListBuilder 
                    name="RequireExcludeAccountsSubjurisdictions"
                    label=""
                    list={subjurisdictionList}
                    errorList={errorList}
                />
            </div>
        </>
    );
};
export default SubjurisdictionFilter;
