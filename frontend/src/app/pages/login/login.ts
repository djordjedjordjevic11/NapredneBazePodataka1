import { Component, inject } from '@angular/core';
import {FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Auth } from '../../core/auth/auth';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  private fb=inject(FormBuilder);
  private auth=inject(Auth);

  form=this.fb.nonNullable.group({
    username:['', [Validators.required, Validators.minLength(3)]],
    password:['', [Validators.required, Validators.minLength(6)]]
  });

  onSubmit(){
    if(this.form.invalid){
      return;
    }

    const dto={
      userName:this.form.controls.username.value,
      password:this.form.controls.password.value
    };

    this.auth.login(dto).subscribe({
      next:(response)=>{
        console.log("Usepsna prijava!", response.token);
      },
      error:(error)=>{
        console.log("Greska!", error);
      }
    });
  
  }
}
