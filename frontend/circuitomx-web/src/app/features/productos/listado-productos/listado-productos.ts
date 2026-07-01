import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProductService } from '../../../core/services/product.service';
import { CategoryService } from '../../../core/services/category.service';
import { Product } from '../../../core/models/product.model';
import { Category } from '../../../core/models/category.model';
import { Buscador } from '../buscador/buscador';

@Component({
  selector: 'app-listado-productos',
  imports: [CurrencyPipe, RouterLink, Buscador],
  templateUrl: './listado-productos.html',
  styleUrl: './listado-productos.css'
})
export class ListadoProductos implements OnInit {
  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  products = signal<Product[]>([]);
  categories = signal<Category[]>([]);
  search = '';
  selectedCategoryId: number | null = null;
  loading = signal(true);
  errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.categoryService.getAll().subscribe(categories => this.categories.set(categories));

    this.route.queryParamMap.subscribe(params => {
      this.search = params.get('search') ?? '';
      const categoryIdParam = params.get('categoryId');
      this.selectedCategoryId = categoryIdParam ? Number(categoryIdParam) : null;
      this.loadProducts();
    });
  }

  private loadProducts(): void {
    this.loading.set(true);
    this.errorMessage.set(null);
    this.productService
      .getAll(this.search || undefined, this.selectedCategoryId ?? undefined)
      .subscribe({
        next: products => {
          this.products.set(products);
          this.loading.set(false);
        },
        error: (err: Error) => {
          this.errorMessage.set(err.message);
          this.loading.set(false);
        }
      });
  }

  onSearchChange(search: string): void {
    this.updateQueryParams({ search: search || null });
  }

  onCategoryChange(categoryId: number | null): void {
    this.updateQueryParams({ categoryId: categoryId ?? null });
  }

  private updateQueryParams(params: Record<string, string | number | null>): void {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: params,
      queryParamsHandling: 'merge'
    });
  }
}
