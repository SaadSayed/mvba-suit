import { useLocation, useParams, useNavigate } from 'react-router-dom';
import { FormIcon } from '../../../icons';
import { Link } from 'react-router-dom';
import { Tab, Tooltip, Badge } from '@fluentui/react-components';
import React from 'react';

interface TabLinkProps {
    route: string;
    children: React.ReactNode;
    value: string;
    icon?: React.ReactNode;
    name: string;
    alertText?: string;
}

const AlertBadge = ({ alertText }: { alertText?: string }) => {
    if (!alertText) return null;

    return (
        <Badge
            appearance="filled"
            size="small"
            shape="circular"
            color="danger"
            style={{ 
                marginLeft: 4, 
           
            }}
        >
            {alertText}
        </Badge>
    );
};

const TabLink = ({ route, children, value, name, icon, alertText }: TabLinkProps) => {
    const location = useLocation();
    const navigate = useNavigate();
    const isActive = location.pathname.includes(route);
    const { id, id2 } = useParams<{ id: string; id2: string }>();
    const activeName = id2 ? `(↑) ${name}` : `(←) shortcut (→) `;

    const handleNavigate = () => {
        navigate(route);
    };
    if (isActive) {
        return (
            <>
                <Tooltip content={activeName} relationship="description">
                    <Link to={route} onClick={handleNavigate}>
                        <Tab value={value} icon={<>{icon}</>}>
                            {children}<AlertBadge alertText={alertText} />
                        </Tab>
                    </Link>
                </Tooltip>
            </>
        );
    }

    return (
        <>
            <Tooltip content={name} relationship="description">
                <Link to={route} onClick={handleNavigate}>
                    <Tab value={value} icon={<>{icon}</>}>
                        {children}<AlertBadge alertText={alertText} />
                    </Tab>
                </Link>
            </Tooltip>
        </>
    );
};
export default TabLink;
