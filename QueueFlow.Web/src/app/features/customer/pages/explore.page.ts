import { CurrencyPipe, DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { forkJoin } from 'rxjs';
import { I18nService } from '../../../core/services/i18n.service';
import { ToastService } from '../../../core/services/toast.service';
import { StatusBadgeComponent } from '../../../shared/components/status-badge.component';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';
import {
  AvailableSlot,
  EmployeeItem,
  ProviderItem,
  QueueItem,
  ServiceItem,
  WorkingHourItem
} from '../../provider/models/provider.models';
import { ProviderWorkspaceService } from '../../provider/services/provider-workspace.service';

@Component({
  selector: 'app-customer-explore-page',
  standalone: true,
  imports: [FormsModule, CurrencyPipe, DatePipe, StatusBadgeComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-8">
      <!-- Page Header -->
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
          <button
            type="button"
            (click)="loadProviders()"
            class="btn-tactile rounded-xl bg-[#1B4332] px-4 py-2 text-xs font-semibold text-[#FBF9F5] cursor-pointer"
          >
            {{ 'common.refresh' | t }}
          </button>
        </div>
      </div>

      <div class="grid lg:grid-cols-12 gap-6 items-start">
        <!-- Providers List -->
        <div class="lg:col-span-4 space-y-3">
          @for (p of providers(); track p.id) {
            <div
              (click)="selectProvider(p)"
              class="card-interactive rounded-2xl border p-4 cursor-pointer"
              [class]="selectedProvider()?.id === p.id
                ? 'border-[#1B4332] bg-[#FFFFFF] ring-2 ring-[#1B4332]/15 shadow-md'
                : 'border-[#EAE5DC] bg-[#FFFFFF] hover:border-[#1B4332]/40'"
            >
              <div class="flex items-start justify-between gap-2">
                <h3 class="text-base font-bold text-[#1C1917]">{{ p.name }}</h3>
                @if (selectedProvider()?.id === p.id) {
                  <span class="h-2.5 w-2.5 rounded-full bg-[#1B4332] shrink-0 mt-1.5"></span>
                }
              </div>
              <p class="text-xs text-[#78716C] mt-1 line-clamp-2">{{ p.description }}</p>
              <p class="text-[11px] font-medium text-[#1B4332] mt-2">{{ p.address }}</p>
            </div>
          }
        </div>

        <!-- Selected Provider Interactive Booking Card -->
        <div class="lg:col-span-8">
          @if (selectedProvider(); as sp) {
            <div class="animate-scale-pop rounded-3xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 shadow-sm space-y-6">
              <!-- Clinic Header -->
              <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 pb-4 border-b border-[#EAE5DC]">
                <div>
                  <h2 class="text-2xl font-extrabold text-[#1C1917]">{{ sp.name }}</h2>
                  <p class="text-xs text-[#78716C] mt-1">{{ sp.address }} · {{ sp.phoneNumber }}</p>
                </div>

                <!-- Clean 3-Tab Switcher -->
                <div class="inline-flex rounded-xl bg-[#F4EFE6] p-1 self-start">
                  <button
                    type="button"
                    (click)="activeTab.set('book')"
                    class="rounded-lg px-3.5 py-1.5 text-xs font-semibold transition-all cursor-pointer"
                    [class]="activeTab() === 'book' ? 'bg-white text-[#1B4332] shadow-xs' : 'text-[#78716C]'"
                  >
                    {{ i18n.isRtl() ? 'حجز ميعاد' : 'Book Slot' }}
                  </button>
                  <button
                    type="button"
                    (click)="activeTab.set('queue')"
                    class="rounded-lg px-3.5 py-1.5 text-xs font-semibold transition-all cursor-pointer"
                    [class]="activeTab() === 'queue' ? 'bg-white text-[#1B4332] shadow-xs' : 'text-[#78716C]'"
                  >
                    {{ i18n.isRtl() ? 'طابور مباشر' : 'Live Queue' }}
                    @if (openQueues().length > 0) {
                      <span class="ms-1 rounded-full bg-[#D96B43] px-1.5 py-0.2 text-[10px] text-white">{{ openQueues().length }}</span>
                    }
                  </button>
                  <button
                    type="button"
                    (click)="activeTab.set('info')"
                    class="rounded-lg px-3.5 py-1.5 text-xs font-semibold transition-all cursor-pointer"
                    [class]="activeTab() === 'info' ? 'bg-white text-[#1B4332] shadow-xs' : 'text-[#78716C]'"
                  >
                    {{ i18n.isRtl() ? 'المواعيد والخدمات' : 'Hours & Info' }}
                  </button>
                </div>
              </div>

              <!-- TAB 1: Effortless Appointment Slot Booking -->
              @if (activeTab() === 'book') {
                @if (services().length === 0 || employees().length === 0) {
                  <p class="py-10 text-center text-sm text-[#78716C]">
                    {{ i18n.isRtl() ? 'المكان ده لسه مضفش خدمات أو دكاترة للحجز.' : 'No bookable services or staff available yet.' }}
                  </p>
                } @else {
                  <div class="space-y-5">
                    <!-- Step 1 & 2: Service & Doctor -->
                    <div class="grid sm:grid-cols-2 gap-3">
                      <div>
                        <label class="block text-xs font-semibold text-[#78716C] mb-1.5">{{ 'explore.pickService' | t }}</label>
                        <select
                          [(ngModel)]="bookServiceId"
                          (ngModelChange)="loadSlots()"
                          class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-3.5 py-2.5 text-sm font-medium focus:border-[#1B4332] focus:outline-none"
                        >
                          @for (s of services(); track s.id) {
                            <option [value]="s.id">{{ s.name }} ({{ s.price }} {{ 'common.egp' | t }} · {{ s.durationInMinutes }} {{ 'common.minutes' | t }})</option>
                          }
                        </select>
                      </div>
                      <div>
                        <label class="block text-xs font-semibold text-[#78716C] mb-1.5">{{ 'explore.pickStaff' | t }}</label>
                        <select
                          [(ngModel)]="bookEmployeeId"
                          (ngModelChange)="loadSlots()"
                          class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-3.5 py-2.5 text-sm font-medium focus:border-[#1B4332] focus:outline-none"
                        >
                          @for (e of employees(); track e.id) {
                            <option [value]="e.id">{{ e.fullName }} — {{ e.jobTitle }}</option>
                          }
                        </select>
                      </div>
                    </div>

                    <!-- Step 3: Quick Date Selector -->
                    <div class="space-y-2">
                      <label class="block text-xs font-semibold text-[#78716C]">{{ 'explore.pickDate' | t }}</label>
                      <div class="flex flex-wrap items-center gap-2">
                        @for (d of quickDates; track d.iso) {
                          <button
                            type="button"
                            (click)="pickDate(d.iso)"
                            class="btn-tactile rounded-xl border px-3.5 py-2 text-xs font-semibold cursor-pointer"
                            [class]="bookDate === d.iso
                              ? 'border-[#1B4332] bg-[#1B4332] text-[#FBF9F5]'
                              : 'border-[#EAE5DC] bg-[#FBF9F5] text-[#1C1917] hover:border-[#1B4332]'"
                          >
                            {{ i18n.isRtl() ? d.labelAr : d.labelEn }}
                          </button>
                        }
                        <input
                          type="date"
                          [(ngModel)]="bookDate"
                          (ngModelChange)="loadSlots()"
                          class="rounded-xl border border-[#EAE5DC] bg-white px-3 py-1.5 text-xs font-medium"
                        />
                      </div>
                    </div>

                    <!-- Earliest Available Slot Highlight Banner -->
                    @if (loadingSlots()) {
                      <div class="grid grid-cols-3 sm:grid-cols-4 gap-2.5">
                        @for (i of [1,2,3,4,5,6,7,8]; track i) {
                          <div class="h-10 rounded-xl bg-[#F4EFE6] animate-pulse"></div>
                        }
                      </div>
                    } @else if (slots().length === 0) {
                      <div class="rounded-2xl border border-dashed border-[#EAE5DC] bg-[#FBF9F5] p-8 text-center space-y-2">
                        <p class="text-sm font-semibold text-[#1C1917]">{{ 'explore.noSlots' | t }}</p>
                        <p class="text-xs text-[#78716C]">
                          {{ i18n.isRtl() ? 'جرب تختار يوم تاني (زي بكرة أو بعد بكرة) عشان تشوف المواعيد الفاضية.' : 'Try picking another day (like Tomorrow) to view available slots.' }}
                        </p>
                      </div>
                    } @else {
                      @if (earliestSlot(); as first) {
                        <div class="animate-scale-pop flex flex-col sm:flex-row sm:items-center justify-between gap-3 rounded-2xl bg-[#E9F0EC] border border-[#1B4332]/20 p-4">
                          <div>
                            <p class="text-[11px] font-bold uppercase tracking-wider text-[#1B4332]">
                              {{ i18n.isRtl() ? '⚡ أقرب ميعاد متاح' : '⚡ Next Available Slot' }}
                            </p>
                            <p class="text-lg font-extrabold text-[#1C1917] tabular-nums mt-0.5" dir="ltr">
                              {{ first.startTime | date:'shortTime' }}
                            </p>
                          </div>
                          <button
                            type="button"
                            (click)="openConfirmModal(first)"
                            class="btn-tactile btn-shimmer rounded-xl bg-[#1B4332] px-5 py-2.5 text-xs font-semibold text-[#FBF9F5] cursor-pointer"
                          >
                            {{ i18n.isRtl() ? 'احجز أقرب ميعاد فوراً' : 'Book Earliest Slot' }}
                          </button>
                        </div>
                      }

                      <div class="space-y-2">
                        <p class="text-xs text-[#78716C]">{{ 'explore.holdSlotHint' | t }}</p>
                        <div class="grid grid-cols-3 sm:grid-cols-4 md:grid-cols-5 gap-2.5">
                          @for (slot of slots(); track slot.startTime) {
                            <button
                              type="button"
                              (click)="openConfirmModal(slot)"
                              class="btn-tactile rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] py-2.5 text-xs font-bold text-[#1B4332] hover:border-[#1B4332] hover:bg-[#1B4332] hover:text-white transition-all tabular-nums cursor-pointer"
                              dir="ltr"
                            >
                              {{ slot.startTime | date:'shortTime' }}
                            </button>
                          }
                        </div>
                      </div>
                    }
                  </div>
                }
              }

              <!-- TAB 2: Live Walk-In Queues -->
              @if (activeTab() === 'queue') {
                <div class="space-y-3">
                  @if (openQueues().length === 0) {
                    <div class="rounded-2xl border border-dashed border-[#EAE5DC] bg-[#FBF9F5] p-10 text-center text-sm text-[#78716C]">
                      {{ 'explore.noOpenQueues' | t }}
                    </div>
                  } @else {
                    @for (q of openQueues(); track q.id) {
                      <div class="card-interactive flex items-center justify-between rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-4">
                        <div>
                          <div class="flex items-center gap-2">
                            <span class="font-bold text-sm text-[#1C1917]">{{ q.name }}</span>
                            <app-status-badge [status]="q.status" />
                          </div>
                          <p class="text-xs text-[#78716C] mt-1">
                            {{ q.serviceName }} · {{ 'queues.currentTicket' | t }} <span dir="ltr">#{{ q.currentTicketNumber }}</span>
                            @if (q.waitingCount !== undefined) {
                              · {{ q.waitingCount }} {{ 'queues.waiting' | t }}
                            }
                          </p>
                        </div>
                        <button
                          type="button"
                          (click)="joinQueue(q.id)"
                          class="btn-tactile btn-shimmer rounded-xl bg-[#D96B43] px-5 py-2.5 text-xs font-semibold text-white hover:bg-[#C25832] cursor-pointer"
                        >
                          {{ 'explore.joinQueue' | t }}
                        </button>
                      </div>
                    }
                  }
                </div>
              }

              <!-- TAB 3: Services & Working Hours -->
              @if (activeTab() === 'info') {
                <div class="space-y-6">
                  <div class="space-y-3">
                    <h3 class="text-xs font-bold uppercase tracking-widest text-[#1B4332]">{{ 'mgmt.services' | t }}</h3>
                    <div class="grid sm:grid-cols-2 gap-3">
                      @for (s of services(); track s.id) {
                        <div class="rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] p-3.5">
                          <p class="text-sm font-bold text-[#1C1917]">{{ s.name }}</p>
                          <p class="text-xs text-[#78716C] mt-0.5">{{ s.durationInMinutes }} {{ 'common.minutes' | t }} · {{ s.price | currency:'EGP ':'symbol':'1.0-0' }}</p>
                        </div>
                      }
                    </div>
                  </div>

                  @if (hours().length > 0) {
                    <div class="space-y-2">
                      <h3 class="text-xs font-bold uppercase tracking-widest text-[#78716C]">{{ 'schedule.weeklyHours' | t }}</h3>
                      <div class="grid sm:grid-cols-2 gap-2 text-xs">
                        @for (h of hours(); track h.dayOfWeek) {
                          <div class="flex justify-between rounded-lg bg-[#FBF9F5] px-3 py-2">
                            <span class="font-semibold text-[#1C1917]">{{ ('day.' + h.dayName) | t }}</span>
                            <span class="tabular-nums text-[#78716C]" dir="ltr">{{ h.isClosed ? ('common.closed' | t) : h.openTime.slice(0,5) + ' – ' + h.closeTime.slice(0,5) }}</span>
                          </div>
                        }
                      </div>
                    </div>
                  }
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
      <!-- Booking Confirmation Dialog -->
      @if (pendingSlot(); as slot) {
        <div
          class="fixed inset-0 z-50 flex items-center justify-center bg-[#1C1917]/50 backdrop-blur-xs p-4"
          (click)="closeConfirmModal()"
        >
          <div
            class="animate-scale-pop w-full max-w-md rounded-3xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 shadow-2xl space-y-5"
            (click)="$event.stopPropagation()"
          >
            <div class="flex items-start justify-between gap-3">
              <div>
                <p class="text-[11px] font-bold uppercase tracking-widest text-[#D96B43]">
                  {{ i18n.isRtl() ? 'مراجعة وتأكيد الحجز' : 'Review & Confirm Booking' }}
                </p>
                <h3 class="text-xl font-extrabold text-[#1C1917] mt-0.5">{{ selectedProvider()?.name }}</h3>
              </div>
              <button
                type="button"
                (click)="closeConfirmModal()"
                class="rounded-lg p-1.5 text-xs text-[#78716C] hover:bg-[#F4EFE6] cursor-pointer"
              >✕</button>
            </div>

            <div class="rounded-2xl border border-[#EAE5DC] bg-[#FBF9F5] p-4 space-y-3 text-sm">
              <div class="flex items-center justify-between">
                <span class="text-xs text-[#78716C]">{{ 'explore.pickService' | t }}</span>
                <span class="font-bold text-[#1C1917]">{{ selectedService()?.name }}</span>
              </div>
              <div class="flex items-center justify-between">
                <span class="text-xs text-[#78716C]">{{ 'explore.pickStaff' | t }}</span>
                <span class="font-semibold text-[#1C1917]">{{ selectedEmployee()?.fullName }}</span>
              </div>
              <div class="flex items-center justify-between">
                <span class="text-xs text-[#78716C]">{{ 'appts.time' | t }}</span>
                <span class="font-bold text-[#1B4332] tabular-nums" dir="ltr">
                  {{ bookDate }} · {{ slot.startTime | date:'shortTime' }}
                </span>
              </div>
              <div class="flex items-center justify-between border-t border-[#EAE5DC] pt-2.5">
                <span class="text-xs text-[#78716C]">{{ 'mgmt.price' | t }}</span>
                <span class="text-base font-extrabold text-[#D96B43] tabular-nums">
                  {{ selectedService()?.price | currency:'EGP ':'symbol':'1.0-0' }}
                </span>
              </div>
            </div>

            <div class="space-y-2.5">
              <button
                type="button"
                [disabled]="bookingBusy()"
                (click)="confirmBooking(true)"
                class="btn-tactile btn-shimmer w-full rounded-xl bg-[#1B4332] py-3 text-sm font-semibold text-[#FBF9F5] hover:bg-[#143326] disabled:opacity-50 cursor-pointer"
              >
                {{ bookingBusy() ? ('common.saving' | t) : (i18n.isRtl() ? 'تأكيد الحجز فوراً ✓' : 'Confirm Booking Now ✓') }}
              </button>

              <div class="grid grid-cols-2 gap-2.5">
                <button
                  type="button"
                  [disabled]="bookingBusy()"
                  (click)="confirmBooking(false)"
                  class="btn-tactile rounded-xl border border-[#1B4332]/25 bg-[#E9F0EC]/60 py-2.5 text-xs font-semibold text-[#1B4332] hover:bg-[#E9F0EC] disabled:opacity-50 cursor-pointer"
                >
                  {{ i18n.isRtl() ? 'حجز مؤقت (3 دقايق)' : 'Hold for 3 Minutes' }}
                </button>
                <button
                  type="button"
                  (click)="closeConfirmModal()"
                  class="btn-tactile rounded-xl border border-[#EAE5DC] bg-white py-2.5 text-xs font-semibold text-[#78716C] hover:text-[#1C1917] cursor-pointer"
                >
                  {{ 'common.cancel' | t }}
                </button>
              </div>
            </div>
          </div>
        </div>
      }
    </div>
  `
})
export class CustomerExplorePage implements OnInit {
  private readonly service = inject(ProviderWorkspaceService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);
  readonly i18n = inject(I18nService);

  readonly providers = signal<ProviderItem[]>([]);
  readonly selectedProvider = signal<ProviderItem | null>(null);
  readonly activeTab = signal<'book' | 'queue' | 'info'>('book');
  readonly queues = signal<QueueItem[]>([]);
  readonly openQueues = computed(() => this.queues().filter((q) => q.status === 'Open'));
  readonly services = signal<ServiceItem[]>([]);
  readonly employees = signal<EmployeeItem[]>([]);
  readonly hours = signal<WorkingHourItem[]>([]);
  readonly slots = signal<AvailableSlot[]>([]);
  readonly loadingSlots = signal(false);
  readonly earliestSlot = computed(() => this.slots()[0] ?? null);
  readonly pendingSlot = signal<AvailableSlot | null>(null);
  readonly bookingBusy = signal(false);

  readonly selectedService = computed(() => this.services().find((s) => s.id === this.bookServiceId) ?? null);
  readonly selectedEmployee = computed(() => this.employees().find((e) => e.id === this.bookEmployeeId) ?? null);

  readonly quickDates = [
    { iso: this.offsetDate(0), labelEn: 'Today', labelAr: 'النهاردة' },
    { iso: this.offsetDate(1), labelEn: 'Tomorrow', labelAr: 'بكرة' },
    { iso: this.offsetDate(2), labelEn: 'In 2 Days', labelAr: 'بعد بكرة' }
  ];

  search = '';
  bookServiceId = '';
  bookEmployeeId = '';
  bookDate = this.offsetDate(0);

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
    this.bookServiceId = '';
    this.bookEmployeeId = '';
    this.slots.set([]);
    this.service.getQueues(p.id).subscribe((q) => this.queues.set(q));
    this.service.getWorkingHours(p.id).subscribe((h) => this.hours.set(h));

    forkJoin({
      services: this.service.getServices(p.id, true),
      employees: this.service.getProviderEmployees(p.id)
    }).subscribe(({ services, employees }) => {
      this.services.set(services);
      this.employees.set(employees);
      this.bookServiceId = services[0]?.id ?? '';
      this.bookEmployeeId = employees[0]?.id ?? '';
      this.tryAutoLoadSlots();
    });
  }

  pickDate(iso: string): void {
    this.bookDate = iso;
    this.loadSlots();
  }

  loadSlots(): void {
    if (!this.bookServiceId || !this.bookEmployeeId || !this.bookDate) return;
    this.loadingSlots.set(true);
    this.service.getAvailableSlots(this.bookServiceId, this.bookEmployeeId, this.bookDate).subscribe({
      next: (list) => {
        this.slots.set(list);
        this.loadingSlots.set(false);
      },
      error: () => {
        this.slots.set([]);
        this.loadingSlots.set(false);
      }
    });
  }

  openConfirmModal(slot: AvailableSlot): void {
    this.pendingSlot.set(slot);
  }

  closeConfirmModal(): void {
    if (this.bookingBusy()) return;
    this.pendingSlot.set(null);
  }

  confirmBooking(instantConfirm: boolean): void {
    const slot = this.pendingSlot();
    if (!slot || this.bookingBusy()) return;

    this.bookingBusy.set(true);
    const appointmentDate = slot.startTime.includes('T')
      ? slot.startTime
      : `${this.bookDate}T${slot.startTime}`;

    this.service
      .bookAppointment({
        serviceId: this.bookServiceId,
        employeeId: this.bookEmployeeId,
        appointmentDate
      })
      .subscribe({
        next: (created) => {
          if (instantConfirm) {
            this.service.confirmAppointment(created.id).subscribe({
              next: () => {
                this.bookingBusy.set(false);
                this.pendingSlot.set(null);
                this.toast.success(
                  this.i18n.isRtl() ? 'تم تأكيد ميعادك بنجاح! 🎉' : 'Appointment confirmed! 🎉'
                );
                void this.router.navigate(['/customer/appointments']);
              },
              error: () => {
                this.bookingBusy.set(false);
                this.pendingSlot.set(null);
                void this.router.navigate(['/customer/appointments']);
              }
            });
          } else {
            this.bookingBusy.set(false);
            this.pendingSlot.set(null);
            this.toast.success(
              this.i18n.isRtl() ? 'اتحجزلك الميعاد 3 دقايق! ⏳' : 'Slot held for 3 minutes! ⏳',
              this.i18n.isRtl() ? 'أكّده دلوقتي من مواعيدي.' : 'Confirm it now in My Appointments.'
            );
            void this.router.navigate(['/customer/appointments']);
          }
        },
        error: () => {
          this.bookingBusy.set(false);
        }
      });
  }

  joinQueue(queueId: string): void {
    this.service.joinQueue(queueId).subscribe((ticket) => {
      this.toast.success(
        this.i18n.isRtl() ? `تم حجز تذكرة رقم #${ticket.ticketNumber}` : `Ticket #${ticket.ticketNumber} issued!`
      );
      void this.router.navigate(['/customer/tickets']);
    });
  }

  private tryAutoLoadSlots(): void {
    if (this.bookServiceId && this.bookEmployeeId && this.bookDate) {
      this.loadSlots();
    }
  }

  private offsetDate(days: number): string {
    const d = new Date();
    d.setDate(d.getDate() + days);
    return d.toISOString().slice(0, 10);
  }
}
