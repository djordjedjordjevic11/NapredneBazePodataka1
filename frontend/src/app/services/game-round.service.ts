import { HttpClient, HttpHeaders } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { environment } from "../../environments/environment.development";
import { Observable } from "rxjs";
import { StopResponse } from "../models/stop-response.model";
import { GameRound as GameRoundModel } from "../models/game-round.model";

@Injectable({
    providedIn: 'root'
})
export class GameRound {
    private http = inject(HttpClient);
    private apiUrl = `${environment.apiUrl}/GameRound`;


    requestStop(gameID: number, roundNumber: number): Observable<StopResponse> {
        const token = localStorage.getItem('token');

        const headers = new HttpHeaders({
            'X-Token': token ?? ''

        });

        return this.http.post<StopResponse>(
            `${this.apiUrl}/RequestStop/${gameID}/${roundNumber}`,
            null,
            { headers }
        );
    }

    getRounds(gameID: number): Observable<GameRoundModel[]> {
        const token = localStorage.getItem('token');

        const headers = new HttpHeaders({
            'X-Token': token ?? ''
        });

        return this.http.get<GameRoundModel[]>(
            `${this.apiUrl}/GetRounds/${gameID}`,
            { headers }
        );
    }

    saveAnswers(answers: {
        gameID: number;
        roundID: number;
        country: string;
        city: string;
        river: string;
        animal: string;
        mountain: string;
    }): Observable<string> {

        const token = localStorage.getItem('token');

        const headers = new HttpHeaders({
            'X-Token': token ?? ''
        });

        return this.http.post(
            `${environment.apiUrl}/PlayerAnswer/SaveAnswers`,
            answers,
            {
                headers,
                responseType: 'text'
            }
        );
    }

    
}