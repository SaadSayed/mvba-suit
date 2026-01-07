import {
    getFileExtension,
    isSupportedFileTypes
} from './utils';
import { describe, it, expect} from 'vitest';

describe('File Upload Utils: getFileExtension', () => {
    it('should return .docx for a word document file', () => {
        const FILE = new File(['file'], 'test.docx');
        const ext = getFileExtension(FILE);
        expect(ext).toEqual('docx');
    });

    it("should return .pdf for a file with multiple '.' in the file name", () => {
        const FILE = new File(['file'], 'bobs.super.dupper.test.pdf');
        const ext = getFileExtension(FILE);
        expect(ext).toEqual('pdf');
    });
});

describe('File Upload Utils: getSupportedFileType', () => {
    it('should return true for an excel file', () => {
        const files = [
            new File(['file'], 'sheet.xlsx', {
                type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
            }),
            new File(['file'], 'sheet2.xlsx', {
                type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
            }),
            new File(['file'], 'image.png', { type: 'image/png' })
        ];
        const isValid = isSupportedFileTypes(files);
        expect(isValid).toBeTruthy();
    });

    it('should return true if the array is empty', () => {
        const files: File[] = [];
        expect(isSupportedFileTypes(files)).toBeTruthy();
    });

    it('should return false if a file type is not on the SUPPORTED_FILE_TYPES list.', () => {
        const files = [
            new File(['file'], 'sheet.xlsx', {
                type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
            }),
            new File(
                ['file'],
                'myVideo.3gpp2',
                { type: 'video/3gpp2' } // <-- Not a valid type!
            ),
            new File(['file'], 'myImage.png', { type: 'image/png' })
        ];
        const isValid = isSupportedFileTypes(files);
        expect(isValid).toBeFalsy();
    });
});

