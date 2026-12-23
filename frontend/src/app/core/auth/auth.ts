import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { UserLoginDTO } from './data/user-login.dto';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { UserRegisterDTO } from './data/auth-register.dto';

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private http = inject(HttpClient);

  login(dto: UserLoginDTO): Observable<{ token: string }> {
    return this.http.post<{ token: string }>(
      `${environment.apiUrl}/User/LoginUser`, dto
    );
  }

  getData(): Observable<any> {
    return this.http.get<any>(
      `${environment.apiUrl}/User/GetData`
    );
  }

  saveToken(token: string): void {
    localStorage.setItem('token', token);
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }
  register(dto: UserRegisterDTO): Observable<string> {
    return this.http.post(
      `${environment.apiUrl}/User/Register`,
      dto,
      { responseType: 'text' }
    );
  }

  logout(): Observable<string> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      'X-Token': token ?? ''
    });

    return this.http.post(
      `${environment.apiUrl}/User/LogOut`,
      null,
      {
        headers,
        responseType: 'text'
      }
    );
  }

  removeToken(): void {
    localStorage.removeItem('token');
  }
}