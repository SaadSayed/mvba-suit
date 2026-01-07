import {
    Toolbar,
    ToolbarButton,
    ToolbarRadioButton,
    ToolbarRadioGroup,
    Text,
    ToolbarProps,
    Skeleton
} from '@fluentui/react-components';
import {
    CheveronDoubleLeftIcon,
    CheveronDoubleRightIcon,
    CheveronLeftIcon,
    CheveronRightIcon
} from '../../icons';
import React from 'react';
import { IPagination } from '../../../app/stores/pagination';
import { ButtonList } from './ButtonList';
import { ItemCount } from './ItemCount';

export type PageChange = (page: number) => void;
export interface PaginationProps {
    pagination: IPagination;
    onPageChange: PageChange;
    isLoading?: boolean;
}

const Pagination = ({
    pagination,
    onPageChange,
    isLoading
}: PaginationProps) => {
    if (isLoading) {
        <Toolbar size="small">
            <ToolbarButton
                icon={<CheveronDoubleLeftIcon />}
                disabled={true}
                data-testid={'start'}
            />
            <ToolbarButton
                icon={<CheveronLeftIcon />}
                disabled={true}
                data-testid={'back'}
            />
            <ToolbarRadioGroup>
                <ToolbarButton
                    name={`page-loading}`}
                    value={'.'}
                    icon={
                        <Text>
                            <Skeleton />
                        </Text>
                    }
                    appearance={'subtle'}
                />
            </ToolbarRadioGroup>
            <ToolbarButton
                icon={<CheveronRightIcon />}
                disabled={true}
                data-testid={'next'}
            />
            <ToolbarButton
                icon={<CheveronDoubleRightIcon />}
                disabled={true}
                data-testid={'end'}
            />
            <ItemCount pagination={pagination} isLoading={isLoading} />
        </Toolbar>;
    } else if (!pagination || pagination.totalPages <= 1) {
        return <></>;
    }
    return (
        <>
            <Toolbar size="small">
                <ToolbarButton
                    icon={<CheveronDoubleLeftIcon />}
                    onClick={() => onPageChange(1)}
                    disabled={pagination.currentPage === 1}
                    data-testid={'start'}
                />
                <ToolbarButton
                    icon={<CheveronLeftIcon />}
                    onClick={() => onPageChange(pagination.currentPage - 1)}
                    disabled={pagination.currentPage === 1}
                    data-testid={'back'}
                />
                <ToolbarRadioGroup>
                    <ButtonList
                        pagination={pagination}
                        onPageChange={onPageChange}
                    />
                </ToolbarRadioGroup>
                <ToolbarButton
                    icon={<CheveronRightIcon />}
                    onClick={() => onPageChange(pagination.currentPage + 1)}
                    disabled={pagination.currentPage === pagination.totalPages}
                    data-testid={'next'}
                />
                <ToolbarButton
                    icon={<CheveronDoubleRightIcon />}
                    onClick={() => onPageChange(pagination.totalPages)}
                    disabled={pagination.currentPage === pagination.totalPages}
                    data-testid={'end'}
                />
                <ItemCount pagination={pagination} isLoading={isLoading} />
            </Toolbar>
        </>
    );
};
export default Pagination;
