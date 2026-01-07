import * as React from 'react';

import {
    TeachingPopover,
    TeachingPopoverBody,
    TeachingPopoverHeader,
    TeachingPopoverTitle,
    TeachingPopoverSurface,
    TeachingPopoverTrigger,
    TeachingPopoverFooter,
    Button
} from '@fluentui/react-components';
import { useUserSettingsStore } from '../../app/stores/userSettings/store';
import { observer } from 'mobx-react-lite';
import { TEACHER_POPOVER_DOMAIN_ID } from '../../app/stores/userSettings/teachingPopoverStore';

export interface ITeachingGuideProps {
    // The content that will trigger the popover
    children: React.ReactElement;

    // popoverId is a unique id for each popover.
    // This gets stored in dismissed popovers list on the TEACHER_POPOVER_DOMAIN_ID setting.
    // The dissmissed popovers list is used to determine whether to show the popover again.
    // The dissmissed popvers list is a Set<string> of popover IDs.
    popoverId: string;

    // The Popover content
    title: string;
    body: React.ReactNode;

    // Optional Learn More action
    onLearnMore?: () => void;
    learnMoreText? : string;
}

const TeachingGuide = ({ children, popoverId, title, body, onLearnMore,
     learnMoreText="Take me there"
     }: ITeachingGuideProps) => {
    const { teachingStore, settingsStore } = useUserSettingsStore();
    const [open, setOpen] = React.useState(false);

    React.useEffect(() => {
        teachingStore.registerSetting(TEACHER_POPOVER_DOMAIN_ID);
        console.log('TeachingGuide useEffect - settings loaded');
        console.log(
            'Should display popover for id',
            popoverId,
            ':',
            teachingStore.shouldDisplayPopover(popoverId)
        );
        if (settingsStore.listUpdated) {
            setOpen(teachingStore.shouldDisplayPopover(popoverId));
        }
    }, [settingsStore.listUpdated]);

    if (!open) {
        return children;
    }

    const handleLearnMore = () => {
        if (onLearnMore) {
            onLearnMore();
        }
        teachingStore.dissmissPopover(popoverId);
        setOpen(false);
    };

    return (
        <>
            <TeachingPopover
                appearance="brand"
                open={open}
                onOpenChange={() => setOpen(false)}
            >
                <TeachingPopoverTrigger>
                    <div>{children}</div>
                </TeachingPopoverTrigger>
                <TeachingPopoverSurface>
                    <TeachingPopoverHeader>Tips</TeachingPopoverHeader>
                    <TeachingPopoverBody mediaLength="medium">
                        <TeachingPopoverTitle>
                            {title}
                        </TeachingPopoverTitle>
                        <div style={{ maxWidth: '300px' }}>{body}</div>
                    </TeachingPopoverBody>
                    <TeachingPopoverFooter
                        primary={
                            <span
                                onClick={() => {
                                    teachingStore.dissmissPopover(
                                        popoverId
                                    );
                                    setOpen(false);
                                }}
                            >
                                Got it
                            </span>
                        }
                        secondary={
                            onLearnMore ? (
                                <span onClick={handleLearnMore}>
                                    {learnMoreText}
                                </span>
                            ) : undefined
                        }
                    ></TeachingPopoverFooter>
                </TeachingPopoverSurface>
            </TeachingPopover>
        </>
    );
};
export default observer(TeachingGuide);
