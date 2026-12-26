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
export const selectRoomLetter = createSelector(
    selectRoomState,
    state => state.letter
);

export const selectStartedByUserName = createSelector(
    selectRoomState,
    state => state.startedByUserName
);

export const selectRoomStarting = createSelector(
    selectRoomState,
    state => state.starting
);