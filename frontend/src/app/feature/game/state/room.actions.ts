import { createAction, props } from "@ngrx/store";
import { GameRoom } from "../../../models/game-room.model";

export const loadGameRoom=createAction(
    '[Room] Load Game Room',
    props<{gameID:number}>()
);

export const loadGameRoomSuccess=createAction(
    '[Room] Load Game Room Success',
    props<{room:GameRoom}>()
);

export const loadGameRoomFailure=createAction(
    '[Room] Load Game Room Failure',
    props<{error:string}>()
);

export const startGame = createAction(
    '[Room] Start Game',
    props<{gameID: number}>()
);

export const startGameSuccess = createAction(
    '[Room] Start Game Success',
    props<{letter: string, startedByUserName: string}>()
);

export const startGameFailure = createAction(
    '[Room] Start Game Failure',
    props<{error: string}>()
);
