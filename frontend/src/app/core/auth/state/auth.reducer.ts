import { createReducer, on } from "@ngrx/store";
import { AuthActions } from "./auth.actions";

export type AuthStatus = 'anonymous' | 'authenticated' | 'loading' | 'error';

export interface AuthState{
    status:AuthStatus;
    error:string | null;
    token:string | null;
}

export const initialAuthState:AuthState={
    status:'anonymous',
    error:null,
    token:null
};

export const authReducer=createReducer(
    initialAuthState,

    on(AuthActions.login, (state)=>({
        ...state,
        status:'loading',
        error:null
    })),

    on(AuthActions.loginSuccess, (state, {token})=>({
        ...state,
        status:'authenticated',
        token,
        error:null
    })),
    on(AuthActions.loginFailure, (state, {error})=>({
        ...state,
        status:'error',
        error
    })),
    on(AuthActions.logout, ()=>initialAuthState),

    on(AuthActions.register, (state)=>({
        ...state,
        status:'loading',
        error:null
    })),
    on(AuthActions.registerSuccess, (state)=>({
        ...state,
        status:'anonymous',
        error:null
    })),
    on(AuthActions.registerFailure, (state, {error})=>({
        ...state,
        status:'error',
        error
    }))
);