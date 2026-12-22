import { HttpClient, HttpHeaders } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { Observable } from 'rxjs';
import { GameLobby } from '../models/game-lobby.model';
import { GameModel } from '../models/game.model';

@Injectable({
  providedIn: 'root',
})
export class Game {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/Game`;

  getAvailableGames(): Observable<GameLobby[]> {
    const token = localStorage.getItem('token');
    const headers = new HttpHeaders({
      'X-Token': token ?? ''
    });
    return this.http.get<GameLobby[]>(
      `${this.apiUrl}/GetAvailableGames`, { headers }
    );
  }
  createGame(name: string): Observable<GameModel> {
    const token = localStorage.getItem('token');

    const headers = new HttpHeaders({
      'X-Token': token ?? '',
      'Content-Type': 'application/json'
    });

    return this.http.post<GameModel>(
      `${this.apiUrl}/CreateGame`,
      JSON.stringify(name),
      { headers }
    );
  }
}