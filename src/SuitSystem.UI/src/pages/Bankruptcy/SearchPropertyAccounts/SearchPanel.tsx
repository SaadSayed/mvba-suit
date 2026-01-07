import { IBankruptcySearchPropertyAccounts } from '../../../app/api/bankruptcy/searchPropertyAccounts/interfaces';
import { useStore } from '../../../app/stores/store';
import { printListOptions } from '../../../app/utilities/listOption/printListOptions';
import { DisplayAddress } from '../../../components/CasePanel';
import { DisplayCurrency } from '../../../components/CasePanel/DisplayCurrency';
import { DisplayDate } from '../../../components/CasePanel/DisplayDate';
import { DisplayText } from '../../../components/CasePanel/DisplayText';
import FourColumn from '../../../components/layout/FourColumn';

interface SearchPanelProps {
    searchResult: IBankruptcySearchPropertyAccounts;
}

const SearchPanel = (props: SearchPanelProps) => {
    const { searchResult } = props;
    const { layoutStore } = useStore();
    return (
        <div
            style={{
                width: layoutStore.gridDimensions.width - 100,
                padding: '10px'
            }}
        >
            <FourColumn
                left={
                    <>
                        <DisplayText
                            text={searchResult.ownerName}
                            bold
                        />
                        <DisplayText text={searchResult.address} />
                        <DisplayDate
                            label="Return Date:"
                            date={searchResult.returnDate}
                        />
                    </>
                }
                leftMiddle={<>
                    <DisplayText
                        label={"Acct No:"}
                        text={searchResult.accountNumber}
                        href={`/#/account/${searchResult.id}/details`}
                    />
                    <DisplayText
                        label="Geo Number:"
                        text={searchResult.geoNumber}
                    />
                    <DisplayText
                        label="Jurisdiction:"
                        text={searchResult.jurisdiction?.label}
                    />
                </>}
                rightMiddle={<>
                    <DisplayText
                        label="Holds:"
                        text={printListOptions(searchResult.holds)}
                        showBlank
                    />
                    <DisplayText
                        label="Cause Number:"
                        text={searchResult.causeNumber}
                        showBlank
                    />
                    <DisplayDate
                        label="Date Filed:"
                        date={searchResult.dateFiled}
                    />
                    <DisplayDate
                        label="Judgment Date:"
                        date={searchResult.judgmentDate}
                    />
                    <DisplayText
                        label="Last Worksheet:"
                        text={searchResult.lastWorksheet}
                    />
                </>}
                right={<>
                    <DisplayCurrency
                        label="Total Due:"
                        text={searchResult.totalDue}
                    />
                    <DisplayText
                        label="Years Due:"
                        text={searchResult.yearsDue}
                        showBlank
                    />
                    <DisplayCurrency
                        label="Base Tax:"
                        text={searchResult.baseTax}
                    />
                </>}
            />
            <DisplayText
                label="Property Description:"
                text={searchResult.propertyDescription}
            />
            <DisplayText
                label="Suit Last Action:"
                text={searchResult.lastAction}
            />
        </div>
    );
};
export default SearchPanel;
