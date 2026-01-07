import { Alert } from '../../../TypeScript/Alert';
import { AlertType } from '../../interfaces/AlertType';
import { toast } from 'react-toastify';
import Debug from 'debug';

const log = Debug('api::alertToast');
const CLOSE = 2000;

export function alertToast(alert: Alert) {
    log('alert: ', alert);
    if (alert.Type === AlertType.Success && alert.Text.length > 0) {
        toast.success(alert.Text, {
            toastId: 'successToast'
        });
    } else if (alert.Type === AlertType.Warning && alert.Text.length > 0) {
        toast.warn(alert.Text, {
            toastId: 'warningToast'
        });
    } else if (alert.Type === AlertType.Danger && alert.Text.length > 0) {
        toast.error(alert.Text, {
            toastId: 'dangerToast'
        });
    }
}
