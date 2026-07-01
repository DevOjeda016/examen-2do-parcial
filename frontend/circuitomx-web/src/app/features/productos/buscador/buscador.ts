import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Category } from '../../../core/models/category.model';

@Component({
  selector: 'app-buscador',
  imports: [FormsModule],
  templateUrl: './buscador.html',
  styleUrl: './buscador.css'
})
export class Buscador {
  @Input() categories: Category[] = [];
  @Input() search = '';
  @Input() selectedCategoryId: number | null = null;

  @Output() searchChange = new EventEmitter<string>();
  @Output() categoryChange = new EventEmitter<number | null>();

  onSearchInput(value: string): void {
    this.searchChange.emit(value);
  }

  onCategoryClick(categoryId: number | null): void {
    this.selectedCategoryId = categoryId;
    this.categoryChange.emit(categoryId);
  }
}
