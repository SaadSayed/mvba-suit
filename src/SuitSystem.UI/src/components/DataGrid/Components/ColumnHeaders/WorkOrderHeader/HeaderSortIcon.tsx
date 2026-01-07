import { observer } from 'mobx-react-lite';
import { SortByParams } from '../../../../../app/stores/mailoutStore/interfaces';
import { useMailoutStore } from '../../../../../app/stores/mailoutStore';
import { ArrowDownIcon,  ArrowUpIcon } from '../../../../icons';

const HeaderSortIcon = ({sortParam }: {sortParam: SortByParams}) => {
    const { workOrderStore } = useMailoutStore();
    const sortBy = workOrderStore.workOrderSearch.sortBy;
    if (sortBy === sortParam) {
        const arrow = workOrderStore.workOrderSearch.orderByDescending ? (
            <ArrowDownIcon />
        ) : (
            <ArrowUpIcon />
        );
        return arrow;
    }
    return <></>;
};
export default observer(HeaderSortIcon);
