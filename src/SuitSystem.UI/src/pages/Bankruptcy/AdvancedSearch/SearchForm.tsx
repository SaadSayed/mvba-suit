import { useBankruptcyCaseStore } from '../../../app/stores/bankruptcyCase/store';
import Form from '../../../components/Form';
import { advancedSearchValidationSchema } from './validation';
import { CLAIMANT_TYPE_LIST } from '../../../app/stores/bankruptcyCase/search/constant';
import {
    IBankruptcyAdvancedSearchFormData,
    IBankruptcyAdvancedSearchFormNames
} from './interfaces';
import { observer } from 'mobx-react-lite';
import { Card } from '@fluentui/react-components';
import { useStore } from '../../../app/stores/store';
import { cardPanelStyles } from '../../../components/CasePanel/CardPanel';
import { useNavigate } from "react-router-dom";
import { SearchIcon } from '../../../components/icons';
import { useBankruptcyReferenceStore } from '../../../app/stores/bankruptcyReferenceStore/store';

const SearchForm = () => {
    const { layoutStore } = useStore();
    const { searchStore } = useBankruptcyCaseStore();
    const { bankruptcyCourtStore } = useBankruptcyReferenceStore();
    const width = layoutStore.contentDimensions.width;
    const className = cardPanelStyles();
    const navigate = useNavigate();

    const handleSearch =  async (data: IBankruptcyAdvancedSearchFormData) => {
       await  searchStore.setAdvancedSearch(data);
        if (!searchStore.isLoading && searchStore.pagination.totalItems > 0) {
            navigate('/bankruptcy/search');
        }
    };

    return (
        <Card style={{ width }} className={className.card}>
            <Form.Context<IBankruptcyAdvancedSearchFormData>
                defaultValues={searchStore.advancedSearch}
                validation={advancedSearchValidationSchema}
            >
                <Form.InputContainer>
                    <Form.RadioGroup<IBankruptcyAdvancedSearchFormNames>
                        label="Claimant Type"
                        name="ClaimantType"
                        list={CLAIMANT_TYPE_LIST}
                        layout={'horizontal'}
                    />
                    <Form.ListBuilder<IBankruptcyAdvancedSearchFormNames>
                        label="Claimants"
                        name="Claimants"
                        list={searchStore.claimantList}
                    />
                    <Form.ListBuilder<IBankruptcyAdvancedSearchFormNames>
                        label="Chapter"
                        name="ChapterTypes"
                        list={searchStore.chapterTypeList}
                    />
                    <Form.ListBuilder<IBankruptcyAdvancedSearchFormNames>
                        label="Court"
                        name="Courts"
                        list={bankruptcyCourtStore.listOptionList}
                    />
                    <Form.ListBuilder<IBankruptcyAdvancedSearchFormNames>
                        label="Status"
                        name="BankruptcyStatusTypes"
                        list={searchStore.statusList}
                    />
                    <Form.ListBuilder<IBankruptcyAdvancedSearchFormNames>
                        label="Activity"
                        name="ActivityTypes"
                        list={searchStore.activityTypeList}
                    />
                    <Form.DateRange<IBankruptcyAdvancedSearchFormNames>
                        name="FilingDateFrom"
                        endDateName="FilingDateTo"
                        label="Filing Date"
                    />
                    <Form.DateRange<IBankruptcyAdvancedSearchFormNames>
                        name="StatusDateFrom"
                        endDateName="StatusDateTo"
                        label="Status Date"
                    />
                    <Form.DateRange<IBankruptcyAdvancedSearchFormNames>
                        name="ActivityDateFrom"
                        endDateName="ActivityDateTo"
                        label="Activity Date"
                    />
                    <Form.CheckGroup<IBankruptcyAdvancedSearchFormNames>
                        label="Asset Types"
                        name="AssetTypes"
                        checkList={searchStore.assetTypeList}
                    />
                    <Form.Checkbox<IBankruptcyAdvancedSearchFormNames>
                        name="ExcludeCasesWithNoAccounts"
                        label="Exclude Cases with No Accounts"
                    />
                    <Form.RadioGroup<IBankruptcyAdvancedSearchFormNames>
                        label="Sort By"
                        name="SortBy"
                        list={searchStore.sortByList}
                        layout={'horizontal'}
                    />
                </Form.InputContainer>
                <Form.ButtonContainer>
                    <Form.SaveButton
                        onSubmit={handleSearch}
                        text="Search"
                        isLoading={searchStore.isLoading}
                        icon={<SearchIcon />}
                    />

                    <Form.ResetButton />
                </Form.ButtonContainer>
            </Form.Context>
        </Card>
    );
};
export default observer(SearchForm);
