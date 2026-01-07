import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import { DEFAULTS, createDefaults } from './defaults';
import { Letter } from './Forms/LetterDetails/Letter';
import TaxYear from './Forms/Filters/TaxYear';
import PropertyTypeYearSelection from './Forms/Filters/PropertyTypeYearSelection';
import Status from './Forms/Filters/Status';
import AccountsAndTaxRecords from './Forms/Filters/AccountsAndTaxRecords';
import { validation } from './validation';
import { RoutePath } from '../../routes';
import { observer } from 'mobx-react-lite';
import Holds from './Forms/Filters/Holds';
import PropertyTypes from './Forms/Filters/PropertyTypes';
import { useMailoutStyles } from '../../styles';
import ActionBar from './ActionBar';
import PageWithPanelScroll from '../../../../components/layout/SideNav/PageWithPanelScroll';
import { ILetterTemplateData } from './interfaces';
import { useStore } from '../../../../app/stores/store';
import Title from '../../../../components/layout/Title';

const LetterTemplate = () => {
    const styles = useMailoutStyles();
    const [defaults, setDefaults] = useState<ILetterTemplateData | undefined>(
        undefined
    );
    const { layoutStore } = useStore();
    const [isActive, setIsActive] = useState<boolean | undefined>(undefined);
    const { letterTemplateStore } = useMailoutStore();
    const { id } = useParams();
    const navigate = useNavigate();

    const handleSubmit = async (data: ILetterTemplateData) => {
        if (id) {
            letterTemplateStore.updateLetterTemplate(id, data);
        } else {
            // assume create new action
            const letter = await letterTemplateStore.createLetterTemplate(data);
            if (letter?.id) {
                navigate(RoutePath.LetterTemplates);
            }
            console.error(`Create Letter Failed: `, letter);
        }
    };

    useEffect(() => {
        if (id) {
            const getDefaults = async () => {
                const letter =
                    await letterTemplateStore.getLetterTemplateById(id);
                if (letter) {
                    setIsActive(letter.status === 'Active');
                    const d = createDefaults(letter);
                    setDefaults(d);
                }
            };
            getDefaults();
        } else {
            setDefaults(DEFAULTS);
        }
    }, [id]);

    const panelConfig = [
        {
            value: 'letterDetails',
            label: 'Details',
            panelTitle: 'Letter Details',
            content: <Letter />,
            action: <ActionBar />
        },
        {
            value: 'taxYear',
            label: 'Tax Years',
            panelTitle: 'Tax Years',
            content: <TaxYear />
        },
        {
            value: 'constraints',
            label: 'Property Type Year',
            panelTitle: 'Property Type Year Selection',
            content: <PropertyTypeYearSelection />
        },
        {
            value: 'propertyTypes',
            label: 'Property Types',
            panelTitle: 'Include the Following Property Types',
            content: <PropertyTypes />
        },
        {
            value: 'status',
            label: 'Bankruptcy and Suit Status',
            panelTitle: 'Bankruptcy and Suit Status',
            content: <Status />
        },
        {
            value: 'taxRecords',
            label: 'Accounts and Tax Records',
            panelTitle: 'Accounts and Tax Records',
            content: <AccountsAndTaxRecords />
        },
        {
            value: 'holds',
            label: 'Holds',
            panelTitle: 'Holds',
            content: <Holds />
        }
    ];

    const formConfig = {
        defaultValues: defaults,
        validation,
        onSubmit: handleSubmit
    };

    return (
        <>
            <Title
                title={{
                    text: id
                        ? 'Edit Letter Template'
                        : 'Create Letter Template',
                    subtitle: id ? defaults?.LetterCode : '',
                    isLoading: !defaults
                }}
                layout={{
                    faviconName: 'letter_template_favicon.png',
                    tabTitle: id
                        ? defaults?.LetterCode
                        : 'Create Letter Template'
                }}
            />

            <PageWithPanelScroll
                panelConfig={panelConfig}
                itemTitle="Letter Template"
                formConfig={formConfig}
                broadcastChannel={letterTemplateStore.broadcastChannel}
            />
        </>
    );
};
export default observer(LetterTemplate);
