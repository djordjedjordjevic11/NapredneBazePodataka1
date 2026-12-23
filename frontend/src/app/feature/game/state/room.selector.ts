import { createFeatureSelector, createSelector } from "@ngrx/store";
import { RoomState } from "./room.reducer";

export const selectRoomState=createFeatureSelector<RoomState>('room');

export const selectGameRoom=createSelector(
    selectRoomState,
    state=>state.room
);

export const selectRoomLoading=createSelector(
    selectRoomState,
    state=>state.loading
);

export const selectRoomError=createSelector(
    selectRoomState,
    state=>state.error
);