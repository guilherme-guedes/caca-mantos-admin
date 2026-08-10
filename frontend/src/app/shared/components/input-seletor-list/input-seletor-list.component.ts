import { CommonModule } from '@angular/common';
import { Component, forwardRef, Input } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Seletor } from '../../../models/seletor';
import { TipoSeletor } from '../../../models/tipo-seletor';

@Component({
  selector: 'app-input-seletor-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './input-seletor-list.component.html',
  styleUrl: './input-seletor-list.component.css',
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => InputSeletorListComponent),
    multi: true
  }]
})
export class InputSeletorListComponent implements ControlValueAccessor {
  @Input() label = 'Seletor';

  seletores: Seletor[] = [];
  expressao = '';
  prioridade = 1;
  tipo = TipoSeletor.XPath;
  tipos = [{ valor: TipoSeletor.XPath, nome: 'XPath' }];

  private onChange = (_: Seletor[]) => {};
  private onTouched = () => {};

  adicionar(): void {
    const expressao = this.expressao.trim();
    if (!expressao) return;
    this.seletores.push({ tipo: this.tipo, expressao, prioridade: this.prioridade });
    this.expressao = '';
    this.prioridade = 1;
    this.emitir();
  }

  remover(indice: number): void {
    this.seletores.splice(indice, 1);
    this.emitir();
  }

  writeValue(value: Seletor[]): void {
    this.seletores = value ? [...value] : [];
  }

  registerOnChange(fn: (value: Seletor[]) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  private emitir(): void {
    this.onChange([...this.seletores]);
    this.onTouched();
  }
}
