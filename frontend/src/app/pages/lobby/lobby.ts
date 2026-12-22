import { Component, inject, OnInit } from '@angular/core';
import { Store } from '@ngrx/store';
import { selectCreatedGame, selectGames, selectLobbyError, selectLobbyLoading } from '../../feature/state/lobby.selectors';
import { createGame, loadGames } from '../../feature/state/lobby.actions';
import { AsyncPipe } from '@angular/common';
import { Router } from '@angular/router';
import { filter } from 'rxjs';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-lobby',
  imports: [AsyncPipe, ReactiveFormsModule],
  templateUrl: './lobby.html',
  styleUrl: './lobby.scss',
})
export class Lobby implements OnInit{
    private store=inject(Store);
    private router=inject(Router);
    private fb=inject(FormBuilder);

    games$=this.store.select(selectGames);
    loading$=this.store.select(selectLobbyLoading);
    error$=this.store.select(selectLobbyError);
    createdGame$=this.store.select(selectCreatedGame);

    form=this.fb.group({
        name:['', Validators.required]
    });

    ngOnInit(): void {
        this.store.dispatch(loadGames());

        this.createdGame$.pipe(
            filter(game=>game!==null)
        ).subscribe(game=>{
            this.router.navigate(['/game-room', game.id]);
        });
    }

    refreshGames():void{
        this.store.dispatch(loadGames());
    }

    createNewGame():void{
        if(this.form.invalid)
        {
            return;
        }
        const name=this.form.value.name!;
        
        this.store.dispatch(createGame({name}));
    }
        
}

