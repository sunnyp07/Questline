import { DatePipe } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PlayerStore } from '../player/data-access/player-store';
import { QuestStore } from '../quests/data-access/quest-store';

// How many quests to show in each list
const LIST_SIZE = 5;

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink, DatePipe],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard {
  readonly playerStore = inject(PlayerStore);
  readonly questStore = inject(QuestStore);

  // Newest quests first
  readonly activeQuests = computed(() =>
    [...this.questStore.activeQuests()]
      .sort((a, b) => b.createdAt.localeCompare(a.createdAt))
      .slice(0, LIST_SIZE)
  );

  // Most recently finished first
  readonly recentlyCompleted = computed(() =>
    [...this.questStore.completedQuests()]
      .sort((a, b) => (b.completedAt ?? '').localeCompare(a.completedAt ?? ''))
      .slice(0, LIST_SIZE)
  );

  // Only true the first time, so the lists don't flicker when you complete a quest
  readonly isFirstLoad = computed(() =>
    this.questStore.loading() && this.questStore.quests().length === 0
  );

  constructor() {
    this.playerStore.loadPlayer();
    this.questStore.loadQuests();
  }

  completeQuest(id: number) {
    // Reload the player afterwards so the XP bar moves
    this.questStore.completeQuest(id).subscribe({
      next: () => this.playerStore.loadPlayer(),
      error: () => {} // the store already saved the message to show
    });
  }
}