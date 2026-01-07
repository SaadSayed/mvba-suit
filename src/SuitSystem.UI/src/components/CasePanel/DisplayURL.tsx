import { Text, Link } from '@fluentui/react-components';

export const DisplayURL = ({ url, label }: { url?: string, label?: string}) => {
    if (!url) return <></>;
    return (<Text>
        {label ? label + ': ' : ''}<Link target="_blank" href={`${url}`}>{url}</Link><br />
    </Text>)
}