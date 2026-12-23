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