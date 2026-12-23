import { inject, Injectable } from "@angular/core";
import { Actions, createEffect, ofType } from "@ngrx/effects";
import { Game } from "../../../services/game";
import { loadGameRoom, loadGameRoomFailure, loadGameRoomSuccess } from "./room.actions";
import { catchError, map, of, switchMap } from "rxjs";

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
}