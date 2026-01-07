import { Link, makeStyles, tokens } from '@fluentui/react-components';


interface IOwnProps {
    href: string;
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

const PageExternalLink = ({ href, id, children }: IOwnProps) => {
    const styles = pageLinkStyles();

    return (
        <>
            <Link href={href}
            >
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
export default PageExternalLink;
