import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { Login } from './pages/login/login';
import { authGuard } from './guards/auth-guard';
import { Register } from './pages/register/register';
import { Lobby } from './pages/lobby/lobby';
import { GameRoom } from './pages/game-room/game-room';

export const routes:Routes=[
    {
        path:'',
        component:Home,
        canActivate:[authGuard]
    },
    {
        path:'login',
        component:Login
    },
    {
        path:'register',
        component:Register
    },
    {
        path:'lobby',
        component:Lobby,
        canActivate:[authGuard]
    },
    {
        path:'game-room/:id',
        component:GameRoom,
        canActivate:[authGuard]
    }
];