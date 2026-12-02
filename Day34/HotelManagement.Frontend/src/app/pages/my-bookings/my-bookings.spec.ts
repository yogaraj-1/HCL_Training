import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import { Observable, of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { Booking } from '../../core/models/models';
import { BookingService } from '../../core/services/booking';
import { MyBookings } from './my-bookings';

describe('MyBookings', () => {
  let page: MyBookings;
  let getMine: ReturnType<typeof vi.fn<( ) => Observable<Booking[]>>>;
  let cancelBooking: ReturnType<typeof vi.fn<(id: number) => Observable<void>>>;
  let activatedRoute: { snapshot: { queryParamMap: ReturnType<typeof convertToParamMap> } };

  const booking = (overrides: Partial<Booking> = {}): Booking => ({
    bookingId: 1,
    bookingReference: 'BKG-001',
    hotelId: 10,
    hotelName: 'Grand Hotel',
    userId: 'user-1',
    customerName: 'Alex Customer',
    checkInDate: '2027-01-10',
    checkOutDate: '2027-01-12',
    bookingDate: '2027-01-01',
    totalAmount: 500,
    bookingStatus: 'Confirmed',
    items: [],
    ...overrides,
  });

  beforeEach(() => {
    getMine = vi.fn<() => Observable<Booking[]>>();
    cancelBooking = vi.fn<(id: number) => Observable<void>>();
    activatedRoute = { snapshot: { queryParamMap: convertToParamMap({}) } };

    TestBed.configureTestingModule({
      providers: [
        { provide: BookingService, useValue: { getMine, cancel: cancelBooking } },
        { provide: ActivatedRoute, useValue: activatedRoute },
      ],
    });

    page = TestBed.runInInjectionContext(() => new MyBookings());
  });

  it('loads and sorts bookings by booking date', () => {
    getMine.mockReturnValue(of([
      booking({ bookingId: 1, bookingDate: '2027-01-01' }),
      booking({ bookingId: 2, bookingDate: '2027-01-20' }),
    ]));

    page.ngOnInit();

    expect(page.loading()).toBe(false);
    expect(page.bookings().map((b) => b.bookingId)).toEqual([2, 1]);
  });

  it('shows the booked success message when redirected after booking', () => {
    activatedRoute.snapshot.queryParamMap = convertToParamMap({ booked: '1' });
    getMine.mockReturnValue(of([]));

    page.ngOnInit();

    expect(page.success()).toBe('Your booking has been placed.');
  });

  it('shows an API error and stops loading', () => {
    getMine.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 500, error: { message: 'Could not load bookings.' } })),
    );

    page.load();

    expect(page.loading()).toBe(false);
    expect(page.error()).toBe('Could not load bookings.');
  });

  it('allows pending and confirmed bookings to be cancelled', () => {
    expect(page.canCancel(booking({ bookingStatus: 'pending' }))).toBe(true);
    expect(page.canCancel(booking({ bookingStatus: 'Confirmed' }))).toBe(true);
    expect(page.canCancel(booking({ bookingStatus: 'Cancelled' }))).toBe(false);
  });

  it('cancels a booking and reloads when confirmed', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    cancelBooking.mockReturnValue(of(undefined));
    getMine.mockReturnValue(of([]));

    page.cancel(booking());

    expect(cancelBooking).toHaveBeenCalledWith(1);
    expect(page.success()).toBe('Booking cancelled.');
    expect(getMine).toHaveBeenCalled();
  });
});
