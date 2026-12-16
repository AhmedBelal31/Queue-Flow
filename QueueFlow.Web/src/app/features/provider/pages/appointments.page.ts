import { CurrencyPipe, DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { I18nService } from '../../../core/services/i18n.service';
import { ToastService } from '../../../core/services/toast.service';
import { StatusBadgeComponent } from '../../../shared/components/status-badge.component';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';
import { AppointmentItem } from '../models/provider.models';
import { ProviderWorkspaceService } from '../services/provider-workspace.service';

interface HourSlot {
  hour: number;
  label: string;
  booking: AppointmentItem | null;
}

@Component({
  selector: 'app-provider-appointments-page',
  standalone: true,
  imports: [FormsModule, DatePipe, CurrencyPipe, StatusBadgeComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-6">
      <!-- Header -->
      <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'nav.appointments' | t }}</p>
          <h1 class="text-3xl font-extrabold text-[#1C1917] mt-1">{{ 'appts.title' | t }}</h1>
        </div>

        <div class="flex items-center gap-2">
          <input
            type="date"
            [(ngModel)]="filterDate"
            (change)="load()"
            class="rounded-xl border border-[#EAE5DC] bg-white px-3 py-2 text-xs font-medium"
          />
          <button
            type="button"
            (click)="filterDate = ''; load()"
            class="btn-tactile rounded-xl border border-[#EAE5DC] bg-white px-3.5 py-2 text-xs font-semibold hover:border-[#1B4332] cursor-pointer"
          >
            {{ 'common.refresh' | t }}
          </button>
        </div>
      </div>

      <!-- Summary KPI Filter Pills -->
      <div class="grid grid-cols-2 sm:grid-cols-4 gap-3">
        <button
          type="button"
          (click)="statusFilter.set('All')"
          class="card-interactive rounded-2xl border p-4 text-start cursor-pointer"
          [class]="statusFilter() === 'All' ? 'border-[#1B4332] bg-[#1B4332] text-[#FBF9F5]' : 'border-[#EAE5DC] bg-white text-[#1C1917]'"
        >
          <p class="text-[11px] font-semibold opacity-75">{{ i18n.isRtl() ? 'كل المواعيد' : 'All Bookings' }}</p>
          <p class="text-2xl font-extrabold tabular-nums mt-1">{{ appointments().length }}</p>
        </button>

        <button
          type="button"
          (click)="statusFilter.set('Confirmed')"
          class="card-interactive rounded-2xl border p-4 text-start cursor-pointer"
          [class]="statusFilter() === 'Confirmed' ? 'border-[#1B4332] bg-[#E9F0EC] text-[#1B4332]' : 'border-[#EAE5DC] bg-white text-[#1C1917]'"
        >
          <p class="text-[11px] font-semibold opacity-75">{{ 'status.Confirmed' | t }}</p>
          <p class="text-2xl font-extrabold tabular-nums mt-1 text-[#1B4332]">{{ countBy('Confirmed') }}</p>
        </button>

        <button
          type="button"
          (click)="statusFilter.set('InProgress')"
          class="card-interactive rounded-2xl border p-4 text-start cursor-pointer"
          [class]="statusFilter() === 'InProgress' ? 'border-[#D96B43] bg-[#FCEEE8] text-[#C25832]' : 'border-[#EAE5DC] bg-white text-[#1C1917]'"
        >
          <p class="text-[11px] font-semibold opacity-75">{{ 'status.InProgress' | t }}</p>
          <p class="text-2xl font-extrabold tabular-nums mt-1 text-[#D96B43]">{{ countBy('InProgress') }}</p>
        </button>

        <button
          type="button"
          (click)="statusFilter.set('Completed')"
          class="card-interactive rounded-2xl border p-4 text-start cursor-pointer"
          [class]="statusFilter() === 'Completed' ? 'border-[#1B4332] bg-[#E9F0EC] text-[#1B4332]' : 'border-[#EAE5DC] bg-white text-[#1C1917]'"
        >
          <p class="text-[11px] font-semibold opacity-75">{{ 'status.Completed' | t }}</p>
          <p class="text-2xl font-extrabold tabular-nums mt-1 text-[#1B4332]">{{ countBy('Completed') }}</p>
        </button>
      </div>

      <!-- Visual Daily Schedule Grid (Booked vs Free Slots) -->
      <section class="rounded-2xl border border-[#EAE5DC] bg-white p-5 space-y-3">
        <div class="flex flex-wrap items-center justify-between gap-2">
          <div>
            <h2 class="text-sm font-bold text-[#1C1917]">
              {{ i18n.isRtl() ? 'جدول اليوم — المواعيد المحجوزة والفاضية' : 'Daily Slot Overview — Booked vs. Free' }}
            </h2>
            <p class="text-xs text-[#78716C]">{{ activeScheduleDate() }}</p>
          </div>
          <div class="flex items-center gap-4 text-[11px] font-semibold">
            <span class="inline-flex items-center gap-1.5 text-[#1B4332]">
              <span class="h-2.5 w-2.5 rounded-sm bg-[#1B4332]"></span>
              {{ i18n.isRtl() ? 'محجوز' : 'Booked' }}
            </span>
            <span class="inline-flex items-center gap-1.5 text-[#78716C]">
              <span class="h-2.5 w-2.5 rounded-sm border border-dashed border-[#A8A29E] bg-[#FBF9F5]"></span>
              {{ i18n.isRtl() ? 'فاضي' : 'Free' }}
            </span>
          </div>
        </div>

        <div class="grid grid-cols-3 sm:grid-cols-4 md:grid-cols-6 gap-2.5">
          @for (slot of dailySlots(); track slot.hour) {
            <div
              class="rounded-xl p-3 text-xs transition-all"
              [class]="slot.booking
                ? 'bg-[#1B4332] text-[#FBF9F5] shadow-sm'
                : 'border border-dashed border-[#EAE5DC] bg-[#FBF9F5] text-[#78716C]'"
            >
              <p class="font-bold tabular-nums" dir="ltr">{{ slot.label }}</p>
              @if (slot.booking; as b) {
                <p class="mt-1 font-semibold truncate text-[11px]">{{ b.customerName }}</p>
                <p class="text-[10px] opacity-75 truncate">{{ ('status.' + b.status) | t }}</p>
              } @else {
                <p class="mt-1 text-[11px] opacity-65">{{ i18n.isRtl() ? 'متاح للحجز' : 'Available' }}</p>
              }
            </div>
          }
        </div>
      </section>

      <!-- Appointments Cards with Contextual Next-Step Buttons -->
      @if (filteredAppointments().length === 0) {
        <div class="rounded-2xl border border-dashed border-[#EAE5DC] bg-white p-12 text-center text-sm text-[#78716C]">
          {{ 'appts.noAppointments' | t }}
        </div>
      } @else {
        <div class="space-y-3">
          @for (a of filteredAppointments(); track a.id) {
            <div class="card-interactive animate-fade-up rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-5 flex flex-col md:flex-row md:items-center justify-between gap-4">
              <div class="space-y-1">
                <div class="flex items-center gap-2.5">
                  <span class="text-base font-bold text-[#1C1917]">{{ a.customerName }}</span>
                  <app-status-badge [status]="a.status" />
                </div>
                <p class="text-xs text-[#78716C]">
                  {{ a.serviceName }} · {{ a.employeeName || '-' }} · {{ a.priceAtBooking | currency:'EGP ':'symbol':'1.0-0' }}
                </p>
                <p class="text-xs font-semibold text-[#1B4332] tabular-nums">
                  {{ a.appointmentDate | date:'medium' }}
                </p>
              </div>

              <!-- Smart Contextual Actions (Only Valid Next Step!) -->
              <div class="flex flex-wrap items-center gap-2">
                @if (a.status === 'Pending') {
                  <button type="button" (click)="setStatus(a.id, 2)" class="btn-tactile rounded-xl bg-[#1B4332] px-4 py-2 text-xs font-semibold text-[#FBF9F5] cursor-pointer">
                    {{ 'myAppts.confirm' | t }}
                  </button>
                  <button type="button" (click)="setStatus(a.id, 5)" class="btn-tactile rounded-xl border border-[#EAE5DC] px-3.5 py-2 text-xs font-semibold text-[#991B1B] cursor-pointer">
                    {{ 'common.cancel' | t }}
                  </button>
                } @else if (a.status === 'Confirmed') {
                  <button type="button" (click)="setStatus(a.id, 3)" class="btn-tactile rounded-xl bg-[#D96B43] px-4 py-2 text-xs font-semibold text-white hover:bg-[#C25832] cursor-pointer">
                    {{ 'queues.start' | t }}
                  </button>
                  <button type="button" (click)="setStatus(a.id, 6)" class="btn-tactile rounded-xl border border-[#EAE5DC] px-3.5 py-2 text-xs font-semibold text-[#991B1B] cursor-pointer">
                    {{ 'queues.noShow' | t }}
                  </button>
                } @else if (a.status === 'InProgress') {
                  <button type="button" (click)="setStatus(a.id, 4)" class="btn-tactile rounded-xl bg-[#1B4332] px-4 py-2 text-xs font-semibold text-[#FBF9F5] cursor-pointer">
                    {{ 'queues.complete' | t }} ✓
                  </button>
                  <button type="button" (click)="setStatus(a.id, 6)" class="btn-tactile rounded-xl border border-[#EAE5DC] px-3.5 py-2 text-xs font-semibold text-[#991B1B] cursor-pointer">
                    {{ 'queues.noShow' | t }}
                  </button>
                } @else {
                  <span class="text-xs font-semibold text-[#78716C] px-2">
                    {{ i18n.isRtl() ? 'منتهي' : 'Finished' }}
                  </span>
                }
              </div>
            </div>
          }
        </div>
      }
    </div>
  `
})
export class ProviderAppointmentsPage implements OnInit {
  private readonly service = inject(ProviderWorkspaceService);
  private readonly toast = inject(ToastService);
  readonly i18n = inject(I18nService);

  readonly appointments = signal<AppointmentItem[]>([]);
  readonly statusFilter = signal<string>('All');
  filterDate = '';

  readonly filteredAppointments = computed(() => {
    const f = this.statusFilter();
    const list = this.appointments();
    return f === 'All' ? list : list.filter((a) => a.status === f);
  });

  readonly activeScheduleDate = computed(() => {
    if (this.filterDate) return this.filterDate;
    const first = this.appointments()[0];
    return first ? first.appointmentDate.slice(0, 10) : new Date().toISOString().slice(0, 10);
  });

  readonly dailySlots = computed<HourSlot[]>(() => {
    const targetDate = this.activeScheduleDate();
    const dayBookings = this.appointments().filter(
      (a) => a.appointmentDate.startsWith(targetDate) && a.status !== 'Cancelled' && a.status !== 'Expired'
    );

    const hours = [9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20];
    return hours.map((hour) => {
      const hh = hour.toString().padStart(2, '0');
      const booking =
        dayBookings.find((b) => {
          const timePart = b.appointmentDate.split('T')[1] ?? '';
          return timePart.startsWith(`${hh}:`);
        }) ?? null;

      return {
        hour,
        label: `${hh}:00`,
        booking
      };
    });
  });

  ngOnInit(): void {
    this.load();
  }

  countBy(status: string): number {
    return this.appointments().filter((a) => a.status === status).length;
  }

  load(): void {
    this.service.getProviderAppointments(this.filterDate || undefined).subscribe((list) => {
      this.appointments.set(list);
    });
  }

  setStatus(id: string, status: number): void {
    this.service.updateAppointmentStatus(id, status).subscribe(() => {
      this.toast.success(
        this.i18n.isRtl() ? 'تم تحديث حالة الميعاد ✓' : 'Appointment status updated ✓'
      );
      this.load();
    });
  }
}
