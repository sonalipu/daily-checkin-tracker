export enum AttendanceStatus {
  Active = 1,
  Completed = 2,
}

export interface CheckInRequest {
  userName: string;
}

export interface CheckOutRequest {
  userName: string;
}

export interface AttendanceRecord {
  userName: string;
  workDate: string;
  checkInTime: string;
  checkOutTime: string | null;
  durationMinutes: number | null;
  status: AttendanceStatus;
}
