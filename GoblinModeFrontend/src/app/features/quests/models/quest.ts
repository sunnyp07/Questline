export interface Quest {
  id: number;
  aspNetUserId: number;
  title: string;
  description: string | null;
  experienceReward: number;
  status: number;
  createdAt: string;
  completedAt: string | null;
}