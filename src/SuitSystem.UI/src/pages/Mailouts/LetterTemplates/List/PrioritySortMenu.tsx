import { makeStyles, shorthands } from '@fluentui/react-components';
import { useMailoutStore } from '../../../../app/stores/mailoutStore';
import { useState } from 'react';
import { PrioritySort } from '../../../../components/ContextMenu/PrioritySort';

export const PrioritySortSubMenu = ({
    sortNumber,
    setOpen,
}: {
    sortNumber: number;
    setOpen: (open: boolean) => void;
}) => {
    const { letterTemplateStore } = useMailoutStore();

    return (
        <PrioritySort
            sortNumber={sortNumber}
            setOpen={setOpen}
            setSortOrder={letterTemplateStore.setSortOrder}
        />
    );
};
