import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';
import { connection } from './app/core/config/connection';

// Manual choice of the API environment; pair it with the matching proxy.<env>.conf.json.
connection.useConnectionString('DEV');

bootstrapApplication(App, appConfig).catch((err) => console.error(err));
