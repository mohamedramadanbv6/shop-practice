/**
 * One import path for every wire shape in the project:
 *
 *   import { Order, Product, ProblemDetails } from '@shop/contracts';
 *
 * Used by the shell and both remotes (and by anything else that talks to the
 * two APIs). The matching C# records live in each API's `Contracts` folder; the
 * mapping is written at the top of each file here.
 */
export * from './common';
export * from './orders';
export * from './catalog';
