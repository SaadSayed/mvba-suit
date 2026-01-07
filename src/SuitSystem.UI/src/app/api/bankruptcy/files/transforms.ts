import { getFileExtensionFromString } from '../../../../components/Form/FileUpload/utils';
import { IBankruptcyFile } from '../../../../pages/Bankruptcy/File/interfaces';
import { FileReactModel } from '../../../../TypeScript/FileReactModel';
import { createId } from '../../../stores/storage/generateId';
import { APIKeyAndDescriptionToListOption } from '../../../utilities/listOption/APIKeyAndDescriptionToListOption';

export function APIToFile(API: FileReactModel): IBankruptcyFile {
    return {
        fileType: APIKeyAndDescriptionToListOption(API.FileType),
        name: API.FileName,
        extension: getFileExtensionFromString(API.FileName),
        id: API.Key,
        isStamped: API.IsStamped,
        lastUpdatedBy: APIKeyAndDescriptionToListOption(API.LastUpdatedBy),
        lastUpdatedAt: API.LastUpdatedAt,
        fileDescription: API.FileDescription
    };
}
