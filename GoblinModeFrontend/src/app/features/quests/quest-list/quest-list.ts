import { Component, inject } from '@angular/core';
import { QuestStore } from '../data-access/quest-store';
import { QuestStatus } from '../models/quest-status';

@Component({
  selector: 'app-quest-list',
  imports: [],
  templateUrl: './quest-list.html',
  styleUrl: './quest-list.css',
})

export class QuestList {
  readonly questStore = inject(QuestStore);
  readonly QuestStatus = QuestStatus;

  constructor() {
    this.questStore.loadQuests();
  }

  completeQuest(id: number) {
    this.questStore.completeQuest(id).subscribe();
  }

  deleteQuest(id: number) {
    this.questStore.deleteQuest(id).subscribe();
  }
}
