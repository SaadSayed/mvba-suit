import { IPagination } from '../../../app/stores/pagination';
import { Caption1, Skeleton } from '@fluentui/react-components';
import { formatNumber } from '../../../app/utilities/strings/formatNumber';

export const ItemCount = ({
    pagination,
    isLoading
}: {
    pagination: IPagination;
    isLoading?: boolean;
}) => {
    if (isLoading) {
        return (
            <Caption1>
                <Skeleton />
            </Caption1>
        );
    }

    const startItem =
        pagination.currentPage * pagination.itemsPerPage -
        pagination.itemsPerPage +
        1;
    const endItem =
        pagination.currentPage === pagination.totalPages
            ? pagination.totalItems
            : pagination.currentPage * pagination.itemsPerPage;
    return (
        <>
            <Caption1>
                {`Showing ${(formatNumber(startItem))}
                to ${formatNumber(endItem)}
                of ${formatNumber(pagination.totalItems)}`}
            </Caption1>
        </>
    );
};
