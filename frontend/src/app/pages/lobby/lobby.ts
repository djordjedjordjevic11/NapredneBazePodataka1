import { Component, inject, OnInit } from '@angular/core';
import { Store } from '@ngrx/store';
import { selectCreatedGame, selectGames, selectJoinedGameID, selectLobbyError, selectLobbyLoading } from '../../feature/state/lobby.selectors';
import { createGame, joinGame, joinGameSuccess, loadGames } from '../../feature/state/lobby.actions';
import { AsyncPipe } from '@angular/common';
import { Router } from '@angular/router';
import { filter } from 'rxjs';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ofType } from '@ngrx/effects';
import { AuthActions } from '../../core/auth/state/auth.actions';
import { SignalrService } from '../../services/signalr.service';

@Component({
    selector: 'app-lobby',
    imports: [AsyncPipe, ReactiveFormsModule],
    templateUrl: './lobby.html',
    styleUrl: './lobby.scss',
})
export class Lobby implements OnInit {
    private store = inject(Store);
    private router = inject(Router);
    private fb = inject(FormBuilder);
    private signalrService=inject(SignalrService);

    games$ = this.store.select(selectGames);
    loading$ = this.store.select(selectLobbyLoading);
    error$ = this.store.select(selectLobbyError);
    createdGame$ = this.store.select(selectCreatedGame);
    joinedGameID$ = this.store.select(selectJoinedGameID);

    form = this.fb.group({
        name: ['', Validators.required]
    });

   ngOnInit(): void {
    this.store.dispatch(loadGames());

    this.signalrService.startConnection().then(() => {

        this.signalrService.onGameCreated(() => {
            console.log('Nova partija je kreirana!');
            this.store.dispatch(loadGames());
        });

        this.signalrService.onGameUpdated(() => {
            console.log('Lista partija je ažurirana!');
            this.store.dispatch(loadGames());
        });

    });

    this.createdGame$.pipe(
        filter(game => game !== null)
    ).subscribe(game => {
        this.router.navigate(['/game-room', game.id]);
    });

    this.joinedGameID$.pipe(
        filter(gameID => gameID !== null)
    ).subscribe(gameID => {
        this.router.navigate(['/game-room', gameID]);
    });
}

    refreshGames(): void {
        this.store.dispatch(loadGames());
    }

    createNewGame(): void {
        if (this.form.invalid) {
            return;
        }
        const name = this.form.value.name!;

        this.store.dispatch(createGame({ name }));
    }

    joinExistingGame(gameID: number): void {
        this.store.dispatch(joinGame({ gameID }));
    }

    logout():void{
        this.store.dispatch(AuthActions.logout());
    }
}

