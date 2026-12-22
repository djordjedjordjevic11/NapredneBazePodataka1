import {createActionGroup, emptyProps, props } from "@ngrx/store";
import { UserRegisterDTO } from "../data/auth-register.dto";

export const AuthActions=createActionGroup({
    source:'Auth',
    events:{
        'Login':props<{userName:string, password:string}>(),
        'Login Success':props<{token:string}>(),
        'Login Failure':props<{error:string}>(),

        'Register':props<{dto:UserRegisterDTO}>(),
        'Register Success':emptyProps(),
        'Register Failure':props<{error:string}>(),

        'Logout': emptyProps()
    }
});