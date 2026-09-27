import { inject, Injectable } from '@angular/core';
import { Quest } from '../models/quest';
import { HttpClient } from '@angular/common/http';
import { CreateQuestRequest } from '../models/create-quest-request';
import { UpdateQuestRequest } from '../models/update-quest-request';

@Injectable({
  providedIn: 'root',
})
export class QuestApi {
  private readonly http = inject(HttpClient);

  private readonly baseUrl =
    'https://localhost:7262/api/quests';

  getQuests() {
    return this.http.get<Quest[]>(this.baseUrl + '/get-quests');
  }

  getQuest(id: number) {
    return this.http.get<Quest>(`${this.baseUrl}/${id}`);
  }

  createQuest(quest: CreateQuestRequest) {
    return this.http.post<Quest>(this.baseUrl + '/create-quest', quest);
  }

  completeQuest(id: number) {
    return this.http.post<Quest>(`${this.baseUrl}/complete-quest/${id}`, {});
  }

  deleteQuest(id: number) {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  updateQuest(id: number, request: UpdateQuestRequest) {
    return this.http.put<Quest>(`${this.baseUrl}/${id}`, request);
  }
}
