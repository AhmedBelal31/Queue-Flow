import { CurrencyPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastService } from '../../../core/services/toast.service';
import { StatusBadgeComponent } from '../../../shared/components/status-badge.component';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';
import { ProviderItem, QueueItem, ServiceItem, WorkingHourItem } from '../../provider/models/provider.models';
import { ProviderWorkspaceService } from '../../provider/services/provider-workspace.service';

@Component({
  selector: 'app-customer-explore-page',
  standalone: true,
  imports: [FormsModule, CurrencyPipe, StatusBadgeComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-8">
      <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'nav.explore' | t }}</p>
          <h1 class="text-3xl font-extrabold text-[#1C1917] mt-1">{{ 'explore.title' | t }}</h1>
        </div>

        <div class="flex items-center gap-2">
          <input
            [(ngModel)]="search"
            (keyup.enter)="loadProviders()"
            [placeholder]="'explore.searchPlaceholder' | t"
            class="w-64 rounded-xl border border-[#EAE5DC] bg-white px-4 py-2 text-sm focus:border-[#1B4332] focus:outline-none"
          />
          <button type="button" (click)="loadProviders()" class="rounded-xl bg-[#1B4332] px-4 py-2 text-xs font-semibold text-[#FBF9F5] cursor-pointer">
            {{ 'common.refresh' | t }}
          </button>
        </div>
      </div>

      <div class="grid lg:grid-cols-12 gap-6">
        <!-- Providers List -->
        <div class="lg:col-span-5 space-y-3">
          @for (p of providers(); track p.id) {
            <div
              (click)="selectProvider(p)"
              class="rounded-2xl border p-5 transition-all cursor-pointer"
              [class]="selectedProvider()?.id === p.id
                ? 'border-[#1B4332] bg-[#FFFFFF] shadow-md'
                : 'border-[#EAE5DC] bg-[#FFFFFF] hover:border-[#1B4332]/40'"
            >
              <h3 class="text-base font-bold text-[#1C1917]">{{ p.name }}</h3>
              <p class="text-xs text-[#78716C] mt-1">{{ p.description }}</p>
              <p class="text-xs font-medium text-[#1B4332] mt-2">{{ p.address }} · {{ p.phoneNumber }}</p>
            </div>
          }
        </div>

        <!-- Selected Provider Details -->
        <div class="lg:col-span-7">
          @if (selectedProvider(); as sp) {
            <div class="rounded-3xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-6">
              <div>
                <h2 class="text-2xl font-extrabold text-[#1C1917]">{{ sp.name }}</h2>
                <p class="text-sm text-[#78716C] mt-1">{{ sp.address }}</p>
              </div>

              <!-- Live Queues -->
              <div class="space-y-3">
                <h3 class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'nav.queues' | t }}</h3>
                @if (queues().length === 0) {
                  <p class="text-sm text-[#78716C] rounded-xl bg-[#FBF9F5] p-4">{{ 'explore.noOpenQueues' | t }}</p>
                } @else {
                  @for (q of queues(); track q.id) {
                    <div class="flex items-center justify-between rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-4">
                      <div>
                        <div class="flex items-center gap-2">
                          <span class="font-bold text-sm text-[#1C1917]">{{ q.name }}</span>
                          <app-status-badge [status]="q.status" />
                        </div>
                        <p class="text-xs text-[#78716C] mt-0.5">{{ q.serviceName }} · #{{ q.currentTicketNumber }}</p>
                      </div>
                      <button
                        type="button"
                        (click)="joinQueue(q.id)"
                        [disabled]="q.status !== 'Open'"
                        class="rounded-xl bg-[#D96B43] px-4 py-2 text-xs font-semibold text-white hover:bg-[#C25832] disabled:opacity-40 cursor-pointer"
                      >
                        {{ 'explore.joinQueue' | t }}
                      </button>
                    </div>
                  }
                }
              </div>

              <!-- Services -->
              <div class="space-y-3">
                <h3 class="text-xs font-bold uppercase tracking-widest text-[#1B4332]">{{ 'mgmt.services' | t }}</h3>
                <div class="grid sm:grid-cols-2 gap-3">
                  @for (s of services(); track s.id) {
                    <div class="rounded-xl border border-[#EAE5DC] p-3.5">
                      <p class="text-sm font-bold text-[#1C1917]">{{ s.name }}</p>
                      <p class="text-xs text-[#78716C] mt-0.5">{{ s.durationInMinutes }} {{ 'common.minutes' | t }} · {{ s.price | currency:'EGP ':'symbol':'1.0-0' }}</p>
                    </div>
                  }
                </div>
              </div>

              <!-- Working Hours -->
              @if (hours().length > 0) {
                <div class="space-y-2">
                  <h3 class="text-xs font-bold uppercase tracking-widest text-[#78716C]">{{ 'schedule.weeklyHours' | t }}</h3>
                  <div class="grid sm:grid-cols-2 gap-2 text-xs">
                    @for (h of hours(); track h.dayOfWeek) {
                      <div class="flex justify-between rounded-lg bg-[#FBF9F5] px-3 py-2">
                        <span class="font-semibold text-[#1C1917]">{{ ('day.' + h.dayName) | t }}</span>
                        <span class="tabular-nums text-[#78716C]">{{ h.isClosed ? ('common.closed' | t) : h.openTime.slice(0,5) + ' – ' + h.closeTime.slice(0,5) }}</span>
                      </div>
                    }
                  </div>
                </div>
              }
            </div>
          } @else {
            <div class="rounded-3xl border border-dashed border-[#EAE5DC] bg-[#FFFFFF] p-16 text-center text-sm text-[#78716C]">
              Select a clinic or studio on the left to view live queues and services.
            </div>
          }
        </div>
      </div>
    </div>
  `
})
export class CustomerExplorePage implements OnInit {
  private readonly service = inject(ProviderWorkspaceService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);

  readonly providers = signal<ProviderItem[]>([]);
  readonly selectedProvider = signal<ProviderItem | null>(null);
  readonly queues = signal<QueueItem[]>([]);
  readonly services = signal<ServiceItem[]>([]);
  readonly hours = signal<WorkingHourItem[]>([]);

  search = '';

  ngOnInit(): void {
    this.loadProviders();
  }

  loadProviders(): void {
    this.service.getProviders(this.search || undefined).subscribe((res) => {
      this.providers.set(res.items);
      if (!this.selectedProvider() && res.items.length > 0) {
        this.selectProvider(res.items[0]);
      }
    });
  }

  selectProvider(p: ProviderItem): void {
    this.selectedProvider.set(p);
    this.service.getQueues(p.id).subscribe((q) => this.queues.set(q));
    this.service.getServices(p.id, true).subscribe((s) => this.services.set(s));
    this.service.getWorkingHours(p.id).subscribe((h) => this.hours.set(h));
  }

  joinQueue(queueId: string): void {
    this.service.joinQueue(queueId).subscribe((ticket) => {
      this.toast.success(`Ticket #${ticket.ticketNumber} issued!`, `Estimated wait: ${ticket.estimatedWaitMinutes} min`);
      void this.router.navigate(['/customer/tickets']);
    });
  }
}
