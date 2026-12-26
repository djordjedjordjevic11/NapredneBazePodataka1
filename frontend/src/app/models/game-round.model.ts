export interface GameRound{
    roundID:number;
    gameID:number;
    roundNumber:number;
    letter:string;
    status:string;
    startedAt:string;
    finishedAt:string | null;
}