import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { routes } from './app.routes';
import { provideStore } from '@ngrx/store';
import { provideEffects } from '@ngrx/effects';
import { authReducer } from './core/auth/state/auth.reducer';
import { AuthEffects } from './core/auth/state/auth.effects';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { lobbyReducer } from './feature/state/lobby.reducer';
import { LobbyEffects } from './feature/state/lobby.effects';
import { RoomEffects } from './feature/game/state/room.effects';
import { roomReducer } from './feature/game/state/room.reducer';

export const appConfig: ApplicationConfig = {
  providers: [provideBrowserGlobalErrorListeners(),
  provideRouter(routes),
  provideHttpClient(withInterceptors([authInterceptor])),
  provideStore({ auth: authReducer, lobby:lobbyReducer, room:roomReducer }),
  provideEffects([AuthEffects, LobbyEffects, RoomEffects]),
  ]
};
