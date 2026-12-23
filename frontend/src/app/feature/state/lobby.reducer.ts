import { createReducer, on, State } from "@ngrx/store";
import { GameLobby } from "../../models/game-lobby.model";
import { createGame, createGameFailure, createGameSuccess, joinGame, joinGameFailure, joinGameSuccess, loadGames, loadGamesFailure, loadGamesSucess } from "./lobby.actions";
import { GameModel } from "../../models/game.model";

export interface LobbyState {
    games: GameLobby[];
    createdGame:GameModel | null;
    loading: boolean;
    error: string | null;
    joinedGameID:number | null;
}

export const initialState: LobbyState = {
    games: [],
    createdGame:null,
    loading: false,
    error: null,
    joinedGameID:null
};

export const lobbyReducer = createReducer(
    initialState,

    on(loadGames, state => ({
        ...state,
        loading: true,
        error: null
    })),

    on(loadGamesSucess, (state, { games }) => ({
        ...state,
        games,
        loading: false,
        error: null
    })),

    on(loadGamesFailure, (state, { error }) => ({
        ...state,
        loading: false,
        error
    })),

    on(createGame, state=>({
        ...state,
        loading:true,
        error:null
    })),

    on(createGameSuccess, (state, {game})=>({
        ...state,
        createdGame:game,
        loading:false,
        error:null
    })),

    on(createGameFailure, (state, {error})=>({
        ...state,
        loading:false,
        error
    })),

    on(joinGame, state => ({
        ...state,
        loading: true,
        error: null
    })),

    on(joinGameSuccess, (state, {gameID}) => ({
        ...state,
        joinedGameID: gameID,
        loading: false,
        error: null,
    })),

    on(joinGameFailure, (state, { error }) => ({
        ...state,
        loading: false,
        error
    }))
);