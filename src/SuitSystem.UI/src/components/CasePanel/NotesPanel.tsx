import React, { useEffect, useRef, useState } from 'react';

import {
    Card,
    CardFooter,
    CardHeader,
    CardPreview,
    Toolbar,
    Subtitle2,
    ToolbarButton,
    shorthands,
    tokens,
    mergeClasses
} from '@fluentui/react-components';
import { makeStyles } from '@fluentui/react-components';
import { Element } from 'react-scroll';
import { useElementDimensions } from '../../hooks/useElementDeimensions';
import { CloseIcon } from '../icons/CloseIcon';
import { TrayItemRemoveIcon } from '../icons/TrayItemRemoveIcon';
import { isWindows } from '../../app/stores/layoutStore';
import { observer } from 'mobx-react-lite';
import { useStore } from '../../app/stores/store';

interface IOwnProps {
    title: string;
    children?: React.ReactNode;
    footer?: React.ReactNode;
    name?: string;
    positionCallBack: (position: string) => void;
    action?: Pick<
        React.DetailedHTMLProps<
            React.HTMLAttributes<HTMLDivElement>,
            HTMLDivElement
        >,
        'key'
    >;
}

const useStyles = makeStyles({
    card: {
        marginLeft: '8px',
        marginTop: '8px',
        ...shorthands.padding('12px'),
        minHeight: '150px', // <-- Necessary to make sure the position call back doesn't happen repeatedly
        height: 'fit-content',
        overflowX: 'hidden'
    },
    stickyCard: {
        position: 'relative',
        top: '-8px',
        backgroundColor: tokens.colorPaletteYellowBackground1 // tokens.colorPaletteGoldBackground2
    },
    title: {},
    hidden: {
        display: 'none'
    },
    spacer: {
        height: '8px'
    },
    sticky: {
        position: 'absolute',
        top: '45px',
        zIndex: '1000'
    },
    stickyBorder: {
        ...shorthands.borderColor(tokens.colorPaletteRedBorderActive),
        ...shorthands.borderStyle('solid'),
        ...shorthands.borderWidth('2px'),
        // marginLeft: '10px',
        ...shorthands.padding('10px'),
        ...shorthands.margin('8px'),
        verticalAlign: 'top'
    },
    notSticky: {
        // width: 'calc(100% - 48px) !important',
        ...shorthands.padding('10px'),
        verticalAlign: 'top'
    }
});
const NotesPanel = ({
    title,
    children,
    footer,
    name = 'undefined',
    positionCallBack,
    action = <></>
}: IOwnProps) => {
    const styles = useStyles();
    const [intersection, setIntersection] = useState(false);
    const { layoutStore } = useStore();
    const [sticky, setSticky] = useState(false);
    const panelRef = useRef<HTMLDivElement>(null);
    const dimensions = useElementDimensions(panelRef);

    const handlePositionChange = () => {
        if (!intersection && dimensions.top <= 150 && dimensions.top > 50) {
            positionCallBack(name);
            setIntersection(true);
        } else {
            setIntersection(false);
        }
    };
    useEffect(() => {
        handlePositionChange();
    }, [dimensions.top]);

    return (
        <>
            <div ref={panelRef} className={sticky ? styles.sticky : ''}>
                <Element name={name}>
                    <Card
                        className={
                            sticky
                                ? mergeClasses(styles.card, styles.stickyCard)
                                : styles.card
                        }
                        style={{
                            width: layoutStore.scrollPanelWidth
                        }}
                    >
                        <div>
                            <CardHeader
                                header={<Subtitle2>{title}</Subtitle2>}
                                action={
                                    <Toolbar>
                                        <>{action}</>
                                        <ToolbarButton
                                            icon={
                                                sticky ? (
                                                    <CloseIcon />
                                                ) : (
                                                    <TrayItemRemoveIcon />
                                                )
                                            }
                                            onClick={() => setSticky(!sticky)}
                                        />
                                    </Toolbar>
                                }
                            />
                        </div>
                        <>
                            <div
                                className={
                                    sticky
                                        ? styles.stickyBorder
                                        : styles.notSticky
                                }
                            >
                                {children}
                            </div>
                        </>
                        <CardFooter>{footer ?? <></>}</CardFooter>
                    </Card>
                </Element>
            </div>
        </>
    );
};
export default observer(NotesPanel);
