import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import type { CreateProductBody, Product } from '@shop/contracts';
import { REMOTE_PROPS } from '@shop/shared';
import { Observable } from 'rxjs';
import { apiBaseUrl } from './config';

/**
 * One method per endpoint. Nothing else in this app talks to the network.
 *
 * The base URL comes from the shell when the shell is hosting (a mount prop), and
 * from this app's own config.js when it is not.
 */
@Injectable({ providedIn: 'root' })
export class CatalogApi {
  private readonly http = inject(HttpClient);
  private readonly props = inject(REMOTE_PROPS, { optional: true });

  private get baseUrl(): string {
    const url = this.props?.apiBaseUrl ?? apiBaseUrl;
    return url.replace(/\/+$/, '');
  }

  list(): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.baseUrl}/products`);
  }

  create(body: CreateProductBody): Observable<Product> {
    return this.http.post<Product>(`${this.baseUrl}/products`, body);
  }
}
