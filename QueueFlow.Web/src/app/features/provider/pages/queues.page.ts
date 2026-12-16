import { ChangeDetectionStrategy, Component, OnInit, computed, effect, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { SignalRService } from '../../../core/services/signalr.service';
import { ToastService } from '../../../core/services/toast.service';
import { StatusBadgeComponent } from '../../../shared/components/status-badge.component';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';
import { EmployeeItem, QueueItem, ServiceItem, TicketItem } from '../models/provider.models';
import { ProviderWorkspaceService } from '../services/provider-workspace.service';

@Component({
  selector: 'app-provider-queues-page',
  standalone: true,
  imports: [FormsModule, StatusBadgeComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-8">
      <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'nav.queues' | t }}</p>
          <h1 class="text-3xl font-extrabold text-[#1C1917] mt-1">{{ 'queues.title' | t }}</h1>
        </div>
        <button
          type="button"
          (click)="toggleCreate()"
          class="btn-tactile rounded-xl bg-[#1B4332] px-4 py-2.5 text-xs font-semibold text-[#FBF9F5] hover:bg-[#143326] transition-colors cursor-pointer"
        >
          {{ (showCreate() ? 'common.close' : 'queues.newQueue') | t }}
        </button>
      </div>

      <!-- Create Queue Form -->
      @if (showCreate()) {
        <div class="rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 grid sm:grid-cols-4 gap-4 items-end">
          <div>
            <label class="block text-xs font-semibold text-[#78716C] mb-1">{{ 'queues.selectService' | t }}</label>
            <select [(ngModel)]="newQueueServiceId" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-3 py-2 text-sm">
              @for (s of services(); track s.id) {
                <option [value]="s.id">{{ s.name }}</option>
              }
            </select>
          </div>
          <div>
            <label class="block text-xs font-semibold text-[#78716C] mb-1">{{ 'queues.queueName' | t }}</label>
            <input [(ngModel)]="newQueueName" [placeholder]="'queues.queueNamePlaceholder' | t" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-3 py-2 text-sm" />
          </div>
          <div>
            <label class="block text-xs font-semibold text-[#78716C] mb-1">{{ 'queues.date' | t }}</label>
            <input type="date" [(ngModel)]="newQueueDate" class="w-full rounded-xl border border-[#EAE5DC] bg-[#FBF9F5] px-3 py-2 text-sm" />
          </div>
          <button
            type="button"
            (click)="createQueue()"
            class="rounded-xl bg-[#D96B43] py-2.5 text-sm font-semibold text-white hover:bg-[#C25832] transition-colors cursor-pointer"
          >
            {{ 'queues.openQueueBtn' | t }}
          </button>
        </div>
      }

      <!-- Active Ticket Control Panel -->
      @if (activeTicket(); as t) {
        <div class="animate-scale-pop rounded-3xl bg-[#1B4332] text-[#FBF9F5] p-6 shadow-xl flex flex-col lg:flex-row lg:items-center justify-between gap-6 relative overflow-hidden">
          <div class="pointer-events-none absolute -end-10 -bottom-10 h-32 w-32 rounded-full bg-[#D96B43]/20 blur-2xl"></div>
          <div class="space-y-1 relative">
            <p class="text-xs uppercase tracking-widest text-[#FBF9F5]/70">{{ 'queues.activeTicket' | t }} · {{ t.queueName }}</p>
            <div class="flex items-center gap-4">
              @for (num of [t.ticketNumber]; track num) {
                <span class="animate-ticket-flip text-5xl font-extrabold tabular-nums" dir="ltr">#{{ num }}</span>
              }
              <app-status-badge [status]="t.status" />
            </div>
          </div>

          <div class="flex flex-wrap items-center gap-2.5">
            @if (t.status === 'Called') {
              <button
                type="button"
                (click)="startTicket(t.id)"
                class="rounded-xl bg-[#D96B43] px-5 py-2.5 text-sm font-semibold text-white hover:bg-[#C25832] cursor-pointer"
              >
                {{ 'queues.start' | t }}
              </button>
            }
            @if (t.status === 'InProgress') {
              <button
                type="button"
                (click)="completeTicket(t.id)"
                class="rounded-xl bg-[#FBF9F5] px-5 py-2.5 text-sm font-semibold text-[#1B4332] hover:bg-white cursor-pointer"
              >
                {{ 'queues.complete' | t }}
              </button>

              @if (employees().length > 0) {
                <div class="flex items-center gap-1.5">
                  <select [(ngModel)]="reassignEmployeeId" class="rounded-xl bg-[#143326] border border-[#FBF9F5]/20 px-3 py-2 text-xs text-[#FBF9F5]">
                    @for (e of employees(); track e.id) {
                      <option [value]="e.id">{{ e.fullName }}</option>
                    }
                  </select>
                  <button
                    type="button"
                    (click)="reassignTicket(t.id)"
                    class="rounded-xl border border-[#FBF9F5]/30 px-3 py-2 text-xs font-semibold hover:bg-[#143326] cursor-pointer"
                  >
                    {{ 'queues.reassign' | t }}
                  </button>
                </div>
              }
            }
            @if (t.status === 'Called' || t.status === 'InProgress') {
              <button
                type="button"
                (click)="markNoShow(t.id)"
                class="rounded-xl border border-[#FBF9F5]/30 px-4 py-2.5 text-xs font-semibold text-[#FCA5A5] hover:bg-[#143326] cursor-pointer"
              >
                {{ 'queues.noShow' | t }}
              </button>
            }
          </div>
        </div>
      }

      <!-- Queues Grid -->
      @if (queues().length === 0) {
        <div class="rounded-2xl border border-dashed border-[#EAE5DC] bg-[#FFFFFF] p-12 text-center space-y-2">
          <p class="text-base font-semibold text-[#1C1917]">{{ 'queues.noQueues' | t }}</p>
          <p class="text-sm text-[#78716C]">{{ 'queues.noQueuesSub' | t }}</p>
        </div>
      } @else {
        <div class="grid md:grid-cols-2 gap-5">
          @for (q of sortedQueues(); track q.id) {
            <div class="card-interactive animate-fade-up rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-4">
              <div class="flex items-start justify-between gap-3">
                <div>
                  <p class="text-xs font-semibold text-[#78716C]">{{ q.serviceName }} · {{ q.queueDate }}</p>
                  <h3 class="text-lg font-bold text-[#1C1917] mt-0.5">{{ q.name }}</h3>
                </div>
                <app-status-badge [status]="q.status" />
              </div>

              @if (q.status === 'Open' && (q.waitingCount === 0 || isDrained(q.id))) {
                <div class="animate-scale-pop flex items-center justify-between rounded-xl bg-[#E9F0EC]/70 border border-[#1B4332]/20 px-4 py-3">
                  <p class="text-xs font-semibold text-[#1B4332]">{{ 'queues.allCaughtUp' | t }}</p>
                  <button
                    type="button"
                    (click)="refreshQueue(q.id)"
                    class="btn-tactile rounded-lg bg-[#1B4332] px-3 py-1.5 text-xs font-semibold text-[#FBF9F5] cursor-pointer"
                  >
                    {{ 'queues.checkAgain' | t }}
                  </button>
                </div>
              } @else {
                <div class="flex items-center justify-between rounded-xl bg-[#FBF9F5] border border-[#EAE5DC] px-4 py-3">
                  <div class="flex items-center gap-4">
                    <div>
                      <p class="text-xs text-[#78716C]">{{ 'queues.currentTicket' | t }}</p>
                      <p class="text-2xl font-extrabold text-[#1B4332] tabular-nums" dir="ltr">#{{ q.currentTicketNumber }}</p>
                    </div>
                    @if (q.waitingCount !== undefined) {
                      <div class="border-s border-[#EAE5DC] ps-4">
                        <p class="text-xs text-[#78716C]">{{ 'queues.waiting' | t }}</p>
                        <p class="text-2xl font-extrabold text-[#D96B43] tabular-nums">{{ q.waitingCount }}</p>
                      </div>
                    }
                  </div>
                  <button
                    type="button"
                    (click)="callNext(q.id)"
                    [disabled]="q.status !== 'Open' || q.waitingCount === 0"
                    class="btn-tactile btn-shimmer rounded-xl bg-[#D96B43] px-5 py-2.5 text-sm font-semibold text-white hover:bg-[#C25832] disabled:opacity-40 cursor-pointer"
                  >
                    {{ 'queues.callNext' | t }}
                  </button>
                </div>
              }

              <div class="flex items-center gap-2 pt-1">
                <button
                  type="button"
                  (click)="setStatus(q.id, 1)"
                  [disabled]="q.status === 'Open'"
                  class="btn-tactile rounded-lg border px-3 py-1.5 text-xs font-semibold cursor-pointer disabled:opacity-50"
                  [class]="q.status === 'Open' ? 'border-[#1B4332] bg-[#E9F0EC] text-[#1B4332]' : 'border-[#EAE5DC] hover:border-[#1B4332]'"
                >{{ 'status.Open' | t }}</button>
                <button
                  type="button"
                  (click)="setStatus(q.id, 2)"
                  [disabled]="q.status === 'Paused'"
                  class="btn-tactile rounded-lg border px-3 py-1.5 text-xs font-semibold cursor-pointer disabled:opacity-50"
                  [class]="q.status === 'Paused' ? 'border-[#D97706] bg-[#FEF3C7] text-[#92400E]' : 'border-[#EAE5DC] hover:border-[#D97706]'"
                >{{ 'queues.pause' | t }}</button>
                <button
                  type="button"
                  (click)="setStatus(q.id, 3)"
                  [disabled]="q.status === 'Closed'"
                  class="btn-tactile rounded-lg border px-3 py-1.5 text-xs font-semibold cursor-pointer disabled:opacity-50"
                  [class]="q.status === 'Closed' ? 'border-[#991B1B] bg-[#FEE2E2] text-[#991B1B]' : 'border-[#EAE5DC] text-[#991B1B] hover:border-[#991B1B]'"
                >{{ 'queues.closeQueue' | t }}</button>
              </div>
            </div>
          }
        </div>
      }
    </div>
  `
})
export class ProviderQueuesPage implements OnInit {
  readonly auth = inject(AuthService);
  private readonly service = inject(ProviderWorkspaceService);
  private readonly signalR = inject(SignalRService);
  private readonly toast = inject(ToastService);

  readonly queues = signal<QueueItem[]>([]);
  readonly drainedIds = signal<string[]>([]);
  readonly sortedQueues = computed(() => {
    const rank: Record<string, number> = { Open: 0, Paused: 1, Closed: 2 };
    return [...this.queues()].sort((a, b) => {
      const rDiff = (rank[a.status] ?? 3) - (rank[b.status] ?? 3);
      if (rDiff !== 0) return rDiff;
      return b.queueDate.localeCompare(a.queueDate);
    });
  });
  readonly services = signal<ServiceItem[]>([]);
  readonly employees = signal<EmployeeItem[]>([]);
  readonly activeTicket = signal<TicketItem | null>(null);
  readonly showCreate = signal(false);

  newQueueServiceId = '';
  newQueueName = '';
  newQueueDate = new Date().toISOString().slice(0, 10);
  reassignEmployeeId = '';

  private lastLoadedProviderId: string | null = null;

  constructor() {
    effect(() => {
      const user = this.auth.currentUser();
      const pid = user?.providerId || (user?.role === 'Provider' ? user.actorId : null);
      if (pid && pid !== this.lastLoadedProviderId) {
        this.lastLoadedProviderId = pid;
        this.loadData(pid);
      }
    });
  }

  ngOnInit(): void {
    this.loadData();
    this.signalR.queueStatusChanged$.subscribe(() => this.loadData());
  }

  loadData(explicitProviderId?: string): void {
    const user = this.auth.currentUser();
    const providerId =
      explicitProviderId || user?.providerId || (user?.role === 'Provider' ? user.actorId : null);
    if (!providerId) return;

    this.service.getQueues(providerId).subscribe((list) => {
      this.queues.set(list);
      list.forEach((q) => void this.signalR.joinQueueGroup(q.id));
    });

    this.service.getServices(providerId, true).subscribe((list) => {
      this.services.set(list);
      if (!this.newQueueServiceId && list.length > 0) {
        this.newQueueServiceId = list[0].id;
      }
    });

    this.service.getProviderEmployees(providerId).subscribe((list) => {
      this.employees.set(list);
      if (!this.reassignEmployeeId && list.length > 0) {
        this.reassignEmployeeId = list[0].id;
      }
    });
  }

  toggleCreate(): void {
    this.showCreate.update((v) => !v);
  }

  createQueue(): void {
    if (!this.newQueueServiceId || !this.newQueueName) return;
    this.service
      .createQueue({
        serviceId: this.newQueueServiceId,
        name: this.newQueueName,
        queueDate: this.newQueueDate,
        maxCapacity: 50
      })
      .subscribe(() => {
        this.toast.success('Queue opened');
        this.newQueueName = '';
        this.showCreate.set(false);
        this.loadData();
      });
  }

  setStatus(queueId: string, status: number): void {
    this.service.updateQueueStatus(queueId, status).subscribe(() => {
      this.toast.success('Queue status updated');
      this.loadData();
    });
  }

  isDrained(queueId: string): boolean {
    return this.drainedIds().includes(queueId);
  }

  refreshQueue(queueId: string): void {
    this.drainedIds.update((ids) => ids.filter((id) => id !== queueId));
    this.loadData();
  }

  callNext(queueId: string): void {
    this.service.callNextTicket(queueId).subscribe({
      next: (ticket) => {
        this.drainedIds.update((ids) => ids.filter((id) => id !== queueId));
        this.activeTicket.set(ticket);
        this.toast.success(`#${ticket.ticketNumber}`);
      },
      error: (err) => {
        if (err?.status === 404) {
          this.drainedIds.update((ids) => (ids.includes(queueId) ? ids : [...ids, queueId]));
        }
      }
    });
  }

  startTicket(ticketId: string): void {
    this.service.startTicket(ticketId).subscribe((ticket) => {
      this.activeTicket.set(ticket);
      this.toast.success(`Started Ticket #${ticket.ticketNumber}`);
    });
  }

  completeTicket(ticketId: string): void {
    this.service.completeTicket(ticketId).subscribe(() => {
      this.activeTicket.set(null);
      this.toast.success('Ticket completed');
    });
  }

  markNoShow(ticketId: string): void {
    this.service.markTicketNoShow(ticketId).subscribe(() => {
      this.activeTicket.set(null);
      this.toast.info('Marked as No-Show');
    });
  }

  reassignTicket(ticketId: string): void {
    if (!this.reassignEmployeeId) return;
    this.service.reassignTicket(ticketId, this.reassignEmployeeId).subscribe((ticket) => {
      this.activeTicket.set(ticket);
      this.toast.success('Ticket reassigned');
    });
  }
}
