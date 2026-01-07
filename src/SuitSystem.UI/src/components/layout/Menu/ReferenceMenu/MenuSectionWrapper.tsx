import React from 'react';

interface IOwnProps {
    title: string;
    hasDivider?: boolean;
    children?: React.ReactNode;
}

/**
 * MenuSectionWrapper
 * @param props title: string
 * @returns a JSX Wrapper for sub menu sections
 */
const MenuSectionWrapper: React.FC<IOwnProps> = (props: IOwnProps) => {
    const hasDivider = props.hasDivider || true;
    return (
        <>
            <div className="dropdown-header pull-left">{props.title}</div>
                {props.children}
            {hasDivider && <div className="divider" />}
        </>
    );
};
export default MenuSectionWrapper;
