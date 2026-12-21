import { createFeatureSelector, createSelector } from "@ngrx/store";
import { AuthState } from "./auth.reducer";

export const selectAuthState=createFeatureSelector<AuthState>('auth');

export const selectAuthStatus=createSelector(
    selectAuthState,
    (state)=>state.status
);

export const selectAuthToken=createSelector(
    selectAuthState,
    (state)=>state.token
);

export const selectAuthError=createSelector(
    selectAuthState,
    (state)=>state.error
);

export const selectIsAuthenticated=createSelector(
    selectAuthStatus,
    (status)=>status==='authenticated'
);  