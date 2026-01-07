import { StoryObj } from '@storybook/react/*';
import { BankruptcyCaseEventType } from '../../interface';
import EventCategoryIcon from '../EventCategoryIcon';
import { IListOption } from '../../../../../app/interfaces/IListOption';

const DisplayIcon = ({
    eventCategory
}: {
    eventCategory: IListOption<BankruptcyCaseEventType>;
}) => {
    return (
        <div
            style={{
                width: '80px',
                height: '80px',
                fontSize: '24px',
                display: 'flex',
                flexDirection: 'column',
                alignItems: 'center',
                justifyContent: 'center'
            }}
        >
            <EventCategoryIcon eventCategory={eventCategory} />
            <span style={{ fontSize: '12px' }}> {eventCategory.label} </span>
        </div>
    );
};

const IconStory = () => {
    return (
        <div style={{ padding: '20px' }}>
            {Object.values(BankruptcyCaseEventType).map((value) => (
                <DisplayIcon
                    key={value}
                    eventCategory={{
                        label: value,
                        value: value as BankruptcyCaseEventType
                    }}
                />
            ))}
        </div>
    );
};

const meta = {
    title: 'Pages/Bankruptcy/CaseHistory/List/EventCategoryIcon',
    component: IconStory
};

export default meta;
type Story = StoryObj<typeof IconStory>;

export const Primary: Story = {
    args: {}
};
