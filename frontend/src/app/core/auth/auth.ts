import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { UserLoginDTO } from './data/user-login.dto';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private http=inject(HttpClient);
  
  login(dto:UserLoginDTO):Observable<{token:string}>{
    return this.http.post<{token:string}>(
      `${environment.apiUrl}/User/LoginUser`, dto
    );
  }
}