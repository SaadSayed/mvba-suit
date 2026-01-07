import { observer } from 'mobx-react-lite';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import Form from '../../../../../components/Form';
import { SETUP_FORM_NAMES } from './validation';
import Debug from 'debug';
import { useEffect, useState } from 'react';
import { IListOption } from '../../../../../app/interfaces/IListOption';
import InputJurisdictionDefaults from './InputJurisdictionDefaults';
import { Message } from '../../../../error/Message';

const log = Debug('pages:Mailouts:WorkOrders:WorkOrderTemplate:New:SetupForm');

const SetupForm = () => {
    const [letterList, setLetterList] = useState<IListOption[]>([]);
    const [emptyListMsg, setEmptyListMsg] = useState<string>('');
    const { jurisdictionLetterStore, letterTemplateStore } = useMailoutStore();

    const { currentValues } = Form.useFormContext();

    useEffect(() => {
        if (currentValues[SETUP_FORM_NAMES.JURISDICTION]) {
            const setup = async () => {
                letterTemplateStore.loadLetterTemplateList();
                const list =
                    await jurisdictionLetterStore.getJurisdictionLetterDefaultList(
                        currentValues[SETUP_FORM_NAMES.JURISDICTION]
                    );

                if (list && list.length > 0) {
                    setLetterList(list);
                    setEmptyListMsg('');
                } else {
                    setEmptyListMsg(
                        'It appears no Letter Templates have been created for this Jurisdiction'
                    );
                }
            };
            setup();
        }
    }, [currentValues]);

    return (
        <>
            <InputJurisdictionDefaults />
            <div
                style={
                    currentValues[SETUP_FORM_NAMES.JURISDICTION]
                        ? { display: 'block' }
                        : { display: 'none' }
                }
            >
                <Form.Select
                    name={SETUP_FORM_NAMES.LETTER}
                    label="Letter"
                    list={letterList}
                />
            </div>
            {!currentValues[SETUP_FORM_NAMES.JURISDICTION] && (
                <>
                    <Form.Span
                        label="Letter"
                        name={SETUP_FORM_NAMES.LETTER}
                        id="letter"
                    />
                </>
            )}
            {emptyListMsg && (
                <>
                    <Message title={'Setup'} message={emptyListMsg} />
                </>
            )}
        </>
    );
};
export default observer(SetupForm);
