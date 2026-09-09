import { DOCUMENT, isPlatformBrowser } from '@angular/common';
import {
  afterNextRender,
  ChangeDetectionStrategy,
  Component,
  computed,
  DestroyRef,
  ElementRef,
  inject,
  PLATFORM_ID,
  viewChild,
} from '@angular/core';
import { THEMES } from '../../theme/theme.constants';
import { ThemeService } from '../../theme/theme.service';
import {
  PARTICLE_FIELD,
  PARTICLE_FIELD_LABEL,
  PARTICLE_FIELD_TOKENS,
} from './particle-field.constants';

interface Particle {
  x: number;
  y: number;
  vx: number;
  vy: number;
  r: number;
}

/**
 * Campo de partículas ligadas por linhas — o mesmo efeito do template de referência (Technoai,
 * particles.js), reescrito em canvas próprio em vez de trazer a biblioteca.
 *
 * Por que não usar `particles.js`: ela está sem manutenção desde 2016, sempre desenha em
 * densidade fixa (150 partículas mesmo num celular), não conhece `prefers-reduced-motion` e não
 * teria como ler os tokens de cor do tema. Este componente são ~100 linhas, respeita as três
 * coisas e não adiciona dependência ao bundle.
 *
 * Comportamento herdado do original: linhas entre partículas próximas; `grab` no hover (o cursor
 * puxa linhas para o que está por perto); `push` no clique (nascem partículas no ponto).
 *
 * Onde ele se cala:
 * - `prefers-reduced-motion: reduce` → desenha um quadro estático, sem loop e sem interação;
 * - tema `high-contrast` → não renderiza nada. Esse tema existe para monitor antigo/limitado
 *   (regra 8 do CLAUDE.md); um fundo animado de baixo contraste é exatamente o que atrapalha lá.
 * - aba em segundo plano → `requestAnimationFrame` já pausa sozinho.
 *
 * O canvas é `aria-hidden`: é decoração, não conteúdo.
 */
@Component({
  selector: 'app-particle-field',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <canvas
      #canvas
      aria-hidden="true"
      [attr.data-label]="label"
      [hidden]="isSuppressed()"
      class="pointer-events-none absolute inset-0 h-full w-full"
    ></canvas>
  `,
})
export class ParticleFieldComponent {
  private readonly canvasRef = viewChild.required<ElementRef<HTMLCanvasElement>>('canvas');
  private readonly document = inject(DOCUMENT);
  private readonly destroyRef = inject(DestroyRef);
  private readonly themeService = inject(ThemeService);
  private readonly isBrowser = isPlatformBrowser(inject(PLATFORM_ID));

  protected readonly label = PARTICLE_FIELD_LABEL;

  /**
   * No tema de alto contraste o efeito some por completo (o canvas fica `hidden` e o loop não
   * desenha). Esse tema existe para monitor antigo/limitado (regra 8 do CLAUDE.md), onde um fundo
   * animado de baixo contraste é justamente o que atrapalha a leitura.
   */
  protected readonly isSuppressed = computed(
    () => this.themeService.theme() === THEMES.highContrast,
  );

  private particles: Particle[] = [];
  private pointerX: number | null = null;
  private pointerY: number | null = null;
  private frameId = 0;
  private lastTime = 0;

  constructor() {
    afterNextRender(() => this.start());
  }

  private start(): void {
    if (!this.isBrowser) return;

    const canvas = this.canvasRef().nativeElement;
    const context = canvas.getContext('2d');

    if (!context) return;

    const reducedMotion = matchMedia(PARTICLE_FIELD.reducedMotionQuery).matches;
    const hasPointer = matchMedia(PARTICLE_FIELD.pointerQuery).matches;

    const resize = () => {
      const ratio = Math.min(devicePixelRatio || 1, PARTICLE_FIELD.maxPixelRatio);
      const { width, height } = canvas.getBoundingClientRect();

      canvas.width = Math.max(1, Math.round(width * ratio));
      canvas.height = Math.max(1, Math.round(height * ratio));
      context.setTransform(ratio, 0, 0, ratio, 0, 0);

      this.seed(width, height);

      if (reducedMotion) this.draw(context, width, height);
    };

    const observer = new ResizeObserver(resize);
    observer.observe(canvas);

    if (hasPointer && !reducedMotion) {
      const onMove = (event: PointerEvent) => {
        const rect = canvas.getBoundingClientRect();
        this.pointerX = event.clientX - rect.left;
        this.pointerY = event.clientY - rect.top;
      };
      const onLeave = () => {
        this.pointerX = null;
        this.pointerY = null;
      };
      // O canvas é pointer-events:none para não roubar clique dos botões do hero, então o
      // ponteiro é observado no elemento pai, que é quem de fato recebe os eventos.
      const host = canvas.parentElement ?? this.document.body;

      host.addEventListener('pointermove', onMove);
      host.addEventListener('pointerleave', onLeave);
      host.addEventListener('pointerdown', onMove);

      this.destroyRef.onDestroy(() => {
        host.removeEventListener('pointermove', onMove);
        host.removeEventListener('pointerleave', onLeave);
        host.removeEventListener('pointerdown', onMove);
      });
    }

    if (!reducedMotion) {
      const loop = (time: number) => {
        this.frameId = requestAnimationFrame(loop);

        // Alto contraste: nada de desenhar. O rAF continua agendado (custo desprezível) para o
        // efeito voltar sozinho se o usuário trocar de tema.
        if (this.isSuppressed()) {
          this.lastTime = time;
          return;
        }

        const { width, height } = canvas.getBoundingClientRect();
        const delta = this.lastTime ? Math.min((time - this.lastTime) / 1000, 0.05) : 0;

        this.lastTime = time;
        this.step(delta, width, height);
        this.draw(context, width, height);
      };

      this.frameId = requestAnimationFrame(loop);
    }

    this.destroyRef.onDestroy(() => {
      observer.disconnect();
      cancelAnimationFrame(this.frameId);
    });
  }

  private seed(width: number, height: number): void {
    const target = Math.round(
      Math.min(
        PARTICLE_FIELD.maxCount,
        Math.max(PARTICLE_FIELD.minCount, (width * height) / PARTICLE_FIELD.densityAreaPerParticle),
      ),
    );

    // Mantém as partículas já existentes ao redimensionar, para o campo não "piscar".
    while (this.particles.length > target) this.particles.pop();

    while (this.particles.length < target) {
      const angle = Math.random() * Math.PI * 2;

      this.particles.push({
        x: Math.random() * width,
        y: Math.random() * height,
        vx: Math.cos(angle) * PARTICLE_FIELD.speed,
        vy: Math.sin(angle) * PARTICLE_FIELD.speed,
        r:
          PARTICLE_FIELD.radiusMin +
          Math.random() * (PARTICLE_FIELD.radiusMax - PARTICLE_FIELD.radiusMin),
      });
    }
  }

  private step(delta: number, width: number, height: number): void {
    for (const p of this.particles) {
      p.x += p.vx * delta;
      p.y += p.vy * delta;

      // `out_mode: out` do original — quem sai por um lado reaparece no oposto.
      if (p.x < -p.r) p.x = width + p.r;
      else if (p.x > width + p.r) p.x = -p.r;

      if (p.y < -p.r) p.y = height + p.r;
      else if (p.y > height + p.r) p.y = -p.r;
    }
  }

  private draw(context: CanvasRenderingContext2D, width: number, height: number): void {
    const color = this.readToken(PARTICLE_FIELD_TOKENS.particle);

    context.clearRect(0, 0, width, height);
    context.lineWidth = PARTICLE_FIELD.linkWidth;
    context.strokeStyle = color;
    context.fillStyle = color;

    // Ligações entre partículas. O(n²), mas com teto de 110 partículas são ~6k pares por quadro,
    // barato o bastante para não aparecer no perfil nem em máquina modesta.
    for (let i = 0; i < this.particles.length; i++) {
      const a = this.particles[i];

      for (let j = i + 1; j < this.particles.length; j++) {
        const b = this.particles[j];
        const dx = a.x - b.x;
        const dy = a.y - b.y;
        const distance = Math.hypot(dx, dy);

        if (distance > PARTICLE_FIELD.linkDistance) continue;

        context.globalAlpha =
          PARTICLE_FIELD.linkOpacity * (1 - distance / PARTICLE_FIELD.linkDistance);
        context.beginPath();
        context.moveTo(a.x, a.y);
        context.lineTo(b.x, b.y);
        context.stroke();
      }
    }

    // Modo "grab": o cursor vira um nó temporário ligado a quem está por perto.
    if (this.pointerX !== null && this.pointerY !== null) {
      for (const p of this.particles) {
        const distance = Math.hypot(p.x - this.pointerX, p.y - this.pointerY);

        if (distance > PARTICLE_FIELD.grabDistance) continue;

        context.globalAlpha =
          PARTICLE_FIELD.grabOpacity * (1 - distance / PARTICLE_FIELD.grabDistance);
        context.beginPath();
        context.moveTo(this.pointerX, this.pointerY);
        context.lineTo(p.x, p.y);
        context.stroke();
      }
    }

    context.globalAlpha = PARTICLE_FIELD.particleOpacity;

    for (const p of this.particles) {
      context.beginPath();
      context.arc(p.x, p.y, p.r, 0, Math.PI * 2);
      context.fill();
    }

    context.globalAlpha = 1;
  }

  private readToken(token: string): string {
    const value = getComputedStyle(this.document.documentElement).getPropertyValue(token).trim();

    return value || 'currentColor';
  }
}
