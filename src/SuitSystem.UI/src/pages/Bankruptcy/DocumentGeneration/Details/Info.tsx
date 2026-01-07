import { Text } from '@fluentui/react-components';

interface InfoProps {
    items: string[];
}

const Info = (props: InfoProps) => {
    return (
        <>
            <Text weight="semibold">This field is used for</Text>
            <br />
            {props.items.map((item, index) => (
                <>
                    <Text key={index}>{item}</Text>
                    <br />
                </>
            ))}
        </>
    );
};
export default Info;
