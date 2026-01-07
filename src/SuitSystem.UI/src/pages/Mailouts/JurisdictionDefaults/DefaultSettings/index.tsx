import Debug from 'debug';
import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import Form from '../../../../components/Form';
import BaseRouteMenu from '../../controls/BaseRouteMenu';
import ControlButtonSpacers from '../../controls/ControlButtonSpacers';
import CreateNewButton from '../../controls/CreateNewButton';
import { TabMenu } from '../TabMenu';
import { IJurisdictionDefault } from '../interfaces';
import Contact from './Forms/Contact';
import Payment from './Forms/Payment';
import { getFormDefaults } from './Forms/createFormDefaults';
import { IJurisdictionDefaultFormData } from './interfaces';
import { jurisdictionDefaultValidationSchema } from './validation';
import Holds from '../../LetterTemplates/LetterTemplate/Forms/Filters/Holds';
import { observer } from 'mobx-react-lite';
import { useMailoutStyles } from '../../styles';
import {
    DocumentBulletListIcon,
    FormIcon,
    FormMultipleIcon
} from '../../../../components/icons';
import PageWithPanelScroll from '../../../../components/layout/SideNav/PageWithPanelScroll';
import { MenuDivider } from '@fluentui/react-components';
import { useStore } from '../../../../app/stores/store';
import Title from '../../../../components/layout/Title';
import { RoutePath } from '../../routes';
import { TabLinkListProps } from '../../../../components/layout/SideNav/Tab/TabLinkList';
import JurisdictionDefaultsTitle from '../JurisdictionDefaultsTitle';
import PaymentSpanish from './Forms/PaymentSpanish';
const log = Debug('pages:Mailouts:JurisdictionDefaults:DefaultSettings');

const DefaultSettings = () => {
    const styles = useMailoutStyles();
    const { jurisdictionDefaultStore } = useMailoutStore();
    const { id } = useParams();
    log('Defaults Id: ', id);
    const [defaults, setDefaults] = useState<
        IJurisdictionDefaultFormData | undefined
    >();

    useEffect(() => {
        if (id) {
            const getDefaults = async () => {
                const jur =
                    await jurisdictionDefaultStore.getJurisdictionDefaultById(
                        id
                    );
                if (jur) {
                    const d = getFormDefaults(jur);
                    setDefaults(d);
                }
            };
            getDefaults();
        }
    }, [id]);

    const handleSubmit = async (data: IJurisdictionDefaultFormData) => {
        log('handleSubmit', data);
        if (id) {
            await jurisdictionDefaultStore.updateJurisdictionDefault(id, data);
        } else {
            console.error('No id found');
        }
    };

    const panelConfig = [
        {
            value: 'contact',
            label: 'Contact',
            panelTitle: 'Mass Mailing Contact',
            content: <Contact />
        },
        {
            value: 'payment',
            label: 'Payment',
            panelTitle: 'Payment Information',
            content: <Payment />
        },
        {
            value: 'payment-spanish',
            label: 'Spanish Payment',
            panelTitle: 'Spanish Payment Information',
            content: <PaymentSpanish />
        },
        {
            value: 'holds',
            label: 'Holds',
            panelTitle: 'Holds',
            content: <Holds />
        },
        {
            value: 'instructions',
            label: 'Special Instructions',
            panelTitle: 'Special Instructions',
            content: <Form.TextArea name="SpecialInstructions" label="" />
        }
    ];

    const formConfig = {
        defaultValues: defaults,
        onSubmit: handleSubmit,
        validation: jurisdictionDefaultValidationSchema
    };

    return (
        <>
            <JurisdictionDefaultsTitle />
            <PageWithPanelScroll
                broadcastChannel={jurisdictionDefaultStore.broadcastChannel}
                panelConfig={panelConfig}
                itemTitle="Jurisdiction Default"
                formConfig={formConfig}
            />
        </>
    );
};
export default observer(DefaultSettings);
