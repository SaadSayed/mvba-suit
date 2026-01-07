import React, { ReactNode, useEffect } from 'react';
import {
    Button,
    Drawer,
    DrawerBody,
    DrawerHeader,
    DrawerHeaderTitle,
    makeStyles,
    MenuGroupHeader,
    Toolbar
} from '@fluentui/react-components';
import { Dismiss24Regular } from '@fluentui/react-icons';
import NaveScrollList from './Menu/NavScrollList';
import { CasePanel } from '../../CasePanel';
import { IListOption } from '../../../app/interfaces/IListOption';
import * as yup from 'yup';
import Form from '../../Form';
import NotesPanel from '../../CasePanel/NotesPanel';
import { Events, scrollSpy } from 'react-scroll';
import { ObjectShape } from 'yup';
import { Form as FormPageLoader } from '../../Loaders/pageTypes/Form';
import Debug from 'debug';
import { useLocation } from 'react-router-dom';
import { useKeyPress } from '../../../app/utilities/keyPress/useKeyDown';
import { KeyboardKey } from '../../../app/utilities/keyPress/keyboardKey';
import { NavigationIcon } from '../../icons';
import useWindowDimensions from '../../../hooks/useWindowDimensions';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';
import CommentPanel from '../Comment/CommentPanel';
import ScrollPaddingSpacer from './ScrollPaddingSpacer';
import PageWithPanelScrollLoader from './PageWithPanelScrollLoader';

const log = Debug('components:pageWithPanelScroll');

export type PanelType = 'notes' | 'standard' | 'form';

export interface IPanelConfig extends IListOption {
    panelTitle?: string;
    panelType?: PanelType;
    content?: React.ReactNode;
    commentConfig?: ICommentConfig;
    action?: Pick<
        React.DetailedHTMLProps<
            React.HTMLAttributes<HTMLDivElement>,
            HTMLDivElement
        >,
        'key'
    >;
    loader?: React.ReactNode;
}

export interface IFormConfig<T extends ObjectShape> {
    defaultValues: T;
    onSubmit: (data: T) => void;
    validation: yup.ObjectSchema<T>;
}

export interface ICommentConfig {
    startClosed?: boolean;
    drawerTitle?: string;
    path?: string;
    isFullPage?: boolean;
    noTextFormatting?: boolean;
}

export interface IPageConfig {
    itemTitle: string;
    panelConfig: IPanelConfig[];
    formConfig?: IFormConfig<any>;
    isLoading?: boolean;
    isSaving?: boolean;
    broadcastChannel?: BroadcastChannel;
    isView?: boolean;
    canEdit?: boolean;
    commonActionToolbar?: ReactNode;
}

const PageWithPanelScroll = ({
    panelConfig,
    itemTitle,
    formConfig,
    isLoading = false,
    isSaving = false,
    broadcastChannel,
    isView = false,
    canEdit = false,
    commonActionToolbar = <></>
}: IPageConfig) => {
    const { layoutStore } = useStore();
    const [currentLocation, setCurrentLocation] = React.useState<string>('');
    const [currentPosition, setCurrentPosition] = React.useState<string>(
        panelConfig[0].value
    );
    const [isCommentOpen, setIsCommentOpen] = React.useState<boolean>(
        panelConfig[0].commentConfig?.startClosed ? false : true
    );

    const ID = 'MENU_ID';
    const location = useLocation();
    const isNew = location.pathname.includes('new');
    const firstPanelRef = React.useRef<HTMLDivElement>(null);
    const lastPanelRef = React.useRef<HTMLDivElement>(null);

    // useEffect is used to perform side effects in functional components.
    // Here, it's used to register scroll events and update scrollSpy when the component mounts.
    useEffect(() => {
        setCurrentLocation(location.pathname);
        // Registering the 'begin' event and logging it to the console when triggered.
        Events.scrollEvent.register('begin', (to, element) => {});

        // Registering the 'end' event and logging it to the console when triggered.
        Events.scrollEvent.register('end', (to, element) => {});

        // Updating scrollSpy when the component mounts.
        scrollSpy.update();

        // Returning a cleanup function to remove the registered events when the component unmounts.
        return () => {
            Events.scrollEvent.remove('begin');
            Events.scrollEvent.remove('end');
        };
    }, [location.pathname]);

    const handleNavClick = (position: string) => {
        setCurrentPosition(position);
    };

    const lastPanel = panelConfig[panelConfig.length - 1];

    const scrollToBottom = () => {
        handleNavClick(lastPanel.value);
        lastPanelRef.current?.scrollIntoView({ behavior: 'smooth' });
    };

    useKeyPress(
        () => {
            handleNavClick(panelConfig[0].value);
            firstPanelRef.current?.scrollIntoView({ behavior: 'smooth' });
        },
        [KeyboardKey.home],
        true
    );

    useKeyPress(
        () => {
            scrollToBottom();
        },
        [KeyboardKey.end],
        true
    );

    return (
        <>
            <div
                style={{
                    position: 'absolute',
                    left: `${layoutStore.contentDimensions.width + 80}px`,
                    top: `${layoutStore.titleHeaderDimensions.height + 8}px`,
                    width: '260px',
                    maxWidth: '160px'
                }}
            >
                <MenuGroupHeader>On this page</MenuGroupHeader>
                <NaveScrollList
                    currentPosition={currentPosition}
                    onClick={handleNavClick}
                    scrollContainerId={ID}
                    menuItems={panelConfig}
                    scrollOffset={layoutStore.scrollToOffset}
                />
            </div>
            {isLoading || currentLocation !== location.pathname ? (
                <>
                    <PageWithPanelScrollLoader panelConfig={panelConfig} />
                </>
            ) : formConfig?.defaultValues ? (
                <>
                    <Form.Context<yup.InferType<typeof formConfig.validation>>
                        defaultValues={formConfig?.defaultValues}
                        validation={formConfig?.validation}
                        broadcastChannel={broadcastChannel}
                        isView={isView}
                    >
                        <Form.InputContainer>
                            {panelConfig.map((item, index) => {
                                if (item.panelType === 'notes') {
                                    {
                                        index === 0 && (
                                            <div ref={firstPanelRef}></div>
                                        );
                                    }
                                    {
                                        panelConfig.length - 1 === index && (
                                            <div ref={lastPanelRef}></div>
                                        );
                                    }

                                    return (
                                        <>
                                            {index === 0 && (
                                                <div ref={firstPanelRef}></div>
                                            )}
                                            {panelConfig.length - 1 ===
                                                index && (
                                                <div ref={lastPanelRef} />
                                            )}
                                            <NotesPanel
                                                key={`${index}${item.value}`}
                                                name={item.value}
                                                title={
                                                    item.panelTitle ??
                                                    item.label
                                                }
                                                positionCallBack={
                                                    handleNavClick
                                                }
                                                action={item.action ?? <></>}
                                            >
                                                {item.content}
                                            </NotesPanel>
                                        </>
                                    );
                                }

                                return (
                                    <>
                                        {index === 0 && (
                                            <div ref={firstPanelRef}></div>
                                        )}
                                        {panelConfig.length - 1 === index && (
                                            <div ref={lastPanelRef} />
                                        )}
                                        <CasePanel
                                            key={`${index}${item.value}`}
                                            name={item.value}
                                            title={
                                                item.panelTitle ?? item.label
                                            }
                                            isFormPanel={
                                                item.panelType === 'form'
                                            }
                                            isCommentPanel={
                                                item.commentConfig
                                                    ? true
                                                    : false
                                            }
                                            positionCallBack={handleNavClick}
                                            action={
                                                <Toolbar>
                                                    {index === 0 &&
                                                        commonActionToolbar}
                                                    {item.action ? (
                                                        item.action
                                                    ) : (
                                                        <></>
                                                    )}
                                                </Toolbar>
                                            }
                                        >
                                            {item.commentConfig && canEdit ? (
                                                <>
                                                    <CommentPanel
                                                        isOpen={isCommentOpen}
                                                        setOpen={
                                                            setIsCommentOpen
                                                        }
                                                        commentConfig={
                                                            item.commentConfig
                                                        }
                                                    >
                                                        {item.content}
                                                    </CommentPanel>
                                                </>
                                            ) : (
                                                <>{item.content}</>
                                            )}
                                        </CasePanel>
                                    </>
                                );
                            })}
                        </Form.InputContainer>
                        <Form.ButtonContainer>
                            <Form.SaveButton
                                onSubmit={formConfig.onSubmit}
                                isLoading={isSaving}
                            />
                            <Form.ResetButton />
                        </Form.ButtonContainer>
                    </Form.Context>
                    <div
                        style={{
                            minHeight: `${layoutStore.windowDimensions.height - 200}px`
                        }}
                    >
                        {/** Spacer to allow scroll  */}
                    </div>
                </>
            ) : (
                <></>
            )}
            <ScrollPaddingSpacer />
        </>
    );
};
export default observer(PageWithPanelScroll);
