import { inject, Injectable } from "@angular/core";
import { Actions, createEffect, ofType } from "@ngrx/effects";
import { Auth } from "../auth";
import { AuthActions } from "./auth.actions";
import { catchError, exhaustMap, map, of, switchMap, tap } from "rxjs";
import { Router } from "@angular/router";

@Injectable()
export class AuthEffects {
    private actions$ = inject(Actions);
    private authService = inject(Auth);
    private router = inject(Router);

    login$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.login),
            exhaustMap(({ userName, password }) =>
                this.authService.login({ userName, password }).pipe(
                    map(({ token }) => {
                        this.authService.saveToken(token);
                        return AuthActions.loginSuccess({ token });
                    }),
                    catchError(() =>
                        of(AuthActions.loginFailure({ error: "Pogresno korisnicko ime ili lozinka!" }))
                    )
                )
            )
        ));

    register$ = createEffect(() =>
        this.actions$.pipe(
            ofType(AuthActions.register),
            exhaustMap(({ dto }) =>
                this.authService.register(dto).pipe(
                    switchMap(() => of(
                        AuthActions.registerSuccess(),
                        AuthActions.login({
                            userName: dto.userName,
                            password: dto.password
                        })
                    )),
                    catchError(() =>
                        of(AuthActions.registerFailure({
                            error: "Registracija neuspesna!"
                        })))
                )
            )
        )
    );

    loginRedirect$ = createEffect(
        () =>
            this.actions$.pipe(
                ofType(AuthActions.loginSuccess),
                tap(() => {
                    this.router.navigate(['/lobby']);
                })
            ),
        { dispatch: false }
    );

    logout$ = createEffect(
    () =>
        this.actions$.pipe(
            ofType(AuthActions.logout),
            exhaustMap(() =>
                this.authService.logout().pipe(
                    catchError(() => of('')),
                    tap(() => {
                        this.authService.removeToken();
                        this.router.navigate(['/']);
                    })
                )
            )
        ),
    { dispatch: false }
);
}