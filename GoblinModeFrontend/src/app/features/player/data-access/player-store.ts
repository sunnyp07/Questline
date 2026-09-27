import { inject, Injectable, signal } from '@angular/core';
import { PlayerApi } from './player-api';
import { Player } from '../models/player';

@Injectable({
  providedIn: 'root'
})
export class PlayerStore {
  private readonly api = inject(PlayerApi);

  private readonly _player = signal<Player | null>(null);
  private readonly _loading = signal(false);
  private readonly _error = signal<string | null>(null);

  readonly player = this._player.asReadonly();
  readonly loading = this._loading.asReadonly();
  readonly error = this._error.asReadonly();

  loadPlayer() {
    this._loading.set(true);
    this._error.set(null);

    this.api.getPlayer().subscribe({
      next: player => {
        this._player.set(player);
        this._loading.set(false);
      },

      error: error => {
        console.error(error);

        this._error.set('Failed to load player.');
        this._loading.set(false);
      }
    });
  }

  setPlayer(player: Player) {
    this._player.set(player);
  }
}