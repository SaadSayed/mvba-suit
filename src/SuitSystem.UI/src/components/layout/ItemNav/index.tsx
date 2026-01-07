import {
    makeStyles,
    Text,
    tokens,
    ToolbarButton,
    ToolbarRadioGroup,
    Tooltip
} from '@fluentui/react-components';
import { ReactNode, useEffect, useState } from 'react';
import { useLocation, useNavigate, useParams } from "react-router-dom";
import { ItemList } from './ItemList';
import {
    CheveronDoubleLeftIcon,
    CheveronDoubleRightIcon,
    CheveronLeftIcon,
    CheveronRightIcon
} from '../../icons';
import { useStore } from '../../../app/stores/store';
import system from '../../../app/api/system';

export interface IItemNav {
    id: string;
    title: string;
    icon?: ReactNode;
    route: string;
}

export interface IItemNavProps {
    items: IItemNav[];
}
const ItemNav = ({ items }: IItemNavProps) => {
    const [currentIndex, setCurrentIndex] = useState(0);
    const { systemStore } = useStore();
    const location = useLocation();
    const navigate = useNavigate();
    const { id, id2 } = useParams<{ id: string; id2: string }>();

    useEffect(() => {
        const handleKeyDown = (event: any) => {
            const currentIndex = items.findIndex(
                (item) => location.pathname === item.route
            );
            if (!id2) {
                return;
            } else if (event.key === 'ArrowLeft' && !systemStore.disableNavigation) {
                if (currentIndex === 0) {
                    const lastRoute = items[items.length - 1].route;
                    return navigate(lastRoute);
                } else {
                    return navigate(
                        items[currentIndex - 1]?.route || items[0].route
                    );
                }
            } else if (event.key === 'ArrowRight' && !systemStore.disableNavigation) {
                if (currentIndex + 1 === items.length) {
                    const firstRoute = items[0].route;
                    return navigate(firstRoute);
                } else {
                    const nextRoute = items[currentIndex + 1]?.route;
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
        // look for the current index based on the route id
        const index = items.findIndex((item) => item.id === id2);
        if (index !== -1) {
            setCurrentIndex(index);
        } else {
            setCurrentIndex(0);
        }
    }, [location.pathname]);

    const handleItemClick = (item: IItemNav) => {
        if (item.route === location.pathname) {
            return; // Do not navigate if the item is already selected
        }

        navigate(item.route);
    };

    return (
        <>
            <ToolbarRadioGroup>
                {items.length > 1 ? (
                    <>
                        <Tooltip
                            content={
                                currentIndex === 0
                                    ? 'none'
                                    : `${items[0].title} (1 of ${items.length})`
                            }
                            relationship="label"
                        >
                            <ToolbarButton
                                icon={<CheveronDoubleLeftIcon />}
                                onClick={() => handleItemClick(items[0])}
                                disabled={currentIndex === 0}
                                data-testid={'start'}
                            />
                        </Tooltip>

                        <Tooltip
                            content={
                                currentIndex === 0 ? 'none' : `shortcut (←)`
                            }
                            relationship="label"
                        >
                            <ToolbarButton
                                icon={<CheveronLeftIcon />}
                                onClick={() =>
                                    handleItemClick(items[currentIndex - 1])
                                }
                                disabled={currentIndex === 0}
                                data-testid={'back'}
                            />
                        </Tooltip>
                    </>
                ) : (
                    <></>
                )}

                <ItemList items={items} currentIndex={currentIndex} />
                {items.length > 1 ? (
                    <>
                        <Tooltip
                            content={
                                currentIndex === items.length - 1
                                    ? 'none'
                                    : `shortcut (→)`
                            }
                            relationship="label"
                        >
                            <ToolbarButton
                                icon={<CheveronRightIcon />}
                                onClick={() =>
                                    handleItemClick(items[currentIndex + 1])
                                }
                                disabled={currentIndex === items.length - 1}
                                data-testid={'next'}
                            />
                        </Tooltip>
                        <Tooltip
                            content={
                                currentIndex === items.length - 1
                                    ? 'none'
                                    : `${items[items.length - 1].title} (${items.length} of ${items.length})`
                            }
                            relationship="label"
                        >
                            <ToolbarButton
                                icon={<CheveronDoubleRightIcon />}
                                onClick={() =>
                                    handleItemClick(items[items.length - 1])
                                }
                                disabled={currentIndex === items.length - 1}
                                data-testid={'end'}
                            />
                        </Tooltip>
                    </>
                ) : (
                    <> </>
                )}
            </ToolbarRadioGroup>
        </>
    );
};
export default ItemNav;
