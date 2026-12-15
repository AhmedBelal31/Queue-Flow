import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { I18nService } from '../../core/services/i18n.service';

@Component({
  selector: 'app-lang-switcher',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <button
      type="button"
      (click)="i18n.toggle()"
      class="inline-flex items-center gap-1.5 rounded-xl border border-[#EAE5DC] bg-[#FFFFFF] px-3 py-1.5 text-xs font-semibold text-[#1C1917] hover:border-[#1B4332] hover:text-[#1B4332] transition-colors cursor-pointer"
      [attr.aria-label]="i18n.lang() === 'en' ? 'Switch to Arabic' : 'Switch to English'"
    >
      <span class="h-1.5 w-1.5 rounded-full bg-[#D96B43]"></span>
      {{ i18n.lang() === 'en' ? 'عربي' : 'EN' }}
    </button>
  `
})
export class LangSwitcherComponent {
  readonly i18n = inject(I18nService);
}
