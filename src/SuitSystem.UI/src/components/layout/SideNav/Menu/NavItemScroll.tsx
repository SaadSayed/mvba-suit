import { makeStyles, Tab, tokens } from '@fluentui/react-components';
import { DetailedHTMLProps, HTMLAttributes } from 'react';
import { Link } from 'react-scroll';



export const useStyles = makeStyles({
    selected: {
        backgroundColor: tokens.colorNeutralBackground2,
        width: '100%',
    },

    notSelected: {
        width: '100%',
        backgroundColor: tokens.colorNeutralBackground1,
    },
    menuNotSelected: {
        backgroundColor: tokens.colorNeutralBackground1,
        width: '100%',
    },
    link: {
        width: '100%',
        ':hover': {
            width: '100%',
            backgroundColor: tokens.colorNeutralBackground1Hover,
          },
    }
});

interface IOwnProps {
    onClick: (position: string) => void;
    currentPosition: string;
    icon?: Pick<
        DetailedHTMLProps<HTMLAttributes<HTMLSpanElement>, HTMLSpanElement>,
        'key'
    >;
    children: React.ReactNode;
    name: string;
    scrollContainerId: string;
    scrollOffset?: number;
}

const NavItemScroll = ({
    name,
    onClick,
    currentPosition,
    icon,
    children,
    scrollContainerId,
    scrollOffset = 0
}: IOwnProps) => {
    const styles = useStyles();
    const isSelected = currentPosition === name;
    return (
        <>
            <Link 
                to={name} 
                containerId={scrollContainerId}
                smooth={true} 
                offset={scrollOffset} 
                className={styles.link}
                //duration={400} 
            >
                <Tab
                    value={name}
                    className={isSelected ? styles.selected : styles.notSelected}
                    onClick={() =>
                        onClick(name)
                    }
                    icon={icon}
                >
                    {children}
                </Tab>
            </Link>
        </>
    );
};
export default NavItemScroll;