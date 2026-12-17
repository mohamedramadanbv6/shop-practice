/**
 * The catalog API, as the browser sees it.
 *
 * Mirror of `apps/api-catalog/src/Catalog.Api/Contracts/CatalogContracts.cs`:
 *   ProductResponse       -> Product
 *   CreateProductRequest  -> CreateProductBody
 */

export type StockStatus = 'in' | 'low' | 'out';

export interface Product {
  id: number;
  sku: string;
  name: string;
  category: string;
  price: number;
  stock: number;
  /** Derived by the API from `stock`, so both remotes show the same three states. */
  stockStatus: StockStatus;
}

export interface CreateProductBody {
  sku: string;
  name: string;
  category: string;
  price: number;
  stock: number;
}
