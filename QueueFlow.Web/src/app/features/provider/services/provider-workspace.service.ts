import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ApiResponse, PagedResponse } from '../../../core/models/api-response.model';
import {
  AppointmentItem,
  AvailableSlot,
  DashboardSummary,
  EmployeeItem,
  HolidayItem,
  ProviderItem,
  QueueItem,
  ServiceItem,
  TicketItem,
  WorkingHourItem
} from '../models/provider.models';

@Injectable({ providedIn: 'root' })
export class ProviderWorkspaceService {
  private readonly http = inject(HttpClient);
  private readonly api = environment.apiUrl;

  getDashboardSummary(from?: string, to?: string): Observable<DashboardSummary> {
    let params = new HttpParams();
    if (from) params = params.set('from', from);
    if (to) params = params.set('to', to);
    return this.http
      .get<ApiResponse<DashboardSummary>>(`${this.api}/dashboard/summary`, { params })
      .pipe(map((r) => r.data));
  }

  getProviders(search?: string): Observable<PagedResponse<ProviderItem>> {
    let params = new HttpParams().set('pageSize', '50');
    if (search) params = params.set('search', search);
    return this.http
      .get<ApiResponse<PagedResponse<ProviderItem>>>(`${this.api}/providers`, { params })
      .pipe(map((r) => r.data));
  }

  // Services
  getServices(providerId: string, onlyActive = false): Observable<ServiceItem[]> {
    return this.http
      .get<ApiResponse<ServiceItem[]>>(`${this.api}/services/provider/${providerId}?onlyActive=${onlyActive}`)
      .pipe(map((r) => r.data));
  }

  createService(payload: { name: string; description: string; price: number; durationInMinutes: number }): Observable<ServiceItem> {
    return this.http.post<ApiResponse<ServiceItem>>(`${this.api}/services`, payload).pipe(map((r) => r.data));
  }

  deleteService(id: string): Observable<void> {
    return this.http.delete<void>(`${this.api}/services/${id}`);
  }

  // Employees
  getEmployees(): Observable<EmployeeItem[]> {
    return this.http.get<ApiResponse<EmployeeItem[]>>(`${this.api}/employees`).pipe(map((r) => r.data));
  }

  createEmployee(payload: { fullName: string; jobTitle: string; email: string; password: string }): Observable<EmployeeItem> {
    return this.http.post<ApiResponse<EmployeeItem>>(`${this.api}/employees`, payload).pipe(map((r) => r.data));
  }

  deleteEmployee(id: string): Observable<void> {
    return this.http.delete<void>(`${this.api}/employees/${id}`);
  }

  // Working Hours & Holidays
  getWorkingHours(providerId: string): Observable<WorkingHourItem[]> {
    return this.http
      .get<ApiResponse<WorkingHourItem[]>>(`${this.api}/working-hours/provider/${providerId}`)
      .pipe(map((r) => r.data));
  }

  upsertWorkingHours(days: { dayOfWeek: number; openTime: string; closeTime: string; isClosed: boolean }[]): Observable<WorkingHourItem[]> {
    return this.http
      .put<ApiResponse<WorkingHourItem[]>>(`${this.api}/working-hours`, { days })
      .pipe(map((r) => r.data));
  }

  getHolidays(providerId: string): Observable<HolidayItem[]> {
    return this.http
      .get<ApiResponse<HolidayItem[]>>(`${this.api}/holidays/provider/${providerId}`)
      .pipe(map((r) => r.data));
  }

  createHoliday(payload: { date: string; reason: string }): Observable<HolidayItem> {
    return this.http.post<ApiResponse<HolidayItem>>(`${this.api}/holidays`, payload).pipe(map((r) => r.data));
  }

  deleteHoliday(id: string): Observable<void> {
    return this.http.delete<void>(`${this.api}/holidays/${id}`);
  }

  // Queues & Tickets
  getQueues(providerId: string, date?: string): Observable<QueueItem[]> {
    let params = new HttpParams();
    if (date) params = params.set('date', date);
    return this.http
      .get<ApiResponse<QueueItem[]>>(`${this.api}/queues/provider/${providerId}`, { params })
      .pipe(map((r) => r.data));
  }

  createQueue(payload: { serviceId: string; name: string; queueDate: string; maxCapacity: number | null }): Observable<QueueItem> {
    return this.http.post<ApiResponse<QueueItem>>(`${this.api}/queues`, payload).pipe(map((r) => r.data));
  }

  updateQueueStatus(id: string, status: number): Observable<QueueItem> {
    return this.http
      .patch<ApiResponse<QueueItem>>(`${this.api}/queues/${id}/status`, { status })
      .pipe(map((r) => r.data));
  }

  callNextTicket(queueId: string): Observable<TicketItem> {
    return this.http.post<ApiResponse<TicketItem>>(`${this.api}/tickets/call-next/${queueId}`, {}).pipe(map((r) => r.data));
  }

  startTicket(ticketId: string): Observable<TicketItem> {
    return this.http.patch<ApiResponse<TicketItem>>(`${this.api}/tickets/${ticketId}/start`, {}).pipe(map((r) => r.data));
  }

  completeTicket(ticketId: string): Observable<TicketItem> {
    return this.http.patch<ApiResponse<TicketItem>>(`${this.api}/tickets/${ticketId}/complete`, {}).pipe(map((r) => r.data));
  }

  markTicketNoShow(ticketId: string): Observable<TicketItem> {
    return this.http.patch<ApiResponse<TicketItem>>(`${this.api}/tickets/${ticketId}/no-show`, {}).pipe(map((r) => r.data));
  }

  reassignTicket(ticketId: string, employeeId: string): Observable<TicketItem> {
    return this.http
      .patch<ApiResponse<TicketItem>>(`${this.api}/tickets/${ticketId}/reassign`, { employeeId })
      .pipe(map((r) => r.data));
  }

  // Customer Ticket & Appointment Operations
  joinQueue(queueId: string): Observable<TicketItem> {
    return this.http.post<ApiResponse<TicketItem>>(`${this.api}/tickets/join/${queueId}`, {}).pipe(map((r) => r.data));
  }

  getMyTickets(): Observable<TicketItem[]> {
    return this.http.get<ApiResponse<TicketItem[]>>(`${this.api}/tickets/my`).pipe(map((r) => r.data));
  }

  cancelTicket(ticketId: string): Observable<TicketItem> {
    return this.http.patch<ApiResponse<TicketItem>>(`${this.api}/tickets/${ticketId}/cancel`, {}).pipe(map((r) => r.data));
  }

  getProviderEmployees(providerId: string): Observable<EmployeeItem[]> {
    return this.http
      .get<ApiResponse<EmployeeItem[]>>(`${this.api}/employees/provider/${providerId}`)
      .pipe(map((r) => r.data));
  }

  getAvailableSlots(serviceId: string, employeeId: string, date: string): Observable<AvailableSlot[]> {
    const params = new HttpParams()
      .set('serviceId', serviceId)
      .set('employeeId', employeeId)
      .set('date', date);
    return this.http
      .get<ApiResponse<AvailableSlot[]>>(`${this.api}/appointments/available-slots`, { params })
      .pipe(map((r) => r.data));
  }

  bookAppointment(payload: { serviceId: string; employeeId: string; appointmentDate: string }): Observable<AppointmentItem> {
    return this.http.post<ApiResponse<AppointmentItem>>(`${this.api}/appointments`, payload).pipe(map((r) => r.data));
  }

  confirmAppointment(id: string): Observable<AppointmentItem> {
    return this.http.patch<ApiResponse<AppointmentItem>>(`${this.api}/appointments/${id}/confirm`, {}).pipe(map((r) => r.data));
  }

  cancelAppointment(id: string): Observable<AppointmentItem> {
    return this.http.patch<ApiResponse<AppointmentItem>>(`${this.api}/appointments/${id}/cancel`, {}).pipe(map((r) => r.data));
  }

  getMyAppointments(): Observable<AppointmentItem[]> {
    return this.http.get<ApiResponse<AppointmentItem[]>>(`${this.api}/appointments/my`).pipe(map((r) => r.data));
  }

  getProviderAppointments(date?: string): Observable<AppointmentItem[]> {
    let params = new HttpParams();
    if (date) params = params.set('date', date);
    return this.http
      .get<ApiResponse<AppointmentItem[]>>(`${this.api}/appointments/provider`, { params })
      .pipe(map((r) => r.data));
  }

  updateAppointmentStatus(id: string, status: number): Observable<AppointmentItem> {
    return this.http
      .patch<ApiResponse<AppointmentItem>>(`${this.api}/appointments/${id}/status`, { status })
      .pipe(map((r) => r.data));
  }
}
