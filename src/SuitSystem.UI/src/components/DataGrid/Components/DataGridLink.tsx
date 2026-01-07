import { Link as FluentLink } from '@fluentui/react-components';
import { ReactNode } from 'react';
import { Link as RouterLink } from "react-router-dom";

interface IDataGridLink {
    children: ReactNode;
    to: string;
}

const DataGridLink = ({ children, to }: IDataGridLink) => {
    return (
        <RouterLink to={to}>
            <FluentLink>{children}</FluentLink>
        </RouterLink>
    );
};

export default DataGridLink;
