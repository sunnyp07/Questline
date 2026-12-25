import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthStore } from '../data-access/auth-store';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private readonly formBuilder = inject(FormBuilder);
  private readonly router = inject(Router);
  readonly authStore = inject(AuthStore);

  // false = sign in, true = create account
  readonly isRegistering = signal(false);

  readonly form = this.formBuilder.nonNullable.group({
    username: ['', Validators.required],
    password: ['', Validators.required]
  });

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const credentials = this.form.getRawValue();

    const request = this.isRegistering()
      ? this.authStore.register(credentials)
      : this.authStore.login(credentials);

    request.subscribe({
      next: () => this.router.navigate(['/quests']),
      error: () => {} // the store already saved the message to show
    });
  }

  switchMode() {
    this.isRegistering.update(value => !value);
    this.authStore.clearError();
  }
}