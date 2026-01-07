import axios from 'axios';
import Debug from 'debug';
import { AlertType } from '../../interfaces/AlertType';
import { alertToast } from './alertToast';
import { load, update, upload } from './api';
import { storage } from '../../stores/storage/storage';
import { Alert } from '../../../TypeScript/Alert';
import { setBadAPIUrl, setLastGoodUrl } from './utils';
import { forEach } from 'lodash';
import { IAsyncNotification } from '../../stores/storage/AsynNotifications/interface';
import { createId } from '../../stores/storage/generateId';
import { asyncNotificationStorage } from '../../stores/storage/AsynNotifications/notificationStorage';
import { NOTIFICATION_STORE_NAME } from '../../stores/notificationStore';
const log = Debug('api::setupResponseInterceptor');

const setErrorMessage = (error: string, title: string) => {
    return {
        message: error,
        title
    };
};

interface IOptions {
    state?: {
        message: string;
        title: string;
    };
    realtive?: string;
    replace?: boolean;
    preventScroll?: boolean;
}

interface IAxiosInterceptor {
    navigate: (path: string, options?: IOptions) => void;
}
interface IResponseInterceptor extends IAxiosInterceptor {
    api: typeof axios;
}

function getInterceptResponse({ navigate }: IAxiosInterceptor) {
    return executeResponseInterceptor({ api: load as typeof axios, navigate });
}

function updateInterceptResponse({ navigate }: IAxiosInterceptor) {
    return executeResponseInterceptor({
        api: update as typeof axios,
        navigate
    });
}

function uploadInterceptResponse({ navigate }: IAxiosInterceptor) {
    return executeResponseInterceptor({
        api: upload as typeof axios,
        navigate
    });
}

function downloadInterceptResponse({ navigate }: IAxiosInterceptor) {
    return executeResponseInterceptor({
        api: upload as typeof axios,
        navigate
    });
}

const mode = import.meta.env.MODE;
const isDev = import.meta.env.DEV;

function createNotification(alert: Alert): IAsyncNotification {
    return {
        id: createId(),
        text: alert.Text,
        type: alert.Type, // <-- Assuming alert has a Type property
        isRead: false,
        date: new Date().toISOString()
    };
}

function handle200Response(
    response: any,
    navigate: (path: string, options?: IOptions) => void,
    alert: Alert | undefined,
    url: string | undefined
) {
    // Check for AsyncNotifications
    if (response.data?.AsyncNotifications) {
        const notifications = response.data.AsyncNotifications as Alert[];
        forEach(notifications, (notification) => {
            const asyncNotification = createNotification(notification);
            asyncNotificationStorage.set(asyncNotification);
        });
        new BroadcastChannel(NOTIFICATION_STORE_NAME).postMessage({
            message: 'create'
        });
    }
    if (alert?.Type === AlertType.Danger) {
        alertToast({
            Type: AlertType.Danger,
            Text: alert.Text
        } as Alert);
        return Promise.reject(
            'The API did not return a success response with a 200 status code'
        );
    } else if (
        alert?.Type === AlertType.Success ||
        alert?.Type === AlertType.Warning
    ) {
        if (alert?.Text) {
            alertToast(alert);
        }

        return response;
    } else {
        console.error(
            'The API did not return a success response',
            response.headers.url
        );
        console.error('response: ', response);
        if (url) {
            setBadAPIUrl(url);
        }
    }
}

function executeResponseInterceptor({ api, navigate }: IResponseInterceptor) {
    api.interceptors.response.use(
        (response) => {
            // 200 Repsones go here
            if (!window.location.pathname.includes('error')) {
                setLastGoodUrl(window.location.pathname);
            }

            const url = response.config?.url;

            if (response.status === 200) {
                // We have two different repsonse alert shapes.
                const alertObj = response.data?.Alert as Alert | undefined;
                const noAlertObj = response.data as Alert | undefined;
                if (alertObj) {
                    const alert = alertObj;
                    return handle200Response(response, navigate, alert, url);
                } else {
                    const alert = noAlertObj;
                    return handle200Response(response, navigate, alert, url);
                }
            }
        },
        (error) => {
            log('error: ', error);
            console.error('errror status: ', error.status);
            console.error('error alert: ', error?.response?.data?.Alert?.Text);
            alertToast(error.response?.data?.Alert as Alert);
            const errorUrl = '/error';
            if (error.status === 304) {
                navigate(errorUrl, {
                    state: setErrorMessage(
                        error.response?.data?.Alert?.Text,
                        '304 Not Modified'
                    )
                });

                return Promise.reject(error);
            } else if (error.status === 400) {
                navigate(errorUrl, {
                    state: setErrorMessage(
                        error.response?.data?.Alert?.Text,
                        '400 Bad Request'
                    )
                });

                return Promise.reject(error);
            } else if (error.status === 401) {
                navigate(errorUrl, {
                    state: setErrorMessage(
                        error.response?.data?.Alert?.Text,
                        '401 Unauthorized'
                    )
                });

                return Promise.reject(error);
            } else if (error.status === 403) {
                console.error('403 Forbidden: ', error);
                navigate(errorUrl, {
                    state: setErrorMessage(
                        error.response?.data?.Alert?.Text,
                        '403 Forbidden'
                    )
                });

                return Promise.reject(error);
            } else if (error.status === 404) {
                console.error('404 Not Found: ', error);

                navigate(errorUrl, {
                    state: setErrorMessage(
                        error.response?.data?.Alert?.Text,
                        '404 Not Found'
                    )
                });

                return Promise.reject(error);
            } else if (error.status === 500) {
                navigate('errorUrl', {
                    state: setErrorMessage(
                        error.response?.data?.Alert?.Text,
                        '500 Internal Server Error'
                    )
                });

                return Promise.reject(error);
            } else if (error.status === 503) {
                /**
                            navigate(errorUrl, {
                    state: setErrorMessage(
                        'It appears that iMPACT is offline.',
                        '503 Service Unavailable'
                    )
                });
                 */

                return Promise.reject(error);
            } else {
                if (error?.response?.data?.Alert) {
                    alertToast(error.response?.data?.Alert as Alert);
                }
                return Promise.reject(error);
            }
        }
    );
}

export function setupResponseInterceptors(
    navigate: (path: string, options?: IOptions) => void
) {
    log('setupResponseInterceptors');
    getInterceptResponse({ navigate });
    updateInterceptResponse({ navigate });
    uploadInterceptResponse({ navigate });
    downloadInterceptResponse({ navigate });
}
