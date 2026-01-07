import { makeStyles, MenuItem, tokens } from '@fluentui/react-components';
import React, { DetailedHTMLProps, HTMLAttributes } from 'react';
import { Link, useMatch } from "react-router-dom";

interface IOwnProps {
    to: string;
    isSelected?: boolean;
    icon?: React.ReactNode;
    id?: string;
    children: React.ReactNode;
}

export const pageItemStyles = makeStyles({
    link: {
        backgroundColor: 'transparent',
        color: tokens.colorBrandForegroundLink,
        ':hover': {
            color: tokens.colorBrandForegroundLinkHover,
            backgroundColor: "transparent",
            textDecoration: "underline",
        }
    },
});

const PageItemRoute = ({ isSelected, to, id, icon, children }: IOwnProps) => {
    const styles = pageItemStyles();

    return (
        <>
            <Link to={to}>
                {icon}
                <span
                    className={styles.link}
                    id={id}
                >
                    {children}      
                </span>
            </Link>
        </>
    );
};
export default PageItemRoute;
