import { inject, Injectable } from "@angular/core";
import { Actions, createEffect, ofType } from "@ngrx/effects";
import { Game } from "../../services/game";

import { createGame, createGameFailure, createGameSuccess, loadGames, loadGamesFailure, loadGamesSucess } from "./lobby.actions";
import { catchError, map, of, switchMap } from "rxjs";

@Injectable()
export class LobbyEffects {
    private actions$ = inject(Actions);
    private gameService = inject(Game);

    loadGames$ = createEffect(() =>
        this.actions$.pipe(
            ofType(loadGames),

            switchMap(() =>
                this.gameService.getAvailableGames().pipe(
                    map(games => loadGamesSucess({ games })),

                    catchError(error =>
                        of(loadGamesFailure({
                            error: error.error?.message || 'Greska prilikom ucitavanja igre!'
                        }))
                    )
                )
            )
        )
    );

    createGame$ = createEffect(() =>
        this.actions$.pipe(
            ofType(createGame),

            switchMap(({ name }) =>
                this.gameService.createGame(name).pipe(
                    map(game => createGameSuccess({game})),

                    catchError(error =>
                        of(createGameFailure({
                            error: error.error?.message || 'Greska prilikom kreiranja igre!'
                        }))
                    )
                )
            )
        )
    );
}