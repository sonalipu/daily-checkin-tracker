import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AttendanceRecord } from './models/attendance.models';
import { AttendanceService } from './services/attendance.service';

@Component({
  selector: 'app-root',
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {
  userName = '';
  records: AttendanceRecord[] = [];
  errorMessage = '';
  isLoading = false;

  constructor(private readonly attendanceService: AttendanceService) {}

  ngOnInit(): void {
    this.loadRecords();
  }

  onCheckIn(): void {
    const userName = this.userName.trim();
    if (!userName) {
      this.errorMessage = 'User name is required.';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.attendanceService.checkIn(userName).subscribe({
      next: () => {
        this.userName = userName;
        this.loadRecords();
      },
      error: (error) => {
        this.errorMessage = this.getErrorMessage(error);
        this.isLoading = false;
      },
    });
  }

  onCheckOut(): void {
    const userName = this.userName.trim();
    if (!userName) {
      this.errorMessage = 'User name is required.';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.attendanceService.checkOut(userName).subscribe({
      next: () => {
        this.userName = userName;
        this.loadRecords();
      },
      error: (error) => {
        this.errorMessage = this.getErrorMessage(error);
        this.isLoading = false;
      },
    });
  }

  trackRecord(index: number, record: AttendanceRecord): string {
    return `${record.userName}-${record.workDate}-${index}`;
  }

  private loadRecords(): void {
    this.attendanceService.getRecords().subscribe({
      next: (records) => {
        this.records = records;
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage = this.getErrorMessage(error);
        this.isLoading = false;
      },
    });
  }

  private getErrorMessage(error: unknown): string {
    if (typeof error === 'object' && error !== null && 'error' in error) {
      const typedError = error as { error?: unknown };
      if (typeof typedError.error === 'string') {
        return typedError.error;
      }
    }

    return 'Something went wrong. Please try again.';
  }
}
