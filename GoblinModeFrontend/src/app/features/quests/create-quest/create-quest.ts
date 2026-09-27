import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CreateQuestRequest } from '../models/create-quest-request';
import { QuestStore } from '../data-access/quest-store';
import { Router } from '@angular/router';

@Component({
  selector: 'app-create-quest',
  imports: [
    ReactiveFormsModule,
  ],
  templateUrl: './create-quest.html',
  styleUrl: './create-quest.css',
})

export class CreateQuest {

  private readonly formBuilder = inject(FormBuilder);
  private readonly router = inject(Router);
  readonly questStore = inject(QuestStore);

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

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const formValue = this.form.getRawValue();

    const request: CreateQuestRequest = {
      userId: 1,
      title: formValue.title,
      description: formValue.description || null,
      experienceReward: formValue.experienceReward
    };

    this.questStore.createQuest(request).subscribe({
      next: () => {
        this.router.navigate(['/quests']);
      }
    });
  }
}