import { storage } from '../storage/storage';
import { AbstractConstructor } from './AbstractConstructor';
import { IBroadcastChannel } from '../../interfaces/IBroadcastChannel';

type Request = {
    ItemIds: string[];
};

export function addDownloadLabels<T extends AbstractConstructor<object>>(Ctor: T) {
    abstract class DownloadLabels extends Ctor {
        isDownloadingLabels = false;
        abstract downloadLabelsAPI(request: Request): Promise<void>;

        downloadLabels = async (ids: string[]) => {
            try {
                this.setDownloading(true);
                const response = await this.downloadLabelsAPI({
                    ItemIds: ids
                });
            
                return response;
            } catch (error) {
               
            } finally {
                this.setDownloading(false);
            }
        };

        setDownloading = (isDownloading: boolean) => {
            this.isDownloadingLabels = isDownloading;
        }
    }
    return DownloadLabels;
}
