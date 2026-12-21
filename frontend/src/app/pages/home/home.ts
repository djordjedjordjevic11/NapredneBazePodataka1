import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../core/auth/auth';
import { Store } from '@ngrx/store';
import { selectAuthToken } from '../../core/auth/state/auth.selectors';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.scss',
})
export class Home implements OnInit{
  private auth=inject(Auth);
  private store=inject(Store);

  token=this.store.selectSignal(selectAuthToken);

  userData:any=null;
  
  ngOnInit(){
    if(this.token()){
      this.auth.getData().subscribe({
        next:(response)=>{
          this.userData=response;
          console.log('Podavi o korisniku: ', response);
        },
        error:(error)=>{
          console.log("Greska", error);
        }
      });
    }
  }
}
