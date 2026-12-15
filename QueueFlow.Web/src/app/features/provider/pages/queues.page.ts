import { ChangeDetectionStrategy, Component, OnInit, effect, inject, signal } from '@angular/core';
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
        <div class="rounded-3xl bg-[#1B4332] text-[#FBF9F5] p-6 shadow-lg flex flex-col lg:flex-row lg:items-center justify-between gap-6">
          <div class="space-y-1">
            <p class="text-xs uppercase tracking-widest text-[#FBF9F5]/70">{{ 'queues.activeTicket' | t }} · {{ t.queueName }}</p>
            <div class="flex items-center gap-4">
              <span class="text-5xl font-extrabold tabular-nums" dir="ltr">#{{ t.ticketNumber }}</span>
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
          @for (q of queues(); track q.id) {
            <div class="card-interactive animate-fade-up rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-4">
              <div class="flex items-start justify-between gap-3">
                <div>
                  <p class="text-xs font-semibold text-[#78716C]">{{ q.serviceName }} · {{ q.queueDate }}</p>
                  <h3 class="text-lg font-bold text-[#1C1917] mt-0.5">{{ q.name }}</h3>
                </div>
                <app-status-badge [status]="q.status" />
              </div>

              <div class="flex items-center justify-between rounded-xl bg-[#FBF9F5] border border-[#EAE5DC] px-4 py-3">
                <div>
                  <p class="text-xs text-[#78716C]">{{ 'queues.currentTicket' | t }}</p>
                  <p class="text-2xl font-extrabold text-[#1B4332] tabular-nums">#{{ q.currentTicketNumber }}</p>
                </div>
                <button
                  type="button"
                  (click)="callNext(q.id)"
                  [disabled]="q.status !== 'Open'"
                  class="rounded-xl bg-[#D96B43] px-5 py-2.5 text-sm font-semibold text-white hover:bg-[#C25832] disabled:opacity-40 transition-colors cursor-pointer"
                >
                  {{ 'queues.callNext' | t }}
                </button>
              </div>

              <div class="flex items-center gap-2 pt-1">
                <button type="button" (click)="setStatus(q.id, 1)" class="rounded-lg border border-[#EAE5DC] px-3 py-1.5 text-xs font-semibold hover:border-[#1B4332] cursor-pointer">{{ 'status.Open' | t }}</button>
                <button type="button" (click)="setStatus(q.id, 2)" class="rounded-lg border border-[#EAE5DC] px-3 py-1.5 text-xs font-semibold hover:border-[#D97706] cursor-pointer">{{ 'queues.pause' | t }}</button>
                <button type="button" (click)="setStatus(q.id, 3)" class="rounded-lg border border-[#EAE5DC] px-3 py-1.5 text-xs font-semibold text-[#991B1B] hover:border-[#991B1B] cursor-pointer">{{ 'queues.closeQueue' | t }}</button>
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

  callNext(queueId: string): void {
    this.service.callNextTicket(queueId).subscribe((ticket) => {
      this.activeTicket.set(ticket);
      this.toast.success(`Called Ticket #${ticket.ticketNumber}`);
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
