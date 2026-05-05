import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IProfileRequest } from '../model/profile.model';

@Injectable({
  providedIn: 'root',
})
export class ProfileService {
  private readonly apiUrl = 'https://localhost:44305/Profilo/Get';

  constructor(private readonly http: HttpClient) {}

  get(): Observable<IProfileRequest> {
    return this.http.get<IProfileRequest>(this.apiUrl);
  }
}
