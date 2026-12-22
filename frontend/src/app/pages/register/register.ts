import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Store } from '@ngrx/store';
import { selectAuthError, selectAuthStatus } from '../../core/auth/state/auth.selectors';
import { AuthActions } from '../../core/auth/state/auth.actions';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule],
  templateUrl: './register.html',
  styleUrl: './register.scss',
})
export class Register {
  private fb=inject(FormBuilder);
  private store=inject(Store);

  authStatus=this.store.selectSignal(selectAuthStatus);
  authError=this.store.selectSignal(selectAuthError);

  form=this.fb.nonNullable.group({
    name:['',[Validators.required]],
    lastName:['', [Validators.required]],
    userName:['', [Validators.required, Validators.minLength(6)]],
    password:['', [Validators.required, Validators.minLength(6)]]
  });

  onSubmit(){
    if(this.form.invalid){
      return;
    }

    this.store.dispatch(
      AuthActions.register({
        dto:{
          name:this.form.controls.name.value,
          lastName:this.form.controls.lastName.value,
          userName:this.form.controls.userName.value,
          password:this.form.controls.password.value
        }
      })
    );
  }
}
