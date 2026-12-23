import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Store } from '@ngrx/store';
import { selectGameRoom, selectRoomError, selectRoomLoading } from '../../feature/game/state/room.selector';
import { loadGameRoom } from '../../feature/game/state/room.actions';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-game-room',
  imports: [CommonModule],
  templateUrl: './game-room.html',
  styleUrl: './game-room.scss',
})
export class GameRoom implements OnInit{
  private store=inject(Store);
  private route=inject(ActivatedRoute);

  room$=this.store.select(selectGameRoom);
  loading$=this.store.select(selectRoomLoading);
  error$=this.store.select(selectRoomError);

  ngOnInit(): void {
    const gameID=Number(this.route.snapshot.paramMap.get('id'));

    this.store.dispatch(loadGameRoom({gameID}));
  }
}
