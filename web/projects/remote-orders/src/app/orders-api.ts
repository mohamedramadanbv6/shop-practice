import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import type { CreateOrderBody, Order } from '@shop/contracts';
import { REMOTE_PROPS } from '@shop/shared';
import { Observable } from 'rxjs';
import { apiBaseUrl } from './config';

/**
 * One method per endpoint. Nothing else in this app talks to the network.
 *
 * The base URL comes from the shell when the shell is hosting (a mount prop), and
 * from this app's own config.js when it is not. That is the whole reason the
 * remote takes props: it never has to know where it is being displayed.
 */
@Injectable({ providedIn: 'root' })
export class OrdersApi {
  private readonly http = inject(HttpClient);
  private readonly props = inject(REMOTE_PROPS, { optional: true });

  private get baseUrl(): string {
    const url = this.props?.apiBaseUrl ?? apiBaseUrl;
    return url.replace(/\/+$/, '');
  }

  list(): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.baseUrl}/orders`);
  }

  create(body: CreateOrderBody): Observable<Order> {
    return this.http.post<Order>(`${this.baseUrl}/orders`, body);
  }
}
