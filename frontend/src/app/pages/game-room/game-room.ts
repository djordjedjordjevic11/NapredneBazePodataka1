
import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Store } from '@ngrx/store';
import { CommonModule } from '@angular/common';
import { GameRound } from '../../services/game-round.service';
import { GameRound as GameRoundModel } from '../../models/game-round.model';
import {
  selectGameRoom,
  selectRoomError,
  selectRoomLetter,
  selectRoomLoading,
  selectRoomStarting,
  selectStartedByUserName
} from '../../feature/game/state/room.selector';
import {
  loadGameRoom,
  startGame as startGameAction
} from '../../feature/game/state/room.actions';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-game-room',
  imports: [CommonModule, FormsModule],
  templateUrl: './game-room.html',
  styleUrl: './game-room.scss',
})
export class GameRoom implements OnInit, OnDestroy {
  private store = inject(Store);
  private route = inject(ActivatedRoute);
  private gameRoundService = inject(GameRound);

  room$ = this.store.select(selectGameRoom);
  loading$ = this.store.select(selectRoomLoading);
  error$ = this.store.select(selectRoomError);
  letter$ = this.store.select(selectRoomLetter);
  startedByUserName$ = this.store.select(selectStartedByUserName);
  starting$ = this.store.select(selectRoomStarting);

  gameID!: number;
  currentRound: GameRoundModel | null = null;

  stopping = false;
  stopMessage = '';
  secondsLeft = 0;
  country = '';
  city = '';
  river = '';
  animal = '';
  mountain = '';

  answersSubmitted = false;

  private countdownInterval: ReturnType<typeof setInterval> | null = null;
  private roundCheckInterval: ReturnType<typeof setInterval> | null = null;

  startGame(gameID: number): void {
    this.store.dispatch(startGameAction({ gameID }));
  }

  ngOnInit(): void {
    this.gameID = Number(this.route.snapshot.paramMap.get('id'));

    this.store.dispatch(loadGameRoom({ gameID: this.gameID }));

    this.loadCurrentRound();

    this.roundCheckInterval = setInterval(() => {
      this.loadCurrentRound();
    }, 2000);
  }

  loadCurrentRound(): void {
    this.gameRoundService.getRounds(this.gameID).subscribe({
      next: (rounds) => {
        const activeRound = rounds.find(
          round => round.status === 'Playing'
        );

        if (activeRound) {
          this.currentRound = activeRound;
        }
      },
      error: (error) => {
        console.error('Greška pri učitavanju runde:', error);
      }
    });
  }

  requestStop(): void {
    if (!this.currentRound || this.stopping) {
      return;
    }

    this.gameRoundService.requestStop(
      this.gameID,
      this.currentRound.roundNumber
    ).subscribe({
      next: (response) => {
        this.stopping = true;
        this.stopMessage = response.message;
        this.secondsLeft = response.stopDuration;

        this.countdownInterval = setInterval(() => {
          this.secondsLeft--;

          if (this.secondsLeft <= 0) {
            this.secondsLeft = 0;
            this.clearCountdown();
          }
        }, 1000);
      },
      error: (error) => {
        console.error('Greška pri aktiviranju STOP-a:', error);

        this.stopMessage = error.error || 'STOP nije mogao biti aktiviran.';

        this.answersSubmitted = false;
      }
    });
  }

  submitAnswers(): void {

    if (!this.currentRound || this.answersSubmitted || this.stopping) {
      return;
    }

    const answers = {
      gameID: this.gameID,
      roundID: this.currentRound.roundID,
      country: this.country.trim(),
      city: this.city.trim(),
      river: this.river.trim(),
      animal: this.animal.trim(),
      mountain: this.mountain.trim()
    };

    const allAnswersFilled =
      answers.country !== '' &&
      answers.city !== '' &&
      answers.river !== '' &&
      answers.animal !== '' &&
      answers.mountain !== '';

    if (!allAnswersFilled) {
      this.stopMessage = 'Morate popuniti svih pet polja!';
      return;
    }

    this.stopMessage = '';

    this.gameRoundService.saveAnswers(answers).subscribe({
      next: (response) => {
        console.log(response);
        this.answersSubmitted = true;
        this.stopMessage = 'Odgovori su uspešno predati!';
      },
      error: (error) => {
        console.error('Greška pri predaji odgovora:', error);
        this.stopMessage = error.error || 'Predaja odgovora nije uspela. Pokušajte ponovo.';
      }
    });
  }

  private clearCountdown(): void {
    if (this.countdownInterval) {
      clearInterval(this.countdownInterval);
      this.countdownInterval = null;
    }
  }

  ngOnDestroy(): void {
    this.clearCountdown();

    if (this.roundCheckInterval) {
      clearInterval(this.roundCheckInterval);
    }
  }



}
