
import { Component, inject, OnInit, OnDestroy, ChangeDetectorRef } from '@angular/core';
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
import { SignalrService } from '../../services/signalr.service';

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
  private signalrService = inject(SignalrService);
  private cdr = inject(ChangeDetectorRef);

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
  stopPlayerName = '';
  answersSubmitted = false;

  private countdownInterval: ReturnType<typeof setInterval> | null = null;
  private roundCheckInterval: ReturnType<typeof setInterval> | null = null;

  startGame(gameID: number): void {
    this.store.dispatch(startGameAction({ gameID }));
  }

  async ngOnInit(): Promise<void> {
    this.gameID = Number(this.route.snapshot.paramMap.get('id'));

    this.store.dispatch(loadGameRoom({ gameID: this.gameID }));

    await this.signalrService.startConnection();

    this.signalrService.onPlayerJoined(() => {
      console.log('NOVI IGRAČ SE PRIDRUŽIO!');
      this.store.dispatch(loadGameRoom({ gameID: this.gameID }));
      this.cdr.detectChanges();
    });

    this.signalrService.onGameStarted((response) => {
      console.log('PRIMLJEN GAME STARTED:', response);

      this.store.dispatch(loadGameRoom({ gameID: this.gameID }));
      this.loadCurrentRound();
      this.cdr.detectChanges();
    });

    this.signalrService.onStopActivated((response) => {
      console.log('STOP AKTIVIRAN:', response);

      this.stopping = true;
      this.stopPlayerName = response.stoppedBy;
      this.stopMessage = `${response.stoppedBy} je aktivirao STOP!`;

      this.startCountdown(response.stopEndsAt);

      this.cdr.detectChanges();
    });

    this.signalrService.onRoundFinished((response) => {
      console.log('RUNDA ZAVRŠENA:', response);

      this.stopping = true;
      this.secondsLeft = 0;
      this.clearCountdown();

      this.stopMessage = response.message;
      this.answersSubmitted = true;

      this.loadCurrentRound();

      this.cdr.detectChanges();
    });

    await this.signalrService.joinGameRoom(this.gameID);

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

        this.cdr.detectChanges();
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
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Greška pri aktiviranju STOP-a:', error);

        this.stopMessage = error.error || 'STOP nije mogao biti aktiviran.';
        this.answersSubmitted = false;

        this.cdr.detectChanges();
      }
    });
  }

  submitAnswers(): void {
    if (!this.currentRound || this.answersSubmitted) {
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
      this.cdr.detectChanges();
      return;
    }

    this.stopMessage = '';

    this.gameRoundService.saveAnswers(answers).subscribe({
      next: (response) => {
        console.log(response);
        this.answersSubmitted = true;
        this.stopMessage = 'Odgovori su uspešno predati!';
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Greška pri predaji odgovora:', error);
        this.stopMessage = error.error || 'Predaja odgovora nije uspela. Pokušajte ponovo.';
        this.cdr.detectChanges();
      }
    });
  }

  private startCountdown(stopEndsAt: number): void {
    this.clearCountdown();

    this.stopping = true;

    const updateCountdown = () => {
      this.secondsLeft = Math.max(
        0,
        Math.ceil(stopEndsAt - Date.now() / 1000)
      );

      this.cdr.detectChanges();

      if (this.secondsLeft === 0) {
        this.clearCountdown();
      }
    };

    updateCountdown();

    this.countdownInterval = setInterval(
      updateCountdown,
      250
    );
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

    this.signalrService.stopConnection();
  }
}