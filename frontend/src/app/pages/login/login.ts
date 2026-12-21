import { Component, inject } from '@angular/core';
import {FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Auth } from '../../core/auth/auth';
import { Store } from '@ngrx/store';
import { selectAuthError, selectAuthStatus } from '../../core/auth/state/auth.selectors';
import { AuthActions } from '../../core/auth/state/auth.actions';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  private fb=inject(FormBuilder);
  private store=inject(Store);

  authStatus=this.store.selectSignal(selectAuthStatus);
  authError=this.store.selectSignal(selectAuthError);

  form=this.fb.nonNullable.group({
    username:['', [Validators.required, Validators.minLength(3)]],
    password:['', [Validators.required, Validators.minLength(6)]]
  });

  onSubmit(){
    if(this.form.invalid){
      return;
    }

    this.store.dispatch(
      AuthActions.login({
        userName:this.form.controls.username.value,
        password:this.form.controls.password.value
      })
    );
  }
}
