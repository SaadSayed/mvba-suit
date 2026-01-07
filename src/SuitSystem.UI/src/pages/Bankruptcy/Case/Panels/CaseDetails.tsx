import { observer } from 'mobx-react-lite';
import { makeStyles, Text, tokens } from '@fluentui/react-components';

import { useBankruptcyCaseStore } from '../../../../app/stores/bankruptcyCase/store';
import { DisplayText } from '../../../../components/CasePanel';
import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import {
    IBankruptcyCase,
    ICaseTotalClaimed
} from '../../CaseDetails/interfaces';
import { DisplayDate } from '../../../../components/CasePanel/DisplayDate';
import DoubleColumn from '../../../../components/layout/DoubleColumn';
import { formatCurrency } from '../../../../components/Form/Currency/CurrencyInput';
import CaseDetailsLoader from './CaseDetailsLoader';
import { lazyLoadText } from '../../../../components/CasePanel/utils';
import { Loader } from '../../../../components/layout/SideNav/loaders/Loader';

export const casePanelStyles = makeStyles({
    alert: {
        color: tokens.colorStatusDangerForeground1
    },
    text: {
        lineHeight: '28px'
    }
});

const TaxesClaimed = ({ tax, loading }: { tax?: ICaseTotalClaimed, loading: boolean }) => {
    if (loading) {
        return <Loader width={300} />;
    }
    if (!tax?.totalAmountClaimed) return <></>;
    const estimated = tax?.hasEstimatedTaxes ? '*' : '';
    return (
        <DisplayText
            label=""
            text={`Total Amount Claimed: ${formatCurrency(tax.totalAmountClaimed)}${estimated}`}
            isLoading={loading}
        />
    );
};

function formatCourt(
    courtState: string,
    courtDistrict?: string,
    courtDivision?: string
) {
    const district = courtDistrict ? `${courtDistrict} ` : '';
    const state = courtState ? `District of ${courtState}` : '';
    const division = (courtDivision  && courtState) ? `, ${courtDivision} Division` : courtDivision ?  `${courtDivision} Division` : '' ;
    return `${district}${state}${division}`;
}

const CaseDetails = () => {
    const styles = casePanelStyles();
    const { id } = useParams<{ id: string }>();
    const [ loading, setLoading ] = useState(true);
    const { caseDetailsStore, claimantStore } = useBankruptcyCaseStore();
    const [caseDetails, setCaseDetails] = useState<IBankruptcyCase | undefined>(
        undefined
    );

    useEffect(() => {
        if (id) {
            const fetchCaseDetails = async () => {
                setLoading(true);
                const details = await caseDetailsStore.getCase(id);

                setCaseDetails(details);
                setLoading(false);
            };
            fetchCaseDetails();
        }
    }, [id]);

    const court = formatCourt(
        caseDetails?.courtState.label ?? '',
        caseDetails?.courtDistrict,
        caseDetails?.courtDivision
    );
   

    return (
        <>
            {' '}
            <Text className={styles.text}>
                <b>Case Alert:</b>{' '}
                <span className={styles.alert}>{lazyLoadText(loading, caseDetails?.caseAlert)}</span>
                <br />
            </Text>
            <br />
            <br />
            <DoubleColumn
                left={
                    <>
                        <DisplayText
                            className={styles.text}
                            label="Case No."
                            text={caseDetails?.caseNumber}
                            isLoading={loading}
                            bold
                            to={
                                claimantStore.data.canEdit
                                    ? `/bankruptcy/${caseDetails?.id}/case-details`
                                    : undefined
                            }
                        />
                        <DisplayText label="" text={court} />
                        <DisplayText
                            label=""
                            text={ caseDetails?.chapterType?.label}
                            isLoading={loading}
                        />
                        <DisplayText
                            label=""
                            text={caseDetails?.assetType?.label}
                            isLoading={loading}
                        />

                        <DisplayText
                            label=""
                            text={
                                caseDetails?.judge
                                    ? 'Assigned to: ' + caseDetails?.judge
                                    : ''
                            }
                            isLoading={loading}
                        />
                        <br />
                        <br />
                    </>
                }
                alignRight
                right={
                    <>
                        <DisplayDate
                            label="Date Filed:"
                            boldLabel={false}
                            date={ caseDetails?.dateFiled ?? ''}
                            isLoading={loading}
                        />
                        <DisplayDate
                            label={
                                caseDetails?.status?.label
                                    ? `${caseDetails?.status?.label}:`
                                    : 'Status: '
                            }
                            boldLabel={false}
                            date={ caseDetails?.statusDate ?? ''}
                            isLoading={loading}
                        />
                        {/**
                         * Missing Dischared and Closed Date
                         * https://github.com/mvbalaw/mvba-suit/issues/798#issuecomment-3006183676
                         * https://github.com/mvbalaw/mvba-suit/issues/551
                         *
                         */}
                    </>
                }
            />
            <TaxesClaimed tax={caseDetails?.totalAmountClaimed} loading={loading} />
            <br />
            <DisplayText
                label="Claimants:"
                boldLabel={false}
                text={claimantStore.fullClaimantStringList}
             
            />
        </>
    );
};
export default observer(CaseDetails);