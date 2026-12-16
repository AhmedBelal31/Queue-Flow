import { CurrencyPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DashboardSummary } from '../models/provider.models';
import { ProviderWorkspaceService } from '../services/provider-workspace.service';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';

@Component({
  selector: 'app-provider-overview-page',
  standalone: true,
  imports: [FormsModule, CurrencyPipe, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-8">
      <!-- Page Header -->
      <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'nav.overview' | t }}</p>
          <h1 class="text-3xl font-extrabold text-[#1C1917] mt-1">{{ 'overview.title' | t }}</h1>
        </div>

        <div class="flex items-center gap-2.5">
          <input
            type="date"
            [(ngModel)]="fromDate"
            class="rounded-xl border border-[#EAE5DC] bg-[#FFFFFF] px-3 py-2 text-xs font-medium text-[#1C1917]"
          />
          <span class="text-xs text-[#78716C]">→</span>
          <input
            type="date"
            [(ngModel)]="toDate"
            class="rounded-xl border border-[#EAE5DC] bg-[#FFFFFF] px-3 py-2 text-xs font-medium text-[#1C1917]"
          />
          <button
            type="button"
            (click)="load()"
            class="rounded-xl bg-[#1B4332] px-4 py-2 text-xs font-semibold text-[#FBF9F5] hover:bg-[#143326] transition-colors cursor-pointer"
          >
            {{ 'common.refresh' | t }}
          </button>
        </div>
      </div>

      @if (loading()) {
        <div class="grid sm:grid-cols-2 lg:grid-cols-4 gap-4">
          @for (i of [1,2,3,4]; track i) {
            <div class="h-28 rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] animate-pulse"></div>
          }
        </div>
      } @else if (summary(); as s) {
        <!-- KPI Cards -->
        <div class="grid sm:grid-cols-2 lg:grid-cols-4 gap-4">
          <div class="card-interactive animate-fade-up rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-5">
            <p class="text-xs font-semibold uppercase tracking-wider text-[#78716C]">{{ 'overview.totalTickets' | t }}</p>
            <p class="text-3xl font-extrabold text-[#1B4332] tabular-nums mt-2">{{ s.tickets.total }}</p>
            <p class="text-xs text-[#78716C] mt-1">{{ s.tickets.completed }} {{ 'overview.completed' | t }} · {{ s.tickets.waiting }} {{ 'overview.waiting' | t }}</p>
          </div>

          <div class="card-interactive animate-fade-up delay-100 rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-5">
            <p class="text-xs font-semibold uppercase tracking-wider text-[#78716C]">{{ 'overview.appointments' | t }}</p>
            <p class="text-3xl font-extrabold text-[#1C1917] tabular-nums mt-2">{{ s.appointments.total }}</p>
            <p class="text-xs text-[#78716C] mt-1">{{ s.appointments.confirmed }} {{ 'overview.confirmed' | t }} · {{ s.appointments.completed }} {{ 'overview.completed' | t }}</p>
          </div>

          <div class="card-interactive animate-fade-up delay-200 rounded-2xl border border-[#EAE5DC] bg-[#1B4332] p-5 text-[#FBF9F5]">
            <p class="text-xs font-semibold uppercase tracking-wider text-[#FBF9F5]/70">{{ 'overview.revenue' | t }}</p>
            <p class="text-3xl font-extrabold tabular-nums mt-2">{{ s.appointments.totalRevenue | currency:'EGP ':'symbol':'1.0-0' }}</p>
            <p class="text-xs text-[#FBF9F5]/70 mt-1">{{ s.fromDate }} → {{ s.toDate }}</p>
          </div>

          <div class="card-interactive animate-fade-up delay-300 rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-5">
            <p class="text-xs font-semibold uppercase tracking-wider text-[#78716C]">{{ 'overview.noShowRate' | t }}</p>
            <p class="text-3xl font-extrabold text-[#D96B43] tabular-nums mt-2">{{ s.tickets.noShowRatePercent }}%</p>
            <p class="text-xs text-[#78716C] mt-1">{{ s.tickets.noShow }} {{ 'overview.noShows' | t }} · {{ s.tickets.expired }} {{ 'overview.expired' | t }}</p>
          </div>
        </div>

        <!-- Two-Column Breakdown -->
        <div class="grid lg:grid-cols-2 gap-6">
          <!-- Employee Performance -->
          <div class="rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-4">
            <h2 class="text-lg font-bold text-[#1C1917]">{{ 'overview.staffPerf' | t }}</h2>
            @if (s.employeePerformance.length === 0) {
              <p class="text-sm text-[#78716C] py-4">{{ 'overview.noStaff' | t }}</p>
            } @else {
              <div class="space-y-3">
                @for (emp of s.employeePerformance; track emp.employeeId) {
                  <div class="card-interactive rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-3 space-y-2">
                    <div class="flex items-center justify-between">
                      <div>
                        <p class="text-sm font-semibold text-[#1C1917]">{{ emp.fullName }}</p>
                        <p class="text-xs text-[#78716C]">{{ emp.ticketsCompleted }} {{ 'overview.ticketsLabel' | t }} · {{ emp.appointmentsCompleted }} {{ 'overview.appointmentsLabel' | t }}</p>
                      </div>
                      <span class="text-sm font-bold text-[#1B4332] tabular-nums">
                        {{ emp.revenueGenerated | currency:'EGP ':'symbol':'1.0-0' }}
                      </span>
                    </div>
                    <div class="h-1.5 w-full rounded-full bg-[#EAE5DC] overflow-hidden">
                      <div
                        class="animate-bar h-full rounded-full bg-[#1B4332]"
                        [style.width.%]="Math.min(100, Math.max(12, (emp.ticketsCompleted + emp.appointmentsCompleted) * 18))"
                      ></div>
                    </div>
                  </div>
                }
              </div>
            }
          </div>

          <!-- Top Services -->
          <div class="rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-4">
            <h2 class="text-lg font-bold text-[#1C1917]">{{ 'overview.topServices' | t }}</h2>
            @if (s.topServices.length === 0) {
              <p class="text-sm text-[#78716C] py-4">{{ 'overview.noServices' | t }}</p>
            } @else {
              <div class="space-y-3">
                @for (svc of s.topServices; track svc.serviceId) {
                  <div class="flex items-center justify-between rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-3">
                    <div>
                      <p class="text-sm font-semibold text-[#1C1917]">{{ svc.serviceName }}</p>
                      <p class="text-xs text-[#78716C]">{{ svc.totalTickets }} {{ 'overview.ticketsLabel' | t }} · {{ svc.totalAppointments }} {{ 'overview.appointmentsLabel' | t }}</p>
                    </div>
                    <span class="text-sm font-bold text-[#D96B43] tabular-nums">
                      {{ svc.revenueGenerated | currency:'EGP ':'symbol':'1.0-0' }}
                    </span>
                  </div>
                }
              </div>
            }
          </div>
        </div>
      }
    </div>
  `
})
export class ProviderOverviewPage implements OnInit {
  private readonly service = inject(ProviderWorkspaceService);
  readonly Math = Math;

  readonly loading = signal(true);
  readonly summary = signal<DashboardSummary | null>(null);

  fromDate = '';
  toDate = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.service.getDashboardSummary(this.fromDate || undefined, this.toDate || undefined).subscribe({
      next: (data) => {
        this.summary.set(data);
        this.fromDate = data.fromDate;
        this.toDate = data.toDate;
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}
