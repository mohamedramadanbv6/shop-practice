/**
 * The orders API, as the browser sees it.
 *
 * Mirror of `apps/api-orders/src/Orders.Api/Contracts/OrderContracts.cs`:
 *   OrderResponse        -> Order
 *   CreateOrderRequest   -> CreateOrderBody
 * If one side changes, change the other. There is no code generation here on
 * purpose: the pair is small enough to keep in step by hand, and a wrong field
 * shows up as a TypeScript error in every app that uses it.
 */

export type OrderStatus = 'pending' | 'paid' | 'shipped' | 'cancelled';

export interface Order {
  id: number;
  customerName: string;
  productSku: string;
  quantity: number;
  /** Price per unit at the moment the order was placed. */
  unitPrice: number;
  /** quantity * unitPrice, computed by the API so the client never does money maths. */
  total: number;
  status: OrderStatus;
  /** ISO 8601 in UTC, for example 2026-12-20T09:00:00+00:00. */
  createdAt: string;
}

export interface CreateOrderBody {
  customerName: string;
  productSku: string;
  quantity: number;
  unitPrice: number;
}
