export interface Point {
  X: number;
  Y: number;
}

export interface Outline {
  Points: Point[];
}

export interface IProfileRequest {
  Outline: Outline;
}
