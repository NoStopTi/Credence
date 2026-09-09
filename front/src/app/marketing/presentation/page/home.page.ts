import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LogoComponent } from '../../../shared/ui/logo/logo.component';
import { ParticleFieldComponent } from '../../../shared/ui/particle-field/particle-field.component';
import { HOME_FEATURES, HOME_LOGO_HEIGHT } from './home.constants';

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [RouterLink, LogoComponent, ParticleFieldComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './home.page.html',
})
export class HomePage {
  protected readonly features = HOME_FEATURES;
  protected readonly logoHeight = HOME_LOGO_HEIGHT;
}
