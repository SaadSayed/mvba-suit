import { MenuItemLink } from '@fluentui/react-components';
import { DetailedHTMLProps, HTMLAttributes } from 'react';
import { pageItemStyles } from './PageItemRoute';

interface IOwnProps {
    href: string;
    isSelected?: boolean;
    icon?: Pick<
        DetailedHTMLProps<HTMLAttributes<HTMLSpanElement>, HTMLSpanElement>,
        'key'
    >;
    id?: string;
    children: React.ReactNode;
}


const PageItemLink = ({ isSelected, href, icon, id, children }: IOwnProps) => {
    const styles = pageItemStyles();

    return (
        <>
         
                <MenuItemLink
                    className={styles.link}
                    icon={icon}
                    href={href}
                    id={id}
                >
                    {children}
                </MenuItemLink>
        </>
    );
};
export default PageItemLink;
