import { Routes } from '@angular/router';
import { authGuard } from './features/auth/auth-guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full'
  },

  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login')
        .then(m => m.Login)
  },

  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/dashboard/dashboard')
        .then(m => m.Dashboard)
  },

  {
    path: 'quests',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/quests/quest-list/quest-list')
        .then(m => m.QuestList)
  },

  {
    path: 'quests/:id/edit',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/quests/edit-quest/edit-quest')
        .then(m => m.EditQuest)
  },

  {
    path: 'create-quest',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/quests/create-quest/create-quest')
        .then(m => m.CreateQuest)
  },

  {
    path: 'profile',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/player/player-profile/player-profile')
        .then(m => m.PlayerProfile)
  }
];