export interface Player {
  id: number;
  username: string;
  level: number;
  totalExperience: number;
  currentXp: number;
  xpNeeded: number;
  isMaxLevel: boolean;
}