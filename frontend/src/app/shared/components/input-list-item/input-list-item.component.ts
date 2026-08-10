import { CommonModule } from '@angular/common';
import { Component, forwardRef, Input, OnChanges, SimpleChanges } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';

export interface ListItem {
  id: number | string;
  name: string;
}

@Component({
  selector: 'app-input-list-item',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],
  templateUrl: './input-list-item.component.html',
  styleUrl: './input-list-item.component.css',
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => InputListItemComponent),
      multi: true
    }
  ]
})
export class InputListItemComponent implements ControlValueAccessor, OnChanges {
  @Input() label: string = '';
  @Input() pluralLabel: string = '';
  @Input() placeholder: string = 'Selecione um item';
  @Input() maxItems: number = 10;
  @Input() allItems: ListItem[] = [];
  @Input() showEmptyAlert: boolean = true;
  
  selectedItems: ListItem[] = [];
  selectedItemId: string = '';
  private valorPendente: (number | string | ListItem)[] = [];
  
  private onChange = (value: (number | string)[]) => {};
  private onTouched = () => {};

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['allItems'])
      this.resolverItensSelecionados();
  }

  get availableItems(): ListItem[] {
    const selectedIds = this.selectedItems.map(r => r.id.toString());
    return this.allItems.filter(item => !selectedIds.includes(item.id.toString()));
  }
  
  addItem(): void {
    if (!this.selectedItemId)
      return;
        
    if (this.selectedItems.length >= this.maxItems) {
      alert(`Você pode adicionar no máximo ${this.maxItems} ${this.label}!`);
      return;
    }
    
    const selectedItem = this.allItems.find(item => 
      item.id.toString() === this.selectedItemId
    );
    
    if (selectedItem) {
      this.selectedItems.push(selectedItem);
      this.selectedItemId = '';
      this.emitir();
    }
  }
  
  removeItem(index: number): void {
    this.selectedItems.splice(index, 1);
    this.emitir();
  }
  
  writeValue(value: (number | string | ListItem)[]): void {
    this.valorPendente = value ?? [];
    this.resolverItensSelecionados();
  }
  
  registerOnChange(fn: (value: (number | string)[]) => void): void {
    this.onChange = fn;
  }
  
  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  private resolverItensSelecionados(): void {
    if (!this.valorPendente?.length || !this.allItems.length) {
      if (!this.valorPendente?.length) this.selectedItems = [];
      return;
    }

    this.selectedItems = this.valorPendente
      .map(valor => {
        const id = typeof valor === 'object' && valor !== null && 'id' in valor
          ? valor.id
          : typeof valor === 'object' && valor !== null && 'identificador' in valor
            ? (valor as ListItem).id
            : valor;
        return this.allItems.find(item => item.id.toString() === id.toString());
      })
      .filter(item => item !== undefined) as ListItem[];
  }

  private emitir(): void {
    const ids = this.selectedItems.map(r => r.id);
    this.onChange(ids);
    this.onTouched();
  }
}