import { createReducer, on } from "@ngrx/store";
import { GameRoom } from "../../../models/game-room.model";
import { loadGameRoom, loadGameRoomFailure, loadGameRoomSuccess, startGame, startGameFailure, startGameSuccess } from "./room.actions";

export interface RoomState {
    room: GameRoom | null;
    loading: boolean;
    error: string | null;
    letter: string | null;
    startedByUserName: string | null;
    starting: boolean;
}

export const initialState: RoomState = {
    room: null,
    loading: false,
    error: null,
    letter: null,
    startedByUserName: null,
    starting: false
};

export const roomReducer = createReducer(
    initialState,

    on(loadGameRoom, (state) => ({
        ...state,
        loading: true,
        error: null
    })),

    on(loadGameRoomSuccess, (state, { room }) => ({
        ...state,
        room,
        loading: false,
        error: null
    })),

    on(loadGameRoomFailure, (state, { error }) => ({
        ...state,
        loading: false,
        error
    })),
    on(startGame, (state) => ({
        ...state,
        starting: true,
        error: null
    })),

    on(startGameSuccess, (state, { letter, startedByUserName }) => ({
        ...state,
        starting: false,
        letter,
        startedByUserName,
        room: state.room ? {
            ...state.room,
            status: 'Playing'
        } : null
    })),

    on(startGameFailure, (state, { error }) => ({
        ...state,
        starting: false,
        error
    }))
);