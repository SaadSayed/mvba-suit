import {
    createTableColumn,
    TableColumnDefinition
} from '@fluentui/react-components';
import { Meta, StoryObj } from '@storybook/react-vite';
import NumberCell from '../Components/NumberCell';
import MoneyCell from '../Components/MoneyCell';
import { DataGrid } from '..';

interface ItemsProps {
    number: string;
    text: string;
    id: string;
}

const Template = (args: { items: ItemsProps[] }) => {
    const columns: TableColumnDefinition<ItemsProps>[] = [
        createTableColumn<ItemsProps>({
            columnId: 'Money',

            renderHeaderCell: () => {
                return 'Money';
            },
            renderCell: (item) => {
                return <MoneyCell value={item.number} />;
            }
        }),
        createTableColumn<ItemsProps>({
            columnId: 'Text',

            renderHeaderCell: () => {
                return 'Text';
            },
            renderCell: (item) => {
                return <>{item.text}</>;
            }
        }),
        createTableColumn<ItemsProps>({
            columnId: 'Number',

            renderHeaderCell: () => {
                return 'Number';
            },
            renderCell: (item) => {
                return <NumberCell value={item.number} />;
            }
        }),
        createTableColumn<ItemsProps>({
            columnId: 'spacer',

            renderHeaderCell: () => {
                return '';
            },
            renderCell: (item) => {
                return <></>;
            }
        })
    ];

    const columnSizingOptions = {
        Money: {
            minWidth: 100,
            idealWidth: 100,
            maxWidth: 200
        },
        Text: {},
        Number: {
            idealWidth: 100,
            maxWidth: 200
        }
    };
    return (
        <>
            <DataGrid<ItemsProps>
                items={args.items}
                columns={columns}
                columnSizingOptions={columnSizingOptions}
            />
            
        </>
    );
};

type Story = StoryObj<typeof Template>;
const meta: Meta<typeof Template> = {
    title: 'components/DataGrid/Numeric',
    component: Template
};
export default meta;

export const TestString: Story = {
    args: {
        items: [
            {
                number: '123456',
                text: 'Hello World',
                id: '1'
            },
            {
                number: '12',
                text: 'Hello World',
                id: '2'
            },
            {
                number: '5123',
                text: 'Hello World',
                id: '3'
            }
        ]
    }
};
