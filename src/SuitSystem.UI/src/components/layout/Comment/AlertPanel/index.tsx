import { observer } from 'mobx-react-lite';
import { useStore } from '../../../../app/stores/store';
import { ICommentConfig } from '../../SideNav/PageWithPanelScroll';
import { useLocation } from 'react-router-dom';
import { Skeleton } from '@fluentui/react-components';
import PrintCommentsAndAlerts from './PrintCommentsAndAlerts';

interface IAlertPanelProps {
  commentConfig?: ICommentConfig;
  maxComments?: number;
}

const AlertPanel = observer(({ commentConfig, maxComments = 3 }: IAlertPanelProps) => {
  const { commentStore } = useStore();
  const location = useLocation();
  const path = commentConfig?.path || location.pathname;
  const isNewPath = path.includes('new');

  if (commentStore.isLoading) return <Skeleton />;
  if (isNewPath) return null;

  const alerts = commentStore.getAlertListByPath(path);
  const comments = commentStore.getCommentListByPath(path);

  if (alerts.length === 0 && comments.length === 0) return null;

  return (
    <PrintCommentsAndAlerts
      noTextFormatting={commentConfig?.noTextFormatting}
      comments={comments}
      alerts={alerts}
      maxComments={maxComments}
    />
  );
});

export default AlertPanel;
