import { HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { Store } from "@ngrx/store";
import { selectAuthToken } from "../auth/state/auth.selectors";

export const authInterceptor:HttpInterceptorFn=(req, next)=>{
    const store=inject(Store);
    
    const token=store.selectSignal(selectAuthToken)();

    if(token){
        const cloneRequest=req.clone({
            setHeaders:{
                'X-Token':token
            }
        });

        return next(cloneRequest);
    }
    return next(req);
};