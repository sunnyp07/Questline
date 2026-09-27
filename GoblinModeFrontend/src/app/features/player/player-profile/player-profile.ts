import { Component, inject } from '@angular/core';
import { PlayerStore } from '../data-access/player-store';
import { QuestStore } from '../../quests/data-access/quest-store';

@Component({
  selector: 'app-player-profile',
  imports: [],
  templateUrl: './player-profile.html',
  styleUrl: './player-profile.css'
})
export class PlayerProfile {
  readonly playerStore = inject(PlayerStore);
  readonly questStore = inject(QuestStore);

  constructor() {
    this.playerStore.loadPlayer();
    this.questStore.loadQuests();
  }
}