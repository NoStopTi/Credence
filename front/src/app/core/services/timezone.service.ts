import { Injectable } from '@angular/core';
import { TIME_ZONE } from '../config/locale.constants';

/**
 * Converts instants to the project's time zone, whatever the browser's is. `DatePipe` does not
 * accept IANA names, so it receives the offset calculated here.
 */
@Injectable({ providedIn: 'root' })
export class TimezoneService {
  private readonly parts = new Intl.DateTimeFormat('en-US', {
    timeZone: TIME_ZONE,
    hourCycle: 'h23',
    year: 'numeric',
    month: 'numeric',
    day: 'numeric',
    hour: 'numeric',
    minute: 'numeric',
    second: 'numeric',
  });

  /** A `Date` whose local fields show the wall clock of the project's time zone. */
  toBrasilia(value: Date | string): Date {
    const [year, month, day, hour, minute, second] = this.wallClock(new Date(value));
    return new Date(year, month - 1, day, hour, minute, second);
  }

  /** Offset of the time zone at that instant, as `DatePipe` expects it: `-0300`. */
  offset(value: Date | string): string {
    const instant = new Date(value);
    const [year, month, day, hour, minute, second] = this.wallClock(instant);
    const wall = Date.UTC(year, month - 1, day, hour, minute, second);
    const minutes = Math.round((wall - instant.getTime()) / 60_000);
    const absolute = Math.abs(minutes);
    const pad = (part: number) => String(part).padStart(2, '0');

    return `${minutes < 0 ? '-' : '+'}${pad(Math.floor(absolute / 60))}${pad(absolute % 60)}`;
  }

  now(): Date {
    return this.toBrasilia(new Date());
  }

  private wallClock(instant: Date): number[] {
    const found = new Map(this.parts.formatToParts(instant).map((p) => [p.type, Number(p.value)]));
    return (['year', 'month', 'day', 'hour', 'minute', 'second'] as const).map((t) => found.get(t)!);
  }
}
