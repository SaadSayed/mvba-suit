import Debug from 'debug';
import { observer } from 'mobx-react-lite';
import React, { useEffect } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import CommonToolbar from './common/CommonToolbar';
import { cardPanelStyles } from '../CasePanel/CardPanel';
import {
    Card,
    CardHeader,
    makeStyles,
    mergeClasses,
    Subtitle2,
    tokens,
    Toolbar
} from '@fluentui/react-components';
import Form from '../Form';
import * as yup from 'yup';
import { useWhatChanged } from '@simbathesailor/use-what-changed';
import { useStore } from '../../app/stores/store';
import { DeleteAPI } from '../../app/stores/abstractStores/interfaces';
import { secondIdErrorHandler } from './common/secondIdErrorHandler';
import PageWithPanelScroll, {
    ICommentConfig,
    IPanelConfig
} from '../layout/SideNav/PageWithPanelScroll';
import { isReactNode } from '../../app/utilities/types/isReactNode';
import CommentPanel from '../layout/Comment/CommentPanel';
import ScrollPaddingSpacer from '../layout/SideNav/ScrollPaddingSpacer';
import { ICommonPageConfig } from './types';


const useEditStyles = makeStyles({
    card: {
        backgroundColor: tokens.colorNeutralBackground2
    }
});

export const FormPage = observer(
    <T extends { id: string }, U extends {}>(
        config: ICommonPageConfig<T, U>
    ) => {
        const log = Debug(`pages:${config.itemName}:FormPage`);
        const { id, id2, id3 } = useParams();
        const { layoutStore, commentStore } = useStore();

        const [item, setItem] = React.useState<T | undefined>(undefined);
        const [isSaving, setIsSaving] = React.useState<boolean>(false);
        const [isLoading, setIsLoading] = React.useState<boolean>(false);
        const [formDefaultValues, setFormDefaultValues] = React.useState<
            U | undefined
        >(undefined);
        const styles = cardPanelStyles();
        const navigate = useNavigate();
        const location = useLocation();

        const useSecondId = config.routing?.useSecondId ?? false;
        const useThirdId = config.routing?.useThirdId ?? false;
        const deps = [id, id2, id3, config.form?.loading];
        const itemId = useThirdId ? id3 : useSecondId ? id2 : id;
        const listId = useThirdId ? id2 : useSecondId ? id : undefined;

        useWhatChanged(deps);
        useEffect(() => {
            log('useEffect itemId: ', itemId);
            setFormDefaultValues(undefined);
            setItem(undefined);
            if (listId && config.routing?.setListId) {
                config.routing.setListId(listId);
            }

            if (itemId) {
                // Validate second/third id configuration
                try {
                    secondIdErrorHandler({
                        useSecondId,
                        useThirdId
                    } as any);
                } catch (e) {
                    // non-fatal; continue
                }

                const fetchItem = async () => {
                    setIsLoading(true);
                    const [response] = await Promise.all([
                        config.data.getItem(itemId),
                        commentStore.loadComments(id as string)
                    ]);
                    setIsLoading(false);
                    if (response) {
                        setItem(response);
                        const defaults = config.form.defaults(response);
                        setFormDefaultValues(defaults);
                    }
                };
                fetchItem();
            } else {
                // Create page defaults
                setItem(undefined);
                const defaults = config.form.defaults(undefined);
                setFormDefaultValues(defaults);
                config.view.setView(false);
            }
            // eslint-disable-next-line react-hooks/exhaustive-deps
        }, deps);

        const handleSubmit = async (data: U) => {
            if (item && itemId) {
                setIsSaving(true);
                const updated = await config.data.update(data, itemId);
                setIsSaving(false);
                if (config.routing?.onUpdateRoute) {
                    navigate(config.routing.onUpdateRoute);
                }
            } else {
                setIsSaving(true);
                const created = await config.data.create(data);
                setIsSaving(false);
                if (created && created.id) {
                    if (config.routing?.onCreateRoute) {
                        navigate(config.routing.onCreateRoute);
                    } else {
                        const newURL = location.pathname.replace(/\/new$/, '');
                        navigate(`${newURL}/${created.id}`);
                    }
                }
            }
        };

        const validation = config.form.validation ?? yup.object({});
        const broadcastChannel = config.routing?.broadcastChannel;
        const isCommentOpenDefault = config.form.comment?.startClosed
            ? false
            : true;
        const [isCommentOpen, setIsCommentOpen] =
            React.useState<boolean>(isCommentOpenDefault);
        const editClass = mergeClasses(styles.card, useEditStyles().card);

        const renderToolbar = (
            <CommonToolbar
                id={itemId || ''}
                item={item}
                name={config.itemName}
                isView={config.view.isView}
                editPermission={config.view.canEdit}
                toggleView={config.view.toggleView}
                onClickDownLoad={config.data.downloadPrintLabels}
                isDownloadingLabels={config.toolbar?.isDownloadingLabels}
                onClickDelete={config.data.delete}
                disable={
                    config.data.canDelete && item
                        ? !config.data.canDelete(item)
                        : false
                }
                deleteTooltip={
                    config.data.deleteTooltip && item
                        ? config.data.deleteTooltip(item)
                        : undefined
                }
                routeOnDelete={config.routing?.onDeleteRoute}
                actionToolbar={config.toolbar?.actionToolbar}
            />
        );

        if (isReactNode(config.form.main)) {
            return (
                <div>
                    <Card
                        className={
                            config.view.isView() ? styles.card : editClass
                        }
                        style={{ width: layoutStore.fullCarddWidth }}
                    >
                        <Form.Context<U>
                            validation={validation}
                            defaultValues={formDefaultValues}
                            isView={config.view.isView()}
                            broadcastChannel={broadcastChannel}
                            isLoading={isLoading}
                        >
                            <Form.InputContainer>
                                <CardHeader
                                    header={
                                        <Subtitle2>
                                            {config.form.panelTitle}
                                        </Subtitle2>
                                    }
                                    action={<Toolbar>{renderToolbar}</Toolbar>}
                                />
                                {config.form.main}
                                {config.form.comment?.isFullPage &&
                                    config.view.canEdit && (
                                        <CommentPanel
                                            isOpen={isCommentOpen}
                                            setOpen={setIsCommentOpen}
                                            commentConfig={config.form.comment}
                                        />
                                    )}
                                {config.form.secondary && (
                                    <>{config.form.secondary}</>
                                )}
                            </Form.InputContainer>
                            <Form.ButtonContainer>
                                <Form.SaveButton
                                    onSubmit={handleSubmit}
                                    isLoading={isSaving}
                                />
                                <Form.ResetButton />
                            </Form.ButtonContainer>
                        </Form.Context>
                        {config.form.nonFormContent && (
                            <>{config.form.nonFormContent}</>
                        )}
                    </Card>
                    <ScrollPaddingSpacer />
                </div>
            );
        } else {
            const panelConfig = {
                defaultValues: formDefaultValues,
                validation,
                onSubmit: handleSubmit
            };
            return (
                <PageWithPanelScroll
                    commonActionToolbar={renderToolbar}
                    panelConfig={config.form.main as IPanelConfig[]}
                    broadcastChannel={broadcastChannel}
                    formConfig={panelConfig}
                    itemTitle={config.itemName}
                    isView={config.view.isView()}
                    canEdit={config.view.canEdit}
                    isSaving={isSaving}
                    isLoading={isLoading}
                />
            );
        }
    }
);

export default FormPage;
