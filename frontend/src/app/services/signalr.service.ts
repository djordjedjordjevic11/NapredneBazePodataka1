
import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';

@Injectable({
    providedIn: 'root'
})
export class SignalrService {

    private hubConnection?: signalR.HubConnection;
    private currentGameID?: number;

    async startConnection(): Promise<void> {

        const token = localStorage.getItem('token');

        if (!token) {
            console.error('Token nije pronađen!');
            return;
        }

        if (this.hubConnection?.state === signalR.HubConnectionState.Connected) {
            return;
        }

        if (this.hubConnection?.state === signalR.HubConnectionState.Connecting) {
            return;
        }

        this.hubConnection = new signalR.HubConnectionBuilder()
            .withUrl('http://localhost:5007/gameHub', {
                accessTokenFactory: () => localStorage.getItem('token') ?? ''
            })
            .withAutomaticReconnect()
            .configureLogging(signalR.LogLevel.Information)
            .build();

        this.hubConnection.onclose(error => {
            console.error('SIGNALR KONEKCIJA PREKINUTA:', error);
        });

        this.hubConnection.onreconnecting(error => {
            console.log('SIGNALR PONOVO POVEZIVANJE:', error);
        });

        this.hubConnection.onreconnected(async () => {
            console.log('SIGNALR PONOVO POVEZAN!');

            if (this.currentGameID !== undefined) {
                await this.joinGameRoom(this.currentGameID);
            }
        });

        try {
            await this.hubConnection.start();
            console.log('SIGNALR USPEŠNO POVEZAN!');
        }
        catch (error) {
            console.error('SIGNALR GREŠKA:', error);
        }
    }

    async joinGameRoom(gameID: number): Promise<void> {

        if (!this.hubConnection ||
            this.hubConnection.state !== signalR.HubConnectionState.Connected) {
            console.error('SIGNALR NIJE POVEZAN!');
            return;
        }

        await this.leaveGameRoom();

        try {
            await this.hubConnection.invoke('JoinGameRoom', gameID);

            this.currentGameID = gameID;

            console.log(`Pridružen grupi game_${gameID}`);
        }
        catch (error) {
            console.error('Greška pri ulasku u sobu:', error);
        }
    }

    async leaveGameRoom(): Promise<void> {

        if (this.currentGameID === undefined) {
            return;
        }

        if (this.hubConnection?.state === signalR.HubConnectionState.Connected) {
            try {
                await this.hubConnection.invoke(
                    'LeaveGameRoom',
                    this.currentGameID
                );
            }
            catch (error) {
                console.error('Greška pri napuštanju sobe:', error);
            }
        }

        this.currentGameID = undefined;
    }

    onGameCreated(callback: () => void): void {
        this.hubConnection?.on('GameCreated', callback);
    }

    onGameUpdated(callback: () => void): void {
        this.hubConnection?.on('GameUpdated', callback);
    }

    onPlayerJoined(callback: (room: any) => void): void {
        this.hubConnection?.on('PlayerJoined', callback);
    }

    onGameStarted(callback: (response: any) => void): void {
        this.hubConnection?.on('GameStarted', callback);
    }

    onStopActivated(callback: (response: any) => void): void {
        this.hubConnection?.on('StopActivated', callback);
    }

    onRoundFinished(callback: (response: any) => void): void {
        this.hubConnection?.on('RoundFinished', callback);
    }

    onNewRound(callback: (response: any) => void): void {
        this.hubConnection?.on('NewRound', callback);
    }

    stopConnection(): void {
        this.hubConnection?.stop();
        this.hubConnection = undefined;
        this.currentGameID = undefined;
    }
    onLeaderboardUpdated(callback: (response: any) => void): void {
        this.hubConnection?.on('LeaderboardUpdated', callback);
    }

    onGameFinished(callback: (response: any) => void): void {
        this.hubConnection?.on('GameFinished', callback);
    }
}
