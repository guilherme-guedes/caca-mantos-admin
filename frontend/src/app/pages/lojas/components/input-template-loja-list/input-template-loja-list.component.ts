import { CommonModule } from '@angular/common';
import { Component, forwardRef, Input, OnChanges } from '@angular/core';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { ListItem } from '../../../../shared/components/input-list-item/input-list-item.component';
import { TemplateLoja } from '../../../../models/template-loja';

@Component({
  selector: 'app-input-template-loja-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './input-template-loja-list.component.html',
  styleUrl: './input-template-loja-list.component.css',
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => InputTemplateLojaListComponent),
    multi: true
  }]
})
export class InputTemplateLojaListComponent implements ControlValueAccessor, OnChanges {
  @Input() opcoesTemplates: ListItem[] = [];

  itens: TemplateLoja[] = [];
  idTemplate = 0;
  site = '';
  urlBuscaTime = '';
  ativo = true;
  versao = 1;

  private onChange = (_: TemplateLoja[]) => {};
  private onTouched = () => {};

  ngOnChanges(): void {
    this.itens = [...this.itens];
  }

  adicionar(): void {
    if (!this.idTemplate || !this.site.trim() || !this.urlBuscaTime.trim()) return;
    this.itens.push({
      id: 0,
      idLoja: '',
      idTemplate: this.idTemplate,
      site: this.site.trim(),
      urlBuscaTime: this.urlBuscaTime.trim(),
      ativo: this.ativo,
      versao: this.versao < 1 ? 1 : this.versao,
      template: null
    });
    this.idTemplate = 0;
    this.site = '';
    this.urlBuscaTime = '';
    this.ativo = true;
    this.versao = 1;
    this.emitir();
  }

  remover(indice: number): void {
    this.itens.splice(indice, 1);
    this.emitir();
  }

  nomeTemplate(idTemplate: number): string {
    return this.opcoesTemplates.find(t => t.id.toString() === idTemplate.toString())?.name ?? `#${idTemplate}`;
  }

  writeValue(value: TemplateLoja[]): void {
    this.itens = value ? [...value] : [];
  }

  registerOnChange(fn: (value: TemplateLoja[]) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  private emitir(): void {
    this.onChange([...this.itens]);
    this.onTouched();
  }
}
