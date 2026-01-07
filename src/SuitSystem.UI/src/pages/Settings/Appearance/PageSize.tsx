import React from 'react';
import { paginationStorage } from '../../../app/stores/storage/storage';
import { makeStyles, Select } from '@fluentui/react-components';

const useStyles = makeStyles({
    select: {
        maxWidth: '100px',
        marginLeft: '10px'
    }
});

export const PageSize = () => {
    const pagination = paginationStorage.get();
    const [size, setSize] = React.useState(pagination.pageSize);
    const styles = useStyles();
    const handleChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
        const value = parseFloat(e.target.value);
        paginationStorage.setPageSize(value);
        setSize(value);
    };
    return (
        <>
            <Select
                id={'selectId'}
                onChange={handleChange}
                value={size}
                className={styles.select}
            >
                <option>25</option>
                <option>50</option>
                <option>100</option>
                <option>200</option>
                <option>500</option>
            </Select>
        </>
    );
};
