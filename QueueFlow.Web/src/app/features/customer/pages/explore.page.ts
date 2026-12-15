import { CurrencyPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastService } from '../../../core/services/toast.service';
import { StatusBadgeComponent } from '../../../shared/components/status-badge.component';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';
import { AvailableSlot, EmployeeItem, ProviderItem, QueueItem, ServiceItem, WorkingHourItem } from '../../provider/models/provider.models';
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
              class="card-interactive rounded-2xl border p-5 cursor-pointer"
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

              <!-- Book Appointment (3-Minute Hold Slot Picker) -->
              @if (services().length > 0 && employees().length > 0) {
                <div class="space-y-3 rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-5">
                  <div class="flex items-center justify-between">
                    <h3 class="text-xs font-bold uppercase tracking-widest text-[#1B4332]">{{ 'explore.bookAppointment' | t }}</h3>
                  </div>

                  <div class="grid sm:grid-cols-3 gap-3">
                    <div>
                      <label class="block text-[11px] font-semibold text-[#78716C] mb-1">{{ 'explore.pickService' | t }}</label>
                      <select [(ngModel)]="bookServiceId" class="w-full rounded-xl border border-[#EAE5DC] bg-white px-3 py-2 text-xs">
                        @for (s of services(); track s.id) {
                          <option [value]="s.id">{{ s.name }}</option>
                        }
                      </select>
                    </div>
                    <div>
                      <label class="block text-[11px] font-semibold text-[#78716C] mb-1">{{ 'explore.pickStaff' | t }}</label>
                      <select [(ngModel)]="bookEmployeeId" class="w-full rounded-xl border border-[#EAE5DC] bg-white px-3 py-2 text-xs">
                        @for (e of employees(); track e.id) {
                          <option [value]="e.id">{{ e.fullName }}</option>
                        }
                      </select>
                    </div>
                    <div>
                      <label class="block text-[11px] font-semibold text-[#78716C] mb-1">{{ 'explore.pickDate' | t }}</label>
                      <input type="date" [(ngModel)]="bookDate" class="w-full rounded-xl border border-[#EAE5DC] bg-white px-3 py-2 text-xs" />
                    </div>
                  </div>

                  <button
                    type="button"
                    (click)="loadSlots()"
                    class="rounded-xl bg-[#1B4332] px-4 py-2 text-xs font-semibold text-[#FBF9F5] hover:bg-[#143326] transition-colors cursor-pointer"
                  >
                    {{ 'explore.checkSlots' | t }}
                  </button>

                  @if (slotsLoaded()) {
                    @if (slots().length === 0) {
                      <p class="text-xs text-[#78716C] pt-1">{{ 'explore.noSlots' | t }}</p>
                    } @else {
                      <p class="text-[11px] text-[#78716C]">{{ 'explore.holdSlotHint' | t }}</p>
                      <div class="flex flex-wrap gap-2 pt-1">
                        @for (slot of slots(); track slot.startTime) {
                          <button
                            type="button"
                            (click)="holdSlot(slot)"
                            class="rounded-xl border border-[#1B4332]/30 bg-white px-3 py-1.5 text-xs font-semibold text-[#1B4332] hover:bg-[#1B4332] hover:text-white transition-colors tabular-nums cursor-pointer"
                          >
                            {{ slot.startTime.slice(0, 5) }}
                          </button>
                        }
                      </div>
                    }
                  }
                </div>
              }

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
              {{ 'explore.selectPrompt' | t }}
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
  readonly employees = signal<EmployeeItem[]>([]);
  readonly hours = signal<WorkingHourItem[]>([]);
  readonly slots = signal<AvailableSlot[]>([]);
  readonly slotsLoaded = signal(false);

  search = '';
  bookServiceId = '';
  bookEmployeeId = '';
  bookDate = new Date().toISOString().slice(0, 10);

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
    this.slots.set([]);
    this.slotsLoaded.set(false);
    this.service.getQueues(p.id).subscribe((q) => this.queues.set(q));
    this.service.getServices(p.id, true).subscribe((s) => {
      this.services.set(s);
      this.bookServiceId = s[0]?.id ?? '';
    });
    this.service.getProviderEmployees(p.id).subscribe((e) => {
      this.employees.set(e);
      this.bookEmployeeId = e[0]?.id ?? '';
    });
    this.service.getWorkingHours(p.id).subscribe((h) => this.hours.set(h));
  }

  loadSlots(): void {
    if (!this.bookServiceId || !this.bookEmployeeId || !this.bookDate) return;
    this.service.getAvailableSlots(this.bookServiceId, this.bookEmployeeId, this.bookDate).subscribe((list) => {
      this.slots.set(list);
      this.slotsLoaded.set(true);
    });
  }

  holdSlot(slot: AvailableSlot): void {
    const appointmentDate = `${this.bookDate}T${slot.startTime}`;
    this.service
      .bookAppointment({
        serviceId: this.bookServiceId,
        employeeId: this.bookEmployeeId,
        appointmentDate
      })
      .subscribe(() => {
        this.toast.success('Slot held for 3 minutes! Confirm it in My Appointments.');
        void this.router.navigate(['/customer/appointments']);
      });
  }

  joinQueue(queueId: string): void {
    this.service.joinQueue(queueId).subscribe((ticket) => {
      this.toast.success(`Ticket #${ticket.ticketNumber} issued!`, `Estimated wait: ${ticket.estimatedWaitMinutes} min`);
      void this.router.navigate(['/customer/tickets']);
    });
  }
}
