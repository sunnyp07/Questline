import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthStore } from '../../features/auth/data-access/auth-store';

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css',
})
export class Sidebar {
  readonly authStore = inject(AuthStore);

  signOut() {
    // Reloading the page also clears this user's quests from memory
    this.authStore.logout().subscribe(() => window.location.assign('/login'));
  }
}