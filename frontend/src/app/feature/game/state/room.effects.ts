import { inject, Injectable } from "@angular/core";
import { Actions, createEffect, ofType } from "@ngrx/effects";
import { Game } from "../../../services/game";
import { loadGameRoom, loadGameRoomFailure, loadGameRoomSuccess, startGame, startGameFailure, startGameSuccess } from "./room.actions";
import { catchError, map, of, switchMap, tap, mergeMap } from "rxjs";

@Injectable()
export class RoomEffects {
    private actions$ = inject(Actions);
    private gameService = inject(Game);

    loadGameRoom$ = createEffect(() =>
        this.actions$.pipe(
            ofType(loadGameRoom),
            switchMap(({ gameID }) =>
                this.gameService.getGameRoom(gameID).pipe(
                    map(room => loadGameRoomSuccess({ room })),
                    catchError(error =>
                        of(loadGameRoomFailure({
                            error: error.error?.message || 'Greska prilikom ucitavanja sobe!'
                        }))
                    )
                )
            )
        )
    );
  

    startGame$ = createEffect(() =>
    this.actions$.pipe(
        ofType(startGame),
        switchMap(({ gameID }) =>
            this.gameService.startGame(gameID).pipe(
                mergeMap(response => [
                    startGameSuccess({
                        letter: response.letter,
                        startedByUserName: response.startedByUserName
                    }),
                    loadGameRoom({ gameID })
                ]),
                catchError(error =>
                    of(startGameFailure({
                        error: error.error?.message || "Greska pri pokretanju igre."
                    }))
                )
            )
        )
    )
);
}