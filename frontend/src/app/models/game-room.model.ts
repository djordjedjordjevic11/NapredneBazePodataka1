import { GameRoomPlayer } from "./game-room-player.model";

export interface GameRoom{
    gameID:number;
    name:string;
    status:string;
    playersCount:number;
    players:GameRoomPlayer[];
}