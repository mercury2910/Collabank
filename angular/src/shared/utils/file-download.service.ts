import { Injectable } from '@angular/core';
import { AppConsts } from '@shared/AppConsts';
import { FileDto } from '@shared/service-proxies/service-proxies';
import * as FileSaver from 'file-saver';

@Injectable()
export class FileDownloadService {

    downloadTempFile(file: FileDto) {
        const url = `${AppConsts.remoteServiceBaseUrl}/File/DownloadTempFile?fileType=${file.fileType}&fileToken=${file.fileToken}&fileName=${file.fileName}`;
        window.open(url);
    }

    downloadFiles(urls: string[]): void {
        if (urls && urls.length > 0) {
            urls.forEach(url => {
                const xhr = new XMLHttpRequest();
                xhr.open('GET', url, true);
                xhr.responseType = 'blob'; // Set the response type to blob

                xhr.onload = () => {
                    if (xhr.status === 200) {
                        // Create a Blob from the response
                        const blob = new Blob([xhr.response], { type: 'application/octet-stream' });
                        // Extract the file name from the URL
                        const fileName = this.extractFileName(url);
                        // Use FileSaver.js to save the file
                        FileSaver.saveAs(blob, fileName);
                    }
                };

                xhr.send();
            });
        }
    }

    private extractFileName(url: string): string {
        // Extract the file name from the URL
        return url.split('/').pop().split('?')[0];
    }
}
