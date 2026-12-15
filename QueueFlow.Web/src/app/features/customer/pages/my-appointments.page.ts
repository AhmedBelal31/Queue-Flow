import { CurrencyPipe, DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { ToastService } from '../../../core/services/toast.service';
import { StatusBadgeComponent } from '../../../shared/components/status-badge.component';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';
import { AppointmentItem } from '../../provider/models/provider.models';
import { ProviderWorkspaceService } from '../../provider/services/provider-workspace.service';

@Component({
  selector: 'app-customer-appointments-page',
  standalone: true,
  imports: [DatePipe, CurrencyPipe, StatusBadgeComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-6">
      <div class="flex items-end justify-between">
        <div>
          <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'nav.myAppointments' | t }}</p>
          <h1 class="text-3xl font-extrabold text-[#1C1917] mt-1">{{ 'myAppts.title' | t }}</h1>
        </div>
        <button type="button" (click)="load()" class="rounded-xl border border-[#EAE5DC] bg-white px-4 py-2 text-xs font-semibold hover:border-[#1B4332] cursor-pointer">
          {{ 'common.refresh' | t }}
        </button>
      </div>

      @if (appointments().length === 0) {
        <div class="rounded-2xl border border-dashed border-[#EAE5DC] bg-white p-12 text-center text-sm text-[#78716C]">
          {{ 'myAppts.noAppointments' | t }}
        </div>
      } @else {
        <div class="space-y-3">
          @for (a of appointments(); track a.id) {
            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-5 flex flex-col sm:flex-row sm:items-center justify-between gap-4">
              <div class="space-y-1">
                <div class="flex items-center gap-2.5">
                  <span class="text-base font-bold text-[#1C1917]">{{ a.serviceName }}</span>
                  <app-status-badge [status]="a.status" />
                </div>
                <p class="text-xs text-[#78716C]">
                  {{ a.employeeName || ('myAppts.assignedStaff' | t) }} · {{ a.priceAtBooking | currency:'EGP ':'symbol':'1.0-0' }}
                </p>
                <p class="text-xs font-semibold text-[#1B4332] tabular-nums">
                  {{ a.appointmentDate | date:'medium' }}
                </p>
                @if (a.status === 'Pending' && a.holdExpiresAt) {
                  <p class="text-xs font-semibold text-[#D96B43]">
                    {{ 'myAppts.holdExpires' | t }} {{ a.holdExpiresAt | date:'shortTime' }}
                  </p>
                }
              </div>

              <div class="flex items-center gap-2">
                @if (a.status === 'Pending') {
                  <button type="button" (click)="confirm(a.id)" class="rounded-xl bg-[#1B4332] px-4 py-2 text-xs font-semibold text-[#FBF9F5] cursor-pointer">
                    {{ 'myAppts.confirm' | t }}
                  </button>
                }
                @if (a.status === 'Pending' || a.status === 'Confirmed') {
                  <button type="button" (click)="cancel(a.id)" class="rounded-xl border border-[#EAE5DC] px-4 py-2 text-xs font-semibold text-[#991B1B] cursor-pointer">
                    {{ 'myAppts.cancel' | t }}
                  </button>
                }
              </div>
            </div>
          }
        </div>
      }
    </div>
  `
})
export class CustomerAppointmentsPage implements OnInit {
  private readonly service = inject(ProviderWorkspaceService);
  private readonly toast = inject(ToastService);

  readonly appointments = signal<AppointmentItem[]>([]);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.service.getMyAppointments().subscribe((list) => this.appointments.set(list));
  }

  confirm(id: string): void {
    this.service.confirmAppointment(id).subscribe(() => {
      this.toast.success('Appointment confirmed!');
      this.load();
    });
  }

  cancel(id: string): void {
    this.service.cancelAppointment(id).subscribe(() => {
      this.toast.info('Appointment cancelled');
      this.load();
    });
  }
}
