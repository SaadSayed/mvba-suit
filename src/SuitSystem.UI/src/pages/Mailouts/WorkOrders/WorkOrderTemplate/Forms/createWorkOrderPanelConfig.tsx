import { IListOption } from '../../../../../app/interfaces/IListOption';
import Form from '../../../../../components/Form';
import Payment from '../../../JurisdictionDefaults/DefaultSettings/Forms/Payment';
import PaymentSpanish from '../../../JurisdictionDefaults/DefaultSettings/Forms/PaymentSpanish';
import PropertyTypes from '../../../LetterTemplates/LetterTemplate/Forms/Filters/PropertyTypes';
import PropertyTypeYearSelection from '../../../LetterTemplates/LetterTemplate/Forms/Filters/PropertyTypeYearSelection';
import Status from '../../../LetterTemplates/LetterTemplate/Forms/Filters/Status';
import TaxYear from '../../../LetterTemplates/LetterTemplate/Forms/Filters/TaxYear';
import InstructionsAndInformation from './InstructionsAndInformation';
import JurisdictionDetails from './JurisdictionDetails';
import MailoutDetails from './MailoutDetails';
import AccountsAndTaxRecords from '../../../LetterTemplates/LetterTemplate/Forms/Filters/AccountsAndTaxRecords';
import { INCLUDE_EXCLUDE_ONLY } from '../../constants';
import Holds from '../../../LetterTemplates/LetterTemplate/Forms/Filters/Holds';
import SubjurisdictionFilter from './SubjurisdictionFilter';
import { PanelType } from '../../../../../components/layout/SideNav/PageWithPanelScroll';
import LoaderInstructionsAndInformation from './LoaderInstructionsAndInformation';

export const createWorkOrderPanelConfig = ({
    subjurisdictionList,
    errorList,
    includeSpanish,
    currentTaxYear
}: {
    subjurisdictionList: IListOption[];
    errorList: IListOption[];
    includeSpanish: boolean;
    currentTaxYear: string | undefined;
}) => {
    return [
        {
            value: 'instructions',
            label: 'Instructions',
            panelTitle: '',
            content: <InstructionsAndInformation />,
            loader: <LoaderInstructionsAndInformation />
        },
        {
            value: 'notes',
            label: 'Notes',
            panelTitle: 'Notes and Instructions',
            panelType: 'notes' as PanelType,
            content: <Form.Span name="Instructions" />
        },
        {
            value: 'mailout',
            label: 'Mailout',
            panelTitle: 'Mailout Details',
            content: (
                <>
                    <MailoutDetails />
                    <Form.ListBuilder
                        name="Subjurisdictions"
                        label="Subjurisdictions"
                        list={subjurisdictionList}
                        errorList={errorList}
                    />
                </>
            )
        },
        {
            value: 'jurisdiction',
            label: 'Jurisdiction',
            panelTitle: 'Jurisdiction Details',
            content: <JurisdictionDetails />
        },
        {
            value: 'payment',
            label: 'Payment',
            panelTitle: 'Payment Information',
            content: <Payment />
        },
        // Only include Spanish payment if includeSpanish is true
        ...(includeSpanish
            ? [
                  {
                      value: 'payment-spanish',
                      label: 'Spanish Payment',
                      panelTitle: 'Spanish Payment Information',
                      content: <PaymentSpanish />
                  }
              ]
            : []),
        {
            value: 'taxYear',
            label: 'Tax Year',
            panelTitle: 'Tax Years',
            content: <TaxYear year={currentTaxYear} />
        },
        {
            value: 'propertyTypeYear',
            label: 'Property Type Year',
            panelTitle: 'Property Type Year Selection',
            content: <PropertyTypeYearSelection />
        },
        {
            value: 'propertyType',
            label: 'Property Type',
            panelTitle: 'Include the FolowingProperty Types',
            content: <PropertyTypes />
        },
        {
            value: 'status',
            label: 'Legal Status',
            panelTitle: 'Bankruptcy and Suit Status',
            content: <Status />
        },
        {
            value: 'taxRecords',
            label: 'Records',
            panelTitle: 'Accounts and Tax Records',
            content: (
                <>
                    <AccountsAndTaxRecords />
                    <Form.RadioGroup
                        name="Returns"
                        label="Returns"
                        list={INCLUDE_EXCLUDE_ONLY}
                        layout={'horizontal'}
                    />
                    <Form.CheckGroup
                        name="InvalidNames"
                        label="Invalid Names"
                        checkList={[
                            {
                                label: 'Include',
                                value: 'include'
                            }
                        ]}
                    />
                </>
            )
        },
        {
            value: 'holds',
            label: 'Holds',
            panelTitle: 'Include Accounts with the Following Holds',
            content: (
                <>
                    <Holds />
                </>
            )
        },
        {
            value: 'filterBySubjurisdiction',
            label: 'Filter Subjurisdictions',
            panelTitle: 'Filter By Subjurisdiction',
            content: (
                <>
                    <SubjurisdictionFilter
                        subjurisdictionList={subjurisdictionList}
                        errorList={errorList}
                    />
                </>
            )
        }
    ];
};
