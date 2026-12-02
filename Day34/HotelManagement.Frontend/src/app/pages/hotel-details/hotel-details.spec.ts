import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, convertToParamMap, Router } from '@angular/router';
import { Observable, of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';

import { Hotel, RoomAvailability } from '../../core/models/models';
import { AuthService } from '../../core/services/auth';
import { BookingService } from '../../core/services/booking';
import { HotelService } from '../../core/services/hotel';
import { RoomInventoryService } from '../../core/services/room-inventory';
import { HotelDetails } from './hotel-details';

describe('HotelDetails', () => {
  let page: HotelDetails;
  let getById: ReturnType<typeof vi.fn<(id: number) => Observable<Hotel>>>;
  let checkAvailability: ReturnType<typeof vi.fn<(hotelId: number, checkIn: string, checkOut: string, guests: number) => Observable<RoomAvailability[]>>>;
  let createBooking: ReturnType<typeof vi.fn>;
  let isLoggedIn: ReturnType<typeof vi.fn<() => boolean>>;
  let router: { navigate: ReturnType<typeof vi.fn>; url: string };
  let activatedRoute: {
    snapshot: {
      paramMap: ReturnType<typeof convertToParamMap>;
      queryParamMap: ReturnType<typeof convertToParamMap>;
    };
  };

  const hotel: Hotel = {
    hotelId: 7,
    name: 'Seaside Hotel',
    description: 'Ocean view',
    address: '1 Beach Road',
    city: 'Goa',
    state: 'Goa',
    country: 'India',
    starRating: 5,
    contactNumber: '1234567890',
    isActive: true,
    images: [],
    amenities: ['Wi-Fi'],
  };

  const room: RoomAvailability = {
    roomTypeId: 3,
    roomTypeName: 'Deluxe',
    pricePerNight: 250,
    capacity: 2,
    availableRooms: 2,
    dailyAvailability: [],
  };

  beforeEach(() => {
    getById = vi.fn<(id: number) => Observable<Hotel>>();
    checkAvailability = vi.fn<
      (hotelId: number, checkIn: string, checkOut: string, guests: number) => Observable<RoomAvailability[]>
    >();
    createBooking = vi.fn();
    isLoggedIn = vi.fn<() => boolean>();
    router = { navigate: vi.fn().mockResolvedValue(true), url: '/hotels/7' };
    activatedRoute = {
      snapshot: {
        paramMap: convertToParamMap({ id: '7' }),
        queryParamMap: convertToParamMap({
          checkIn: '2027-01-10',
          checkOut: '2027-01-12',
          guests: '2',
        }),
      },
    };

    TestBed.configureTestingModule({
      providers: [
        { provide: ActivatedRoute, useValue: activatedRoute },
        { provide: Router, useValue: router },
        { provide: HotelService, useValue: { getById } },
        { provide: RoomInventoryService, useValue: { checkAvailability } },
        { provide: BookingService, useValue: { create: createBooking } },
        { provide: AuthService, useValue: { isLoggedIn } },
      ],
    });

    page = TestBed.runInInjectionContext(() => new HotelDetails());
  });

  it('loads the hotel and availability on initialization', () => {
    getById.mockReturnValue(of(hotel));
    checkAvailability.mockReturnValue(of([room]));

    page.ngOnInit();

    expect(page.hotel()).toEqual(hotel);
    expect(page.loading()).toBe(false);
    expect(page.rooms()).toEqual([room]);
    expect(checkAvailability).toHaveBeenCalledWith(7, '2027-01-10', '2027-01-12', 2);
  });

  it('calculates nights, selected count, and total', () => {
    page.checkIn = '2027-01-10';
    page.checkOut = '2027-01-12';
    page.rooms.set([room]);
    page.quantities = { 3: 2 };

    expect(page.nights).toBe(2);
    expect(page.selectedCount).toBe(2);
    expect(page.total).toBe(1000);
  });

  it('redirects unauthenticated users to login', () => {
    isLoggedIn.mockReturnValue(false);

    page.book();

    expect(router.navigate).toHaveBeenCalledWith(['/login'], {
      queryParams: { returnUrl: '/hotels/7' },
    });
  });

  it('creates a booking with selected room quantities', () => {
    isLoggedIn.mockReturnValue(true);
    page.hotelId = 7;
    page.checkIn = '2027-01-10';
    page.checkOut = '2027-01-12';
    page.rooms.set([room]);
    page.quantities = { 3: 1 };
    createBooking.mockReturnValue(of({}));

    page.book();

    expect(createBooking).toHaveBeenCalledWith({
      hotelId: 7,
      checkInDate: '2027-01-10',
      checkOutDate: '2027-01-12',
      items: [{ roomTypeId: 3, quantity: 1 }],
    });
    expect(router.navigate).toHaveBeenCalledWith(['/my-bookings'], {
      queryParams: { booked: 1 },
    });
  });

  it('shows hotel and availability errors', () => {
    getById.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 404, error: { message: 'Hotel not found.' } })),
    );

    page.ngOnInit();
    expect(page.loading()).toBe(false);
    expect(page.error()).toBe('Hotel not found.');

    getById.mockReturnValue(of(hotel));
    checkAvailability.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 500, error: { message: 'Availability unavailable.' } })),
    );

    page.ngOnInit();
    expect(page.roomsError()).toBe('Availability unavailable.');
    expect(page.loadingRooms()).toBe(false);
  });

  it('rejects invalid date ranges', () => {
    page.checkIn = '2027-01-12';
    page.checkOut = '2027-01-10';

    page.checkAvailability();

    expect(page.roomsError()).toBe('Check-out must be after check-in.');
    expect(page.rooms()).toEqual([]);
  });
});
