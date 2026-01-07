import { ToolbarButton } from '@fluentui/react-components';
import { PaginationProps } from '.';
import { PageButton } from './PageButton';
import { MoreHorizontalIcon } from '../../icons';

const SmallList = ({ pagination, onPageChange }: PaginationProps) => {
    const list = [];
    for (let i = 1; i <= pagination.totalPages; i++) {
        list.push(
            <PageButton
                key={i}
                page={i}
                currentPage={pagination.currentPage}
                onPageChange={onPageChange}
            />
        );
    }

    return <>{list}</>;
};

const MiddleLeftOption = ({ pagination, onPageChange }: PaginationProps) => {
    const page = pagination.currentPage;
    if (page <= 3) return <></>;
    else if (page === 4) {
        return (
            <PageButton
                key={3}
                page={3}
                currentPage={pagination.currentPage}
                onPageChange={() => onPageChange(3)}
            />
        );
    }
    return (
        <>
            <ToolbarButton
                onClick={() => onPageChange(page - 2)}
                icon={<MoreHorizontalIcon />}
                data-testid={'middle-left'}
            />
            <PageButton
                key={page - 1}
                page={page - 1}
                currentPage={pagination.currentPage}
                onPageChange={() => onPageChange(page - 1)}
            />
        </>
    );
};

const MiddleRightOption = ({ pagination, onPageChange }: PaginationProps) => {
    const page = pagination.currentPage;
    if (page >= pagination.totalPages - 2) return <></>;
    else if (page === pagination.totalPages - 3) {
        return (
            <PageButton
                key={pagination.totalPages - 2}
                page={pagination.totalPages - 2}
                currentPage={pagination.currentPage}
                onPageChange={onPageChange}
            />
        );
    }
    return (
        <>
            <PageButton
                key={page + 1}
                page={page + 1}
                currentPage={pagination.currentPage}
                onPageChange={() => onPageChange(page + 1)}
            />
            <ToolbarButton
                onClick={() => onPageChange(page + 2)}
                icon={<MoreHorizontalIcon />}
                data-testid={'middle-right'}
            />
        </>
    );
};

const CurrentMiddlePage = ({ pagination, onPageChange }: PaginationProps) => {
    const page = pagination.currentPage;
    if (page > 2 && page < pagination.totalPages - 1) {
        return (
            <>
                <MiddleLeftOption
                    pagination={pagination}
                    onPageChange={onPageChange}
                />
                <PageButton
                    key={page}
                    page={page}
                    currentPage={pagination.currentPage}
                    onPageChange={onPageChange}
                />
                <MiddleRightOption
                    pagination={pagination}
                    onPageChange={onPageChange}
                />
            </>
        );
    } else if (page < 2) {
        return (
            <ToolbarButton
                onClick={() => onPageChange(3)}
                icon={<MoreHorizontalIcon />}
                data-testid={'middle'}
            />
        );
    } 
   else if (page === 2) {
        return (<>
            <PageButton
                    key={3}
                    page={3}
                    currentPage={pagination.currentPage}
                    onPageChange={() => onPageChange(3)}
                />
            <ToolbarButton
                onClick={() => onPageChange(4)}
                icon={<MoreHorizontalIcon />}
                data-testid={'middle'}
            />
       </> );
    }   
    
    else if (page > pagination.totalPages - 2) {
        return (
            <ToolbarButton
                onClick={() => onPageChange(pagination.totalPages - 2)}
                icon={<MoreHorizontalIcon />}
                data-testid={'middle'}
            />
        );
    }
    return <></>;
};

const MiddleList = ({ pagination, onPageChange }: PaginationProps) => {
    return (
        <>
            <CurrentMiddlePage
                pagination={pagination}
                onPageChange={onPageChange}
            />
        </>
    );
};

const BigList = ({ pagination, onPageChange }: PaginationProps) => {
    return (
        <>
            <PageButton
                key={1}
                page={1}
                currentPage={pagination.currentPage}
                onPageChange={onPageChange}
            />
            <PageButton
                key={2}
                page={2}
                currentPage={pagination.currentPage}
                onPageChange={onPageChange}
            />
            <MiddleList pagination={pagination} onPageChange={onPageChange} />
            <PageButton
                key={pagination.totalPages - 1}
                page={pagination.totalPages - 1}
                currentPage={pagination.currentPage}
                onPageChange={onPageChange}
            />
            <PageButton
                key={pagination.totalPages}
                page={pagination.totalPages}
                currentPage={pagination.currentPage}
                onPageChange={onPageChange}
            />
        </>
    );
};

export const ButtonList = ({ pagination, onPageChange }: PaginationProps) => {
    if (pagination.totalPages <= 7) {
        return (
            <SmallList pagination={pagination} onPageChange={onPageChange} />
        );
    }

    return <BigList pagination={pagination} onPageChange={onPageChange} />;
};
