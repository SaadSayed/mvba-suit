type ActionColumnsProps = {
    left: React.ReactNode;
    right: React.ReactNode;
};

export const ActionColumns = ({ left, right }: ActionColumnsProps) => {
    return (
        <div style={{ display: 'flex', justifyContent: 'space-between' }}>
            <div style={{ float: 'left', paddingTop: '10px' }}>{left}</div>
            <div>{right}</div>
        </div>
    );
};
