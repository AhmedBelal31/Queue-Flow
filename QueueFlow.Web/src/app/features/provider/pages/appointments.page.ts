import { CurrencyPipe, DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastService } from '../../../core/services/toast.service';
import { StatusBadgeComponent } from '../../../shared/components/status-badge.component';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';
import { AppointmentItem } from '../models/provider.models';
import { ProviderWorkspaceService } from '../services/provider-workspace.service';

@Component({
  selector: 'app-provider-appointments-page',
  standalone: true,
  imports: [FormsModule, DatePipe, CurrencyPipe, StatusBadgeComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-6">
      <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'nav.appointments' | t }}</p>
          <h1 class="text-3xl font-extrabold text-[#1C1917] mt-1">{{ 'appts.title' | t }}</h1>
        </div>

        <div class="flex items-center gap-2">
          <input type="date" [(ngModel)]="filterDate" (change)="load()" class="rounded-xl border border-[#EAE5DC] bg-white px-3 py-2 text-xs" />
          <button type="button" (click)="filterDate = ''; load()" class="rounded-xl border border-[#EAE5DC] bg-white px-3 py-2 text-xs font-semibold cursor-pointer">{{ 'common.refresh' | t }}</button>
        </div>
      </div>

      @if (appointments().length === 0) {
        <div class="rounded-2xl border border-dashed border-[#EAE5DC] bg-white p-12 text-center text-sm text-[#78716C]">
          {{ 'appts.noAppointments' | t }}
        </div>
      } @else {
        <div class="space-y-3">
          @for (a of appointments(); track a.id) {
            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-5 flex flex-col md:flex-row md:items-center justify-between gap-4">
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

              <div class="flex flex-wrap gap-2">
                <button type="button" (click)="setStatus(a.id, 2)" class="rounded-lg border border-[#EAE5DC] px-3 py-1.5 text-xs font-semibold hover:border-[#1B4332] cursor-pointer">{{ 'myAppts.confirm' | t }}</button>
                <button type="button" (click)="setStatus(a.id, 3)" class="rounded-lg bg-[#D96B43] px-3 py-1.5 text-xs font-semibold text-white cursor-pointer">{{ 'queues.start' | t }}</button>
                <button type="button" (click)="setStatus(a.id, 4)" class="rounded-lg bg-[#1B4332] px-3 py-1.5 text-xs font-semibold text-[#FBF9F5] cursor-pointer">{{ 'queues.complete' | t }}</button>
                <button type="button" (click)="setStatus(a.id, 6)" class="rounded-lg border border-[#EAE5DC] px-3 py-1.5 text-xs font-semibold text-[#991B1B] cursor-pointer">{{ 'queues.noShow' | t }}</button>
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

  readonly appointments = signal<AppointmentItem[]>([]);
  filterDate = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.service.getProviderAppointments(this.filterDate || undefined).subscribe((list) => {
      this.appointments.set(list);
    });
  }

  setStatus(id: string, status: number): void {
    this.service.updateAppointmentStatus(id, status).subscribe(() => {
      this.toast.success('Appointment status updated');
      this.load();
    });
  }
}
