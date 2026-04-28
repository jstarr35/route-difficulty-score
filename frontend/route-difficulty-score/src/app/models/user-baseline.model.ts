export interface BaselineCluster {
  terrainClusterId: number;
  avgPace: number;
  avgPower: number;
  stdDev: number;
  sampleSize: number;
}

export interface UserBaseline {
  userId: number;
  clusters: BaselineCluster[];
}
