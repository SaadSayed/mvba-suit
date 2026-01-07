import { observer } from 'mobx-react-lite';
import { useStore } from '../../../app/stores/store';
import { Subtitle2 } from '@fluentui/react-text';
import { useTitleStyles } from '.';
import { Skeleton, SkeletonItem } from '@fluentui/react-components';

const isValid = (value: string | undefined) =>
    value !== undefined && value.length > 0;

export interface ITitleSubtitleTextProps {
    subtitle?: string;
    hasActions?: boolean;
    isLoading?: boolean;   
}

const SubtitleText = (props: ITitleSubtitleTextProps) => {
    const styles = useTitleStyles();
    const hasSubtitle = isValid(props.subtitle) || props.hasActions;

 if (props.isLoading) {
        return (
           <Subtitle2>{":"}</Subtitle2>
        );
    } else  if (!hasSubtitle) {
        return <></>;
    } 

    return (
        <>
            <Subtitle2 className={styles.subtitle}>{props.subtitle}</Subtitle2>
        </>
    );
};
export default SubtitleText;
