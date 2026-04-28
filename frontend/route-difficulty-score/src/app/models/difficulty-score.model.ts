export interface DifficultyScore {
  id?: number;
  activityId?: number;
  score: number;
  elevationScore: number;
  gradeScore: number;
  weatherScore: number;
  surfaceScore: number;
  effortDeviationScore: number;
  percentileVsHistory: number;
  classification: string;
  comparisonMessage: string;
}
