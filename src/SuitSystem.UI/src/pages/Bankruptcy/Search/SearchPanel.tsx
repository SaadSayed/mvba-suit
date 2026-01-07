import {

    Body1Strong,
    makeStyles,

    tokens
} from '@fluentui/react-components';
import { IBankruptcySearch } from '../../../app/api/bankruptcy/search/interface';
import PageLink from '../../../components/layout/SideNav/Menu/PageLink';
import TripleColumn from '../../../components/layout/TripleColumn';
import { formatDate } from '../../../app/utilities/date/formatDate';
import { DisplayText } from '../../../components/CasePanel';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';
import PrintList from '../../../components/layout/PrintList';
import { Text } from '../../../components/typography/Text';

interface SearchPanelProps {
    searchResult: IBankruptcySearch;
}

const ClaimList = ({
    claims
}: {
    claims: { date: Date; description: string }[];
}) => {
    if (!claims || claims.length === 0) return <></>;
    return (
        <>
            {claims.map((claim, index) => (
                <span key={index}>
                    {claim.description} ({formatDate(claim.date)})
                    {index < claims.length - 1 ? ' and ' : '.'}
                </span>
            ))}
        </>
    );
};

export const searchStyles = makeStyles({
    alert: {
        color: tokens.colorStatusDangerForeground1
    }
});

const SearchPangel = (props: SearchPanelProps) => {
    const { searchResult } = props;
    const { layoutStore } = useStore();
    const styles = searchStyles();

    return (
        <div
            style={{
                width: layoutStore.gridDimensions.width - 100,
                padding: '10px'
            }}
        >
            <DisplayText
                label="Debtors(s):"
                boldLabel
                text={
                    <PrintList list={searchResult.debtors} bold />
                }
            />
            <TripleColumn
                left={
                    <>
                        <DisplayText
                            label="Case Number:"
                            boldLabel
                            text={
                                <PageLink to={`/bankruptcy/${searchResult.id}`}>
                                    {searchResult.caseNumber}{' '}
                                </PageLink>
                            }
                        />
                        <DisplayText label="Court:" boldLabel text={searchResult.court} />
                        <DisplayText
                            label="Status: "
                            boldLabel
                            text={searchResult.caseStatus.label}
                        />
                        <DisplayText
                            label="Create Date:"
                            boldLabel
                            text={
                                searchResult.dateCreated
                                    ? formatDate(searchResult.dateCreated)
                                    : ''
                            }
                        />
                    </>
                }
                middle={
                    <>
                        <DisplayText
                            label="Chapter Type:"
                            boldLabel
                            text={searchResult.chapterType}
                        />
                        {searchResult.claims &&
                            searchResult.claims.length > 0 && (
                                <DisplayText
                                    label="Claim(s):"
                                    boldLabel
                                    text={
                                        <ClaimList
                                            claims={searchResult.claims}
                                        />
                                    }
                                />
                            )}
                    </>
                }
                right={
                    <>
                        <DisplayText
                            label="Date Filed:"
                            boldLabel
                            text={
                                searchResult.dateFiled
                                    ? formatDate(searchResult.dateFiled)
                                    : ''
                            }
                        />
                        <DisplayText
                            label="Base Tax:"
                            boldLabel
                            text={searchResult.baseTax}
                        />
                        <DisplayText
                            label="Total Claimed:"
                            boldLabel
                            text={searchResult.totalClaimed}
                        />
                        <DisplayText
                            label="Total Due:"
                            boldLabel
                            text={searchResult.totalDue}
                        />
                    </>
                }
            />
            {searchResult.caseAlert && (
                <>
                    <DisplayText
                        label="Case Alert:"
                        boldLabel
                        text={
                            <span className={styles.alert}>
                                {searchResult.caseAlert}
                            </span>
                        }
                    />
                </>
            )}
            {searchResult.claimants && searchResult.claimants.length > 0 && (
                <DisplayText
                    label="Claimant(s):"
                    boldLabel
                    
                    text={<PrintList list={searchResult.claimants} />}
                />
            )}
            <br/>
        </div>
    );
};
export default observer(SearchPangel);
