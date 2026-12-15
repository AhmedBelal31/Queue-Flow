import { Injectable, computed, effect, signal } from '@angular/core';
import { Lang, TRANSLATIONS } from '../i18n/translations';

const LANG_KEY = 'qf_lang';

@Injectable({ providedIn: 'root' })
export class I18nService {
  readonly lang = signal<Lang>(this.loadInitialLang());
  readonly isRtl = computed(() => this.lang() === 'ar');

  constructor() {
    effect(() => {
      const current = this.lang();
      document.documentElement.lang = current;
      document.documentElement.dir = current === 'ar' ? 'rtl' : 'ltr';
      localStorage.setItem(LANG_KEY, current);
    });
  }

  setLang(lang: Lang): void {
    this.lang.set(lang);
  }

  toggle(): void {
    this.lang.update((l) => (l === 'en' ? 'ar' : 'en'));
  }

  t(key: string): string {
    const dict = TRANSLATIONS[this.lang()];
    return dict[key] ?? TRANSLATIONS.en[key] ?? key;
  }

  private loadInitialLang(): Lang {
    const saved = localStorage.getItem(LANG_KEY);
    return saved === 'ar' || saved === 'en' ? saved : 'en';
  }
}
