import {
    Title1,
    Body1,
    Body1Strong,
    Body1Stronger,
    Title2,
    Title3
} from '@fluentui/react-components';
import ReactMarkdown from 'react-markdown';

export interface IMarkdownProps {
    content: string;
}
import type { Components } from 'react-markdown';

const Markdown = (props: IMarkdownProps) => {
    const components: Components = {
        h1: ({ node, ...props }) => <Title1 {...props} />,
        h2: ({ node, ...props }) => <Title2 {...props} />,
        h3: ({ node, ...props }) => <Title3 {...props} />,
        p: ({ node, ...props }) => <Body1 {...props} />,
        b: ({ node, ...props }) => <Body1Strong {...props} />,
        strong: ({ node, ...props }) => <Body1Stronger {...props} />
    };

    return (
        <ReactMarkdown components={components}>{props.content}</ReactMarkdown>
    );
};
export default Markdown;
