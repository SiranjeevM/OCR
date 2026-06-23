import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class OcrService {

  private apiUrl = 'http://localhost:5156/api/FileUpload';

  constructor(private http: HttpClient) { }
  uploadFile(file: File) {
    const formData = new FormData();

    formData.append('file', file, file.name);
    return this.http.post(this.apiUrl, formData,{ responseType: 'text' });
  }
}