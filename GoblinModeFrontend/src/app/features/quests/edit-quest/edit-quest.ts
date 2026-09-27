import { Component, inject } from '@angular/core';
import {FormBuilder, ReactiveFormsModule, Validators} from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { QuestStore } from '../data-access/quest-store';
import { UpdateQuestRequest } from '../models/update-quest-request';

@Component({
  selector: 'app-edit-quest',
  imports: [ReactiveFormsModule],
  templateUrl: './edit-quest.html',
  styleUrl: './edit-quest.css'
})
export class EditQuest {
  private readonly formBuilder = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly questStore = inject(QuestStore);

  readonly questId =
    Number(this.route.snapshot.paramMap.get('id'));

  readonly form = this.formBuilder.nonNullable.group({
    title: [
      '',
      [
        Validators.required,
        Validators.maxLength(200)
      ]
    ],

    description: [''],

    experienceReward: [
      50,
      [
        Validators.required,
        Validators.min(1)
      ]
    ]
  });

  constructor() {
    this.questStore.getQuest(this.questId)
      .subscribe(quest => {

        this.form.patchValue({
          title: quest.title,
          description: quest.description ?? '',
          experienceReward: quest.experienceReward
        });

      });
  }

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    const request: UpdateQuestRequest = {
      title: value.title,
      description: value.description || null,
      experienceReward: value.experienceReward
    };

    this.questStore
      .updateQuest(this.questId, request)
      .subscribe({
        next: () => {
          this.router.navigate(['/quests']);
        }
      });
  }

  cancel() {
    this.router.navigate(['/quests']);
  }
}