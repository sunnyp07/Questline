import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

import { Player } from '../models/player';

@Injectable({
  providedIn: 'root'
})
export class PlayerApi {
  private readonly http = inject(HttpClient);

  private readonly baseUrl =
    'https://localhost:7262/api/player';

  getPlayer() {
    return this.http.get<Player>(this.baseUrl);
  }
}