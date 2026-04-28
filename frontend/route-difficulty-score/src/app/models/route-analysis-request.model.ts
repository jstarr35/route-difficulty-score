export interface RouteAnalysisRequest {
  distanceMeters: number;
  elevationGainMeters: number;
  elevationProfile: number[];
  distanceProfile: number[];
  surfaceType?: string;
  userId: number;
}
