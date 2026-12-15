import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { HolidayItem, WorkingHourItem } from '../models/provider.models';
import { ProviderWorkspaceService } from '../services/provider-workspace.service';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';

const DEFAULT_WEEK: WorkingHourItem[] = [
  { dayOfWeek: 6, dayName: 'Saturday', openTime: '09:00:00', closeTime: '21:00:00', isClosed: false },
  { dayOfWeek: 0, dayName: 'Sunday', openTime: '09:00:00', closeTime: '21:00:00', isClosed: false },
  { dayOfWeek: 1, dayName: 'Monday', openTime: '09:00:00', closeTime: '21:00:00', isClosed: false },
  { dayOfWeek: 2, dayName: 'Tuesday', openTime: '09:00:00', closeTime: '21:00:00', isClosed: false },
  { dayOfWeek: 3, dayName: 'Wednesday', openTime: '09:00:00', closeTime: '21:00:00', isClosed: false },
  { dayOfWeek: 4, dayName: 'Thursday', openTime: '09:00:00', closeTime: '21:00:00', isClosed: false },
  { dayOfWeek: 5, dayName: 'Friday', openTime: '00:00:00', closeTime: '00:00:00', isClosed: true }
];

@Component({
  selector: 'app-provider-schedule-page',
  standalone: true,
  imports: [FormsModule, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-8">
      <div>
        <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'nav.schedule' | t }}</p>
        <h1 class="text-3xl font-extrabold text-[#1C1917] mt-1">{{ 'schedule.title' | t }}</h1>
      </div>

      <div class="grid lg:grid-cols-12 gap-8">
        <!-- Weekly Hours -->
        <section class="lg:col-span-7 rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-4">
          <div class="flex items-center justify-between">
            <h2 class="text-lg font-bold text-[#1C1917]">{{ 'schedule.weeklyHours' | t }}</h2>
            <button
              type="button"
              (click)="saveHours()"
              class="rounded-xl bg-[#1B4332] px-4 py-2 text-xs font-semibold text-[#FBF9F5] hover:bg-[#143326] cursor-pointer"
            >
              {{ 'schedule.saveHours' | t }}
            </button>
          </div>

          <div class="space-y-2.5">
            @for (day of hours(); track day.dayOfWeek) {
              <div class="flex flex-wrap items-center justify-between gap-3 rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-4 py-3">
                <div class="w-28 font-semibold text-sm text-[#1C1917]">{{ ('day.' + day.dayName) | t }}</div>
                <label class="inline-flex items-center gap-2 text-xs font-medium text-[#78716C] cursor-pointer">
                  <input type="checkbox" [(ngModel)]="day.isClosed" class="accent-[#D96B43]" />
                  {{ 'common.closed' | t }}
                </label>
                @if (!day.isClosed) {
                  <div class="flex items-center gap-2">
                    <input type="time" step="1" [(ngModel)]="day.openTime" class="rounded-lg border border-[#EAE5DC] bg-white px-2.5 py-1 text-xs tabular-nums" />
                    <span class="text-xs text-[#78716C]">→</span>
                    <input type="time" step="1" [(ngModel)]="day.closeTime" class="rounded-lg border border-[#EAE5DC] bg-white px-2.5 py-1 text-xs tabular-nums" />
                  </div>
                } @else {
                  <span class="text-xs font-semibold text-[#991B1B]">{{ 'common.closed' | t }}</span>
                }
              </div>
            }
          </div>
        </section>

        <!-- Holidays -->
        <section class="lg:col-span-5 rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-4">
          <h2 class="text-lg font-bold text-[#1C1917]">{{ 'schedule.holidays' | t }}</h2>

          <div class="space-y-3 rounded-xl bg-[#FBF9F5] border border-[#EAE5DC] p-4">
            <input type="date" [(ngModel)]="holidayDate" class="w-full rounded-lg border border-[#EAE5DC] bg-white px-3 py-2 text-sm" />
            <input [(ngModel)]="holidayReason" [placeholder]="'schedule.holidayReason' | t" class="w-full rounded-lg border border-[#EAE5DC] bg-white px-3 py-2 text-sm" />
            <button type="button" (click)="addHoliday()" class="w-full rounded-xl bg-[#D96B43] py-2 text-xs font-semibold text-white hover:bg-[#C25832] cursor-pointer">
              + {{ 'schedule.addHoliday' | t }}
            </button>
          </div>

          <div class="space-y-2">
            @for (h of holidays(); track h.id) {
              <div class="flex items-center justify-between rounded-xl border border-[#EAE5DC] px-4 py-3">
                <div>
                  <p class="text-sm font-semibold text-[#1C1917] tabular-nums">{{ h.date }}</p>
                  <p class="text-xs text-[#78716C]">{{ h.reason }}</p>
                </div>
                <button type="button" (click)="removeHoliday(h.id)" class="text-xs font-semibold text-[#991B1B] hover:underline cursor-pointer">{{ 'common.delete' | t }}</button>
              </div>
            }
          </div>
        </section>
      </div>
    </div>
  `
})
export class ProviderSchedulePage implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly service = inject(ProviderWorkspaceService);
  private readonly toast = inject(ToastService);

  readonly hours = signal<WorkingHourItem[]>(DEFAULT_WEEK.map((d) => ({ ...d })));
  readonly holidays = signal<HolidayItem[]>([]);

  holidayDate = '';
  holidayReason = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    const providerId = this.auth.currentUser()?.actorId;
    if (!providerId) return;

    this.service.getWorkingHours(providerId).subscribe((list) => {
      if (list.length > 0) {
        this.hours.set(list);
      }
    });

    this.service.getHolidays(providerId).subscribe((list) => this.holidays.set(list));
  }

  saveHours(): void {
    const payload = this.hours().map((d) => ({
      dayOfWeek: d.dayOfWeek,
      openTime: d.isClosed ? '00:00:00' : this.normalizeTime(d.openTime),
      closeTime: d.isClosed ? '00:00:00' : this.normalizeTime(d.closeTime),
      isClosed: d.isClosed
    }));

    this.service.upsertWorkingHours(payload).subscribe((updated) => {
      this.hours.set(updated);
      this.toast.success('Working hours saved');
    });
  }

  addHoliday(): void {
    if (!this.holidayDate || !this.holidayReason) return;
    this.service.createHoliday({ date: this.holidayDate, reason: this.holidayReason }).subscribe(() => {
      this.toast.success('Holiday added');
      this.holidayDate = '';
      this.holidayReason = '';
      this.load();
    });
  }

  removeHoliday(id: string): void {
    this.service.deleteHoliday(id).subscribe(() => {
      this.toast.info('Holiday removed');
      this.load();
    });
  }

  private normalizeTime(value: string): string {
    return value.length === 5 ? `${value}:00` : value;
  }
}
