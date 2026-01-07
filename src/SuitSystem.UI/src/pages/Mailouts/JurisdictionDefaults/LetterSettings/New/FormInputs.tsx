import { observer } from 'mobx-react-lite';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import Form from '../../../../../components/Form';
import Debug from 'debug';
import { useEffect, useState } from 'react';
import { IListOption } from '../../../../../app/interfaces/IListOption';
import InputJurisdictionDefaults from './InputJurisdictionDefaults';
import { ISetupFormNames } from './interfaces';

const log = Debug('pages:Mailouts:WorkOrders:WorkOrderTemplate:New:SetupForm');

const SetupForm = () => {
    const [letterList, setLetterList] = useState<IListOption[]>([]);
    const { jurisdictionLetterStore, letterTemplateStore } = useMailoutStore();

    const { currentValues } = Form.useFormContext();

    useEffect(() => {
        log(
            'currentValue Jurisdiction has changed',
            currentValues.JurisdictionDefault
        );
        letterTemplateStore.loadLetterTemplateList();
        if (currentValues.JurisdictionDefault) {
            const setup = async () => {
                const list =
                    await jurisdictionLetterStore.getLetterTemplateListForJurisdiction(
                        currentValues.JurisdictionDefault
                    );
                if (list) {
                    setLetterList(list);
                }
            };
            setup();
        }
    }, [currentValues.JurisdictionDefault]);

    return (
        <>
            <InputJurisdictionDefaults />
            <div
                style={
                    currentValues.JurisdictionDefault
                        ? { display: 'block' }
                        : { display: 'none' }
                }
            >
                <Form.Select<ISetupFormNames>
                    name="JurisdictionLetterDefault"
                    label="Letter"
                    list={letterList}
                />
            </div>
            {!currentValues.JurisdictionDefault && (
                <>
                    <Form.Span<ISetupFormNames>
                        label="Letter"
                        name="JurisdictionLetterDefault"
                        id="letter"
                    />
                </>
            )}
        </>
    );
};
export default observer(SetupForm);
