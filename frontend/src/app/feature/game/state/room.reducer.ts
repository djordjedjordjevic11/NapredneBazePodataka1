import { createReducer, on } from "@ngrx/store";
import { GameRoom } from "../../../models/game-room.model";
import { loadGameRoom, loadGameRoomFailure, loadGameRoomSuccess } from "./room.actions";

export interface RoomState{
    room:GameRoom | null;
    loading:boolean;
    error:string | null;
}

export const initialState:RoomState={
    room:null,
    loading:false,
    error:null
};

export const roomReducer=createReducer(
    initialState,

    on(loadGameRoom, (state)=>({
        ...state,
        loading:true,
        error:null
    })),

    on(loadGameRoomSuccess, (state, {room})=>({
        ...state,
        room,
        loading:false,
        error:null
    })),
    
    on(loadGameRoomFailure, (state, {error})=>({
        ...state,
        loading:false,
        error
    }))
);