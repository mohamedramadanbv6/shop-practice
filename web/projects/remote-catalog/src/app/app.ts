import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import type { CreateProductBody, Product, StockStatus } from '@shop/contracts';
import { BadgeTone, PageHeader, StatusBadge, describeProblem } from '@shop/shared';
import { CatalogApi } from './catalog-api';
import { loadBuildCommit } from './config';

/**
 * The catalog screen. Same shape as the orders remote, different domain and a
 * different API: that is the point of two remotes instead of one big app.
 */
@Component({
  selector: 'shop-remote-catalog',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [FormsModule, PageHeader, StatusBadge],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class RemoteCatalog implements OnInit {
  private readonly api = inject(CatalogApi);

  protected readonly products = signal<Product[]>([]);
  protected readonly loading = signal(false);
  protected readonly notice = signal<string | null>(null);
  protected readonly problem = signal<string | null>(null);
  protected readonly fieldErrors = signal<Record<string, string[]>>({});
  protected readonly commit = signal('local');

  protected form = { sku: '', name: '', category: '', price: 0, stock: 0 };

  public ngOnInit(): void {
    this.refresh();
    void loadBuildCommit().then((commit) => this.commit.set(commit));
  }

  protected refresh(): void {
    this.loading.set(true);

    this.api.list().subscribe({
      next: (products) => {
        this.products.set(products);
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

    const body: CreateProductBody = {
      sku: this.form.sku,
      name: this.form.name,
      category: this.form.category,
      price: Number(this.form.price),
      stock: Number(this.form.stock),
    };

    this.api.create(body).subscribe({
      next: (product) => {
        this.notice.set(`${product.name} (${product.sku}) added.`);
        this.form = { sku: '', name: '', category: '', price: 0, stock: 0 };
        this.refresh();
      },
      error: (error: unknown) => this.showProblem(error),
    });
  }

  /** The one place this app decides how a stock status should look. */
  protected toneFor(status: StockStatus): BadgeTone {
    switch (status) {
      case 'in':
        return 'ok';
      case 'low':
        return 'warn';
      default:
        return 'bad';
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
