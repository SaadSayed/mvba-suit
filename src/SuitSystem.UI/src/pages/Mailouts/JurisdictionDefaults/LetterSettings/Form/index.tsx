import { useNavigate, useParams } from 'react-router-dom';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import { useEffect, useState } from 'react';
import { jurisdictionLetterSchema } from './validation';
import Address from './Address';
import Processing from './Processing';
import { IJurisdictionLetterFormData } from './interfaces';
import PaymentSelectorForm from './PaymentSelector';
import Debug from 'debug';
import { getDefaults } from './utils';
import { IJurisdictionLetter, IJurisdictionLetterSetup } from '../interfaces';
import { observer } from 'mobx-react-lite';
import ActionBar from './ActionBar';
import PageWithPanelScroll from '../../../../../components/layout/SideNav/PageWithPanelScroll';
import { useStore } from '../../../../../app/stores/store';
import JurisdictionDefaultsTitle from '../../JurisdictionDefaultsTitle';
import { Span } from '../../../../../components/Form/Span';
import SpanishPaymentSelectorForm from './SpanishPaymentSelector';
import { createPanelConfig } from './createPanelConfig';
const log = Debug('pages:Mailouts:JurisdictionDefaults:LetterSettings:Form');

const LetterSettings = () => {
    const { layoutStore } = useStore();
    const { id, letterId } = useParams();
    const { jurisdictionLetterStore } = useMailoutStore();
    const navigate = useNavigate();

    const [formDefaults, setFormDefaults] = useState<
        IJurisdictionLetterFormData | undefined
    >();
    const [letter, setLetter] = useState<
        IJurisdictionLetter | undefined
    >();

    log('Letter Settings Default: ', id);

    useEffect(() => {
        if (id && letterId) {
            const setup = async () => {
                const jur = await jurisdictionLetterStore.getLetter(letterId);
                if (jur) {
                    setLetter(jur);
                    const d = getDefaults(jur);
                    setFormDefaults(d);
                }
            };
            setup();
        }
    }, [id, letterId]);

    const handleSubmit = async (data: IJurisdictionLetterFormData) => {
        if (id && letterId) {
            const letter = await jurisdictionLetterStore.updateLetter(
                letterId,
                data
            );
            if (letter) {
                navigate(`/mailouts/jurisdiction-defaults/${id}/letters`);
            }
        }
    };

    const panelConfig = createPanelConfig({
        letter,
    });

    const formConfig = {
        defaultValues: formDefaults,
        validation: jurisdictionLetterSchema,
        onSubmit: handleSubmit
    };
    log('formDefaults', formDefaults);
    return (
        <>
            <JurisdictionDefaultsTitle
                title={`Jurisdiction Letter Defaults: ${id}`}
                subtitle={`Letter: ${letter?.letterTemplateName}`}
                tabTitle={`${letter?.letterTemplateName}`}
            />
            <PageWithPanelScroll
                panelConfig={panelConfig}
                itemTitle="Letter Default"
                formConfig={formConfig}
                broadcastChannel={jurisdictionLetterStore.broadcastChannel}
            />
        </>
    );
};
export default observer(LetterSettings);
