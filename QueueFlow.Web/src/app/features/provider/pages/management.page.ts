import { CurrencyPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { EmployeeItem, ServiceItem } from '../models/provider.models';
import { ProviderWorkspaceService } from '../services/provider-workspace.service';
import { TranslatePipe } from '../../../shared/pipes/translate.pipe';

@Component({
  selector: 'app-provider-management-page',
  standalone: true,
  imports: [FormsModule, CurrencyPipe, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="space-y-10">
      <div>
        <p class="text-xs font-bold uppercase tracking-widest text-[#D96B43]">{{ 'nav.management' | t }}</p>
        <h1 class="text-3xl font-extrabold text-[#1C1917] mt-1">{{ 'mgmt.title' | t }}</h1>
      </div>

      <div class="grid lg:grid-cols-2 gap-8">
        <!-- Services Section -->
        <section class="rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-5">
          <h2 class="text-lg font-bold text-[#1C1917]">{{ 'mgmt.services' | t }}</h2>

          <div class="grid grid-cols-2 gap-3 rounded-xl bg-[#FBF9F5] border border-[#EAE5DC] p-4">
            <input [(ngModel)]="svcName" [placeholder]="'mgmt.serviceName' | t" class="col-span-2 rounded-lg border border-[#EAE5DC] bg-white px-3 py-2 text-sm" />
            <input [(ngModel)]="svcDesc" [placeholder]="'mgmt.description' | t" class="col-span-2 rounded-lg border border-[#EAE5DC] bg-white px-3 py-2 text-sm" />
            <input type="number" [(ngModel)]="svcPrice" [placeholder]="'mgmt.price' | t" class="rounded-lg border border-[#EAE5DC] bg-white px-3 py-2 text-sm" />
            <input type="number" [(ngModel)]="svcDuration" [placeholder]="'mgmt.duration' | t" class="rounded-lg border border-[#EAE5DC] bg-white px-3 py-2 text-sm" />
            <button type="button" (click)="addService()" class="col-span-2 rounded-xl bg-[#1B4332] py-2 text-xs font-semibold text-[#FBF9F5] hover:bg-[#143326] cursor-pointer">
              + {{ 'mgmt.addService' | t }}
            </button>
          </div>

          <div class="space-y-2.5">
            @for (s of services(); track s.id) {
              <div class="flex items-center justify-between rounded-xl border border-[#EAE5DC] px-4 py-3">
                <div>
                  <p class="text-sm font-semibold text-[#1C1917]">{{ s.name }}</p>
                  <p class="text-xs text-[#78716C]">{{ s.durationInMinutes }} {{ 'common.minutes' | t }} · {{ s.price | currency:'EGP ':'symbol':'1.0-0' }}</p>
                </div>
                <button type="button" (click)="removeService(s.id)" class="text-xs font-semibold text-[#991B1B] hover:underline cursor-pointer">{{ 'common.delete' | t }}</button>
              </div>
            }
          </div>
        </section>

        <!-- Staff Section -->
        <section class="rounded-2xl border border-[#EAE5DC] bg-[#FFFFFF] p-6 space-y-5">
          <h2 class="text-lg font-bold text-[#1C1917]">{{ 'mgmt.employees' | t }}</h2>

          <div class="grid grid-cols-2 gap-3 rounded-xl bg-[#FBF9F5] border border-[#EAE5DC] p-4">
            <input [(ngModel)]="empName" [placeholder]="'mgmt.employeeName' | t" class="rounded-lg border border-[#EAE5DC] bg-white px-3 py-2 text-sm" />
            <input [(ngModel)]="empTitle" [placeholder]="'mgmt.jobTitle' | t" class="rounded-lg border border-[#EAE5DC] bg-white px-3 py-2 text-sm" />
            <input type="email" [(ngModel)]="empEmail" [placeholder]="'auth.email' | t" class="rounded-lg border border-[#EAE5DC] bg-white px-3 py-2 text-sm" />
            <input type="password" [(ngModel)]="empPass" [placeholder]="'auth.password' | t" class="rounded-lg border border-[#EAE5DC] bg-white px-3 py-2 text-sm" />
            <button type="button" (click)="addEmployee()" class="col-span-2 rounded-xl bg-[#D96B43] py-2 text-xs font-semibold text-white hover:bg-[#C25832] cursor-pointer">
              + {{ 'mgmt.addEmployee' | t }}
            </button>
          </div>

          <div class="space-y-2.5">
            @for (e of employees(); track e.id) {
              <div class="flex items-center justify-between rounded-xl border border-[#EAE5DC] px-4 py-3">
                <div>
                  <p class="text-sm font-semibold text-[#1C1917]">{{ e.fullName }}</p>
                  <p class="text-xs text-[#78716C]">{{ e.jobTitle }} · {{ e.email }}</p>
                </div>
                <button type="button" (click)="removeEmployee(e.id)" class="text-xs font-semibold text-[#991B1B] hover:underline cursor-pointer">{{ 'common.delete' | t }}</button>
              </div>
            }
          </div>
        </section>
      </div>
    </div>
  `
})
export class ProviderManagementPage implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly service = inject(ProviderWorkspaceService);
  private readonly toast = inject(ToastService);

  readonly services = signal<ServiceItem[]>([]);
  readonly employees = signal<EmployeeItem[]>([]);

  svcName = '';
  svcDesc = '';
  svcPrice = 200;
  svcDuration = 30;

  empName = '';
  empTitle = '';
  empEmail = '';
  empPass = 'Password123!';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    const providerId = this.auth.currentUser()?.actorId;
    if (!providerId) return;
    this.service.getServices(providerId).subscribe((list) => this.services.set(list));
    this.service.getEmployees().subscribe((list) => this.employees.set(list));
  }

  addService(): void {
    if (!this.svcName) return;
    this.service
      .createService({
        name: this.svcName,
        description: this.svcDesc,
        price: Number(this.svcPrice),
        durationInMinutes: Number(this.svcDuration)
      })
      .subscribe(() => {
        this.toast.success('Service added');
        this.svcName = '';
        this.svcDesc = '';
        this.load();
      });
  }

  removeService(id: string): void {
    this.service.deleteService(id).subscribe(() => {
      this.toast.info('Service deleted');
      this.load();
    });
  }

  addEmployee(): void {
    if (!this.empName || !this.empEmail) return;
    this.service
      .createEmployee({
        fullName: this.empName,
        jobTitle: this.empTitle || 'Specialist',
        email: this.empEmail,
        password: this.empPass
      })
      .subscribe(() => {
        this.toast.success('Employee account created');
        this.empName = '';
        this.empTitle = '';
        this.empEmail = '';
        this.load();
      });
  }

  removeEmployee(id: string): void {
    this.service.deleteEmployee(id).subscribe(() => {
      this.toast.info('Employee removed');
      this.load();
    });
  }
}
