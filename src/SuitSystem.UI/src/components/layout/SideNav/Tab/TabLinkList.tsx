import { TabList } from '@fluentui/react-components';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import TabLink from './TabLink';
import { useContext, useEffect, useState } from 'react';
import { useStore } from '../../../../app/stores/store';
import { ThemeContext } from '../../../../contexts/themeContext';

export interface TabLinkConfig {
    route: string;
    name: string;
    icon?: React.ReactNode;
}

export interface TabLinkListProps {
    config: TabLinkConfig[];
    alertConfig?: TabLinkAlertConfig[];
    iconOnly?: boolean;
}

export interface TabLinkAlertConfig {
    name: string; // <-- name of the tab to show the alert on
    alertText: string;
}

/**
 * Creates a list of TabLinks (Tabs) based on the configuration provided
 * @param props TabLnkConfig
 * @returns
 */
const TabLinkList = (props: TabLinkListProps) => {
    const [currentIndex, setCurrentIndex] = useState(0);
    const { systemStore } = useStore();
    const location = useLocation();
    const navigate = useNavigate();
    const { fontSize } = useContext(ThemeContext);
    const { pathname } = location;
    const { id, id2 } = useParams<{ id: string; id2: string }>();

    let defaultWithPossibleNestedRoute = pathname;

    useEffect(() => {
        const handleKeyDown = (event: any) => {
            const currentIndex = props.config.findIndex(
                (item) => location.pathname === item.route
            );
            if (event.key === 'ArrowUp' && !systemStore.disableNavigation) {
                // Move back to the closets partent route
                const parent = pathname.substring(0, pathname.lastIndexOf('/'));
                return navigate(parent);
            }
            // If we are a sub-route, don't navigate.
            else if (id2) {
                return;
            } else if (
                event.key === 'ArrowLeft' &&
                !systemStore.disableNavigation
            ) {
                if (currentIndex === 0) {
                    const lastRoute =
                        props.config[props.config.length - 1].route;
                    return navigate(lastRoute);
                } else {
                    return navigate(
                        props.config[currentIndex - 1]?.route ||
                            props.config[0].route
                    );
                }
            } else if (
                event.key === 'ArrowRight' &&
                !systemStore.disableNavigation
            ) {
                if (currentIndex + 1 === props.config.length) {
                    const firstRoute = props.config[0].route;
                    return navigate(firstRoute);
                } else {
                    const nextRoute = props.config[currentIndex + 1]?.route;
                    return navigate(nextRoute);
                }
            }
        };
        window.addEventListener('keydown', handleKeyDown);

        return () => {
            window.removeEventListener('keydown', handleKeyDown);
        };
    }, [navigate, location.pathname]);

    useEffect(() => {
        // look for the current index based on the route
        const index = props.config.findIndex((config) =>
            id2
                ? // If we have a sub-route, check if the parent route matches
                  pathname.substring(0, pathname.lastIndexOf('/')) ===
                  config.route
                : pathname === config.route
        );
        if (index !== -1) {
            setCurrentIndex(index);
        } else {
            setCurrentIndex(0);
        }
    }, [navigate, location.pathname, id2]);

    /**
     * Check if the current route is part of the config.
     * We are doing this because if nested routes are present, we want to highlight the parent route
     */
    for (let i = 0; i < props.config.length; i++) {
        const found = pathname.includes(props.config[i].route);
        if (found) {
            defaultWithPossibleNestedRoute = props.config[i].route;
        }
    }

    return (
        <>
            <TabList
                defaultSelectedValue={defaultWithPossibleNestedRoute}
                selectedValue={props.config[currentIndex].route}
                size={fontSize}
            >
                {props.config.map((tab) => (
                    <TabLink
                        key={tab.route}
                        route={tab.route}
                        value={tab.route}
                        icon={tab.icon}
                        name={tab.name}
                        alertText={
                            props.alertConfig?.find(
                                (alert) => alert.name === tab.name
                            )?.alertText
                        }
                    >
                        {defaultWithPossibleNestedRoute === tab.route ? (
                            tab.name
                        ) : props.iconOnly ? (
                            <></>
                        ) : (
                            tab.name
                        )}
                    </TabLink>
                ))}
            </TabList>
        </>
    );
};
export default TabLinkList;
