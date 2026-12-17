import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import type { CreateOrderBody, Order, OrderStatus } from '@shop/contracts';
import { BadgeTone, PageHeader, StatusBadge, describeProblem } from '@shop/shared';
import { loadBuildCommit } from './config';
import { OrdersApi } from './orders-api';

/**
 * The orders screen. It is an ordinary Angular component: the fact that the shell
 * mounts it inside a slot, from another origin, changes nothing here.
 */
@Component({
  selector: 'shop-remote-orders',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [FormsModule, PageHeader, StatusBadge],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class RemoteOrders implements OnInit {
  private readonly api = inject(OrdersApi);

  protected readonly orders = signal<Order[]>([]);
  protected readonly loading = signal(false);
  protected readonly notice = signal<string | null>(null);
  protected readonly problem = signal<string | null>(null);
  protected readonly fieldErrors = signal<Record<string, string[]>>({});
  protected readonly commit = signal('local');

  protected form = { customerName: '', productSku: '', quantity: 1, unitPrice: 0 };

  public ngOnInit(): void {
    this.refresh();
    void loadBuildCommit().then((commit) => this.commit.set(commit));
  }

  /** Loads the list again. Called on start and after every change. */
  protected refresh(): void {
    this.loading.set(true);

    this.api.list().subscribe({
      next: (orders) => {
        this.orders.set(orders);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.loading.set(false);
        this.showProblem(error);
      },
    });
  }

  protected create(): void {
    this.clearMessages();

    const body: CreateOrderBody = {
      customerName: this.form.customerName,
      productSku: this.form.productSku,
      quantity: Number(this.form.quantity),
      unitPrice: Number(this.form.unitPrice),
    };

    this.api.create(body).subscribe({
      next: (order) => {
        this.notice.set(`Order #${order.id} saved for ${order.customerName}.`);
        this.form = { customerName: '', productSku: '', quantity: 1, unitPrice: 0 };
        this.refresh();
      },
      error: (error: unknown) => this.showProblem(error),
    });
  }

  /** The one place this app decides how an order status should look. */
  protected toneFor(status: OrderStatus): BadgeTone {
    switch (status) {
      case 'paid':
      case 'shipped':
        return 'ok';
      case 'cancelled':
        return 'bad';
      default:
        return 'warn';
    }
  }

  protected fieldError(field: string): string | null {
    return this.fieldErrors()[field]?.[0] ?? null;
  }

  protected dismiss(): void {
    this.clearMessages();
  }

  private clearMessages(): void {
    this.notice.set(null);
    this.problem.set(null);
    this.fieldErrors.set({});
  }

  private showProblem(error: unknown): void {
    const problem = describeProblem(error);
    this.fieldErrors.set(problem.fieldErrors);
    this.problem.set(problem.message);
  }
}
