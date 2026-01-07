import { makeStyles, tokens } from '@fluentui/react-components';
import DataGridLink from '../../../DataGrid/Components/DataGridLink';
interface IOwnProps {
    to: string;
    id?: string;
    children: React.ReactNode;
}

export const pageLinkStyles = makeStyles({
    link: {
        backgroundColor: 'transparent',
        color: tokens.colorBrandForegroundLink,
        cursor: 'pointer',
        ':hover': {
            color: tokens.colorBrandForegroundLinkHover,
            backgroundColor: "transparent",
            textDecoration: "underline",
        }
    },
});

const PageLink = ({ to, id, children }: IOwnProps) => {
    return (
        <>
            <DataGridLink to={to}>
                {children}
            </DataGridLink>
        </>
    );
};
export default PageLink;
