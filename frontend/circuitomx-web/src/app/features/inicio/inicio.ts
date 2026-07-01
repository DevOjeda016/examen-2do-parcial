import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { Product } from '../../core/models/product.model';

@Component({
  selector: 'app-inicio',
  imports: [RouterLink, CurrencyPipe],
  templateUrl: './inicio.html',
  styleUrl: './inicio.css'
})
export class Inicio implements OnInit {
  private productService = inject(ProductService);
  featuredProducts = signal<Product[]>([]);

  ngOnInit(): void {
    this.productService.getAll().subscribe(products => {
      this.featuredProducts.set(products.slice(0, 3));
    });
  }
}
