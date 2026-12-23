import { createAction, props } from "@ngrx/store";
import { GameLobby } from "../../models/game-lobby.model";
import { GameModel } from "../../models/game.model";

export const loadGames=createAction(
    '[Lobby] Load Games'
);

export const loadGamesSucess=createAction(
    '[Lobby] Load Games Success',
    props<{games:GameLobby[]}>()
);

export const loadGamesFailure=createAction(
    '[Lobby] Load Games Failure',
    props<{error:string}>()
);

export const createGame=createAction(
    '[Lobby] Create Game',
    props<{name:string}>()
);
export const createGameSuccess=createAction(
    '[Lobby] Create Game Success',
    props<{game:GameModel}>()
);

export const createGameFailure=createAction(
    '[Lobby] Create Game Failure',
    props<{error:string}>()
);

export const joinGame = createAction(
  '[Lobby] Join Game',
  props<{ gameID: number }>()
);

export const joinGameSuccess = createAction(
  '[Lobby] Join Game Success',
  props<{gameID:number}>()
);

export const joinGameFailure = createAction(
  '[Lobby] Join Game Failure',
  props<{ error: string }>()
);