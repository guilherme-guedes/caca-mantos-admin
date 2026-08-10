import { Component, EventEmitter, Input, OnChanges, Output } from '@angular/core';
import { FormGroup, ReactiveFormsModule } from '@angular/forms';
import { LojaFormService } from '../../../../services/forms/loja-form.service';
import { CommonModule, Location } from '@angular/common';
import { InputListItemComponent, ListItem } from '../../../../shared/components/input-list-item/input-list-item.component';
import { InputTemplateLojaListComponent } from '../input-template-loja-list/input-template-loja-list.component';
import { Loja } from '../../../../models/loja';
import { Template } from '../../../../models/template';

@Component({
  selector: 'app-form-loja',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule, InputListItemComponent, InputTemplateLojaListComponent],
  templateUrl: './form-loja.component.html',
  styleUrl: './form-loja.component.css'
})
export class FormLojaComponent implements OnChanges {
  formGroup: FormGroup;
  
  @Input() dadosIniciais: Loja | null = null;
  @Input() opcoesTimes: ListItem[] = [];
  @Input() opcoesTemplates: ListItem[] = [];
  @Input() templates: Template[] = [];
  @Input() titulo: string = 'Nova loja';
  @Input() salvando = false;
  @Output() onSubmited = new EventEmitter<Loja>();

  constructor(
    private readonly lojaFormService: LojaFormService,
    private readonly location: Location
  ) {
    this.formGroup = this.lojaFormService.criarForm();
  }

  ngOnChanges(): void {
    if (this.dadosIniciais)
      this.lojaFormService.atualizarForm(this.formGroup, this.dadosIniciais);
  }

  onCancelar() {
    this.location.back();
  }
  
  onSubmit() {
    if (!this.formGroup.valid || this.salvando) return;
    const loja = Object.assign({}, this.formGroup.value) as Loja;
    if (this.dadosIniciais?.id) loja.id = this.dadosIniciais.id;
    this.onSubmited.emit(loja);
  }
}
