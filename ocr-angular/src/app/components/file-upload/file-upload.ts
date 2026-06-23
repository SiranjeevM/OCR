import { Component } from '@angular/core';
import { OcrService } from '../../services/ocr';

@Component({
  selector: 'app-file-upload',
  standalone: true,
  templateUrl: './file-upload.html'
})
export class FileUploadComponent {

  selectedFile!: File;

  extractedText: any = '';

  constructor(
    private ocrService: OcrService
  ) {}

  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
  }

  uploadFile() {

    if (!this.selectedFile)
      return;

    this.ocrService
      .uploadFile(this.selectedFile)
      .subscribe({
        next: (response: any) => {

          this.extractedText = response;

          console.log(response);
        },

        error: error => {
          console.log(error);
        }
      });
  }
}