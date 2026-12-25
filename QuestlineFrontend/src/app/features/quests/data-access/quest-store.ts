import { inject, Injectable, signal, computed } from '@angular/core';
import { QuestApi } from './quest-api';
import { Quest } from '../models/quest';
import { CreateQuestRequest } from '../models/create-quest-request';
import { catchError, finalize, tap, throwError } from 'rxjs';
import { UpdateQuestRequest } from '../models/update-quest-request';
import { QuestStatus } from '../models/quest-status';

@Injectable({
  providedIn: 'root'
})
export class QuestStore {

    private readonly api = inject(QuestApi);
    private readonly _quests = signal<Quest[]>([]);
    private readonly _loading = signal(false);
    private readonly _error = signal<string | null>(null);
    readonly quests = this._quests.asReadonly();
    readonly loading = this._loading.asReadonly();
    readonly error = this._error.asReadonly();

    readonly activeQuests = computed(() =>
        this._quests().filter(
            quest => quest.status === QuestStatus.Pending
        )
    );

    readonly completedQuests = computed(() =>
        this._quests().filter(
            quest => quest.status === QuestStatus.Complete
        )
    );

    readonly activeQuestCount = computed(() =>
        this.activeQuests().length
    );

    readonly completedQuestCount = computed(() =>
        this.completedQuests().length
    );

    loadQuests() {
        this._loading.set(true);
        this._error.set(null);

        this.api.getQuests().subscribe({
            next: quests => {
                this._quests.set(quests);
                this._loading.set(false);
            },
            error: error => {
                console.error(error);

                this._error.set('Failed to load quests.');
                this._loading.set(false);
            }
        });
    }

    getQuest(id: number) {
        this._loading.set(true);
        this._error.set(null);

        return this.api.getQuest(id).pipe(
            catchError(error => {
                console.error(error);

                this._error.set('Failed to load quest.');

                return throwError(() => error);
            }),

            finalize(() => {
                this._loading.set(false);
            })
        );
    }

    createQuest(request: CreateQuestRequest) {
        this._loading.set(true);
        this._error.set(null);

        return this.api.createQuest(request).pipe(
            tap(createdQuest => {
                this._quests.update(quests => [
                    ...quests,
                    createdQuest
                ]);

                this._loading.set(false);
            }),
            catchError(error => {
                console.error(error);

                this._error.set('Failed to create quest.');
                this._loading.set(false);

                throw error;
            })
        );
    }

    completeQuest(id: number) {
        this._loading.set(true);
        this._error.set(null);

        return this.api.completeQuest(id).pipe(
            tap(completedQuest => {
            console.log('BACKEND RETURNED:', completedQuest);

                this._quests.update(quests =>
                    quests.map(quest =>
                    quest.id === completedQuest.id
                        ? completedQuest
                        : quest
                    )
                );
            }),
            catchError(error => {
                console.error('COMPLETE QUEST ERROR:', error);

                this._error.set('Failed to complete quest.');

                return throwError(() => error);
            }),
            finalize(() => {
                this._loading.set(false);
            })
        );
    }

    deleteQuest(id: number) {
        this._loading.set(true);
        this._error.set(null);

        return this.api.deleteQuest(id).pipe(
            tap(() => {
                this._quests.update(quests =>
                    quests.filter(quest => quest.id !== id)
                );
            }),
            catchError(error => {
                console.error(error);

                this._error.set('Failed to delete quest.');

                return throwError(() => error);
            }),
            finalize(() => {
                this._loading.set(false);
            })
        );
    }

    updateQuest(id: number, request: UpdateQuestRequest) {
        this._loading.set(true);
        this._error.set(null);

        return this.api.updateQuest(id, request).pipe(
            tap(updatedQuest => {
                this._quests.update(quests =>
                    quests.map(quest =>
                    quest.id === updatedQuest.id
                        ? updatedQuest
                        : quest
                    )
                );
            }),
            catchError(error => {
                console.error(error);
                this._error.set('Failed to update quest.');

                return throwError(() => error);
            }),
             finalize(() => {
                this._loading.set(false);
            })
        );
    }
}