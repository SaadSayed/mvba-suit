import axios from 'axios';
import { BASEURL } from '../../utilities/constants';
import axiosRetry from 'axios-retry';

let URL = BASEURL(); 

const isDev = import.meta.env.DEV;
const mode = import.meta.env.MODE;

export const isDeveloperEnabled = isDev || mode === 'development';

const localNetwork = 'http://192.168.7.33:8060'; // 'http://localhost:8060'  // 'http://192.168.5.248:8060/'; // 'http://impacttest/'

if (!isDev && mode === 'development') {
    URL = localNetwork;
    console.log('API: URL: ', URL);
}

const loadConfig = {
    baseURL: URL,
    withCredentials: false,
    headers: {}
};

export const load = axios.create(loadConfig);
axiosRetry(load, { retries: 3, retryDelay: axiosRetry.exponentialDelay });

export const update = axios.create({
    baseURL: URL,
    withCredentials: false,
    headers: {}
});

export const upload = axios.create({
    baseURL: URL,
    withCredentials: false,
    headers: {
        'Content-Type': 'multipart/form-data'
    }
});

export const download = axios.create({
    baseURL: URL,
    withCredentials: false,
    responseType: 'blob',
    headers: {}
});

