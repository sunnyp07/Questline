export interface CreateQuestRequest {
  userId: number;
  title: string;
  description: string | null;
  experienceReward: number;
}