import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse, AppNotification } from '../../core/models/api-response.model';
import { AuthService } from '../../core/services/auth.service';
import { I18nService } from '../../core/services/i18n.service';
import { SignalRService } from '../../core/services/signalr.service';
import { BrandLogoComponent } from '../components/brand-logo.component';
import { LangSwitcherComponent } from '../components/lang-switcher.component';
import { TranslatePipe } from '../pipes/translate.pipe';

interface NavItem {
  labelKey: string;
  path: string;
  roles: string[];
}

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, BrandLogoComponent, LangSwitcherComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="min-h-screen bg-[#FBF9F5] flex">
      <!-- Warm Editorial Sidebar -->
      <aside class="hidden md:flex md:w-64 md:flex-col border-e border-[#EAE5DC] bg-[#FFFFFF] px-4 py-6 justify-between shrink-0">
        <div class="space-y-8">
          <a routerLink="/" class="flex items-center gap-2.5 px-2">
            <app-brand-logo [size]="36" [showWordmark]="false" />
            <div>
              <p class="text-lg font-extrabold leading-none text-[#1C1917]">Queue<span class="text-[#1B4332]">Flow</span></p>
              <p class="text-[11px] font-medium text-[#78716C] mt-0.5">{{ ('role.' + (auth.role() || 'Customer')) | t }} · {{ 'app.workspace' | t }}</p>
            </div>
          </a>

          <nav class="space-y-1">
            @for (item of visibleNav(); track item.path) {
              <a
                [routerLink]="item.path"
                routerLinkActive="bg-[#E9F0EC] text-[#1B4332] font-semibold"
                class="flex items-center gap-3 rounded-xl px-3.5 py-2.5 text-sm font-medium text-[#78716C] hover:bg-[#F4EFE6] hover:text-[#1C1917] transition-colors"
              >
                <span class="h-1.5 w-1.5 rounded-full bg-current opacity-60"></span>
                {{ item.labelKey | t }}
              </a>
            }
          </nav>
        </div>

        <div class="space-y-3 border-t border-[#EAE5DC] pt-4">
          <div class="flex items-center justify-between px-2 text-xs">
            <span class="text-[#78716C]">{{ 'common.liveSignalR' | t }}</span>
            <span class="inline-flex items-center gap-1.5 font-semibold" [class]="signalR.isConnected() ? 'text-[#1B4332]' : 'text-[#78716C]'">
              <span class="h-2 w-2 rounded-full" [class]="signalR.isConnected() ? 'live-dot bg-[#15803D] text-[#15803D]' : 'bg-[#A8A29E]'"></span>
              {{ (signalR.isConnected() ? 'common.connected' : 'common.offline') | t }}
            </span>
          </div>

          <div class="rounded-2xl bg-[#FBF9F5] border border-[#EAE5DC] p-3">
            <p class="text-xs font-semibold text-[#1C1917] truncate">{{ auth.currentUser()?.displayName || auth.currentUser()?.email }}</p>
            <p class="text-[11px] text-[#78716C] truncate">{{ auth.currentUser()?.email }}</p>
            <button
              type="button"
              (click)="logout()"
              class="mt-2.5 w-full rounded-lg border border-[#EAE5DC] bg-white py-1.5 text-xs font-semibold text-[#991B1B] hover:bg-[#FEE2E2]/50 transition-colors cursor-pointer"
            >
              {{ 'common.signOut' | t }}
            </button>
          </div>
        </div>
      </aside>

      <!-- Main Column -->
      <div class="flex-1 flex flex-col min-w-0">
        <!-- Top Header -->
        <header class="h-16 border-b border-[#EAE5DC] bg-[#FBF9F5]/90 backdrop-blur-md px-6 flex items-center justify-between sticky top-0 z-20">
          <div class="flex items-center gap-3 md:hidden">
            <div class="h-8 w-8 rounded-lg bg-[#1B4332] text-[#FBF9F5] flex items-center justify-center font-bold">Q</div>
            <span class="font-bold text-[#1C1917]">QueueFlow</span>
          </div>

          <div class="hidden md:block text-sm text-[#78716C]">
            {{ 'common.signedInAs' | t }} <span class="font-semibold text-[#1C1917]">{{ auth.currentUser()?.displayName || auth.currentUser()?.email }}</span>
          </div>

          <div class="flex items-center gap-2.5">
            <app-lang-switcher />

            <!-- Notifications Bell -->
            <div class="relative">
              <button
                type="button"
                (click)="toggleNotifications()"
                class="relative rounded-xl border border-[#EAE5DC] bg-[#FFFFFF] px-3.5 py-2 text-xs font-semibold text-[#1C1917] hover:border-[#1B4332] transition-colors cursor-pointer flex items-center gap-2"
              >
                <span>{{ 'common.notifications' | t }}</span>
                @if (unreadCount() > 0) {
                  <span class="rounded-full bg-[#D96B43] px-1.5 py-0.5 text-[10px] font-bold text-white tabular-nums">
                    {{ unreadCount() }}
                  </span>
                }
              </button>

              @if (notifOpen()) {
                <div class="absolute end-0 mt-2 w-80 rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] shadow-xl p-3 space-y-2 z-40">
                  <div class="flex items-center justify-between px-1">
                    <span class="text-xs font-bold uppercase tracking-wider text-[#78716C]">{{ 'common.recentAlerts' | t }}</span>
                    <button type="button" (click)="notifOpen.set(false)" class="text-xs text-[#78716C] cursor-pointer">{{ 'common.close' | t }}</button>
                  </div>
                  @if (notifications().length === 0) {
                    <p class="py-6 text-center text-xs text-[#78716C]">{{ 'common.noNotifications' | t }}</p>
                  } @else {
                    <div class="max-h-72 overflow-y-auto space-y-1.5">
                      @for (n of notifications(); track n.id) {
                        <div
                          (click)="markRead(n)"
                          class="rounded-xl p-2.5 text-xs border transition-colors cursor-pointer"
                          [class]="n.isRead ? 'border-transparent bg-[#FBF9F5] text-[#78716C]' : 'border-[#D96B43]/30 bg-[#FCEEE8]/40 text-[#1C1917]'"
                        >
                          <p class="font-semibold">{{ n.title }}</p>
                          <p class="mt-0.5 opacity-80">{{ n.message }}</p>
                        </div>
                      }
                    </div>
                  }
                </div>
              }
            </div>
          </div>
        </header>

        <!-- Routed Content -->
        <main class="flex-1 p-6 lg:p-8 pb-24 md:pb-8 max-w-6xl w-full mx-auto animate-fade-up">
          <router-outlet />
        </main>

        <!-- Frosted Mobile Bottom Navigation -->
        <nav class="md:hidden fixed bottom-0 inset-x-0 z-30 border-t border-[#EAE5DC] bg-[#FFFFFF]/90 backdrop-blur-lg px-2 py-2 flex items-center justify-around">
          @for (item of visibleNav(); track item.path) {
            <a
              [routerLink]="item.path"
              routerLinkActive="text-[#1B4332] bg-[#E9F0EC] font-bold"
              class="flex flex-col items-center rounded-xl px-2.5 py-1.5 text-[11px] font-medium text-[#78716C] transition-all"
            >
              {{ item.labelKey | t }}
            </a>
          }
        </nav>
      </div>
    </div>
  `
})
export class AppShellComponent implements OnInit, OnDestroy {
  readonly auth = inject(AuthService);
  readonly signalR = inject(SignalRService);
  readonly i18n = inject(I18nService);
  private readonly http = inject(HttpClient);

  readonly notifOpen = signal(false);
  readonly notifications = signal<AppNotification[]>([]);
  readonly unreadCount = computed(() => this.notifications().filter((n) => !n.isRead).length);

  private readonly navItems: NavItem[] = [
    { labelKey: 'nav.overview', path: '/provider/overview', roles: ['Provider'] },
    { labelKey: 'nav.queues', path: '/provider/queues', roles: ['Provider', 'Employee'] },
    { labelKey: 'nav.appointments', path: '/provider/appointments', roles: ['Provider', 'Employee'] },
    { labelKey: 'nav.management', path: '/provider/management', roles: ['Provider'] },
    { labelKey: 'nav.schedule', path: '/provider/schedule', roles: ['Provider'] },
    { labelKey: 'nav.explore', path: '/customer/explore', roles: ['Customer'] },
    { labelKey: 'nav.myTickets', path: '/customer/tickets', roles: ['Customer'] },
    { labelKey: 'nav.myAppointments', path: '/customer/appointments', roles: ['Customer'] }
  ];

  readonly visibleNav = computed(() => {
    const role = this.auth.role();
    return role ? this.navItems.filter((item) => item.roles.includes(role)) : [];
  });

  ngOnInit(): void {
    this.auth.loadMe().subscribe();
    void this.signalR.start();
    this.loadNotifications();
    this.signalR.notification$.subscribe((incoming) => {
      this.notifications.update((list) => [incoming, ...list]);
    });
  }

  ngOnDestroy(): void {
    void this.signalR.stop();
  }

  toggleNotifications(): void {
    this.notifOpen.update((v) => !v);
    if (this.notifOpen()) {
      this.loadNotifications();
    }
  }

  markRead(n: AppNotification): void {
    if (n.isRead) return;
    this.http.patch(`${environment.apiUrl}/notifications/${n.id}/read`, {}).subscribe(() => {
      this.notifications.update((list) =>
        list.map((item) => (item.id === n.id ? { ...item, isRead: true } : item))
      );
    });
  }

  logout(): void {
    void this.signalR.stop();
    this.auth.logout();
  }

  private loadNotifications(): void {
    this.http
      .get<ApiResponse<AppNotification[]>>(`${environment.apiUrl}/notifications`)
      .pipe(map((r) => r.data))
      .subscribe({ next: (data) => this.notifications.set(data), error: () => {} });
  }
}
