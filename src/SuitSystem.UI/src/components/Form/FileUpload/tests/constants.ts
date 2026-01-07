export const WORD = new File(['file'], 'myFile.docx', {
    type: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'
});

export const POWER_POINT = new File(['file'], 'myPresentation.pptx', {
    type: "application/vnd.openxmlformats-officedocument.presentationml.presentation"
});

export const EXCEL = new File(['file'], 'myWorksheet.xlsx', {
    type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
});

export const JPEG = new File(['file'], 'myPic.jpeg', {
    type: "image/jpeg"
});

export const PNG = new File(['file'], 'myPhoto.png', {
    type: "image/png"
});

export const GIF = new File(['file'], 'myWebPic.gif', {
    type: "image/gif"
});

export const PDF = new File(['file'], 'myDoc.pdf', {
    type: "application/pdf"
});

export const MPG4 = new File(['file'], `myVideo.mpg4`, {
    type: 'video/mp4'
})