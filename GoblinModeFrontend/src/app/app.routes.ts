import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'dashboard',
    pathMatch: 'full'
  },

  {
    path: 'dashboard',
    loadComponent: () =>
      import('./features/dashboard/dashboard')
        .then(m => m.Dashboard)
  },

  {
    path: 'quests',
    loadComponent: () =>
      import('./features/quests/quest-list/quest-list')
        .then(m => m.QuestList)
  },

  {
    path: 'quests/:id/edit',
    loadComponent: () =>
      import('./features/quests/edit-quest/edit-quest')
        .then(m => m.EditQuest)
  },

  {
    path: 'create-quest',
    loadComponent: () =>
      import('./features/quests/create-quest/create-quest')
        .then(m => m.CreateQuest)
  },

  {
    path: 'profile',
    loadComponent: () =>
      import('./features/player/player-profile/player-profile')
        .then(m => m.PlayerProfile)
  }
];