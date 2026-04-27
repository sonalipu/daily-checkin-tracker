import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { App } from './app';
import { AttendanceService } from './services/attendance.service';

describe('App', () => {
  const attendanceServiceMock = {
    getRecords: jasmine.createSpy('getRecords').and.returnValue(of([])),
    checkIn: jasmine.createSpy('checkIn').and.returnValue(of(null)),
    checkOut: jasmine.createSpy('checkOut').and.returnValue(of(null)),
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [{ provide: AttendanceService, useValue: attendanceServiceMock }],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should render heading', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('h1')?.textContent).toContain('Daily Check-In Tracker');
  });
});
