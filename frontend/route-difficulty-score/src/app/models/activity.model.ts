import { DifficultyScore } from './difficulty-score.model';

export interface Activity {
  id: number;
  stravaActivityId: number;
  name: string;
  distanceMeters: number;
  elevationGainMeters: number;
  movingTimeSeconds: number;
  averageSpeed: number;
  startDate: string;
  difficultyScore?: DifficultyScore;
}
