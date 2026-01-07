import { useParams } from "react-router-dom";
import { useBankruptcyCaseStore } from '../../../../../app/stores/bankruptcyCase/store';
import MenuLink from '../../../../../components/layout/SideNav/Menu/MenuLink';
import {
    AddIcon,
    SearchIcon,
    TaskListSquareAddIcon
} from '../../../../../components/icons';
import {
    Badge,
    Skeleton,
    SkeletonItem,
    Tooltip
} from '@fluentui/react-components';
import { observer } from 'mobx-react-lite';

const BatchLoading = (props: { isLoading: boolean }) => {
    return (
        <>
            {props.isLoading ? (
                <div style={{ padding: '4px' }}>
                    <Tooltip
                        content="Loading Batches"
                        relationship="description"
                    >
                        <Skeleton aria-label="Loading Batches">
                            <SkeletonItem size={16} />
                        </Skeleton>
                    </Tooltip>
                </div>
            ) : (
                <>No Batch Accounts Available</>
            )}
        </>
    );
};

const NewTractMenuList = () => {
    const { id } = useParams<{ id: string }>();
    const { tractStore } = useBankruptcyCaseStore();
    return (
        <>
            <MenuLink to={`/bankruptcy/${id}/tracts/new`} icon={<AddIcon />}>
                Enter New Tract
            </MenuLink>
            <MenuLink
                to={`/bankruptcy/${id}/tracts/search-property-accounts`}
                icon={<SearchIcon />}
            >
                Search Property Accounts
            </MenuLink>

            <MenuLink
                to={`/bankruptcy/${id}/tracts/batch-account-list`}
                icon={<TaskListSquareAddIcon />}
                disabled={tractStore.batchAccountsNotOnBankruptcy.length === 0}
            >
                {tractStore.batchAccountsNotOnBankruptcy.length > 0 ? (
                    <>
                        Create Tract from Batch{' '}
                        <Badge>
                            {tractStore.batchAccountsNotOnBankruptcy.length}
                        </Badge>
                    </>
                ) : (
                    <BatchLoading isLoading={tractStore.loadingBatches} />
                )}
            </MenuLink>
        </>
    );
};
export default observer(NewTractMenuList);
