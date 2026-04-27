import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AttendanceRecord, CheckInRequest, CheckOutRequest } from '../models/attendance.models';

@Injectable({ providedIn: 'root' })
export class AttendanceService {
  private readonly baseUrl = 'http://localhost:5154/api/attendance';

  constructor(private readonly http: HttpClient) {}

  checkIn(userName: string): Observable<AttendanceRecord> {
    const payload: CheckInRequest = { userName };
    return this.http.post<AttendanceRecord>(`${this.baseUrl}/check-in`, payload);
  }

  checkOut(userName: string): Observable<AttendanceRecord> {
    const payload: CheckOutRequest = { userName };
    return this.http.post<AttendanceRecord>(`${this.baseUrl}/check-out`, payload);
  }

  getRecords(): Observable<AttendanceRecord[]> {
    return this.http.get<AttendanceRecord[]>(this.baseUrl);
  }
}
