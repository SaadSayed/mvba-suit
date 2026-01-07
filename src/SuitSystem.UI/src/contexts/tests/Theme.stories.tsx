import { makeStyles, tokens } from '@fluentui/react-components';
import { StoryObj } from '@storybook/react-vite';

const styles = makeStyles({
    brand: {
        color: '#fff',
        textAlign: 'center',
        verticalAlign: 'middle',
        height: '50px',
        backgroundColor: tokens.colorBrandBackground
    },
    success: {
        color: '#fff',
        textAlign: 'center',
        verticalAlign: 'middle',
        height: '50px',
        backgroundColor: tokens.colorStatusSuccessForegroundInverted
    },
    warning: {
        color: '#fff',
        textAlign: 'center',
        verticalAlign: 'middle',
        height: '50px',
        backgroundColor: tokens.colorStatusWarningBackground3
    },
    error: {
        color: '#fff',
        textAlign: 'center',
        verticalAlign: 'middle',
        height: '50px',
        // This is the red used by Fluent form error.
        backgroundColor: '#be302f'
    }
});

const Template = () => {
    const className = styles();
    return (
        <>
            <div className={className.brand}>Brand #346897</div>
            <div style={{ height: '50px' }} />
            <div className={className.success}>Success #54b054</div>
            <div style={{ height: '50px' }} />
            <div className={className.warning}>Warning #f7640b</div>
            <div style={{ height: '50px' }} />
            <div className={className.error}>Danger #be302f</div>
        </>
    );
};

const meta = {
    title: 'Components/AppTheme',
    component: Template
};
export default meta;
type Story = StoryObj<typeof Template>;

export const Default: Story = {};
