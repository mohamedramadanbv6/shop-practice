import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { routes } from './routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    // withComponentInputBinding lets a route's data object fill the inputs of the
    // component it points at, which is how RemoteHost gets its remote id and props.
    provideRouter(routes, withComponentInputBinding()),
  ],
};
