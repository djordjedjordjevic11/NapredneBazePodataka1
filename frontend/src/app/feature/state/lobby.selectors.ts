import { createFeatureSelector, createSelector } from "@ngrx/store";
import { LobbyState } from "./lobby.reducer";

export const selectLobbyState=createFeatureSelector<LobbyState>('lobby');

export const selectGames=createSelector(
    selectLobbyState,
    state=>state.games
);

export const selectLobbyLoading=createSelector(
    selectLobbyState,
    state=>state.loading
);

export const selectLobbyError=createSelector(
    selectLobbyState,
    state=>state.error
);

export const selectCreatedGame=createSelector(
    selectLobbyState,
    state=>state.createdGame
);

export const selectJoinedGameID = createSelector(
    selectLobbyState,
    state => state.joinedGameID
);