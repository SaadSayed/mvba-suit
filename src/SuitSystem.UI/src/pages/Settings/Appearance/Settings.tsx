import React from 'react';
import { ThemeContext } from '../../../contexts/themeContext';
import {
    Button,
    Card,
    Subtitle1,
    Toolbar,
    ToolbarButton,
    ToolbarDivider
} from '@fluentui/react-components';
import {
    AlignEndHorizontalRegular,
    AlignEndVerticalRegular,
    CircleRegular,
    ColumnArrowRightRegular,
    DarkThemeRegular,
    FontDecreaseRegular,
    FontIncreaseRegular,
    RowTripleRegular,
    TextFontSizeRegular
} from '@fluentui/react-icons';
import { cardPanelStyles } from '../../../components/CasePanel/CardPanel';
import DoubleColumn from '../../../components/layout/DoubleColumn';
import Form from '../../../components/Form';
import * as yup from 'yup';
import {
    userGridViewStorage,
    userMultiselectStorage
} from '../../../app/stores/storage/storage';
import {
    IUserGridView,
    IUserMultiselect
} from '../../../app/stores/interfaces';
import { GridIcon, ListIcon } from '../../../components/icons';
import { MockTable } from './MockTable';
import { MockCard } from './MockCard';
import { PageSize } from './PageSize';
import { useStore } from '../../../app/stores/store';
import { observer } from 'mobx-react-lite';
import { MockMultiselect } from './MockMultiselect';
import { useUserSettingsStore } from '../../../app/stores/userSettings/store';
import { TeacheringPopoverIds } from '../../../app/stores/userSettings/constants';
import TeachingPopover from '../../../components/TeachingPopover';

const Settings = () => {
    const { layoutStore, userStore } = useStore();
    const { teachingStore } = useUserSettingsStore();
    const {
        toggleTheme,
        dark,
        verticalFormAlignment,
        toggleFormAlgignment,
        fontSize,
        changeFontSize
    } = React.useContext(ThemeContext);

    const styles = cardPanelStyles();
    const userGridView = userGridViewStorage.get();
    const userMultiselect = userMultiselectStorage.get();
    const [gridView, setGridView] = React.useState<IUserGridView>(userGridView);
    const [multiselect, setMultiselect] =
        React.useState<IUserMultiselect>(userMultiselect);

    const setView = (view: IUserGridView) => {
        userGridViewStorage.set(view);
        window.dispatchEvent(new Event('gridView'));
        setGridView(view);
    };

    const setFormMultiselect = (selection: any) => {
        userMultiselectStorage.set(selection);
        window.dispatchEvent(new Event('multiselect'));
        setMultiselect(selection);
    };

    const PADDING = 16;
    const width = layoutStore.fullCarddWidth;

    return (
        <>
            <Card className={styles.card} style={{ width }}>
                <Subtitle1>Theme</Subtitle1>
                <Toolbar>
                    <ToolbarButton
                        icon={<CircleRegular />}
                        onClick={toggleTheme}
                        appearance={!dark ? 'primary' : 'subtle'}
                    />
                    <ToolbarDivider />
                    Light Mode
                </Toolbar>
                <Toolbar>
                    <ToolbarButton
                        icon={<DarkThemeRegular />}
                        onClick={toggleTheme}
                        appearance={dark ? 'primary' : 'subtle'}
                    />
                    <ToolbarDivider />
                    Dark Mode
                </Toolbar>
            </Card>
            <Card className={styles.card} style={{ width }}>
                <Subtitle1>Font Size</Subtitle1>

                <Toolbar>
                    <TeachingPopover
                        popoverId={TeacheringPopoverIds.TextSizeOptions}
                        title="Text Size Options"
                        body={
                            <>
                             Select your preferred text size: Small, Medium, or Large.
                            </>
                        }
                    >
                        <ToolbarButton
                            icon={<FontDecreaseRegular />}
                            onClick={() => changeFontSize('small')}
                            appearance={
                                fontSize === 'small' ? 'primary' : 'subtle'
                            }
                        />
                    </TeachingPopover>
                    <ToolbarDivider />
                    <span style={{ fontSize: '14px' }}>Small</span>
                </Toolbar>
                <Toolbar>
                    <ToolbarButton
                        icon={<TextFontSizeRegular />}
                        onClick={() => changeFontSize('medium')}
                        appearance={
                            fontSize === 'medium' ? 'primary' : 'subtle'
                        }
                    />
                    <ToolbarDivider />
                    <span style={{ fontSize: '16px' }}>Medium</span>
                </Toolbar>
                <Toolbar>
                    <ToolbarButton
                        icon={<FontIncreaseRegular />}
                        onClick={() => changeFontSize('large')}
                        appearance={fontSize === 'large' ? 'primary' : 'subtle'}
                    />

                    <ToolbarDivider />
                    <span style={{ fontSize: '18px' }}>Large</span>
                </Toolbar>
            </Card>
            <Card className={styles.card} style={{ width }}>
                <Subtitle1>Form Alignment</Subtitle1>
                <DoubleColumn
                    shrinkLeft
                    left={
                        <>
                            <Toolbar>
                                <ToolbarButton
                                    icon={<AlignEndVerticalRegular />}
                                    appearance={
                                        verticalFormAlignment
                                            ? 'primary'
                                            : 'subtle'
                                    }
                                    onClick={toggleFormAlgignment}
                                />
                                <ToolbarDivider />
                                Vertical
                            </Toolbar>
                            <Toolbar>
                                <ToolbarButton
                                    icon={<AlignEndHorizontalRegular />}
                                    appearance={
                                        !verticalFormAlignment
                                            ? 'primary'
                                            : 'subtle'
                                    }
                                    onClick={toggleFormAlgignment}
                                />
                                <ToolbarDivider />
                                Horizontal
                            </Toolbar>
                        </>
                    }
                    right={
                        <>
                            <Form.Context
                                defaultValues={{
                                    Name: '',
                                    Email: ''
                                }}
                                validation={yup.object({
                                    Name: yup.string().required(),
                                    Email: yup.string().email().required()
                                })}
                            >
                                <Form.InputContainer>
                                    <Form.Input name="Name" label="Name" />
                                    <Form.Input
                                        name="Email"
                                        label="Email or Phone Number"
                                    />
                                </Form.InputContainer>
                            </Form.Context>
                        </>
                    }
                />
            </Card>
            <Card className={styles.card} style={{ width }}>
                <Subtitle1>Multiselect</Subtitle1>
                <DoubleColumn
                    shrinkLeft
                    left={
                        <>
                            <Toolbar>
                                <ToolbarButton
                                    data-testid="table-view-button"
                                    icon={<ColumnArrowRightRegular />}
                                    appearance={
                                        userMultiselect ===
                                        'left-right-selector'
                                            ? 'primary'
                                            : 'subtle'
                                    }
                                    onClick={() =>
                                        setFormMultiselect(
                                            'left-right-selector'
                                        )
                                    }
                                />
                                <ToolbarDivider />
                                Left-Right Selector
                            </Toolbar>
                            <Toolbar>
                                <ToolbarButton
                                    data-testid="table-view-button"
                                    icon={<RowTripleRegular />}
                                    appearance={
                                        userMultiselect === 'dropdown'
                                            ? 'primary'
                                            : 'subtle'
                                    }
                                    onClick={() =>
                                        setFormMultiselect('dropdown')
                                    }
                                />
                                <ToolbarDivider />
                                Dropdown
                            </Toolbar>
                        </>
                    }
                    right={<MockMultiselect />}
                />
                The Left-Right-Selector does not support touch screens.
            </Card>
            <Card className={styles.card} style={{ width }}>
                <Subtitle1>List View</Subtitle1>
                <DoubleColumn
                    shrinkLeft
                    left={
                        <>
                            <Toolbar>
                                <ToolbarButton
                                    onClick={() => setView('tableView')}
                                    data-testid="table-view-button"
                                    icon={<ListIcon />}
                                    appearance={
                                        userGridView === 'tableView'
                                            ? 'primary'
                                            : 'subtle'
                                    }
                                />
                                <ToolbarDivider />
                                Table View
                            </Toolbar>
                            <Toolbar>
                                <ToolbarButton
                                    onClick={() => setView('cardView')}
                                    data-testid="table-view-button"
                                    icon={<GridIcon />}
                                    appearance={
                                        userGridView === 'tableView'
                                            ? 'subtle'
                                            : 'primary'
                                    }
                                />
                                <ToolbarDivider />
                                Card View
                            </Toolbar>
                        </>
                    }
                    right={
                        <>
                            {gridView === 'tableView' ? (
                                <>
                                    <MockTable />
                                </>
                            ) : (
                                <>
                                    <MockCard />
                                </>
                            )}
                        </>
                    }
                />
                Not all lists have a card view.
            </Card>
            <Card className={styles.card} style={{ width }}>
                <Subtitle1>Maximum List Size</Subtitle1>
                <PageSize />
                List size only applies to paginated lists.
            </Card>

            <Card className={styles.card} style={{ width }}>
                <Subtitle1>Reset Learning Popovers</Subtitle1>
                <Button
                    style={{
                        maxWidth: `150px`
                    }}
                    onClick={() => {
                        teachingStore.resetDismissedPopovers();
                    }}
                >
                    Reset Popovers
                </Button>
            </Card>
        </>
    );
};
export default observer(Settings);
