import { Text, tokens } from '@fluentui/react-components';
import { ICaseAlert } from '../../pages/Bankruptcy/CaseDetails/interfaces';

export const DisplayCaseAlert = ({ caseAlert }: { caseAlert?: ICaseAlert }) => {
    if (!caseAlert) return <></>;
    return (
        <Text
            style={{
                color:
                    caseAlert.messageType === 'danger'
                        ? tokens.colorStatusDangerForeground1
                        : tokens.colorNeutralForeground1,
                lineHeight: '28px'
            }}
        >
            {caseAlert.message}
        </Text>
    );
};
