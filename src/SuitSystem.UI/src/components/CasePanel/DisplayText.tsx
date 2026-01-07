import {
    Body1,
    Body1Strong,
    makeStyles,
    Text
} from '@fluentui/react-components';
import { ReactNode } from 'react';
import PageLink, { pageLinkStyles } from '../layout/SideNav/Menu/PageLink';
import { Loader } from '../layout/SideNav/loaders/Loader';
import DisplayLoader from './DisplayLoader';
import { text } from 'stream/consumers';

export interface IDisplayTextProps {
    text?: string | ReactNode;
    label?: string;
    showBlank?: boolean;
    boldLabel?: boolean;
    bold?: boolean;
    className?: string;
    to?: string;
    href?: string;
    // Loading
    isLoading?: boolean;
    isForm?: boolean; // Needed to set line height differently for form fields
}

export const useDisplayTextStyles = makeStyles({
    text: {
     //   lineHeight: '28px',
        whiteSpace: 'pre-wrap',
    },
    subtitle: {
     //   lineHeight: '24px',
        fontSize: '14px'
    },
    label: {
        paddingLeft: '0px',
        marginLeft: '0px'
    },
    form: {
        lineHeight: '28px',
         whiteSpace: 'pre-wrap',
    }
});

const FormatText = ({
    label,
    boldLabel = false,
    text,
    bold = false,
    isForm = false
}: IDisplayTextProps) => {
    const styles = useDisplayTextStyles();
    return (
        <>
            {label && boldLabel ? <Body1Strong>{`${label} `}</Body1Strong> : ''}
            {label && !boldLabel ? <Body1>{`${label} `}</Body1> : ''}

            {bold ? <Body1Strong>{text}</Body1Strong> : <>{text}</>}
            <br />
        </>
    );
};

export const DisplayText = (props: IDisplayTextProps) => {
    const styles = useDisplayTextStyles();
    const linkStyles = pageLinkStyles();
    const textStyles = props.isForm ? styles.form : styles.text;
    if (props.isLoading) {
       return <DisplayLoader />
    }

    else if (!props.text && !props.showBlank) return <></>;

    else if (props.to) {
        return (
            <Text className={props.className ?? textStyles}>
                <PageLink to={props.to}>
                    <Body1Strong>
                        {props.label} {props.text}
                    </Body1Strong>
                </PageLink>
                <br />
            </Text>
        );
    } else if (props.href) {
        return (
            <Text className={props.className ?? textStyles}>
                <Body1Strong>{props.label} </Body1Strong>
                <a className={linkStyles.link} href={props.href}>
                    {props.text}
                </a>
                <br />
            </Text>
        );
    }
    return (
        <Text className={props.className ?? textStyles}>
            <FormatText {...props} />
        </Text>
    );
};
